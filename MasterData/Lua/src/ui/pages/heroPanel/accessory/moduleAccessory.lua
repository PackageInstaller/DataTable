local this = class("moduleAccessory", require("ui.pages.HeroPanel.moduleHeroBase"))
local _accessoryTpl = L_GameTpl:getAccessoryTpl()
local _heroInterimTpl = L_GameTpl:getHeroInterimTpl()
local pageAccessorySoulEssenceListContentName = "pageAccessorySoulEssenceEquipment"
local ANIM_IN = "anim_accessory_in"
local ANIM_CHANGE = "anim_accessory_change"
local CHANGE_REFRESH_DELAY = 0.24
local CHANGE_REFRESH_TIMER = "accessoryChangeRefresh"
local accessory = {
  L_AccessoryConst.accessoryType.earring,
  L_AccessoryConst.accessoryType.pants,
  L_AccessoryConst.accessoryType.weapon,
  L_AccessoryConst.accessoryType.coat,
  L_AccessoryConst.accessoryType.ring
}
local slotModuleNames = {
  "cellAccessorySlotEarring",
  "cellAccessorySlotPants",
  "cellAccessorySlotWeapon",
  "cellAccessorySlotCoat",
  "cellAccessorySlotRing"
}
local accessoryDisplayIndex = {
  3,
  4,
  2,
  1
}

local function isSameGuid(a, b)
  if math.isEmpty(a) or math.isEmpty(b) then
    return math.isEmpty(a) and math.isEmpty(b)
  end
  return a == b
end

local function fillSlotDisplay(slotData, accessoryId, quality, isGold, level)
  local tpl = _accessoryTpl:getTplById(accessoryId)
  slotData.go_equipped = true
  slotData.go_empty = false
  slotData.accessoryId = accessoryId
  slotData.img_quality_angle = string.format("UI/Atlas/EquipmentRarityep/tex_icon_equipment_rarityep_%s.png", quality + 1)
  local iconPath = _accessoryTpl:getSlotIcon(tpl)
  slotData.img_icon = isGold and iconPath:gsub("%.png$", "_G.png") or iconPath
  slotData.txt_level = tostring(level)
  local headRank = _accessoryTpl:getHeadRank(tpl)
  slotData.go_headRank = 0 < headRank
  if 0 < headRank then
    slotData.img_headRank = C_AccessoryMgr:getAccessoryHeadRankIcon(headRank)
  end
end

local function onClickAccessorySlot(self, data)
  if self:showCurrentProperty() or data == nil then
    return
  end
  L_UI:open(pageAccessorySoulEssenceListContentName, {
    isSoulEssence = false,
    heroGuid = data.selectHeroGuid,
    accessoryType = data.accessoryType,
    selectGuid = data.guid,
    isBlockJump = self:GetSourceLuaPageOptions("failure_jump")
  })
end

function this.bind()
  return {
    go_moduleHeroAccessory = true,
    cellAccessorySlotEarring = {
      moduleName = "pages/heroPanel/accessory/cellAccessorySlot"
    },
    cellAccessorySlotPants = {
      moduleName = "pages/heroPanel/accessory/cellAccessorySlot"
    },
    cellAccessorySlotWeapon = {
      moduleName = "pages/heroPanel/accessory/cellAccessorySlot"
    },
    cellAccessorySlotCoat = {
      moduleName = "pages/heroPanel/accessory/cellAccessorySlot"
    },
    cellAccessorySlotRing = {
      moduleName = "pages/heroPanel/accessory/cellAccessorySlot"
    },
    moduleSoulEssence = {
      moduleName = "pages/heroPanel/accessory/moduleAccessoryShowSoulEssence"
    },
    deatilBtn = L_Const.ModuleInfo.ModuleBtn,
    equipBtn = L_Const.ModuleInfo.ModuleBtn,
    active_btnGroup = true
  }
end

