function descriptor()
 return {title="Seek Preview",version="1.0.0",author="Seek Preview",shortdesc="Seek Preview",description="Hover over the timeline to preview local video.",capabilities={"input-listener"}}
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
function activate()
 input_changed()
 os.execute('start "" /b "%APPDATA%\\vlc\\SeekPreview\\SeekPreview.exe"')
end
function deactivate() publish("quit") end
function close() vlc.deactivate() end
