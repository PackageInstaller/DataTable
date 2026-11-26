local this = class("moduleCommonBottomTab", G_UIModuleBase)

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
    local addModule = addModuleGeneric(CS.Lens.Gameplay.UI.ModuleCommonBottomTab, CS.UnityEngine.GameObject)
    self.transferModule = addModule(moduleParent.csharpPage, moduleParent.csharpPage, self.gameObject)
  end
end

function this:setData(param)
  if self.transferModule then
    self.transferModule:Lua_SetData(param)
  end
end

function this:selectTab(luaIndex, notify, force)
  if self.transferModule then
    self.transferModule:Lua_SelectTab(luaIndex, notify, force)
  end
end

function this:selectTabById(tabId, notify, force)
  if self.transferModule then
    return self.transferModule:SelectTabById(tabId, notify, force)
  end
  return false
end

function this:switchToPrevTab()
  if self.transferModule then
    self.transferModule:SwitchToPrevTab()
  end
end

function this:switchToNextTab()
  if self.transferModule then
    self.transferModule:SwitchToNextTab()
  end
end

return this
