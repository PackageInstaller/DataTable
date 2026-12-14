local Slider = CS.UnityEngine.UI.Slider
local Image = CS.UnityEngine.UI.Image
local UIAnimationController = CS.Z1Client.UIAnimationController
local Vector3 = CS.UnityEngine.Vector3
local DOTween = CS.DG.Tweening.DOTween
local Tweening = CS.DG.Tweening
local WorldStageMainView, Super = NewClass("WorldStageMainView", BaseView)
WorldStageMainView.uiResCls = UI_Dbgcopy_Panel_Main_NewResource

function WorldStageMainView:ctor(stageGroupId, stageId)
  Super.ctor(self)
  self.stageGroupId = stageGroupId
  self.stageId = stageId
  self.stageGroupType = DT.StageGroup[self.stageGroupId].Type
  self.stageData = WorldStageManager.Instance:GetStageData(self.stageGroupId)
  self.isTransfering = false
  self._lastHpInfo = nil
  self._lastCardCounts = nil
  self._eyeFXTimer = nil
  self._lastHasRelicKey = false
  self._relicTipsUiRes = nil
end

function WorldStageMainView:OnBuildView()
  self:AddViewComponentOnce(self.ui.UI_Dbgcopy_Item_RelicList, WorldStageRelicListComp)
  self.settingGroup = self:AddViewComponentOnce(self.ui.Set_Bg, CompMapAndBattleSettingGroup, self.stageId, self.stageGroupId, true)
  if CopyDataUtils.IsNewStageChapter(self.stageId) then
    self.chapterComp = self:AddViewComponentOnce(self.ui.UI_Common_Btn_StageChapter, CompCopyChapterVueComp, self.stageId, true)
  end
  self:BindKeeperRole()
  self:BindRelicKey()
  self:InitUIBothSidesUI()
end

function WorldStageMainView:OnEnterView()
  Super.OnEnterView(self)
  WorldStageMainModel.Instance:SetStageInfo(self.stageGroupId, self.stageId, WorldStageManager.Instance:GetStageData(self.stageGroupId))
  self:RefreshRelicList()
  self:RefreshRoleAbilityItems()
  self:RefreshResourceArea()
  self:RefreshTopArea()
  self:_RefreshRelicKeyVisible()
  self:BindTimer(0.1, 1, function()
    self:OpenCopyTaskPanel()
  end)
  Logger.Info("WorldStageMainView OnEnterView", self.stageGroupId, self.stageId)
end

function WorldStageMainView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.ShowAwakerVoice, System.fn(self, self.ShowAwakerVoice))
  self:BindEvent(EventMgr.Instance.StageTransfer, System.fn(self, self.OnStageTransfer))
  self:BindEvent(EventMgr.Instance.OnStoryStart, System.fn(self, self.OnStoryStart))
  self:BindEvent(EventMgr.Instance.OnStoryEnd, System.fn(self, self.OnStoryEnd))
  self:BindEvent(EventMgr.Instance.BattleBottomUI, System.fn(self, self.BottomAreaVisible))
  self:BindEvent(EventMgr.Instance.OnExtendedRelicNum, System.fn(self, self.OnExtendedRelicNum))
  self:RegisterLocalNotify(NotifyId.OnWorldStageMainRelicKeyChanged, System.fn(self, self._OnRelicKeyChanged))
  self:RegisterLocalNotify(NotifyId.OnWorldStageMainCardCountChanged, System.fn(self, self._RefreshRemainCards))
  self:RegisterLocalNotify(NotifyId.OnWorldStageMainHpChanged, System.fn(self, self._OnHpChanged))
  self:RegisterLocalNotify(NotifyId.OnWorldStageMainGoldChanged, System.fn(self, self._RefreshGold))
  self:RegisterLocalNotify(NotifyId.OnWorldStageMainRespawn, System.fn(self, self._OnRespawn))
  self:RegisterLocalNotify(NotifyId.OnCopyChapterRailWayChanged, System.fn(self, self._RefreshRailWayMile))
end

function WorldStageMainView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Setting, System.fn(self, self._OnClickSetting))
  self:AddButtonClickListener(self.ui.Group_Battle_Remain, System.fn(self, self._OnClickCard))
  self:AddButtonClickListener(self.ui.Group_Blood, System.fn(self, self._OnClickBlood))
  self:AddButtonClickListener(self.ui.Group_Dead, System.fn(self, self._OnClickDeathResist))
  self:AddButtonClickListener(self.ui.Group_Round, System.fn(self, self._OnClickRound))
  self:AddButtonClickListener(self.ui.Btn_BattleReward, System.fn(self, self._OnClickRailWayMile))
  local existsInitStates = StageInitialStateModel.Instance:ExistsInitialState(self.stageId)
  if existsInitStates then
    self:AddButtonClickListener(self.ui.Group_Dissolution, System.fn(self, self._OnClickInitialState))
  end
  self:AddButtonClickListener(self.ui.Group_Coin, System.fn(self, self._OnClickCoin))