function this.methods()
  return {
    cellAccessorySlotEarring = {onClick_item = onClickAccessorySlot},
    cellAccessorySlotPants = {onClick_item = onClickAccessorySlot},
    cellAccessorySlotWeapon = {onClick_item = onClickAccessorySlot},
    cellAccessorySlotCoat = {onClick_item = onClickAccessorySlot},
    cellAccessorySlotRing = {onClick_item = onClickAccessorySlot},
    onClick_quickEquipAccessory = function(self)
      self:onClickQuickEquipAccessory()
    end,
    onClick_unequipAccessory = function(self)
      self:onClickUnequipAllAccessory()
    end
  }
end

function this:open()
  self.bInVoiceCD = false
  self.modules.deatilBtn:setData({
    txtName = L_WordsTpl:getValue("ui_talent_btn_detail"),
    callback = handler(self, function()
      L_UI:open("pageHeroProperty", {
        heroConfigId = AzurWorld.heroMgr:GetHero(self._heroGuid).configId,
        heroGuid = self._heroGuid,
        isPreview = self:isPreviewMode() and (self.parent:showCurrentProperty() == nil or self.parent:showCurrentProperty() == false),
        bTrail = self:showCurrentProperty() and self:showCurrentProperty() == true
      })
    end)
  })
  self.modules.equipBtn:setData({
    txtName = L_WordsTpl:getValue("ui_accessory_auto_equip_btn"),
    callback = handler(self, function()
      self:onClickQuickEquipAccessory()
    end)
  })
  self:playEnterAni()
end

function this:show()
  L_UI:addListener(L_UI.pageEvent.closed, self.onEvent_hidePage, self)
  L_HeroManager:curModuleChanged(L_Const.heroModuleType.Accessory, true)
end

function this:hide()
end

function this:close()
  L_UI:removeListener(L_UI.pageEvent.closed, self.onEvent_hidePage)
  L_HeroManager:curModuleChanged(L_Const.heroModuleType.Accessory, false)
  self:stopTimer("equipVoiceCD")
  self.bInVoiceCD = false
  self:stopTimer(CHANGE_REFRESH_TIMER)
  self._isPageReady = false
end

function this:onEvent_hidePage(pageName)
  if pageName == "pageSoulEssenceInfo" then
    self:refreshPage()
  elseif pageName == pageAccessorySoulEssenceListContentName then
    if self:isWearGuidChanged() then
      if self:isWearGuidChanged(true) then
        self:playEquipChangeSound()
      end
      self:playChangeAndDelayRefresh()
    else
      self:refreshPage()
    end
  end
end

function this:initPage(params)
  this.super.initPage(self)
  self.bind.active_btnGroup = not self:showCurrentProperty() == true
  self.bind.txt_autoEquipBtn = L_WordsTpl:getValue("ui_accessory_auto_equip_btn")
  local heroChanged = self._isPageReady and self._heroGuid ~= nil and self._heroGuid ~= self:getModeController():getSelectGuid()
  if heroChanged then
    self:playChangeAndDelayRefresh()
    return
  end
  L_AudioUtil.playSound("Play_SFX_System_UI_Inventory_Enter")
  self:refreshPage()
  self._isPageReady = true
end

function this:getTimelineState()
  return L_Const.heroTimelineState.Equip
end

function this:refreshPage()
  self._heroGuid = self:getModeController():getSelectGuid()
  self._heroInterimTpl = self:getCurrentHeroInterimTpl()
  self:initAccessorySlotList()
  self:initSoulEssence()
end

function this:initSoulEssence()
  local trialSpiritData = self:getTrialSpiritData()
  self._spiritGuid = trialSpiritData and 0 or L_HeroStore:getHeroSoulEssenceGuid(self:getHero(self._heroGuid))
  local soulEssenceModule = self.modules.moduleSoulEssence
  if soulEssenceModule == nil then
    return
  end
  soulEssenceModule:initModule({
    spiritGuid = self._spiritGuid,
    heroGuid = self._heroGuid,
    trialSpiritData = trialSpiritData,
    isPreview = self:isPreviewMode()
  })
  soulEssenceModule:onGetShowSpiritFunc(function(spiritGuid, heroGuid)
    L_UI:open(pageAccessorySoulEssenceListContentName, {
      isSoulEssence = true,
      spiritGuid = self._spiritGuid,
      heroGuid = self._heroGuid,
      isBlockJump = self:GetSourceLuaPageOptions("failure_jump")
    })
  end)
