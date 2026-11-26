local this = class("moduleTutorialDesc", G_UIModuleBase)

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
    local addModule = addModuleGeneric(CS.Lens.Gameplay.UI.ModuleShortcutRichText, CS.UnityEngine.GameObject)
    self.transferModule = addModule(moduleParent.csharpPage, moduleParent.csharpPage, self.gameObject)
  end
end

function this:setText(text)
  if self.transferModule then
    self.transferModule:SetText(text)
  end
end

return this