end

function WorldStageMainView:OnExitView()
  Super.OnExitView(self)
  if self.bloodReduceTween then
    self.bloodReduceTween:Kill(true)
    self.bloodReduceTween = nil
  end
  if self.bloodTween then
    self.bloodTween:Kill(true)
    self.bloodTween = nil
  end
  if self.remainFxTimer then
    self:StopTimer(self.remainFxTimer)
    self.remainFxTimer = nil
  end
  if self._voiceTimer then
    self:StopTimer(self._voiceTimer)
    self._voiceTimer = nil
  end
  if self._eyeFXTimer then
    self:StopTimer(self._eyeFXTimer)
    self._eyeFXTimer = nil
  end
  if self._relicTipsUiRes then
    PoolManager.Instance:FreeItemUI(self._relicTipsUiRes)
    self._relicTipsUiRes = nil
  end
  UIManager.Instance:ClearBackExpandFuc()
  Logger.Info("WorldStageMainView OnExitView")
end

function WorldStageMainView:RefreshRelicList()
end

function WorldStageMainView:RefreshRoleAbilityItems()
  local stageData = WorldStageManager.Instance:GetStageData(self.stageGroupId)
  if not stageData or not stageData.role then
    return
  end
  local role = stageData.role
  self:RefreshRole(role)
  local awakerInfos = role.awakerInfos
  for index = 1, #awakerInfos do
    self:RefreshRoleByIndex(role, index)
  end
end

function WorldStageMainView:RefreshRole(role)
  local awakerInfos = role.awakerInfos
  local maxNum = 4
  for index = #awakerInfos + 1, maxNum do
    self:RefreshRoleByIndex(role, index)
  end
end

function WorldStageMainView:RefreshRoleByIndex(role, index)
  local awakerInfo = role.awakerInfos[index]
  local awakerId = awakerInfo and awakerInfo.tid or 0
  local awakerIcon = self.ui["AwakerSkill_" .. index]
  if not awakerIcon then
    Logger.Warn("WorldStageMainView:RefreshRoleByIndex AwakerSkill_" .. index .. " is nil")
    return
  end
  self:SetActive(awakerIcon, awakerId and 0 ~= awakerId)
  if awakerId and 0 ~= awakerId then
    self:AddViewComponentOnce(awakerIcon, WorldStageRoleAbilityComp, awakerId, role, index, self.ui.uiNode)
  end
end

function WorldStageMainView:RefreshTopArea()
  self:SetText(self.ui.Text_C_Setting, LT.Text("SettingPanelTitle"))
  local showSetting = self:_IsShowSetting()
  self:SetActive(self.ui.Btn_Setting, showSetting)
  local banIdList = DT.Constant.PrologueStressBlock.Data
  local showStress = not table.contains(banIdList, self.stageId)
  self:SetActive(self.ui.UI_Dbgcopy_Item_Stress_New, showStress)
  if not CopyDataUtils.IsNewStageChapter(self.stageId) then
    self:SetActive(self.ui.UI_Common_Btn_StageChapter, false)
  end
  if IntroductionDataUtils.IsFinish() and showSetting then
    UIManager.Instance:UpdateBackExpandFunc(function()
      self.settingGroup:SwitchVisible()
    end)
  end
end

function WorldStageMainView:_IsShowSetting()
  local stageData = WorldStageManager.Instance:GetCurStageData()
  if stageData and not stageData.isPrize then
    return true
  end
  local banIdList = DT.Constant.PrologueSettingButtonBlock.Data
  return not table.contains(banIdList, self.stageId)
end

function WorldStageMainView:_OnClickSetting()
  if self.settingGroup then
    self.settingGroup:SwitchVisible()
  end
end

function WorldStageMainView:OpenCopyTaskPanel()
  local tasks = self.stageData.tasks or {}
  local panelData = {
    stageId = self.stageId,
    taskList = tasks,
    stageGroupId = self.stageGroupId
  }
  local stageGroupCfg = DT.StageGroup[self.stageGroupId]
  local url = Urls.WorldStageDescView
  if stageGroupCfg.Type == CommonDefine.StageGroupType.DailyChallenge then
    url = Urls.WorldStageDailyChallengeDescView
  end
  UIManager.Instance:Reopen(url, panelData)
  self.binder:onDestroy(function()
    UIManager.Instance:CloseByUrl(url)
  end)
