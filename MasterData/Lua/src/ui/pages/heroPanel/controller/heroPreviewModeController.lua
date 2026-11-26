local this = class("heroPreviewModeController", require("ui.pages.heroPanel.controller.heroPreviewModeControllerBase"))
local uiTopBarTpl = L_GameTpl:getUiTopBarTpl()
local trailShowModuleTypes = {
  [L_Const.heroModuleType.Property] = true,
  [L_Const.heroModuleType.Talent] = false,
  [L_Const.heroModuleType.Accessory] = true,
  [L_Const.heroModuleType.Data] = true
}

function this:getShowModuleTypes()
  if self:showCurrentProperty() then
    return trailShowModuleTypes
  end
  return this.super.getShowModuleTypes(self)
end

function this:getHomeName()
  local tpl_uiTopBar = uiTopBarTpl:getTplByPageName("pageHero")
  local name = uiTopBarTpl:getBackTxt(tpl_uiTopBar, 3)
  local resource = uiTopBarTpl:getResourceBar(tpl_uiTopBar, 3)
  local tb = L_LuaToCSharpUtil.parseLuaCfgList(resource)
  C_IntegrateMgr.TopBarModule:Lua_SetResourcesByResList(tb)
  return name
end

function this:setCurrentProperty(b)
  self.currentProperty = b
end

function this:showCurrentProperty()
  return self.currentProperty
end

function this:getSelectConfigId()
  local hero = L_HeroStore:getHero(self:getSelectGuid())
  if hero then
    return L_HeroStore:getHeroConfigId(hero)
  end
  return this.super.getSelectConfigId(self)
end

function this:checkModuleIsShow(moduleType)
  if moduleType == L_Const.heroModuleType.Grade then
    return self.parent:checkCanShowGrade(true)
  else
    return this.super.checkModuleIsShow(self, moduleType)
  end
end

function this:checkShowFavorabilityInfo()
  return false
end

return this
