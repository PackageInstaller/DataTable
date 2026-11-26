local this = class("moduleHeroData", require("ui.pages.HeroPanel.moduleHeroBase"))
local _heroTpl = L_GameTpl:getHeroTpl()
local _charDataTpl = L_GameTpl:getCharDataTpl()
local _charVoiceTpl = L_GameTpl:getCharVoiceTpl()
local _charStoryTpl = L_GameTpl:getCharStoryTpl()
local _speciesTpl = L_GameTpl:getSpeciesTpl()
local _nationsTpl = L_GameTpl:getGroupsTpl()
local _charPlotTpl = L_GameTpl:getCharPlotTpl()
local _charKiboTpl = L_GameTpl:getCharKiboTpl()
local _petTpl = L_GameTpl:getPetTpl()
local _heroTpl = L_GameTpl:getHeroTpl()
local animationName = {
  [L_Const.heroDataModuleType.Info] = "infoAnimation",
  [L_Const.heroDataModuleType.Story] = "storyAnimation",
  [L_Const.heroDataModuleType.Voice] = "voiceAnimation",
  [L_Const.heroDataModuleType.Drama] = "dramaAnimation"
}
local dataPanelNames = {
  [L_Const.heroDataModuleType.Info] = "infoPanel",
  [L_Const.heroDataModuleType.Story] = "storyPanel",
  [L_Const.heroDataModuleType.Voice] = "voicePanel",
  [L_Const.heroDataModuleType.Drama] = "dramaPanel",
  [L_Const.heroDataModuleType.Pet] = "petPanel"
}
local charDataTabConfig = {
  [L_Const.heroDataModuleType.Story] = {
    dataType = L_Const.heroData.story,
    panelName = "storyPanel",
    list = "storyItemList",
    reddot = "reddotStory"
  },
  [L_Const.heroDataModuleType.Voice] = {
    dataType = L_Const.heroData.voice,
    panelName = "voicePanel",
    list = "voiceItemList",
    reddot = "reddotVoice"
  },
  [L_Const.heroDataModuleType.Drama] = {
    dataType = L_Const.heroData.drama,
    panelName = "dramaPanel",
    list = "dramaItemList",
    reddot = "reddotDrama"
  }
}
local gamepadGroups = {
  back = "Back",
  scroll = "Scroll",
  play = "Play",
  expand = "Expand",
  collapse = "Collapse"
}
local gamepadAreas = {
  toggles = "Toggles",
  panel_Story = "Panel_Story",
  panel_Voice = "Panel_Voice",
  panel_Drama = "Panel_Drama"
}

function this.bind()
  return {
    content = {
      type = "toggleModule",
      infoPanel = {
        assetName = "UI/Pages/HeroPanel/moduleHeroDataInfoPanel",
        moduleName = "pages/heroPanel/moduleHeroDataPanel",
        panelName = "infoPanel"
      },
      storyPanel = {
        assetName = "UI/Pages/HeroPanel/moduleHeroDataStoryPanel",
        moduleName = "pages/heroPanel/moduleHeroDataPanel",
        panelName = "storyPanel"
      },
      voicePanel = {
        assetName = "UI/Pages/HeroPanel/moduleHeroDataVoicePanel",
        moduleName = "pages/heroPanel/moduleHeroDataPanel",
        panelName = "voicePanel"
      },
      dramaPanel = {
        assetName = "UI/Pages/HeroPanel/moduleHeroDataDramaPanel",
        moduleName = "pages/heroPanel/moduleHeroDataPanel",
        panelName = "dramaPanel"
      },
      petPanel = {
        assetName = "UI/Pages/HeroPanel/moduleHeroDataPetPanel",
        moduleName = "pages/heroPanel/moduleHeroDataPanel",
        panelName = "petPanel"
      }
    },
    contentModuleName = "",
    infoChoice = true,
    storyChoice = false,
    voiceChoice = false,
    dramaChoice = false,
    petChoice = false,
    infoBackground = false,
    storyBackground = true,
    voiceBackground = true,
    dramaBackground = true,
    petBackground = true,
    goPetInfo = true,
    goPetDesc = true,
    goInfo_nextLine = true,
    goStory = false,
    goStory_nextLine = true,
    goVoice = false,
    goDrama = false,
    goVoice_nextLine = true,
    nationOtherText = "",
    favorabilityDramaCount = "",
    active_dramaLine = false,
    moduleHeroFavorabilityArea = {
      moduleName = "pages/heroPanel/moduleHeroFavorabilityArea"
    }
  }
end