end

function WorldStageMainView:ShowAwakerVoice(voiceId, delay, duration)
  local voiceConfig = DT.Voice[voiceId]
  if not voiceConfig then
    Logger.Warn("WorldStageMainView:ShowAwakerVoice config is nil, voiceId =", voiceId)
    return
  end
  local awakerConfig = DT.AwakerConfig[voiceConfig.AwakerID]
  if not awakerConfig then
    Logger.Warn("WorldStageMainView:ShowAwakerVoice awakerConfig is nil, awakerId =", voiceConfig.AwakerID)
    return
  end
  
  local function ShowVoice()
    self:SetActive(self.ui.Image_Voice_Bg, true)
    self:SetText(self.ui.Text_Description, voiceConfig.AwakerVoiceContent)
    self:SetText(self.ui.Text_Name, awakerConfig.Name)
    self:SetImage(self.ui.Image_Avatar, AwakerDataUtils.GetLittleIcon(voiceConfig.AwakerID))
    if self._voiceTimer then
      self:StopTimer(self._voiceTimer)
      self._voiceTimer = nil
    end
    self._voiceTimer = self:BindTimer(duration, 1, function()
      self:SetActive(self.ui.Image_Voice_Bg, false)
      self._voiceTimer = nil
    end)
  end
  
  if not delay then
    ShowVoice()
  else
    delay = delay / 1000
    self:BindTimer(delay, 1, ShowVoice)
  end
end

function WorldStageMainView:OnStageTransfer()
  self.isTransfering = true
  self:SetActive(self.ui.UI_Dbgcopy_Item_Effect_Transition, true)
  local animator = self.ui.UI_Dbgcopy_Item_Effect_Transition:GetComponent(typeof(CS.UnityEngine.Animator))
  AnimatorUtils.SetStateEndInBehavior(animator, nil, function()
    self.isTransfering = false
    self:SetActive(self.ui.UI_Dbgcopy_Item_Effect_Transition, false)
    EventMgr.Instance.StageTransferEnd:Dispatch()
  end)
end

function WorldStageMainView:OnStoryStart()
  self:SetActive(self.ui.uiNode, false)
end

function WorldStageMainView:OnStoryEnd()
  self:SetActive(self.ui.uiNode, true)
end

function WorldStageMainView:BottomAreaVisible(isShow)
  local keeperSkillId = self.stageData.keeperSkillId or 0
  if 0 ~= keeperSkillId then
    self:SetActive(self.ui.KeepRoleItem, isShow)
  end
  self:SetActive(self.ui.Group_Blood, isShow)
  self:SetActive(self.ui.Group_Battle_Remain, isShow)
end

function WorldStageMainView:OnExtendedRelicNum(isExtended)
  if self.ui.Image_D_Line then
    self:SetActive(self.ui.Image_D_Line, not isExtended)
  end
end

function WorldStageMainView:BindKeeperRole()
  local keeperSkillId = self.stageData.keeperSkillId or 0
  if 0 == keeperSkillId then
    self:SetActive(self.ui.KeepRoleItem, false)
    return
  end
  self:SetActive(self.ui.KeepRoleItem, true)
  local roleInfo = {}
  roleInfo.name = PlayerDataUtils.GetName()
  roleInfo.gender = PlayerDataUtils.GetGender()
  roleInfo.keeperSkillId = self.stageData.keeperSkillId
  
  function roleInfo.GetKeeperSkillId()
    return self.stageData.keeperSkillId
  end
  
  function roleInfo.keeper_energy()
    return CopyAwakerDataUtils.GetAwakerAttrs(0, "keeper_energy") or 0
  end
  
  function roleInfo.GetLivesFunc()
    return self.stageData.lives - 1
  end
  
  function roleInfo.maxEnergy()
    local max_keeper_energy = CopyAwakerDataUtils.GetAwakerAttrs(0, "max_keeper_energy") or 0
    local keeper_energy_cost_per = CopyAwakerDataUtils.GetAwakerAttrs(0, "keeper_energy_cost_per") or 0
    return max_keeper_energy * (1 + keeper_energy_cost_per / 100)
  end
  
  function roleInfo.GetPercentFunc()
    local keeper_energy = CopyAwakerDataUtils.GetAwakerAttrs(0, "keeper_energy") or 0
    local max_keeper_energy = CopyAwakerDataUtils.GetAwakerAttrs(0, "max_keeper_energy") or 0
    local keeper_energy_cost_per = CopyAwakerDataUtils.GetAwakerAttrs(0, "keeper_energy_cost_per") or 0
    local max_energy = max_keeper_energy * (1 + keeper_energy_cost_per / 100) or 0
    Logger.Debug("keeper_energy", keeper_energy, "max_energy", max_energy)
    if max_energy <= 0 then
      return 0
    end
    return keeper_energy / max_energy
  end
  
  function roleInfo.GetExtraEnergyPercentFunc()
    local max_keeper_energy = CopyAwakerDataUtils.GetAwakerAttrs(0, "max_keeper_energy") or 0
    local max_keeper_energy_per = CopyAwakerDataUtils.GetAwakerAttrs(0, "max_keeper_energy_per") or 0
    local keeper_energy = math.max(CopyAwakerDataUtils.GetAwakerAttrs(0, "keeper_energy") or 0, max_keeper_energy)
    local keeper_energy_cost_per = CopyAwakerDataUtils.GetAwakerAttrs(0, "keeper_energy_cost_per") or 0
    local skill_keeper_energy = max_keeper_energy * (1 + keeper_energy_cost_per / 100)
    local max_keeper_enery_overlay = max_keeper_energy * (1 + max_keeper_energy_per / 100) * (1 + keeper_energy_cost_per / 100)
    if keeper_energy - skill_keeper_energy <= 0 or max_keeper_enery_overlay - skill_keeper_energy <= 0 then
      return 0
    end
    return (keeper_energy - skill_keeper_energy) / (max_keeper_enery_overlay - skill_keeper_energy)
  end
  
  self:AddViewComponentOnce(self.ui.KeepRoleItem, UIStageKeeperRoleItem, roleInfo)
