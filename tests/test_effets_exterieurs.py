"""Gardes des effets extérieurs : pas de suppression ni de publication hors d'un terminal."""

import importlib.util
import os
import pty
import subprocess
import unittest
from pathlib import Path
from unittest import mock

ROOT = Path(__file__).resolve().parent.parent
spec = importlib.util.spec_from_file_location("discord_reports", ROOT / "mod/tools/discord_reports.py")
reports = importlib.util.module_from_spec(spec)
spec.loader.exec_module(reports)


def stdin(tty: bool):
    return mock.patch.object(reports.sys, "stdin", mock.Mock(isatty=lambda: tty))


class DeleteGuard(unittest.TestCase):
    def test_refuses_yes_outside_terminal(self):
        with stdin(False), self.assertRaises(SystemExit) as e:
            reports.confirm_delete(["1"], yes=True)
        self.assertIn("refused", str(e.exception))

    def test_cmd_delete_stops_before_any_call(self):
        with stdin(False), mock.patch.object(reports, "find") as find, self.assertRaises(SystemExit):
            reports.cmd_delete(["--yes", "1"])
        find.assert_not_called()

    def test_yes_in_terminal_passes(self):
        with stdin(True):
            reports.confirm_delete(["1"], yes=True)

    def test_terminal_asks_and_accepts(self):
        with stdin(True), mock.patch("builtins.input", return_value="y"):
            reports.confirm_delete(["1"], yes=False)

    def test_terminal_asks_and_declines(self):
        with stdin(True), mock.patch("builtins.input", return_value=""), self.assertRaises(SystemExit):
            reports.confirm_delete(["1"], yes=False)


class PublishGuard(unittest.TestCase):
    script = str(ROOT / "mod/workshop/publish.sh")

    def test_refuses_yes_outside_terminal(self):
        r = subprocess.run(["bash", self.script, "--yes", "private"], stdin=subprocess.DEVNULL,
                           capture_output=True, text=True)
        self.assertEqual(r.returncode, 1)
        self.assertIn("publish refused", r.stderr)

    def test_terminal_asks_and_declines(self):
        # Réponse « n » : seule issue qui ne lance pas la publication.
        pid, fd = pty.fork()
        if pid == 0:
            os.execvp("bash", ["bash", self.script, "private"])
        out = b""
        os.write(fd, b"n\n")
        try:
            while chunk := os.read(fd, 1024):
                out += chunk
        except OSError:
            pass
        _, status = os.waitpid(pid, 0)
        self.assertIn(b"Publish the mod", out)
        self.assertEqual(os.waitstatus_to_exitcode(status), 1)


if __name__ == "__main__":
    unittest.main()
