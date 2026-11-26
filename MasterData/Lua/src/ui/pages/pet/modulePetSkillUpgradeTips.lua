local this = class("modulePetSkillUpgradeTips", G_UIModuleBase)

function this.bind()
  return {
    list_capacity = {
      moduleName = "pages/pet/new/cellPetNewTipSkill"
    },
    module_curSkill = {
      moduleName = "pages/pet/new/cellPetNewTipSkill"
    },
    module_nextSkill = {
      moduleName = "pages/pet/new/cellPetNewTipSkill"
    },
    active_maxLevel = false,
    active_upgrade = true
  }
end

function this:Init(data)
  self:clearRefreshBubbleTask()
  self.pet = data.pet
  self.skillData = data.skillData
  self.isMaxStage = data.isMaxStage
  self.clickedIndex = data.clickedIndex
  if self.isMaxStage then
    self:showMaxLevelMode()
  else
    self:showUpgradeMode()
  end
end

function this:close()
  self:clearRefreshBubbleTask()
  this.super.close(self)
end

function this:showMaxLevelMode()
  self.bind.active_maxLevel = true
  self.bind.active_upgrade = false
  local listData = {}
  for i, v in ipairs(self.skillData) do
    table.insert(listData, {kiboInfo = v, isKiboFProperty = false})
  end
  self.bind.list_capacity:clear()
  self.bind.list_capacity:insert_array(listData)
  for _, v in pairs(self.modules.list_capacity) do
    v:showDetail(true)
  end
  self:updateContentHeight()
end

function this:showUpgradeMode()
  self.bind.active_maxLevel = false
  self.bind.active_upgrade = true
  local clickedSkill = self.skillData[self.clickedIndex]
  if not clickedSkill then
    return
  end
  self.modules.module_curSkill:setKiboInfo(clickedSkill, false)
  self.modules.module_curSkill:showDetail(true)
  local nextKiboInfo = self:buildNextKiboInfo(clickedSkill)
  self.modules.module_nextSkill:setKiboInfo(nextKiboInfo, false)
  self.modules.module_nextSkill:showDetail(true)
  self:updateContentHeight()
end

function this:updateContentHeight()
  self:applyContentHeight()
  self:scheduleRefreshBubble()
end

function this:applyContentHeight()
  if not self.bindComponents or not self.bindComponents.rect_content then
    return
  end
  local rect = self.bindComponents.rect_content
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rect)
  local vlg = rect:GetComponent("VerticalLayoutGroup")
  if vlg then
    local height = vlg.preferredHeight
    rect:SetSizeWithCurrentAnchors(1, height)
    self.bindComponents.layoutElement_content.preferredHeight = height
  end
end

function this:scheduleRefreshBubble()
  self:clearRefreshBubbleTask()
  self._refreshBubbleTaskId = FrameScheduler.add(function()
    self._refreshBubbleTaskId = nil
    self:refreshBubbleBg()
  end, 1)
end

function this:clearRefreshBubbleTask()
  if self._refreshBubbleTaskId then
    FrameScheduler.remove(self._refreshBubbleTaskId)
    self._refreshBubbleTaskId = nil
  end
end

function this:refreshBubbleBg()
  if not self.isBind or self.tipRefreshBgFun == nil then
    return
  end
  self:applyContentHeight()
  self.tipRefreshBgFun()
end

function this:buildNextKiboInfo(kiboInfo)
  if not kiboInfo.skillLevelTpl then
    return kiboInfo
  end
  local curLevel = tonumber(tostring(kiboInfo.skillLv):match("%d+")) or 1
  local nextLevel = curLevel + 1
  local skillLevelTpl = L_GameTpl:getSkillLevelTpl()
  local nextTpl = skillLevelTpl:getTplByIdAndLevel(kiboInfo.skillId, nextLevel)
  local nextKiboInfo = {
    index = kiboInfo.index,
    listIndex = kiboInfo.listIndex,
    skillId = kiboInfo.skillId,
    skillSlot = kiboInfo.skillSlot,
    skillName = kiboInfo.skillName,
    skillElement = kiboInfo.skillElement,
    skillLv = tostring(nextLevel),
    itemIcon = kiboInfo.itemIcon,
    skillLevelShow = kiboInfo.skillLevelShow,
    levelLabel = kiboInfo.levelLabel,
    skillPowerName = kiboInfo.skillPowerName,
    name = kiboInfo.name,
    describe = kiboInfo.describe,
    skillPower = kiboInfo.skillPower,
    skillCd = kiboInfo.skillCd,
    skillLevelTpl = kiboInfo.skillLevelTpl,
    isPreview = true
  }
  if nextTpl then
    nextKiboInfo.describe = skillLevelTpl:getSkillDescribe(nextTpl) or ""
    nextKiboInfo.skillPower = skillLevelTpl:getSkillPower(nextTpl)
    local skillSubLogicTpl = L_GameTpl:getSkillsubLogicTpl()
    local subTpl = skillSubLogicTpl:getTplById(skillLevelTpl:getSkillGroupId(nextTpl))
    nextKiboInfo.skillCd = skillSubLogicTpl:getCoolDown(subTpl)
    nextKiboInfo.skillLevelTpl = nextTpl
  end
  return nextKiboInfo
end

return this
