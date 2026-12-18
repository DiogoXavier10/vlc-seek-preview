-- Runs inside VLC only. The extension records explicit choices in enabled.txt.
local folder=vlc.config.userdatadir().."\\SeekPreview\\"
local launcher="seekpreview"
local last=nil
local running=false
local nextTry=0

local function enabled()
 local f=io.open(folder.."enabled.txt","rb")
 if not f then return true end
 local value=f:read(1)
 f:close()
 return value~="0"
end

local function publish(value)
 if value==last then return true end
 local f=io.open(folder.."current.txt","wb")
 if not f then return false end
 local ok=f:write(value)
 if not f:close() or not ok then return false end
 last=value
 return true
end

local function update()
 if not enabled() then
  if publish("quit") then running=false nextTry=0 end
  return
 end
 local item=vlc.input.item()
 local uri=item and item:uri() or ""
 local value=uri:match("^file:///") and uri or "-"
 if not publish(value) or value=="-" or running then return end
 if vlc.misc.mdate()<nextTry then return end
 nextTry=vlc.misc.mdate()+5000000
 if vlc.sd.is_loaded(launcher) then vlc.sd.remove(launcher) end
 vlc.sd.add(launcher)
 running=vlc.sd.is_loaded(launcher)
 if running then
  vlc.sd.remove(launcher)
 else
  vlc.msg.err("Seek Preview launcher unavailable. Check VLC_PLUGIN_PATH.")
 end
end

repeat
 local ok,err=pcall(update)
 if not ok then vlc.msg.err(tostring(err)) end
until not pcall(vlc.misc.mwait,vlc.misc.mdate()+250000)
-- Session cleanup must not change the user's saved choice.
publish("quit")