end

function WorldStageMainView:BindRelicKey()
  local relicKeyTid = DT.GetConstant("RelicKey")
  self:AddButtonClickListener(self.ui.Group_eye, function()
    self:_OnClickRelicKey(relicKeyTid)
  end)
end

function WorldStageMainView:_HasRelicKey(relicKeyTid)
  if not self.stageData.specialItemBag then
    return false
  end
  for _, tbl in pairs(self.stageData.specialItemBag) do
    if tbl.tid == relicKeyTid then
      return true
    end
  end
  return false
end

function WorldStageMainView:_RefreshRelicKeyVisible()
  local relicKeyTid = DT.GetConstant("RelicKey")
  local hasKey = self:_HasRelicKey(relicKeyTid)
  self._lastHasRelicKey = hasKey
  self:SetActive(self.ui.Group_eye, hasKey)
end

function WorldStageMainView:_OnRelicKeyChanged()
  local relicKeyTid = DT.GetConstant("RelicKey")
  local hasKey = self:_HasRelicKey(relicKeyTid)
  if hasKey then
    if self._eyeFXTimer then
      self:StopTimer(self._eyeFXTimer)
      self._eyeFXTimer = nil
    end
    self._eyeFXTimer = self:BindTimer(0.7, 1, function()
      if not self._lastHasRelicKey then
        AudioManager.Instance:PostSoundEvent("Play_Explore_VFX_GetKey_HUD")
      end
      self:SetActive(self.ui.Group_eye, true)
      self._lastHasRelicKey = true
      self._eyeFXTimer = nil
    end)
  else
    self:SetActive(self.ui.Group_eye, false)
    self._lastHasRelicKey = false
  end
end

function WorldStageMainView:_OnClickRelicKey(relicKeyTid)
  local parent = CS.UnityEngine.GameObject.Find("UIRoot/SafeArea/TipPopRoot")
  if self._relicTipsUiRes then
    PoolManager.Instance:FreeItemUI(self._relicTipsUiRes)
    self._relicTipsUiRes = nil
  end
  local uiRes = PoolManager.Instance:GetItemUIResouce(UI_Common_Popup_Tips_6Resource)
  local uiNode = uiRes.uiNode
  UIManager.InitUIPos(parent, uiNode)
  CS.Framework.UIUtilTool.ClearAllTextInPrefab(uiNode)
  uiNode:SetActive(true)
  self._relicTipsUiRes = uiRes
  local data = {
    relicTid = relicKeyTid,
    stageId = DataCenter.playerData.DRole.level,
    isGrey = true
  }
  local comp = self:AddViewComponentOnce(uiNode, CompPublicRelicTips, nil, data)
  local pos = self.ui.Group_eye.transform.position
  comp:SetItemPos2(pos)
end

function WorldStageMainView:InitUIBothSidesUI()
  local leftUIGroup = {
    [self.ui.Group_Left] = 0
  }
  local rightUIGroup = {
    [self.ui.Group_Right] = 0
  }
  leftUIGroup, rightUIGroup = UIManager.Instance:InitBothSidesUIOriPos(leftUIGroup, rightUIGroup)
  UIManager.Instance:UIBothSidesAdaptation(leftUIGroup, rightUIGroup, CommonDefine.BothSideUILimitDeltaLen.WorldStage)