function this.methods()
  return {
    onClick_toggleInfo = function(self)
      C_AudioManager.Play("Play_SFX_System_UI_General_Parchment_Switch_L1")
      self:btnChoice(L_Const.heroDataModuleType.Info, true)
    end,
    onClick_toggleStory = function(self)
      if not self:getSystemIsOpen(L_SystemConst.enum.heroDataStory) then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_systemMessage_16"))
        return
      end
      C_AudioManager.Play("Play_SFX_System_UI_General_Parchment_Switch_L1")
      self:btnChoice(L_Const.heroDataModuleType.Story, true)
    end,
    onClick_toggleVoice = function(self)
      if not self:getSystemIsOpen(L_SystemConst.enum.heroDataVoice) then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_systemMessage_16"))
        return
      end
      C_AudioManager.Play("Play_SFX_System_UI_General_Parchment_Switch_L1")
      self:btnChoice(L_Const.heroDataModuleType.Voice, true)
    end,
    onClick_toggleDrama = function(self)
      if not self:getSystemIsOpen(L_SystemConst.enum.heroDataDrama) then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_systemMessage_16"))
        return
      end
      C_AudioManager.Play("Play_SFX_System_UI_General_Parchment_Switch_L1")
      self:btnChoice(L_Const.heroDataModuleType.Drama, true)
    end,
    onClick_togglePet = function(self)
      C_AudioManager.Play("Play_SFX_System_UI_General_Parchment_Switch_L1")
      self:btnChoice(L_Const.heroDataModuleType.Pet, true)
    end,
    onClick_goHome = function(self)
      local wordsTpl = L_GameTpl:getWordsTpl()
      L_FlyMsgManager:showNormalMsg(wordsTpl:getValue("notice_system_notdo"))
    end,
    storyItemList = {
      storyToggle = function(self, id, newBool)
        if newBool then
          AzurWorld.heroMgr:ReqUpdateHeroCharData(self:getHeroId(), L_Const.heroData.story, {id})
        end
        for i = 1, #self:getDataPanel("storyPanel").bind.storyItemList do
          if id ~= self:getDataPanel("storyPanel").bind.storyItemList:getValue(i, "id") and self:getDataPanel("storyPanel").bind.storyItemList:getValue(i, "isInfoOpen") then
            self:getDataPanel("storyPanel").bind.storyItemList:change(i, {isInfoOpen = false})
            self:getDataPanel("storyPanel").bind.storyItemList:getItemCls(i):refresh(false)
          end
        end
        self.backScrollNormalize = self:getDataPanel("storyPanel").bindComponents.storyScroll.verticalNormalizedPosition
      end,
      storyToggle_Gamepad = function(self, isInfoOpen)
        self:refreshStoryPanelBottom(isInfoOpen)
      end,
      storySelect = function(self, isInfoOpen)
        self:refreshStoryPanelBottom(isInfoOpen)
      end
    },
    voiceItemList = {
      voiceToggle = function(self, id, newBool, audioEvent)
        if newBool then
          AzurWorld.heroMgr:ReqUpdateHeroCharData(self:getHeroId(), L_Const.heroData.voice, {id})
        end
        for i = 1, #self:getDataPanel("voicePanel").bind.voiceItemList do
          if id ~= self:getDataPanel("voicePanel").bind.voiceItemList:getValue(i, "id") and self:getDataPanel("voicePanel").bind.voiceItemList:getValue(i, "isInfoOpen") then
            self:getDataPanel("voicePanel").bind.voiceItemList:change(i, {isInfoOpen = false})
            self:getDataPanel("voicePanel").bind.voiceItemList:getItemCls(i):refresh()
          end
        end
        L_HeroVoiceManager:playHeroVoice(audioEvent)
        self.backScrollNormalize = self:getDataPanel("voicePanel").bindComponents.voiceScroll.verticalNormalizedPosition
      end,
      voiceToggle_Gamepad = function(self, isInfoOpen)
        self:refreshVoicePanelBottom(isInfoOpen)
      end,
      voiceSelect = function(self, isInfoOpen)
        self:refreshVoicePanelBottom(isInfoOpen)
      end
    },
    dramaItemList = {
      cellSelect = function(self)
        self:refreshGamepadBottom(gamepadGroups.back, gamepadAreas.panel_Drama)
      end
    },
    onValueChanged_storyItemList = function(self, _)
      if not self.lockBackVertical then
        self.backScrollNormalize = nil
      end
    end,
    onValueChanged_voiceItemList = function(self, _)
      if not self.lockBackVertical then
        self.backScrollNormalize = nil
      end
    end
  }
end

function this:created(...)
  this.super.created(self, ...)
end

function this:open()
  self.heroGuid = self:getModeController():getSelectGuid()
  self.heroConfigId = self:getModeController():getSelectConfigId()
  C_AudioManager.Play("Play_SFX_System_UI_General_Parchment_Open_L3")
  self._ESyncHeroServerDataHandler = handler(self, self.onEvent_refreshHero)
  AzurWorld.heroMgr:RegisterEvent(C_EHeroEvent.ESyncHeroServerData, self._ESyncHeroServerDataHandler)
  self._refreshTaskHandler = self._refreshTaskHandler or handler(self, self.onEvent_refreshTask)
  AzurWorld.TaskMgr:RegisterEvent(C_ETaskEvent.RefreshUITask, self._refreshTaskHandler)
  self:playEnterAni()
end

function this:close()
  self.bind.contentModuleName = ""
  self.curPanelEnum = nil
  C_AudioManager.Play("Play_SFX_System_UI_General_Parchment_Close_L3")
  self:markCurrentTabItemsRead()
  self._charDataTabUnbound = {}
  self:destroyAllLocker()
  AzurWorld.heroMgr:UnregisterEvent(C_EHeroEvent.ESyncHeroServerData, self._ESyncHeroServerDataHandler)
  if self._refreshTaskHandler then
    AzurWorld.TaskMgr:UnregisterEvent(C_ETaskEvent.RefreshUITask, self._refreshTaskHandler)
  end
  L_PhotoManager:releaseHead(self)
end

function this:initSystem()
  self.systemToTrans = {
    [L_SystemConst.enum.heroFavorability] = {
      self.bindComponents.favorabilityUnlockArea
    },
    [L_SystemConst.enum.heroDataStory] = {
      self.bindComponents.toggleStory
    },
    [L_SystemConst.enum.heroDataVoice] = {
      self.bindComponents.toggleVoice
    },
    [L_SystemConst.enum.heroDataDrama] = {
      self.bindComponents.toggleDrama
    },
    [L_SystemConst.enum.heroDataPet] = {
      self.bindComponents.togglePet
    }
  }
  for systemId, v in pairs(self.systemToTrans) do
    v.locker = C_IntegrateMgr.SystemUnlockModule:TryGenerateLocker(systemId)
    if v.locker then
      self:refreshSystem(systemId, false)
      v.locker:setCallback(self.refreshSystem, self, self.gameObject)
    else
      for _, trans in pairs(self.systemToTrans[systemId]) do
        trans.gameObject:ActiveTrans(true)
      end
    end
  end
  if self:getSystemIsOpen(L_SystemConst.enum.dorm) == false then
    self.bind.active_dorm = false
  else
    self.bind.active_dorm = true
  end
  local herotpl = _heroTpl:getTplById(self:getHeroId())
  local kiboId = _heroTpl:getKiboId(herotpl)
  local tableData = _charKiboTpl:getTplById(self:getHeroId())
  if kiboId == nil or tableData == nil then
    self.bindComponents.togglePet:ActiveTrans(false)
    self.bind.active_dramaLine = false
  else
    self.bindComponents.togglePet:ActiveTrans(true)
    self.bind.active_dramaLine = true
  end
  if self:showCurrentProperty() then
    self.bindComponents.toggleStory:ActiveTrans(false)
    self.bindComponents.togglePet:ActiveTrans(false)
  end
end

function this:destroyAllLocker()
  for _, v in pairs(self.systemToTrans) do
    local locker = v.locker
    if locker then
      C_IntegrateMgr.SystemUnlockModule:RemoveLocker(locker)
    end
  end