end

function this:initAccessorySlotList()
  local slotList = self.accessoryData or {}
  local isPreview = self:isPreviewMode()
  for i, v in ipairs(accessory) do
    local slotData = slotList[i] or {}
    slotList[i] = slotData
    slotData.type = v
    slotData.index = v
    slotData.heroId = self._heroGuid
    slotData.guid = nil
    slotData.accessoryId = nil
    slotData.isPreview = isPreview
    slotData.go_equipped = false
    slotData.go_empty = true
    slotData.go_btnStrength = false
    slotData.img_quality_angle = nil
    slotData.img_icon = nil
    slotData.txt_level = nil
    slotData.go_headRank = false
    slotData.img_headRank = nil
  end
  local trialAccessoryList = self:getTrialAccessorySet()
  if trialAccessoryList then
    self:fillTrialAccessorySlots(slotList, trialAccessoryList)
  else
    self:fillHeroAccessorySlots(slotList)
  end
  for i, moduleName in ipairs(slotModuleNames) do
    local slotModule = self.modules[moduleName]
    if slotModule then
      slotModule:setData(slotList[i])
    end
  end
  self.accessoryData = slotList
end

function this:fillHeroAccessorySlots(slotList)
  local accessoryList = self:dealAccessoryData(L_HeroStore:getHeroAccessoryGuidList(self:getHero(self._heroGuid)))
  for i, guid in ipairs(accessoryList) do
    local slotData = slotList[i]
    if slotData and not math.isEmpty(guid) then
      local serverData = C_AccessoryMgr:getAccessory(guid)
      local configData = L_ItemTplManager:getAccessoryItem(serverData.accessoryId)
      slotData.guid = guid
      slotData.go_btnStrength = not C_AccessoryMgr:getIsMaxLevel(guid)
      fillSlotDisplay(slotData, serverData.accessoryId, configData.quality, serverData.quality == 5, serverData.level)
    end
  end
end

function this:fillTrialAccessorySlots(slotList, accessoryList)
  for _, v in ipairs(accessoryList) do
    local accessoryId = v and v[1] or 0
    if not math.isEmpty(accessoryId) then
      local accessoryType = _accessoryTpl:getType(_accessoryTpl:getTplById(accessoryId))
      local slotIndex
      for i, slotType in ipairs(accessory) do
        if slotType == accessoryType then
          slotIndex = i
          break
        end
      end
      if slotIndex then
        local quality = v[4] or 0
        local configData = L_ItemTplManager:getAccessoryItem(accessoryId)
        local slotData = slotList[slotIndex]
        slotData.guid = 0
        slotData.go_btnStrength = false
        fillSlotDisplay(slotData, accessoryId, configData and configData.quality or quality, quality == 5, v[2] or 0)
      else
        errorf(string.format("试玩装备部位未匹配到UI槽位, accessoryId:%s type:%s", tostring(accessoryId), tostring(accessoryType)))
      end
    end
  end
end

function this:dealAccessoryData(accessoryList)
  local newAccessoryList = self._sortedAccessoryList or {}
  self._sortedAccessoryList = newAccessoryList
  for i = #newAccessoryList, 1, -1 do
    newAccessoryList[i] = nil
  end
  for i = 1, #accessoryList do
    newAccessoryList[accessoryDisplayIndex[i] or i] = accessoryList[i]
  end
  return newAccessoryList
end

function this:isWearGuidChanged(ignoreUnequip)
  if self:showCurrentProperty() then
    return false
  end
  local hero = self:getHero(self._heroGuid)
  if hero == nil then
    return false
  end
  local spiritGuid = L_HeroStore:getHeroSoulEssenceGuid(hero)
  if not isSameGuid(spiritGuid, self._spiritGuid) and (not ignoreUnequip or not math.isEmpty(spiritGuid)) then
    return true
  end
  local accessoryList = self:dealAccessoryData(L_HeroStore:getHeroAccessoryGuidList(hero))
  for i = 1, #accessory do
    local slotData = self.accessoryData and self.accessoryData[i]
    if not isSameGuid(accessoryList[i], slotData and slotData.guid) and (not ignoreUnequip or not math.isEmpty(accessoryList[i])) then
      return true
    end
  end
  return false
