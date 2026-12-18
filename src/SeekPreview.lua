-- VLC calls trigger only for an explicit menu action, never on shutdown.
function descriptor()
 return {title="Toggle Seek Preview",version="1.2.0",author="Seek Preview",
  shortdesc="Toggle Seek Preview",description="Remember previews across VLC restarts.",
  capabilities={"trigger"}}
end

function trigger()
 local path=vlc.config.userdatadir().."\\SeekPreview\\enabled.txt"
 local f=io.open(path,"rb")
 local wasOn=true
 if f then wasOn=f:read(1)~="0" f:close() end
 f=io.open(path,"wb")
 if not f then vlc.msg.err("Seek Preview cannot save its preference") return end
 local ok=f:write(wasOn and "0" or "1")
 if not f:close() or not ok then vlc.msg.err("Seek Preview preference write failed") return end
 vlc.osd.message(wasOn and "Seek Preview OFF" or "Seek Preview ON")
end
