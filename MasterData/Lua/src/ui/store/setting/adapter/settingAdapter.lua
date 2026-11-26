local this = class("settingAdapter")

function this:ctor()
end

function this:adapt(id, value)
  error("lua设置已废弃，如果还有在调用的@wangsongyan  调用堆栈" .. debug.traceback())
  if self[id] then
    self[id](self, value)
  else
  end
end

return this