end

function WorldStageMainView:RefreshResourceArea()
  self:_RefreshHp(false)
  self:_RefreshDeathResist()
  self:_RefreshRoundCount()
  self:_RefreshRailWayMile()
  self:_RefreshRemainCards()
  self:_RefreshInitialState()
  self:_RefreshGold()
  self:_UpdateRightBtnSpacing()
  if self.ui.Group_Fortunate then
    self:SetActive(self.ui.Group_Fortunate, false)
  end
end

function WorldStageMainView:_OnHpChanged()
  self:_RefreshHp(true)
  self:_RefreshDeathResist()
end

function WorldStageMainView:_OnRespawn()
  if self.stageData.isRespawing then
    self.stageData.isRespawing = false
    local animCtrl = self.ui.Group_Blood:GetComponent(typeof(UIAnimationController))
    animCtrl:PlayState("UI_Battle_Blood_Share_DeadResistance_01")
  end
end

function WorldStageMainView:_RefreshHp(animate)
  local role = self.stageData.role
  local hp = role.hp or 0
  local maxHp = role.max_hp or 100
  local oldHpInfo = self._lastHpInfo
  local newHpInfo = {hp, maxHp}
  if not animate or not oldHpInfo then
    self:_SetHpUI(hp, maxHp)
    self._lastHpInfo = newHpInfo
    return
  end
  local oldHp = oldHpInfo[1]
  local oldMaxHp = oldHpInfo[2]
  if oldHp and oldHp <= 0 then
    self:_SetHpUI(hp, maxHp)
    self._lastHpInfo = newHpInfo
    return
  end
  if oldHp then
    self:_PlayHpChangeAnimation(hp, maxHp, oldHp, oldMaxHp)
    self:_PlayHpChangeSound(hp, maxHp, oldHp, oldMaxHp)
  else
    self:_SetHpUI(hp, maxHp)
  end
  self._lastHpInfo = newHpInfo
end

function WorldStageMainView:_SetHpUI(hp, maxHp)
  local bloodSlider = self.ui.Slider_LifeBloor:GetComponent(typeof(Slider))
  local bloodReduceImg = self.ui.Slider_LifeBloor_Effect:GetComponent(typeof(Image))
  self:SetText(self.ui.Text_LifeBloor, string.format("%s/%s", hp, maxHp))
  bloodSlider.value = hp / maxHp
  bloodReduceImg.fillAmount = hp / maxHp
end

function WorldStageMainView:_PlayHpChangeAnimation(hp, maxHp, oldHp, oldMaxHp)
  local changeHp = hp - oldHp
  local changeMaxHp = math.abs(oldMaxHp - maxHp)
  local totalNum = math.min(math.abs(changeHp), 20)
  if 0 == totalNum then
    totalNum = changeMaxHp
  end
  self:_PlayHpNumberAnimation(hp, maxHp, oldHp, totalNum)
  self:_PlayHpSliderAnimation(hp, maxHp, changeHp)
  if changeHp < 0 then
    self:_PlayHpReduceFillAnimation(hp, maxHp)
    self:_PlayHpFloatText(changeHp)
  end
end

function WorldStageMainView:_PlayHpNumberAnimation(hp, maxHp, oldHp, totalNum)
  if totalNum <= 0 then
    return
  end
  local num = 0
  self:BindTimer(0.02, totalNum, function()
    num = num + 1
    local curHp = math.floor(oldHp + (hp - oldHp) * num / totalNum)
    self:SetText(self.ui.Text_LifeBloor, string.format("%s/%s", curHp, maxHp))
  end)
end

function WorldStageMainView:_PlayHpSliderAnimation(hp, maxHp, changeHp)
  local bloodSlider = self.ui.Slider_LifeBloor:GetComponent(typeof(Slider))
  local bloodReduceImg = self.ui.Slider_LifeBloor_Effect:GetComponent(typeof(Image))
  if self.bloodTween then
    self.bloodTween:Kill(true)
  end
  self.bloodTween = bloodSlider:DOValue(hp / maxHp, 1.2):OnComplete(function()
    if changeHp > 0 then
      bloodReduceImg.fillAmount = hp / maxHp
    end
  end)
end

function WorldStageMainView:_PlayHpReduceFillAnimation(hp, maxHp)
  local bloodReduceImg = self.ui.Slider_LifeBloor_Effect:GetComponent(typeof(Image))
  self:SetActive(self.ui.Slider_LifeBloor_Effect, true)
  if self.bloodReduceTween then
    self.bloodReduceTween:Kill(true)
  end
  self.bloodReduceTween = bloodReduceImg:DOFillAmount(hp / maxHp, 1.2):OnComplete(function()
    self:SetActive(self.ui.Slider_LifeBloor_Effect, false)
  end):SetDelay(0.2)
