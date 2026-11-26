local this = {}
local QuickRouletteClickPathIds = {
  20,
  21,
  22,
  23,
  24,
  25,
  26,
  27,
  28
}

function this:setGuideNavigationGo(go, isAutoSubmit)
  if go == nil then
    self.navigationTb = nil
    return
  end
  self.navigationTb = {submitGo = go, autoSubmit = isAutoSubmit}
end

function this:getGuideNavigationGo()
  if self:isGuideInputSuspended() then
    return nil
  end
  return self.navigationTb
end

function this:setRStickRouletteIndex(index)
  self.rouletteIndex = index
end

function this:getRStickRouletteTargetPath()
  if not self.rouletteIndex then
    return nil
  end
  local clickPathId = QuickRouletteClickPathIds[self.rouletteIndex]
  if not clickPathId then
    return nil
  end
  local guideClickPathTpl = L_GameTpl:getGuideClickPathTpl():getTplById(clickPathId)
  if not guideClickPathTpl then
    return nil
  end
  return L_GameTpl:getGuideClickPathTpl():getPath(guideClickPathTpl)
end

return this
