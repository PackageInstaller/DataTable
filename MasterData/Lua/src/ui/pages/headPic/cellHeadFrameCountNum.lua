local this = class("cellHeadFrameCountNum", G_UIModuleBase)
local _playerDressTpl = L_GameTpl:getPlayercardDressTpl()

function this.bind()
  return {img = nil}
end

function this:open()
end

function this:refresh()
  local num = self.bind.num
  if num ~= nil then
    local tpl = _playerDressTpl:getTplById(self.bind.dressId)
    if tpl then
      local pathList = _playerDressTpl:getNumRes(tpl)
      local path = pathList[num + 1]
      self.bind.img = path
    end
  end
end

return this
