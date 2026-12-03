#!/bin/sh
# Stage <project>/Packages/manifest.json without the Unity CLI's Pipeline package,
# leaving the working copy (which the CLI needs) untouched, then hide the local
# difference from `git status`.
#   scripts/stage-manifest.sh junkyard
set -e
f="$1/Packages/manifest.json"
git update-index --no-skip-worktree "$f" 2>/dev/null || true
# Dropping the Pipeline line (always the last dependency) leaves a trailing comma
# on the line before the closing "  }"; the awk strips it. awk rather than
# `sed -z`, which only GNU sed has: macOS's BSD sed rejects it. A CRLF line
# ending, as on a Windows checkout, is kept as found.
clean=$(grep -v '"com\.unity\.pipeline"' "$f" | awk '
    NR > 1 {
        if ($0 ~ /^  }\r?$/) { if (prev ~ /,\r$/) sub(/,\r$/, "\r", prev); else sub(/,$/, "", prev) }
        print prev
    }
    { prev = $0 }
    END { if (NR > 0) print prev }
' | git hash-object -w --stdin)
git update-index --add --cacheinfo 100644,"$clean","$f"
git update-index --skip-worktree "$f"
echo "staged $f without com.unity.pipeline"
