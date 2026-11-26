local this = {}

function this:showNormalMsgByKey(str, param, overrideLen)
  local msg
  local langStr = L_WordsTpl:getValue(str, param)
  if string.isEmpty(langStr) then
    self:showNormalMsg(str, overrideLen)
    return
  end
  self:showNormalMsg(langStr, overrideLen)
end

function this:showNormalMsg(str, overrideLen)
  CS.Lens.Gameplay.Modules.Azur.WorldAdapter.ShowFlyMsg(str, false, nil, overrideLen or 1)
end

return this
