local this = class("moduleGuideClickTipsBox", G_UIModuleBase)

function this.bind()
  return {}
end

function this.methods()
  return {}
end

function this:toBind(uiBinding)
  self.super.toBind(self, uiBinding)
  local moduleParent = self.parent
  while moduleParent and not moduleParent.csharpPage do
    moduleParent = moduleParent.parent
  end
  if moduleParent and moduleParent.csharpPage then
    local addModuleGeneric = xlua.get_generic_method(moduleParent.csharpPage:GetType(), "AddModule", 1)
    local addModule = addModuleGeneric(CS.Lens.Gameplay.UI.ModuleGuideClickTipsBox, CS.UnityEngine.GameObject)
    self.transferModule = addModule(moduleParent.csharpPage, moduleParent.csharpPage, self.gameObject)
  end
end

function this:setTipText(text)
  if self.transferModule then
    self.transferModule:SetTipText(text)
  end
end

function this:setStarNodeActive(active)
  if self.transferModule then
    self.transferModule:SetStarNodeActive(active)
  end
end

function this:setStarAnchoredPos(pos)
  if self.transferModule then
    self.transferModule:SetStarAnchoredPos(pos)
  end
end

function this:setTabDirection(direction)
  if self.transferModule then
    self.transferModule:SetTabDirection(direction)
  end
end

function this:setHeadIcon(icon)
  if self.transferModule then
    self.transferModule:SetHeadIcon(icon)
  end
end

function this:setArrowIconActive(active)
  if self.transferModule then
    self.transferModule:SetArrowIconActive(active)
  end
end

function this:setDotIconActive(active)
  if self.transferModule then
    self.transferModule:SetDotIconActive(active)
  end
end

function this:setProgressActive(active)
  if self.transferModule then
    self.transferModule:SetProgressActive(active)
  end
end

function this:setProgressValue(value)
  if self.transferModule then
    self.transferModule:SetProgressValue(value)
  end
end

return this