end

function this:getCurrentHeroInterimTpl()
  if not self:showCurrentProperty() then
    return nil
  end
  local heroData = AzurWorld.heroMgr:GetHero(self._heroGuid)
  local heroConfigId = C_DataUtil.GetUuid2ConfigId(heroData.guid)
  if not math.isEmpty(heroConfigId) then
    return _heroInterimTpl:getTplById(heroConfigId)
  end
end

function this:getTrialSpiritData()
  if not self._heroInterimTpl then
    return nil
  end
  local spiritData = _heroInterimTpl:getSoulEssence(self._heroInterimTpl)
  if spiritData == nil or math.isEmpty(spiritData[1]) then
    return nil
  end
  return {
    guid = 0,
    soulEssenceId = spiritData[1],
    star = spiritData[2] == 0 and 1 or spiritData[2],
    level = spiritData[3] or 1,
    rank = spiritData[2] or 1
  }
end

function this:getTrialAccessorySet()
  if not self._heroInterimTpl then
    return nil
  end
  return _heroInterimTpl:getAccessorySet(self._heroInterimTpl)
end

function this:onClickUnequipAllAccessory()
  local bEquip = false
  for key, value in pairs(self.accessoryData) do
    if value.go_empty == false then
      bEquip = true
      break
    end
  end
  if bEquip == false then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_no_accessory_auto_remove"))
    return
  end
  L_GameUtil.showCommonTip({
    txtContent = L_Lang:get(L_WordsTpl:getValue("ui_accessory_remove_all_notice")),
    confirmCallback = function()
      C_AccessoryMgr:req_removeAccessory(self._heroGuid, 0, true, function(errorCode)
        if errorCode == L_Const.errorCode.ErrCodeSucc then
          self:playChangeAndDelayRefresh()
        end
      end)
    end
  })
end

function this:onClickQuickEquipAccessory()
  local targetAccessoryGuidList, accessoryNeedOpenConfirmTip = self:getQuickEquipTargetAccessoryGuidList()
  local targetSoulEssenceGuid, soulEssenceNeedOpenConfirmTip = self:getQuickEquipTargetSoulEssenceGuid()
  local needOpenConfirmTip = accessoryNeedOpenConfirmTip or soulEssenceNeedOpenConfirmTip
  if table.isEmpty(targetAccessoryGuidList) and targetSoulEssenceGuid == nil then
    L_FlyMsgManager:showNormalMsg(L_Lang:get(L_WordsTpl:getValue("ui_one_key_no_equip")))
    return
  end
  
  local function requestQuickEquipAccessory()
    if L_BattleDataManager:checkPlayerBattle() then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_accessoryStore"))
      return
    end
    local data = {
      hero_guid = self._heroGuid,
      soulessence_guid = targetSoulEssenceGuid,
      ornament_guids = targetAccessoryGuidList
    }
    printf("6028 一键装备 参数data:", data)
    L_Net:sendMessage(MsgGenCode.CSProtoQuickWear, data, function(rspData, errorCode)
      if errorCode == L_Const.errorCode.ErrCodeSucc then
        self:playEquipChangeSound()
        L_AudioUtil.playSound("Play_SFX_System_UI_Inventory_ItemEquipped")
        self:playChangeAndDelayRefresh()
      end
    end)
  end
  
  if needOpenConfirmTip then
    L_GameUtil.showCommonTip({
      txtContent = L_Lang:get(L_WordsTpl:getValue("ui_notice_one_key_equip")),
      confirmCallback = requestQuickEquipAccessory
    })
  else
    requestQuickEquipAccessory()
  end
end

