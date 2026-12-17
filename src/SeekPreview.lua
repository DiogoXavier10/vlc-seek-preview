function descriptor()
 return {title="Seek Preview",version="1.1.1",author="Seek Preview",shortdesc="Seek Preview",description="Hover over the timeline to preview local video.",capabilities={"input-listener"}}
end
function publish(value)
 local f=io.open(vlc.config.userdatadir().."\\SeekPreview\\current.txt","wb")
 if f then f:write(value) f:close() end
end
function input_changed()
 local item=vlc.input.item()
 local path=item and item:uri() or ""
 publish(path:match("^file:///") and path or "-")
end
local launcher = "seekpreview"
local warning
function activate()
 input_changed()
 if vlc.sd.is_loaded(launcher) then vlc.sd.remove(launcher) end
 vlc.sd.add(launcher)
 if vlc.sd.is_loaded(launcher) then
  vlc.sd.remove(launcher)
 else
  warning = vlc.dialog("Seek Preview")
  warning:add_label("Launcher unavailable. Check installation and restart VLC.")
  warning:show()
 end
end
function deactivate()
 if warning then warning:delete() warning=nil end
 publish("quit")
end
function close() vlc.deactivate() end
