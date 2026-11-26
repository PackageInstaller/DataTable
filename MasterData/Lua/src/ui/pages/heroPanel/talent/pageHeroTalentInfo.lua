local this = class("pageHeroTalentInfo", G_UIPageBase)
local talentRuneTpl = L_GameTpl:getTalentRuneTpl()

function this:created(...)
  this.super.created(self, ...)
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(function()
    error(111)
    if not L_UI:checkPageOpen("pageHeroTalentInfo") then
      return
    end
    L_UI:close(self.pageName)
  end)
end

function this.bind()
  return {
    runeTypeText = "",
    runeIcon = "",
    bg_runeTypeText = "",
    txt_hold_num = "",
    moduleCurrency = {
      moduleName = "modulePages/moduleCurrency"
    },
    moduleTalentContent = {
      moduleName = "pages/heroPanel/talent/moduleTalentContent"
    }
  }
end

function this.methods()
  return {}
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  self.isRuneEquipRequestPending = false
  self.onEvent_composeSuccessHandle = handler(self, self.onEvent_composeSuccess)
  C_BagEvent.instance:Listen(C_EBagEvent.BagChange, self.onEvent_composeSuccessHandle)
  self.onEvent_runeEquipFeedbackBeginHandle = handler(self, self.onEvent_runeEquipFeedbackBegin)
  self.onEvent_runeEquipFeedbackClosedHandle = handler(self, self.onEvent_runeEquipFeedbackClosed)
  AzurWorld.heroMgr:RegisterEvent(C_EHeroEvent.ERuneEquipFeedbackBegin, self.onEvent_runeEquipFeedbackBeginHandle)
  AzurWorld.heroMgr:RegisterEvent(C_EHeroEvent.ERuneEquipFeedbackClosed, self.onEvent_runeEquipFeedbackClosedHandle)
  self.options = options
  self:initPage()
end

function this:close(options)
  C_BagEvent.instance:Cancel(C_EBagEvent.BagChange, self.onEvent_composeSuccessHandle)
  AzurWorld.heroMgr:UnregisterEvent(C_EHeroEvent.ERuneEquipFeedbackBegin, self.onEvent_runeEquipFeedbackBeginHandle)
  AzurWorld.heroMgr:UnregisterEvent(C_EHeroEvent.ERuneEquipFeedbackClosed, self.onEvent_runeEquipFeedbackClosedHandle)
  self.onEvent_runeEquipFeedbackBeginHandle = nil
  self.onEvent_runeEquipFeedbackClosedHandle = nil
end

function this:onEvent_runeEquipFeedbackBegin(enum, varList)
  local hero = varList:GetObject(0)
  if hero and L_HeroStore:getHeroGuid(hero) == self.options.heroGuid then
    self.isRuneEquipRequestPending = true
  end
end

function this:onEvent_runeEquipFeedbackClosed(enum, varList)
  local hero = varList:GetObject(0)
  if not hero or L_HeroStore:getHeroGuid(hero) ~= self.options.heroGuid or not self.isRuneEquipRequestPending then
    return
  end
  self.isRuneEquipRequestPending = false
  self:initPage()
end

function this:onEvent_composeSuccess()
  self:initPage(true)
end

function this:initPage(isCompose)
  if self.isRuneEquipRequestPending then
    return
  end
  local runeTpl = talentRuneTpl:getTplById(self.options.runeId)
  local itemId = talentRuneTpl:getRuneItem(runeTpl)
  local item = L_ItemTplManager:getCommonItem(itemId)
  self.bind.runeIcon = item.icon
  self.isLackRune = C_BagMgr:getItemNumByItemId(itemId) <= 0
  self.bind.txt_hold_num = L_WordsTpl:getValue("ui_hero_rune_stock", {
    [0] = C_BagMgr:getItemNumByItemId(itemId)
  })
  local runeSkills = talentRuneTpl:getRuneSkill(runeTpl)
  local hasSkill = 0 < #runeSkills
  self.modules.moduleTalentContent:initPage(table.clone(self.options))
  self.bind.runeTypeText = talentRuneTpl:getRuneTypeName(runeTpl)
  self.bind.bg_runeTypeText = talentRuneTpl:getRuneTypeEngName(runeTpl)
  local tpl_sys = L_GameTpl:getSystemUnlockTpl():getTplById(L_SystemConst.enum.heroTalent)
  self.modules.moduleCurrency:refreshRes(tpl_sys)
end

return this