end

function WorldStageMainView:_PlayHpFloatText(changeHp)
  self:SetActive(self.ui.UI_Vx_Battle_Text_Normal_01, true)
  local floatUI = UI_Vx_Battle_Text_Normal_01Resource(self.ui.UI_Vx_Battle_Text_Normal_01)
  local animCtrl = self.ui.UI_Vx_Battle_Text_Normal_01:GetComponentInChildren(typeof(UIAnimationController))
  self:SetText(floatUI.Text, changeHp)
  animCtrl:PlayState("UI_Vx_Battle_Text_Normal_01")
end

function WorldStageMainView:_PlayHpChangeSound(hp, maxHp, oldHp, oldMaxHp)
  if oldHp < hp or oldMaxHp < maxHp then
    AudioManager.Instance:PostSoundEvent("EXPLORE_HEAL")
  elseif hp < oldHp or maxHp < oldMaxHp then
    AudioManager.Instance:PostSoundEvent("EXPLORE_HURT")
  end
end

function WorldStageMainView:_RefreshDeathResist()
  local role = self.stageData.role
  local deathResistRes = Btn_Battle_DbgResource(self.ui.Group_Dead)
  self:SetActive(self.ui.Group_Dead, true)
  local deathResist = role.death_resist or 0
  local deathResistTimes = role.death_resist_times or 0
  local coffPlus = role.death_resist_coefficient_plus or 0
  local cfgCoff = DT.GetConstant("Death_resist_coefficient", 0.5)
  local coff = 1 - (cfgCoff - coffPlus / 100)
  local num = math.ceil(deathResist * coff ^ deathResistTimes)
  self:SetText(deathResistRes.Text_Count, LT.Textf("DeathResistPercent", num))
  self:SetText(deathResistRes.Text_Title, LT.Text("Battle_DeathResist"))
end

function WorldStageMainView:_RefreshRoundCount()
  local showRound = self.stageGroupType == CommonDefine.StageGroupType.DailyChallenge or self.stageGroupType == CommonDefine.StageGroupType.RailWay
  self:SetActive(self.ui.Group_Round, showRound)
  if not showRound then
    return
  end
  local totalRoundRes = Btn_Battle_DbgResource(self.ui.Group_Round)
  local boutCount = self.stageData.stats.BoutCount or 0
  self:SetText(totalRoundRes.Text_Count, boutCount)
  self:SetText(totalRoundRes.Text_Title, LT.Text("Battle_BoutCount"))
end

function WorldStageMainView:_RefreshRailWayMile()
  local showRailWay = self.stageGroupType == CommonDefine.StageGroupType.RailWay
  self:SetActive(self.ui.Btn_BattleReward, showRailWay)
  if not showRailWay then
    if self.ui.Group_Btns then
      self.ui.Group_Btns.transform.localScale = Vector3(1, 1, 1)
    end
    return
  end
  local mileUIRes = Btn_Battle_DbgResource(self.ui.Btn_BattleReward)
  local nowMileExp, totalMileExp = RailWayDataUtils.GetRailWayStageMileExpProgress(self.stageId, self.stageData)
  self:SetText(mileUIRes.Text_Count, LT.Textf("UniversalProgressDisplay", nowMileExp, totalMileExp))
  self:SetText(mileUIRes.Text_Title, LT.Text("RailWayStageMileExpGetTitle"))
  if self.ui.Group_Btns then
    self.ui.Group_Btns.transform.localScale = Vector3(0.8, 0.8, 1)
  end
end