end

function this:refreshSystem(systemId, isUnlock)
  local node = self.systemToTrans[systemId]
  local locker = node.locker
  for _, v in ipairs(node) do
    local isNeedShow = locker:tryShowOrHide(v, isUnlock)
    if isNeedShow then
      v.gameObject:ActiveTrans(isUnlock)
    end
  end
end

function this:onEvent_refreshCharKibo()
  if self.bind.contentModuleName == "petPanel" then
    self:petPanelSet()
  end
end

local INFO_ANIM_TMP = "anim_heroes_data_tmp"
local INFO_ANIM_SWITCH_IN = "anim_heroes_data_switch_in"

function this:playInfoAnim(clipName, prepareOnly)
  local anim = self.bindComponents and self.bindComponents.infoAnimation
  if not anim then
    return
  end
  anim:Stop()
  if self._infoAnimationNeedsRebind then
    for _, name in ipairs({INFO_ANIM_TMP, INFO_ANIM_SWITCH_IN}) do
      local state = anim:get_Item(name)
      if state then
        local clip = state.clip
        anim:RemoveClip(name)
        anim:AddClip(clip, name)
      end
    end
    self._infoAnimationNeedsRebind = false
  end
  anim:Play(clipName)
  local state = anim:get_Item(clipName)
  if state then
    state.time = 0
    anim:Sample()
  end
  if prepareOnly then
    anim:Stop()
  end
end

function this:snapInfoAnimToEnd()
  local anim = self.bindComponents and self.bindComponents.infoAnimation
  if not anim then
    return
  end
  local clipName = INFO_ANIM_TMP
  if anim:IsPlaying(INFO_ANIM_SWITCH_IN) then
    clipName = INFO_ANIM_SWITCH_IN
  end
  local state = anim:get_Item(clipName)
  if not state then
    return
  end
  anim:Play(clipName)
  state.normalizedTime = 1
  anim:Sample()
  anim:Stop()
end

function this:initPage(params, preOpenInit)
  self.bInGetPetCD = false
  this.super.initPage(self)
  local selectGuid = self:getModeController():getSelectGuid()
  local heroChanged = self.heroGuid ~= nil and self.heroGuid ~= selectGuid
  local clipName = heroChanged and INFO_ANIM_SWITCH_IN or INFO_ANIM_TMP
  self._infoAnimClip = clipName
  if heroChanged then
    self:animationRefresh(params)
  else
    self:refresh(params, true)
  end
  local prepareOnly = preOpenInit and not self.parent.csharpPage.bOpen
  self:playInfoAnim(clipName, prepareOnly)
  if heroChanged then
    self:playChangeEffect()
  end
  self:initSystem()
end

function this:playChangeEffect()
  self.bindComponents.favorabilityAnimation:Stop("anim_heroes_data_favor_show")
  self.bindComponents.favorabilityAnimation:Play("anim_heroes_data_favor_show")
end

function this:onEvent_refreshHero()
  if self.delayRefreshTimer then
    return
  end
  self.modules.moduleHeroFavorabilityArea:refreshHeroFavorabilityInfo()
  self:refreshFavorabilityDramaCount()
  self:refreshFavorabilityEntries()
  if self.curPanelEnum == L_Const.heroDataModuleType.Info then
  elseif self.curPanelEnum == L_Const.heroDataModuleType.Story then
    self:refreshStory()
  elseif self.curPanelEnum == L_Const.heroDataModuleType.Voice then
    self:refreshVoice()
  elseif self.curPanelEnum == L_Const.heroDataModuleType.Drama then
    self:refreshDrama()
  end
end

function this:refreshVoice()
  local panel = self:getDataPanel("voicePanel")
  if not panel or not panel.isBind then
    return
  end
  for i = 1, #panel.bind.voiceItemList do
    local id = panel.bind.voiceItemList:getValue(i, "id")
    local tpl = _charVoiceTpl:getTplById(id)
    local unLockCondition = _charVoiceTpl:getUnlockCondition(tpl)
    local name = _charVoiceTpl:getTitle(tpl)
    local isComp, lockIndex = self:getConditionStatus(unLockCondition)
    if lockIndex then
      name = L_GameUtil.fillColor(_charVoiceTpl:getUnlockConditionText(tpl, lockIndex), L_Const.colorHtml.grey004)
    end
    local new = not L_HeroStore:getIsCharDataRead(self:getHeroId(), L_Const.heroData.voice, id)
    if not isComp then
      new = false
    end
    panel.bind.voiceItemList:change(i, {
      title = name,
      lock = not isComp,
      new = new,
      openText = isComp
    })
  end
end

function this:refreshStory()
  local panel = self:getDataPanel("storyPanel")
  if not panel or not panel.isBind then
    return
  end
  for i = 1, #panel.bind.storyItemList do
    local id = panel.bind.storyItemList:getValue(i, "id")
    local tpl = _charStoryTpl:getTplById(id)
    local unLockCondition = _charStoryTpl:getUnlockCondition(tpl)
    local name = _charStoryTpl:getTitle(tpl)
    local isComp, lockIndex = self:getConditionStatus(unLockCondition)
    if lockIndex then
      name = L_GameUtil.fillColor(_charStoryTpl:getUnlockConditionText(tpl, lockIndex), L_Const.colorHtml.grey004)
    end
    local new = not L_HeroStore:getIsCharDataRead(self:getHeroId(), L_Const.heroData.story, id)
    if not isComp then
      new = false
    end
    panel.bind.storyItemList:change(i, {
      name = name,
      lock = not isComp,
      new = new,
      openText = isComp
    })
  end
end

function this:refreshDrama()
  local panel = self:getDataPanel("dramaPanel")
  if not panel or not panel.isBind then
    return
  end
  for i = 1, #panel.bind.dramaItemList do
    local charPlot = _charPlotTpl:getTplByHeroId(self:getHeroId(), i)
    local dramaDesc = _charPlotTpl:getTitle(charPlot)
    local isComp, lockIndex = self:getConditionStatus(_charPlotTpl:getUnlockCondition(charPlot))
    if lockIndex then
      dramaDesc = _charPlotTpl:getUnlockConditionText(charPlot, lockIndex)
    end
    panel.bind.dramaItemList:change(i, {
      unlockTips = dramaDesc,
      isUnlock = isComp,
      new = self:isDramaItemNew(charPlot, isComp)
    })
  end
  self:refreshDramaNum()
