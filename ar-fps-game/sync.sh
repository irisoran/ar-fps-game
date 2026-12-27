#!/usr/bin/env bash
# مزامنة تلقائية كل دقيقة. أوقفها بـ Ctrl+C
cd "$(dirname "$0")" || exit 1
while true; do
  if [ -n "$(git status --porcelain)" ]; then
    git add -A && git commit -m "sync $(date '+%F %T')"
  fi
  git pull --rebase && git push || echo "فشلت المزامنة، تحقق من الرسالة أعلاه"
  sleep 60
done