function WorldStageMainView:_RefreshRemainCards()
  local remainUI = Btn_Battle_DbgResource(self.ui.Group_Battle_Remain)
  local cards = self:_GetCards()
  local unlockNum, awakenNum, curseCardNum = 0, 0, 0
  for _, card in ipairs(cards) do
    if not card.lock then
      unlockNum = unlockNum + 1
    end
    if card.lock ~= nil and card.lock == false then
      awakenNum = awakenNum + 1
    end
    local config = card.cardCfg
    if config then
      local awakerConfigId = config.AwakerID
      local awaker
      if nil ~= awakerConfigId then
        awaker = CopyAwakerDataUtils.GetBattleAwakerData(awakerConfigId)
      end
      local _, potencyLevel = AwakerDataUtils.GetBreakAndPotencyLevel(awaker)
      local breakSkillLevel = AwakerDataUtils.GetBreakSkillLevel(awaker)
      local skillTypes = BattleSkillUtils.GetSkillType(config, breakSkillLevel, potencyLevel)
      if skillTypes[1] == CommonDefine.SkillType.Card_Curse then
        curseCardNum = curseCardNum + 1
      end
    end
  end
  local last = self._lastCardCounts or {}
  if last.unlockNum and unlockNum > last.unlockNum then
    AudioManager.Instance:PostSoundEvent("INGAME_GET_CARD")
    local remainUIAnimCtrl = self.ui.Group_Battle_Remain:GetComponent(typeof(UIAnimationController))
    remainUIAnimCtrl:PlayState("UI_Battle_Extraction_Btn_Mix_02")
  elseif last.unlockNum and unlockNum < last.unlockNum then
    AudioManager.Instance:PostSoundEvent("CARD_DELETED")
  end
  if last.awakenNum then
    if awakenNum < last.awakenNum then
      AudioManager.Instance:PostSoundEvent("INGAME_CARD_SEALED")
    elseif awakenNum > last.awakenNum then
      AudioManager.Instance:PostSoundEvent("INGAME_AWAKER_AWAKEN")
    end
  end
  if last.curseCardNum and curseCardNum > last.curseCardNum then
    AudioManager.Instance:PostSoundEvent("INGAME_GET_CARD_CURSED")
  end
  self._lastCardCounts = {
    unlockNum = unlockNum,
    awakenNum = awakenNum,
    curseCardNum = curseCardNum
  }
  self:SetText(remainUI.Text_Count, unlockNum)
end

function WorldStageMainView:_RefreshInitialState()
  local existsInitStates = StageInitialStateModel.Instance:ExistsInitialState(self.stageId)
  local isHide = StageInitialStateModel.Instance:IsHideStageInitState(self.stageId)
  local show = existsInitStates and not isHide
  self:SetActive(self.ui.Group_Dissolution, show)
  self:SetCanvasGroup(self.ui.Group_Dissolution, show and 1 or 0)
  if not show then
    return
  end
  local btnIconPath = CommonRes.StageInitialStateBtnIcon.Debuff
  if StageInitialStateModel.Instance:HasPositiveInitialBuffState(self.stageId) then
    btnIconPath = CommonRes.StageInitialStateBtnIcon.Buff
  end
  self:SetImage(self.ui.Image_Icon_Suppress, btnIconPath)
  self:SetText(self.ui.Text_Count, LT.Text(StageInitialStateModel.Instance:GetStageInitStateText(self.stageId)))
end

function WorldStageMainView:_RefreshGold()
  local moneyRes = Btn_Battle_DbgResource(self.ui.Group_Coin)
  self:SetText(moneyRes.Text_Title, LT.Text("Battle_Btn_GoldInfo"))
  local gold = DataCenter.playerData.DMoney.gold or 0
  self:SetText(moneyRes.Text_Count, gold)
  local lastGold = self._lastGold or 0
  if gold > lastGold and 0 ~= gold then
    AudioManager.Instance:PostSoundEvent("INGAME_GET_COIN")
    local animCtrl = self.ui.Group_Coin:GetComponent(typeof(UIAnimationController))
    animCtrl:PlayState("UI_Dbgcopy_Panel_Main_New_Coin")
  end
  self._lastGold = gold
  local showGold = IntroductionDataUtils.IsFinish()
  if showGold then
    local banIdList = DT.Constant.ProloguePhiloStoneBlock.Data
    showGold = not table.contains(banIdList, self.stageId)
  end
  self:SetActive(self.ui.Group_Coin, showGold)
end

function WorldStageMainView:_UpdateRightBtnSpacing()
  local transform = self.ui.Group_Dissolution.transform.parent
  if not transform then
    return
  end
  local activeCount = 0
  for i = 1, transform.childCount do
    local go = transform:GetChild(i - 1).gameObject
    if go.activeSelf then
      activeCount = activeCount + 1
    end
  end
  local horizontalLayoutGroup = transform.gameObject:GetComponent(typeof(CS.UnityEngine.UI.HorizontalLayoutGroup))
  if horizontalLayoutGroup then
    horizontalLayoutGroup.spacing = activeCount > 4 and -17 or -9
  end
end

function WorldStageMainView:_GetCards()
  return CardDataUtils.GetCopyCards()
end

function WorldStageMainView:_OnClickCard()
  if UIManager.Instance:GetWindow(Urls.WorldStageCardViewEx) then
    UIManager.Instance:CloseByUrl(Urls.WorldStageCardViewEx)
    return
  end
  if WorldStageManager.Instance:IsBlockingMap() then
    return
  end
  local params = {
    title = LT.Text("Battle_CardGroup"),
    drawCards = self:_GetCards(),
    needOrder = true
  }
  UIManager.Instance:Reopen(Urls.WorldStageCardViewEx, params)
  AudioManager.Instance:PostSoundEvent("EXPLORE_DECK_BUTTON")