end

function this:refreshDramaNum()
  local panel = self:getDataPanel("dramaPanel")
  if not panel or not panel.isBind then
    return
  end
  local compCount = 0
  for i = 1, #panel.bind.dramaItemList do
    local charPlot = _charPlotTpl:getTplByHeroId(self:getHeroId(), i)
    local isComp, lockIndex = self:getConditionStatus(_charPlotTpl:getUnlockCondition(charPlot))
    if isComp then
      compCount = compCount + 1
    end
  end
  panel.bind.txt_dramaNum = string.format("%d/%d", compCount, #panel.bind.dramaItemList)
end

function this:refreshFavorabilityDramaCount()
  local charPlots = _charPlotTpl:getChildren(self:getHeroId())
  local unlockCount = 0
  local allCount = 0
  for _, charPlot in ipairs(charPlots) do
    allCount = allCount + 1
    local isComp, _ = L_ConditionManager:isComplete(_charPlotTpl:getUnlockCondition(charPlot))
    if isComp then
      local taskId = _charPlotTpl:getTaskId(charPlot)
      local taskFinish = true
      if taskId and taskId ~= 0 then
        taskFinish = AzurWorld.TaskMgr:IsFinishTask(taskId)
      end
      if taskFinish then
        unlockCount = unlockCount + 1
      end
    end
  end
  self.bind.favorabilityDramaCount = unlockCount .. "/" .. allCount
end

function this:onEvent_refreshTask(type, list)
  if self.delayRefreshTimer then
    return
  end
  if self.bind.contentModuleName ~= "dramaPanel" then
    return
  end
  self.modules.moduleHeroFavorabilityArea:refreshHeroFavorabilityInfo()
  self:refreshFavorabilityEntries()
  self:refreshFavorabilityDramaCount()
  self:refreshFavorabilityEntries()
  for i = 1, #self:getDataPanel("dramaPanel").bind.dramaItemList do
    local charPlot = _charPlotTpl:getTplByHeroId(self:getHeroId(), i)
    local dramaDesc = _charPlotTpl:getTitle(charPlot)
    local isComp, result = L_ConditionManager:isComplete(_charPlotTpl:getUnlockCondition(charPlot))
    if isComp then
    else
      for i, v in ipairs(result) do
        if not v then
          dramaDesc = _charPlotTpl:getUnlockConditionText(charPlot, i)
          break
        end
      end
    end
    self:getDataPanel("dramaPanel").bind.dramaItemList:change(i, {
      unlockTips = dramaDesc,
      isUnlock = isComp,
      new = self:isDramaItemNew(charPlot, isComp)
    })
    self:getDataPanel("dramaPanel").bind.dramaItemList:getItemCls(i):refresh()
  end
  self:refreshDramaNum()
end

function this:refresh(params)
  local openPanelEnum = L_Const.heroDataModuleType.Info
  if params and params.openPanelEnum then
    openPanelEnum = params.openPanelEnum
  end
  local newGuid = self:getModeController():getSelectGuid()
  local newConfigId = self:getModeController():getSelectConfigId()
  local heroChanged = self.heroGuid ~= nil and self.heroGuid ~= newGuid
  if heroChanged then
    self:markCurrentTabItemsRead()
    self._charDataTabUnbound = {}
    self.panelEnum = nil
  elseif self.panelEnum and self.panelEnum ~= openPanelEnum then
    self:markCurrentTabItemsRead()
    self._charDataTabUnbound = {}
    self.panelEnum = nil
  end
  self.heroGuid = newGuid
  self.heroConfigId = newConfigId
  local favorArea = self.modules.moduleHeroFavorabilityArea
  if favorArea then
    favorArea:setData(self.heroGuid, self.heroConfigId, self:getModeController(), nil, true)
  end
  self:clearDelayAnimationRefresh()
  local hero = self:getHero(self.heroGuid)
  self.rank = L_HeroStore:getHeroRank(hero)
  self:bindCharDataTabRedDots()
  self:btnChoice(openPanelEnum)
  self.modules.moduleHeroFavorabilityArea:refreshHeroFavorabilityInfo()
  self:refreshFavorabilityEntries()
end

function this:refreshHeroHead()
  local panel = self:getDataPanel("infoPanel")
  if not panel or not panel.isBind then
    return
  end
  local hero = self:getHero(self.heroGuid)
  local heroConfigId = L_HeroStore:getHeroConfigId(hero)
  if self.heroGuid == L_HeroStore:getDefaultHeroGuid() or self:showCurrentProperty() and C_GameUtil.IsMainHero(heroConfigId) then
    panel.bind.go_dynamicHead = false
    L_PhotoManager:fillMainHead(self, panel.bindComponents.head.gameObject, nil, L_Const.avatarTextureIndex.head_talk, function()
      if panel.isBind then
        panel.bind.go_dynamicHead = true
      end
    end)
  else
    L_PhotoManager:releaseHead(self)
    panel.bind.go_dynamicHead = true
    panel.bind.dynamicHead = ""
    local clothingId = AzurWorld.heroMgr:GetUsingClothingId(self.heroGuid, heroConfigId)
    panel.bind.dynamicHead = L_GameUtil.getAvatarTexturePath(clothingId, L_Const.resourceIndexOfAvatarTextureInHeroTpl.mid)
  end
end

function this:refreshFavorabilityEntries()
  local tpl = _heroTpl:getTplById(self:getHeroId())
  local haveFavor = _heroTpl:getFavor(tpl) == 1
  local showFavorabilityInfo = self:getModeController():checkShowFavorabilityInfo() and haveFavor
  local showGoDrama = showFavorabilityInfo and self:getOnlySystemUnlock(L_SystemConst.enum.heroDataDrama)
  self.bind.goDrama = showGoDrama
  self.bind.goVoice_nextLine = showGoDrama
  if self:showCurrentProperty() then
    self.bind.goStory = false
    self.bind.goDrama = false
  end
end

function this:refreshPanelData(panelEnum, bForceRefresh)
  self.backScrollNormalize = nil
  self.curPanelEnum = panelEnum
  if panelEnum == L_Const.heroDataModuleType.Info then
    self:infoPanelSet()
  elseif panelEnum == L_Const.heroDataModuleType.Story then
    self:storyPanelSet()
  elseif panelEnum == L_Const.heroDataModuleType.Voice then
    self:voicePanelSet()
  elseif panelEnum == L_Const.heroDataModuleType.Drama then
    self:dramaPanelSet()
  elseif panelEnum == L_Const.heroDataModuleType.Pet then
    self:petPanelSet()
  end
end

function this:animationRefresh(params)
  local animation
  if self.panelEnum ~= nil then
    local name = animationName[self.panelEnum]
    if name then
      animation = self.bindComponents[name]
    end
  end
  if animation == nil then
    self:refresh(params)
    return
  end
  self:refresh(params)
  self:clearDelayAnimationRefresh()
end

function this:unBind()
  self.super.unBind(self)
  self:clearDelayAnimationRefresh()
  if self.photoEntity then
    self.photoEntity:dispose()
    self.photoEntity = nil
  end
end

function this:clearDelayAnimationRefresh()
  if self.delayRefreshTimer then
    Timer.remove(self.delayRefreshTimer)
    self.delayRefreshTimer = nil
  end
end

function this:delayAnimationRefresh(params)
  local animation
  if self.panelEnum ~= nil then
    local name = animationName[self.panelEnum]
    if name then
      animation = self.bindComponents[name]
    end
  end
  if animation then
  end
  self:refresh(params)
end

function this:btnChoice(panelEnum, bCheckPanel)
  if panelEnum == self.panelEnum and bCheckPanel then
    return
  end
  local oldPanel = self.panelEnum
  self.panelEnum = panelEnum
  if oldPanel and oldPanel ~= panelEnum then
    self:markTabItemsRead(oldPanel)
  end
  self.bind.contentModuleName = dataPanelNames[panelEnum]
  self.bind.infoChoice = panelEnum == L_Const.heroDataModuleType.Info
  self.bind.storyChoice = panelEnum == L_Const.heroDataModuleType.Story
  self.bind.voiceChoice = panelEnum == L_Const.heroDataModuleType.Voice
  self.bind.dramaChoice = panelEnum == L_Const.heroDataModuleType.Drama
  self.bind.petChoice = panelEnum == L_Const.heroDataModuleType.Pet
  self.bind.infoBackground = panelEnum ~= L_Const.heroDataModuleType.Info
  self.bind.storyBackground = panelEnum ~= L_Const.heroDataModuleType.Story
  self.bind.voiceBackground = panelEnum ~= L_Const.heroDataModuleType.Voice
  self.bind.dramaBackground = panelEnum ~= L_Const.heroDataModuleType.Drama
  self.bind.petBackground = panelEnum ~= L_Const.heroDataModuleType.Pet
  self:refreshPanelData(self.panelEnum)
  self:refreshContentGamepadBindings()
  self:hideCharDataTabRedDot(panelEnum)
  self:refreshToggleBottom(panelEnum)
  local moduleArea, pageArea
  if oldPanel == L_Const.heroDataModuleType.Story then
    moduleArea = gamepadAreas.panel_Story
    pageArea = L_Const.heroPageGamepadAreaName.dataPanelStory
  elseif oldPanel == L_Const.heroDataModuleType.Voice then
    moduleArea = gamepadAreas.panel_Voice
    pageArea = L_Const.heroPageGamepadAreaName.dataPanelVoice
  elseif oldPanel == L_Const.heroDataModuleType.Drama then
    moduleArea = gamepadAreas.panel_Drama
    pageArea = L_Const.heroPageGamepadAreaName.dataPanelDrama
  end
  self:clearAreaSelect(moduleArea)
  if not string.isEmpty(pageArea) then
    local stateMachine = C_UIPageAreaStateMachine.instance
    local pageName = self.parent.pageName
    stateMachine:ClearPrevSelectable(pageName, pageArea)
    if oldPanel ~= panelEnum and stateMachine:IsCurrentArea(pageName, pageArea) then
      stateMachine:RequireSwitchArea(pageName, L_Const.heroPageGamepadAreaName.dataToggle, true)
    end
  end
end

function this:getHeroId()
  local heroConfigId = self.heroConfigId
  local heroTpl = L_GameTpl:getHeroTpl():getTplById(heroConfigId)
  if not heroTpl then
    local hero = AzurWorld.heroMgr:GetHero(heroConfigId)
    heroConfigId = hero.configId
  end
  return heroConfigId
end

function this:infoPanelSet()
  local panel = self:getDataPanel("infoPanel")
  if not panel or not panel.isBind then
    return
  end
  self:refreshHeroHead()
  local heroConfigId = self:getHeroId()
  local charDataTpl = _charDataTpl:getTplById(heroConfigId)
  local tempName = _charDataTpl:getCharacterName(charDataTpl)
  if self.heroGuid == L_HeroStore:getDefaultHeroGuid() or self:showCurrentProperty() and C_GameUtil.IsMainHero(heroConfigId) then
    tempName = L_PlayerStore:getPlayerName()
  end
  panel.bind.name = tempName
  panel.bind.birthday = _charDataTpl:getCharacterBirthday(charDataTpl)
  if heroConfigId == L_GameUtil.getDefaultHeroId(L_PlayerStore:getSex()) then
    local baseInfo = L_PlayerStore:getPlayerBaseInfo()
    local birthday = L_FriendStore:getPlayerBirthday(baseInfo)
    local notSetBirth = table.isEmpty(birthday)
    if not notSetBirth then
      panel.bind.birthday = L_WordsTpl:getValue("notice_playercard_birthday", {
        month = birthday.month,
        day = birthday.day
      })
    else
      panel.bind.birthday = L_WordsTpl:getValue("notice_playercard_birthday", {month = "？", day = "？"})
    end
  end
  local nationId = _charDataTpl:getCharacterNation(charDataTpl)
  panel.bind.nation = _nationsTpl:getName(_nationsTpl:getTplById(nationId))
  self.bind.nationOtherText = _nationsTpl:getName(_nationsTpl:getTplById(nationId))
  local raceId = _charDataTpl:getCharacterRace(charDataTpl)
  panel.bind.race = _speciesTpl:getName(_speciesTpl:getTplById(raceId))
  panel.bind.resume = _charDataTpl:getIntroduction(charDataTpl)
  panel.bind.nationActive = nationId ~= L_Const.nations.other
  panel.bind.nationOtherActive = nationId == L_Const.nations.other
  local heroTpl = L_GameTpl:getHeroTpl()
  local _heroTpl = heroTpl:getTplById(self:getHeroId())
  local _petTpl = L_GameTpl:getPetTpl()
  local petId = _heroTpl.kiboId
  panel.bind.heroPetList:clear()
  if petId and 0 < #petId then
    local listPet = {}
    for i = 1, #petId do
      table.insert(listPet, {
        id = petId[i]
      })
    end
    panel.bind.heroPetList:insert_array(listPet)
  else
  end
  if nationId ~= L_Const.nations.other then
    local groupsTpl = L_GameTpl:getGroupsTpl()
    local iconPath = groupsTpl:getIcon(groupsTpl:getTplById(nationId), L_Const.nationTextureIndex.heroNation)
    panel.bind.nationIcon = iconPath
  end
  panel.bind.infoScrollNormalize = 1
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(panel.bindComponents.heroPetListRect)
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(panel.bindComponents.infoContentRect)
  L_TimerManager:newOrResetTimer(self, "refreshInfoScrollView", function()
    if not panel.isBind then
      return
    end
    if panel.bindComponents.infoContentRect.rect.size.y <= 430 then
      panel.bindComponents.infoScrollView.enabled = false
    else
      panel.bindComponents.infoScrollView.enabled = true
    end
  end, 0)
end

function this:storyPanelSet()
  local panel = self:getDataPanel("storyPanel")
  if not panel or not panel.isBind then
    return
  end
  panel.bind.storyItemList:clear()
  panel.bind.storyScrollNormalize = 1
  local charDataTpl = _charDataTpl:getTplById(self:getHeroId())
  local storyTable = _charDataTpl:getCharacterStory(charDataTpl)
  local temp = {}
  for i, v in ipairs(storyTable) do
    local tpl = _charStoryTpl:getTplById(v)
    local unLockCondition = _charStoryTpl:getUnlockCondition(tpl)
    local name = _charStoryTpl:getTitle(tpl)
    local isComp, lockIndex = self:getConditionStatus(unLockCondition)
    if lockIndex then
      name = L_GameUtil.fillColor(_charStoryTpl:getUnlockConditionText(tpl, lockIndex), L_Const.colorHtml.grey004)
    end
    local new = not L_HeroStore:getIsCharDataRead(self:getHeroId(), L_Const.heroData.story, v)
    if not isComp then
      new = false
    end
    table.insert(temp, {
      id = v,
      name = name,
      lock = not isComp,
      new = new,
      openText = isComp,
      infoText = _charStoryTpl:getText(tpl),
      heroStory = Unity.Vector2(480, 115),
      isInfoOpen = false,
      heroId = self.heroGuid
    })
  end
  panel.bind.storyItemList:insert_array(temp)
end

function this:voicePanelSet(keepPos)
  local panel = self:getDataPanel("voicePanel")
  if not panel or not panel.isBind then
    return
  end
  panel.bind.voiceItemList:clear()
  if not keepPos then
    panel.bind.voiceScrollNormalize = 1
  end
  local charDataTpl = _charDataTpl:getTplById(self:getHeroId())
  local voiceTable = _charDataTpl:getCharacterVoice(charDataTpl)
  local temp = {}
  self.voiceNew = false
  for _, v in ipairs(voiceTable) do
    local tpl = _charVoiceTpl:getTplById(v)
    local unLockCondition = _charVoiceTpl:getUnlockCondition(tpl)
    local name = _charVoiceTpl:getTitle(tpl)
    local isComp, lockIndex = self:getConditionStatus(unLockCondition)
    if lockIndex then
      name = L_GameUtil.fillColor(_charVoiceTpl:getUnlockConditionText(tpl, lockIndex), L_Const.colorHtml.grey004)
    end
    local new = not L_HeroStore:getIsCharDataRead(self:getHeroId(), L_Const.heroData.voice, v)
    if not isComp then
      new = false
    end
    table.insert(temp, {
      id = v,
      title = name,
      action = _charVoiceTpl:getAction(_charVoiceTpl:getTplById(v)),
      audioEvent = _charVoiceTpl:getAudioEvent(_charVoiceTpl:getTplById(v)),
      lock = not isComp,
      new = new,
      infoText = _charVoiceTpl:getText(_charVoiceTpl:getTplById(v)),
      openText = isComp,
      heroVoice = Unity.Vector2(480, 115),
      isInfoOpen = false,
      heroId = self.heroGuid
    })
  end
  panel.bind.voiceItemList:insert_array(temp)
end

function this:getConditionStatus(unLockCondition)
  local isComp, results = L_ConditionManager:isComplete(unLockCondition)
  if not isComp then
    for k, result in ipairs(results) do
      if not result then
        return isComp, k
      end
    end
  end
  return isComp
end

function this:dramaPanelSet()
  local panel = self:getDataPanel("dramaPanel")
  if not panel or not panel.isBind then
    return
  end
  panel.bind.dramaItemList:clear()
  local charPlots = _charPlotTpl:getChildren(self:getHeroId())
  local temp = {}
  local jumpIndex = 1
  for i, charPlot in ipairs(charPlots) do
    local dramaDesc = _charPlotTpl:getTitle(charPlot)
    local isComp, lockIndex = self:getConditionStatus(_charPlotTpl:getUnlockCondition(charPlot))
    if lockIndex then
      dramaDesc = _charPlotTpl:getUnlockConditionText(charPlot, lockIndex)
    end
    local charId = _charPlotTpl:getId(charPlot)
    local new = self:isDramaItemNew(charPlot, isComp)
    table.insert(temp, {
      id = charId,
      heroId = self.heroGuid,
      heroConfigId = self:getHeroId(),
      unlockTips = dramaDesc,
      isUnlock = isComp,
      isPreview = self:isPreviewMode(),
      new = new,
      heroId = self.heroGuid
    })
    local taskId = _charPlotTpl:getTaskId(charPlot)
    local taskFinish = AzurWorld.TaskMgr:IsFinishTask(taskId)
    if jumpIndex == 1 and isComp and not taskFinish and new then
      jumpIndex = i
    end
  end
  if 0 < #temp then
    panel.bind.go_dramaEmpty = false
    panel.bind.go_dramaContent = true
    panel.bind.dramaItemList:insert_array(temp)
    panel.bindComponents.dramaTableView:FocusItemIndex(jumpIndex - 1)
    self:refreshFavorabilityDramaCount()
  else
    panel.bind.go_dramaEmpty = true
    panel.bind.go_dramaContent = false
  end
  self:refreshDramaNum()
end

function this:petPanelSet()
  local panel = self:getDataPanel("petPanel")
  if not panel or not panel.isBind then
    return
  end
  local tableData = _charKiboTpl:getTplById(self:getHeroId())
  local herotpl = _heroTpl:getTplById(self:getHeroId())
  local kiboId = _heroTpl:getKiboId(herotpl)
  local tpl_pet = _petTpl:getTplById(kiboId)
  panel.bind.img_pet = _petTpl:getKiboBoxCardIcon(tpl_pet, 5)
  local modulePet = panel.modules.modulePet
  modulePet:setConfigId(kiboId, true, false)
  panel.bind.txt_petName = _petTpl:getName(tpl_pet)
  local unLockCondition = _charKiboTpl:getUnlockCondition(tableData)
  local isComp, lockIndex = self:getConditionStatus(unLockCondition)
  if tableData.getType == 1 then
    if isComp then
      if L_PetStore:getPetNum(kiboId) == 0 then
        panel.bind.goPetLock = false
        panel.bind.goPetHouse = false
        panel.bind.goPetTask = false
        panel.bind.goPetGet = true
      else
        panel.bind.goPetLock = false
        panel.bind.goPetHouse = true
        panel.bind.goPetTask = false
        panel.bind.goPetGet = false
      end
    else
      panel.bind.goPetLock = true
      panel.bind.goPetHouse = false
      panel.bind.goPetTask = false
      panel.bind.goPetGet = false
      panel.bind.txt_petLock = _charKiboTpl:getUnlockDesc(tableData)
    end
  elseif isComp then
    panel.bind.goPetLock = false
    panel.bind.goPetHouse = true
    panel.bind.goPetTask = false
    panel.bind.goPetGet = false
  else
    panel.bind.goPetLock = false
    panel.bind.goPetHouse = false
    panel.bind.goPetTask = true
    panel.bind.goPetGet = false
  end
  panel.modules.btn_getPet:setData({
    txtName = L_WordsTpl:getValue("puzzle_interact_2"),
    active_cost = false,
    callback = handler(self, function()
      if self.bInGetPetCD == true then
        return
      end
      self.bInGetPetCD = true
      self:newOrResetTimer("timer", function()
        self.bInGetPetCD = false
      end, 1.5)
      if not L_PetStore:getIsPetBoxHasValidSlot() then
        local wordsTpl = L_GameTpl:getWordsTpl()
        L_FlyMsgManager:showNormalMsg(wordsTpl:getValue("notice_kibo_box_full_can_not_receive"))
        return
      end
      local herotpl = _heroTpl:getTplById(self:getHeroId())
      local kiboId = _heroTpl:getKiboId(herotpl)
      AzurWorld.heroMgr:ReqGetCharKibo(self.heroGuid, kiboId, function()
        self:onEvent_refreshCharKibo()
      end)
    end)
  })
  panel.modules.btn_jumpTask:setData({
    txtName = _charKiboTpl:getUnlockDesc(tableData),
    active_cost = false,
    callback = handler(self, function()
      local tpl = _charKiboTpl:getTplById(self:getHeroId())
      L_JumpMgr:jumpTo(tpl.systemJump)
    end)
  })
  panel.modules.btn_jumpPetHouse:setData({
    txtName = L_WordsTpl:getValue("ui_gameevents_gotosee"),
    active_cost = false,
    callback = handler(self, function()
      if self.bInGetPetCD == true then
        return
      end
      local herotpl = _heroTpl:getTplById(self:getHeroId())
      local kiboId = _heroTpl:getKiboId(herotpl)
      if kiboId and L_PetStore:getPetNum(kiboId) == 0 or L_PetManager:checkPetInMailReward(kiboId) then
        local wordsTpl = L_GameTpl:getWordsTpl()
        L_FlyMsgManager:showNormalMsg(wordsTpl:getValue("notice_kibo_box_full_mail"))
        return
      end
      local allPet = L_PetStore:getPetList()
      local petList = {}
      for i, pet in pairs(allPet) do
        if pet.id == kiboId then
          table.insert(petList, {
            guid = pet.guid
          })
        end
      end
      table.sort(petList, function(a, b)
        return a.guid < b.guid
      end)
      L_UI:open("pagePetBox", {
        defaultPetGuid = petList[1].guid,
        failure_jump = self:GetSourceLuaPageOptions("failure_jump")
      })
    end)
  })
end

function this:getTimelineState()
  return L_Const.heroTimelineState.Equip
end

function this:getOnlySystemUnlock(enumNumber)
  return C_IntegrateMgr.SystemUnlockModule:getOnlySystemUnlock(enumNumber)
end

function this:getSystemIsOpen(enumNumber)
  return C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(enumNumber)
end

function this:checkItemPos(uiBinding, isInfoOpen, scrollName)
  if isInfoOpen then
    local panel = self:getDataPanel(self.bind.contentModuleName)
    local scroll = panel and panel.isBind and panel.bindComponents[scrollName]
    if not scroll then
      return
    end
    local uiElementRect = uiBinding:GetComponent(typeof(C_RectTransform))
    local contentPos = scroll.content.localPosition
    local cellMinY = uiElementRect.localPosition.y - uiElementRect.rect.size.y
    local distance = -cellMinY - contentPos.y - scroll.viewport.rect.size.y
    if 0 < distance then
      scroll.content.localPosition = contentPos + L_Vector3.new(0, distance, 0)
    end
  end
end

function this:playEnterAni()
  self:playInfoAnim(self._infoAnimClip or INFO_ANIM_TMP)
  self:playChangeEffect()
end

function this:show(options)
  L_HeroManager:curModuleChanged(L_Const.heroModuleType.Data, true)
end

function this:hide(options)
  self:snapInfoAnimToEnd()
  self:markCurrentTabItemsRead()
  self._charDataTabUnbound = {}
  L_HeroManager:curModuleChanged(L_Const.heroModuleType.Data, false)
end

function this:bindCharDataTabRedDots()
  if self:showCurrentProperty() then
    self.bindComponents.reddotStory.gameObject:SetActive(false)
    self.bindComponents.reddotVoice.gameObject:SetActive(false)
    self.bindComponents.reddotDrama.gameObject:SetActive(false)
    self.bindComponents.reddotPet.gameObject:SetActive(false)
    return
  end
  self:bindOneCharDataTabRedDot(L_Const.heroData.story, "reddotStory")
  self:bindOneCharDataTabRedDot(L_Const.heroData.voice, "reddotVoice")
  self:bindOneCharDataTabRedDot(L_Const.heroData.drama, "reddotDrama")
  AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroPet_%s", self.heroGuid), self.bindComponents.reddotPet.gameObject)
end

function this:bindOneCharDataTabRedDot(dataType, reddotName, heroGuid)
  local go = self.bindComponents[reddotName]
  if not go then
    return
  end
  if self._charDataTabUnbound and self._charDataTabUnbound[dataType] then
    go.gameObject:SetActive(false)
    return
  end
  heroGuid = heroGuid or self.heroGuid
  AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroCharDataType_%s_%s", heroGuid, dataType), go.gameObject)
end

function this:hideCharDataTabRedDot(panelEnum)
  local cfg = charDataTabConfig[panelEnum]
  if not cfg or self:showCurrentProperty() then
    return
  end
  self._charDataTabUnbound = self._charDataTabUnbound or {}
  self._charDataTabUnbound[cfg.dataType] = true
  local key = string.format("HeroCharDataType_%s_%s", self.heroGuid, cfg.dataType)
  AzurWorld.RedDotMgr:UnBindRedDotRenderer(key)
  local go = self.bindComponents[cfg.reddot]
  if go then
    go.gameObject:SetActive(false)
  end
end

function this:markCurrentTabItemsRead()
  self:markTabItemsRead(self.panelEnum)
end

function this:markTabItemsRead(panelEnum)
  local cfg = charDataTabConfig[panelEnum]
  if not cfg or self:showCurrentProperty() or self:isPreviewMode() then
    return
  end
  local ids = self:collectUnreadCharDataIds(cfg)
  local heroGuid = self.heroGuid
  local configId = self:getHeroId()
  if not heroGuid or not configId then
    return
  end
  
  local function tryBindTab()
    if not self.isBind then
      return
    end
    if self.heroGuid ~= heroGuid then
      return
    end
    if self.panelEnum == panelEnum then
      return
    end
    self._charDataTabUnbound = self._charDataTabUnbound or {}
    self._charDataTabUnbound[cfg.dataType] = nil
    self:bindOneCharDataTabRedDot(cfg.dataType, cfg.reddot, heroGuid)
  end
  
  if #ids == 0 then
    tryBindTab()
    return
  end
  self._markingCharData = self._markingCharData or {}
  local markKey = string.format("%s_%s", heroGuid, cfg.dataType)
  if self._markingCharData[markKey] then
    return
  end
  self._markingCharData[markKey] = true
  AzurWorld.heroMgr:ReqUpdateHeroCharData(configId, cfg.dataType, ids, function()
    if self._markingCharData then
      self._markingCharData[markKey] = nil
    end
    tryBindTab()
  end)
end

function this:collectUnreadCharDataIds(cfg)
  local ids = {}
  local panel = self:getDataPanel(cfg.panelName)
  local list = panel and panel.isBind and panel.bind[cfg.list]
  if not list then
    return ids
  end
  for i = 1, #list do
    local id = list:getValue(i, "id")
    if id then
      local isNew = list:getValue(i, "new")
      if isNew then
        table.insert(ids, id)
      end
    end
  end
  return ids
end

function this:getDataPanel(panelName)
  return self.modules.content and self.modules.content[panelName]
end

function this:playerAnim(action)
  self.parent:playerAnim(action)
end

function this:refreshContentGamepadBindings()
  local navigation = self.bindComponents.UINavigationBinding
  if L_CommonUtil.isValid(navigation) then
    navigation:ResetData()
  end
  local input = self.bindComponents.UIInputActionBinding
  if L_CommonUtil.isValid(input) then
    input:ResetData()
  end
end

function this:isDramaItemNew(charPlot, isUnlock)
  if not isUnlock or self:isPreviewMode() then
    return false
  end
  local charId = _charPlotTpl:getId(charPlot)
  if L_HeroStore:getIsCharDataRead(self:getHeroId(), L_Const.heroData.drama, charId) then
    return false
  end
  local taskId = _charPlotTpl:getTaskId(charPlot)
  if taskId and taskId ~= 0 and AzurWorld.TaskMgr:IsFinishTask(taskId) then
    return false
  end
  return true
end

function this:refreshToggleBottom(panelEnum)
  local group
  if panelEnum == L_Const.heroDataModuleType.Info then
    group = gamepadGroups.scroll
  else
    group = gamepadGroups.back
  end
  self:refreshGamepadBottom(group, gamepadAreas.toggles)
end

function this:refreshStoryPanelBottom(isInfoOpen)
  local group
  if isInfoOpen then
    group = gamepadGroups.collapse
  else
    group = gamepadGroups.expand
  end
  self:refreshGamepadBottom(group, gamepadAreas.panel_Story)
end

function this:refreshVoicePanelBottom(isInfoOpen)
  local group
  if isInfoOpen then
    group = gamepadGroups.collapse
  else
    group = gamepadGroups.play
  end
  self:refreshGamepadBottom(group, gamepadAreas.panel_Voice)
end

function this:refreshGamepadBottom(group, area)
  local uiIABinding = self.bindComponents.UIInputActionBinding
  if L_CommonUtil.isValid(uiIABinding) and not string.isEmpty(group) and not string.isEmpty(area) then
    uiIABinding:SetBottomCutsGroupInitName(group, area, true)
  end
end

function this:clearToggleAreaSelect()
  self:clearAreaSelect(gamepadAreas.toggles)
end

function this:clearAreaSelect(area)
  if string.isEmpty(area) then
    return
  end
  local uiNav = self.bindComponents.UINavigationBinding
  if not L_CommonUtil.isValid(uiNav) then
    return
  end
  uiNav:ClearSelectableObj(area)
end

return this