function this:getQuickEquipTargetAccessoryGuidList()
  local accessoryType2targetAccessory = {}
  for _, accessoryType in ipairs(accessory) do
    local csTargetList = C_AccessoryMgr:GetQuickEquipTargetList(self._heroGuid, accessoryType)
    if csTargetList ~= nil and csTargetList.Count > 0 then
      accessoryType2targetAccessory[accessoryType] = csTargetList[0]
    end
  end
  local heroAccessoryGuidList = L_HeroStore:getHeroAccessoryGuidList(L_HeroStore:getHero(self._heroGuid))
  local accessoryType2HeroAccessoryGuid = {}
  for _, heroAccessoryGuid in pairs(heroAccessoryGuidList) do
    if not math.isEmpty(heroAccessoryGuid) then
      local heroAccessory = C_AccessoryMgr:getAccessory(heroAccessoryGuid)
      local accessoryTpl = _accessoryTpl:getTplById(heroAccessory.accessoryId)
      accessoryType2HeroAccessoryGuid[_accessoryTpl:getType(accessoryTpl)] = heroAccessoryGuid
    end
  end
  printf("一键装备 英雄身上的装备guidList", accessoryType2HeroAccessoryGuid)
  local needOpenConfirmTip = false
  local targetAccessoryGuidList = {}
  for _, accessoryType in ipairs(accessory) do
    local targetAccessory = accessoryType2targetAccessory[accessoryType]
    if targetAccessory then
      local heroAccessoryGuid = accessoryType2HeroAccessoryGuid[accessoryType]
      if heroAccessoryGuid == nil then
        table.insert(targetAccessoryGuidList, targetAccessory.guid)
      elseif targetAccessory.guid ~= heroAccessoryGuid then
        needOpenConfirmTip = true
        table.insert(targetAccessoryGuidList, targetAccessory.guid)
      end
    end
  end
  return targetAccessoryGuidList, needOpenConfirmTip
end

function this:getQuickEquipTargetSoulEssenceGuid()
  local csSoulEssenceList = C_SoulEssenceMgr:GetQuickEquipTargetList(self._heroGuid)
  local targetSoulEssence = csSoulEssenceList ~= nil and csSoulEssenceList.Count > 0 and csSoulEssenceList[0] or nil
  local targetSoulEssenceGuid = targetSoulEssence and targetSoulEssence.guid or nil
  local needOpenConfirmTip = false
  local heroSoulEssenceGuid = L_HeroStore:getHeroSoulEssenceGuid(self:getHero(self._heroGuid))
  printf("一键装备 英雄身上的灵子guid", heroSoulEssenceGuid)
  if not math.isEmpty(heroSoulEssenceGuid) then
    if targetSoulEssenceGuid == heroSoulEssenceGuid then
      targetSoulEssenceGuid = nil
    else
      needOpenConfirmTip = true
    end
  end
  return targetSoulEssenceGuid, needOpenConfirmTip
end

function this:playEquipChangeSound()
  if self.bInVoiceCD then
    return
  end
  self.bInVoiceCD = true
  local configId = L_HeroStore:getHero(self._heroGuid).configId
  L_HeroVoiceManager:playHeroVoice("Play_VO_System_" .. configId .. "_ChangeEquip")
  self:newOrResetTimer("equipVoiceCD", function()
    self.bInVoiceCD = false
  end, L_GameTpl:getGameConstTpl():getData("CHARACTER_CHANGEEQUIP_VOICE_CD", L_Const.GameTplType.int))
end

function this:getAnimation()
  if not self.isBind or not self.bindComponents then
    return nil
  end
  return self.bindComponents.anim_Accessory
end

function this:playChangeAndDelayRefresh()
  self:onPlayAnimChange()
  self:newOrResetTimer(CHANGE_REFRESH_TIMER, function()
    self:refreshPage()
  end, CHANGE_REFRESH_DELAY)
end

function this:onPlayAnimChange()
  if not self._isPageReady then
    return
  end
  local anim = self:getAnimation()
  if anim == nil then
    return
  end
  anim:Stop(ANIM_CHANGE)
  anim:Play(ANIM_CHANGE)
end

function this:playEnterAni()
  local anim = self:getAnimation()
  if anim == nil then
    return
  end
  anim:Stop()
  anim:Rewind()
  anim:Play(ANIM_IN)
end

return this