end

function WorldStageMainView:_OnClickBlood()
  Alert.ShowToolTips(40001, self.ui.Group_Blood)
end

function WorldStageMainView:_OnClickDeathResist()
  local title = LT.Text("Battle_DeathResist")
  local desc = LT.Text("Battle_Tips_DeathResist", true)
  self:_ClickToShowTips(title, desc, self.ui.Group_Dead)
end

function WorldStageMainView:_OnClickRound()
  local title = LT.Text("Battle_BoutCount")
  local desc = LT.Text("Battle_Tips_BoutCount", true)
  local totalRoundRes = Btn_Battle_DbgResource(self.ui.Group_Round)
  self:_ClickToShowTips(title, desc, totalRoundRes.uiNode)
end

function WorldStageMainView:_OnClickRailWayMile()
  local nowMileExp, totalMileExp = RailWayDataUtils.GetRailWayStageMileExpProgress(self.stageId, self.stageData)
  local respawnedNum = self.stageData.respawnedNum or 0
  local desc = LT.Textf("RailWayStageMileExpGetDesc", totalMileExp, nowMileExp, respawnedNum)
  local title = LT.Text("RailWayStageMileExpGetTitle")
  local mileUIRes = Btn_Battle_DbgResource(self.ui.Btn_BattleReward)
  self:_ClickToShowTips(title, desc, mileUIRes.uiNode)
end

function WorldStageMainView:_OnClickInitialState()
  UIManager.Instance:Reopen(Urls.StageInitialStateDetailView, self.stageId)
end

function WorldStageMainView:_OnClickCoin()
  local data = {
    configId = CommonDefine.CurrencyType.CopiesMoney,
    isMonster = false,
    isItem = nil,
    itemType = CommonDefine.ItemType.CopiesItem,
    rootGameObject = self.ui.Group_Coin,
    autoAdjustPos = true
  }
  local uiRes = PoolManager.Instance:GetItemUIResouce(Item_Public_Object_TipResource)
  local uiNode = uiRes.uiNode
  UIManager.InitUIPos(UIManager.GetTipPopRoot(), uiNode)
  uiNode:SetActive(true)
  local comp = self:AddViewComponentOnce(uiNode, CompPublicItemObjectTip, nil, data)
  comp._itemObjectTipUiRes = uiRes
end

function WorldStageMainView:_ClickToShowTips(title, desc, root)
  local tipsData = {title = title, desc = desc}
  Alert.ShowToolTipsByData(tipsData, root)
end

function WorldStageMainView:GetCardBagWorldPos()
  if self.ui and self.ui.Group_Battle_Remain then
    return self.ui.Group_Battle_Remain.transform.position
  end
  return nil
end

function WorldStageMainView:FlyCardToDraw(cardTid)
  local cardItem = self:AddViewComponentOnce(self.ui.uiNode, CompCardBaseComponent, nil, cardTid, nil, nil, nil, true)
  local destWorldPos = self.ui.Group_Battle_Remain.transform.position
  local cardTransform = cardItem.rootRectTransform
  cardTransform.anchoredPosition = CS.UnityEngine.Vector2(0, 0)
  local sequence = DOTween.Sequence(self)
  local transformSequence = DOTween.Sequence(self)
  local totalTime = 0.3
  local firstRotaTime = 0.16
  destWorldPos.y = destWorldPos.y + 3.5
  cardItem.ui.Group_Effect:SetActive(true)
  local trailRender = cardItem.ui.Group_Effect:GetComponentInChildren(typeof(CS.UnityEngine.TrailRenderer))
  transformSequence:Insert(0, cardTransform:DORotate(Vector3(0, 0, 66), firstRotaTime))
  transformSequence:Insert(firstRotaTime, cardTransform:DORotate(Vector3(0, 0, 0), totalTime - firstRotaTime))
  transformSequence:Insert(0, cardTransform:DOMove(destWorldPos, totalTime):SetEase(Tweening.Ease.OutSine))
  sequence:Insert(DOTween.To(function()
    return trailRender.widthMultiplier
  end, function(v)
    trailRender.widthMultiplier = v
  end, 1, totalTime, self))
  sequence:Append(transformSequence)
  sequence:AppendCallback(function()
    Logger.Info("播放完毕，要删掉卡牌")
    if cardItem and cardItem.ui and cardItem.ui.uiNode then
      CS.UnityEngine.GameObject.Destroy(cardItem.ui.uiNode)
    end
  end)
end

return WorldStageMainView
