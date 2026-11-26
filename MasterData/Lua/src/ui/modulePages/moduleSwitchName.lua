local this = class("moduleSwitchName", G_UIModuleBase)

function this.bind()
  return {}
end

function this.methods()
  return {}
end

function this:toBind(uiBinding)
  if self.parent then
    local moduleParent = self.parent
    while moduleParent and not moduleParent.csharpPage do
      moduleParent = moduleParent.parent
    end
    if moduleParent and moduleParent.csharpPage then
      self.super.toBind(self, uiBinding)
      local addModuleGeneric = xlua.get_generic_method(moduleParent.csharpPage:GetType(), "AddModuleMulti")
      local addModule = addModuleGeneric(CS.Lens.Gameplay.UI.ModuleSwitchName, CS.UnityEngine.GameObject)
      self.transferModule = addModule(moduleParent.csharpPage, moduleParent.csharpPage, self.gameObject)
    end
  end
end

function this:initModule(localKey, switchCallback)
  self.transferModule:InitData(localKey, switchCallback)
end

return this
