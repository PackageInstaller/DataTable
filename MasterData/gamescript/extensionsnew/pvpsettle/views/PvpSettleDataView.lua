local BattleResult = CommonDefine.BattleResult
local PvPMoreGameState = CommonDefine.PvPMoreGameState
local Vector3 = CS.UnityEngine.Vector3
local Z1ButtonState = CommonDefine.Z1ButtonState
local ClearAllTextInPrefab = CS.Framework.UIUtilTool.ClearAllTextInPrefab
local UNIT_MAX_NUM = 5
local AWAKER_MAX_NUM = 4
local MoreGameState2AlertContnetMap = {
  [PvPMoreGameState.Refuse] = LT.Text("PvPMoreGameBtnRefuseStateTips"),
  [PvPMoreGameState.ClickRefuse] = LT.Text("PvPMoreGameBtnActiveRefuseStateTips"),
  [PvPMoreGameState.NoMoreGame] = LT.Text("PvPMoreGameBtnOverWinStateTips"),
  [PvPMoreGameState.AiOpponent] = LT.Text("PVP_Opponent_Exited")
}
local PvpSettleDataView, Super = System.NewClass("PvpSettleDataView", BaseView)
PvpSettleDataView.uiResCls = UI_Pvp_Panel_SettlementResource

function PvpSettleDataView:ctor(closeCb, battleRst, battleRecordData)
  Super.ctor(self)
  self._closeCb = closeCb
  self._battleRst = battleRst
  self._battleRecordData = battleRecordData
  self:_BuildSettleData()
end

function PvpSettleDataView:_BuildSettleData()
  local stateData = PvPSettleDataUtils.GetStatsData()
  if not table.next(stateData) then
    Logger.ReportApusInfo("没有pvp结算数据")
  end
  if not DataCenter.playerData.DRole.uid then
    Logger.ReportApusInfo("没有playerData.DRole.uid ")
  end
  local myUid = DataCenter.playerData.DRole.uid
  local enemyStatsData, playerStatsData
  for uid, stats in pairs(stateData) do
    if uid == myUid then
      playerStatsData = stats
      playerStatsData.uid = uid
    else
      enemyStatsData = stats
      enemyStatsData.uid = uid
    end
  end
  self._playerInfo = playerStatsData or {}
  self._enermyInfo = enemyStatsData or {}
  self._moreGameState = PvPMoreGameState.CanPlay
  if PvPSettleDataUtils.GetNoMoreGame() then
    self._moreGameState = PvPMoreGameState.NoMoreGame
  end
  self._playerTeamSettleDataGroup = playerStatsData and self:_CreateShowingData(playerStatsData) or {}
  self._enermyTeamSettleDataGroup = enemyStatsData and self:_CreateShowingData(enemyStatsData) or {}
  local playerHighestVal = self:_GetTeamSettleDataGroupHighestVal(self._playerTeamSettleDataGroup)
  local enermyHighestVal = self:_GetTeamSettleDataGroupHighestVal(self._enermyTeamSettleDataGroup)
  self._highestVal = math.max(playerHighestVal, enermyHighestVal)
end

function PvpSettleDataView:_CreateShowingData(statsData)
  local rst = {
    {
      settleData = statsData.specialStats.stats,
      type = CommonDefine.PvPUnitSettleType.Keeper,
      tid1 = statsData.keeperSkillList[1].tid,
      tid2 = statsData.keeperSkillList[2].tid
    }
  }
  for i = 1, AWAKER_MAX_NUM do
    table.insert(rst, {
      settleData = statsData.awakerList[i].stats,
      type = CommonDefine.PvPUnitSettleType.Awaker,
      tid1 = statsData.awakerList[i].awakers.tid,
      curSkin = statsData.awakerList[i].awakers.curSkin,
      tid2 = statsData.weaponList[i].tid,
      awakerData = statsData.awakerList[i].awakers
    })
  end
  return rst
end

function PvpSettleDataView:_GetSettleDataTotalVal(settleData)
  return settleData.damage + settleData.heal + settleData.shield
end

function PvpSettleDataView:_GetTeamSettleDataGroupHighestVal(settleDataGroup)
  local rst = 0
  for _, showData in pairs(settleDataGroup) do
    rst = math.max(self:_GetSettleDataTotalVal(showData.settleData), rst)
  end
  return rst
end

function PvpSettleDataView:OnBuildView()
  Super.OnBuildView(self)
  self:_InitUIGroups()
  self:LoadAllLangFont(self.ui.Text_Name_1)
  self:LoadAllLangFont(self.ui.Text_Name_2)
  self:_RefreshResultImage()
  self:_RefreshScores()
  self:_RefreshPlayerSettleData()
  self:_RefreshEnermySettleData()
  self:_RefreshConfirmBtn()
  self:_RefreshSocialElement()
  self:_RefreshMoreGameBtn()
  self:_RefreshCopyBattleRecord()
end

function PvpSettleDataView:_InitUIGroups()
  self._playerScoreUIGroup = {
    self.ui.Player_Score_5,
    self.ui.Player_Score_4,
    self.ui.Player_Score_3,
    self.ui.Player_Score_2,
    self.ui.Player_Score_1
  }
  self._playerContentGroup = {
    self.ui.Player_Content_5,
    self.ui.Player_Content_4,
    self.ui.Player_Content_3,
    self.ui.Player_Content_2,
    self.ui.Player_Content_1
  }
  self._enermyScoreUIGroup = {
    self.ui.Enermy_Score_5,
    self.ui.Enermy_Score_4,
    self.ui.Enermy_Score_3,
    self.ui.Enermy_Score_2,
    self.ui.Enermy_Score_1
  }
  self._enermyContentGroup = {
    self.ui.Enermy_Content_5,
    self.ui.Enermy_Content_4,
    self.ui.Enermy_Content_3,
    self.ui.Enermy_Content_2,
    self.ui.Enermy_Content_1
  }
end

function PvpSettleDataView:_RefreshResultImage()
  self.ui.Image_Victory:SetActive(self._battleRst == BattleResult.Win)
  self.ui.Image_Fail:SetActive(self._battleRst == BattleResult.Fail)
end

function PvpSettleDataView:_RefreshScores()
  self:SetText(self.ui.Text_Integral_01, DataCenter.pvpSettleData.finalScore)
  self:SetText(self.ui.Text_Integral_02, DataCenter.pvpSettleData.opponentScore)
  if PvPSettleDataUtils.GetIsFriendGame() then
    self:SetText(self.ui.Text_Integral_03, "")
    self:SetText(self.ui.Text_Integral_04, "")
    return
  end
  local scoreVar_1 = DataCenter.pvpSettleData.finalScore - DataCenter.pvpSettleData.lastFinalScore
  local scoreVar_2 = DataCenter.pvpSettleData.opponentScore - DataCenter.pvpSettleData.lastOpponentScore
  local greenColor = "#74ce96"
  local redColor = "#bb646d"
  if scoreVar_1 > 0 then
    self:SetText(self.ui.Text_Integral_03, string.format("<color=%s>+%s</color>", greenColor, scoreVar_1))
  elseif scoreVar_1 < 0 then
    self:SetText(self.ui.Text_Integral_03, string.format("<color=%s>%s</color>", redColor, scoreVar_1))
  elseif self._battleRst == BattleResult.Win then
    self:SetText(self.ui.Text_Integral_03, string.format("<color=%s>+%s</color>", greenColor, scoreVar_1))
  else
    self:SetText(self.ui.Text_Integral_03, string.format("<color=%s>-%s</color>", redColor, scoreVar_1))
  end
  if scoreVar_2 > 0 then
    self:SetText(self.ui.Text_Integral_04, string.format("<color=%s>+%s</color>", greenColor, scoreVar_2))
  elseif scoreVar_2 < 0 then
    self:SetText(self.ui.Text_Integral_04, string.format("<color=%s>%s</color>", redColor, scoreVar_2))
  elseif self._battleRst == BattleResult.Win then
    self:SetText(self.ui.Text_Integral_04, string.format("<color=%s>-%s</color>", redColor, scoreVar_2))
  else
    self:SetText(self.ui.Text_Integral_04, string.format("<color=%s>+%s</color>", greenColor, scoreVar_2))
  end
end

function PvpSettleDataView:_RefreshPlayerSettleData()
  self:_RefreshOneSideSettleData(self._playerInfo, self.ui.Own_Head, self.ui.Text_Name_1, self.ui.Image_MySelf_Pvp, self.ui.Image_MySelf_RotationMode, self._playerScoreUIGroup, self._playerContentGroup, self._playerTeamSettleDataGroup)
end

function PvpSettleDataView:_RefreshEnermySettleData()
  self:_RefreshOneSideSettleData(self._enermyInfo, self.ui.Enemy_Head, self.ui.Text_Name_2, self.ui.Image_Enemy_Pvp, self.ui.Image_Enemy_RotationMode, self._enermyScoreUIGroup, self._enermyContentGroup, self._enermyTeamSettleDataGroup)
end

function PvpSettleDataView:_RefreshOneSideSettleData(info, headUi, nameText, pvpImg, rotationModeImg, scoreUIGroup, contentGroup, settleDataGroup)
  self:SetText(nameText, LT.Text(info.name))
  local headRes = UI_Common_HeadResource(headUi)
  self:SetImage(headRes.Image_Awaker_Head, ItemDataUtils.GetAvatarIcon(info.icon))
  self:SetImage(headRes.UI_Common_HeadFrame, ItemDataUtils.GetItemIcon(info.avatarFrame))
  local isDraftPvp = PvPSettleDataUtils.GetPvpType() == PvpDefine.PvpType.Draft
  pvpImg:SetActive(not isDraftPvp)
  rotationModeImg:SetActive(isDraftPvp)
  local isOtherSide = info.uid ~= DataCenter.playerData.DRole.uid
  for i = 1, UNIT_MAX_NUM do
    local unitSettleData = settleDataGroup[i]
    self:_AddScoreColumComp(scoreUIGroup[i], unitSettleData)
    if unitSettleData.type == CommonDefine.PvPUnitSettleType.Awaker then
      self:_AddAwakerUnitCompGroup(contentGroup[i], unitSettleData, isOtherSide)
    elseif unitSettleData.type == CommonDefine.PvPUnitSettleType.Keeper then
      self:_AddKeeperUnitCompGroup(contentGroup[i], unitSettleData)
    end
  end
end

function PvpSettleDataView:_AddScoreColumComp(obj, unitSettleData)
  local itemData = {
    damage = unitSettleData.settleData.damage,
    heal = unitSettleData.settleData.heal,
    shield = unitSettleData.settleData.shield,
    columPercent = self:_GetSettleDataTotalVal(unitSettleData.settleData) / self._highestVal
  }
  self:AddViewComponent(obj, PvpSettleScoreColumItem, itemData)
end

function PvpSettleDataView:_AddAwakerUnitCompGroup(parentNode, unitSettleData, isOtherSide)
  self:_AddUnitComp(parentNode, function()
    local img = DT.PVPCollect[unitSettleData.tid1].CollectImage
    if unitSettleData.curSkin and 0 ~= unitSettleData.curSkin then
      local awakerTid = PvpCollectCfgUtils.GetCollectAwakerTid(unitSettleData.tid1)
      if awakerTid then
        img = AwakerDataUtils.ReplaceSkinTidRes(img, awakerTid, unitSettleData.curSkin)
      end
    end
    return img
  end, function()
    return PvpCollectCfgUtils.GetCollectionName(unitSettleData.tid1)
  end, DT.PVPCollect[unitSettleData.tid1].Type, function()
    return PVPCollectionDataUtils.GetPositionColorFrameImage(unitSettleData.tid1)
  end, function()
    local awakerTid = PvpCollectCfgUtils.GetCollectAwakerTid(unitSettleData.tid1)
    if not awakerTid then
      return false
    end
    local awakerData = isOtherSide and unitSettleData.awakerData or nil
    return FavorabilityVisualUtils.IsPremiumCardFaceUnlocked(awakerTid, awakerData, isOtherSide)
  end)
  self:_AddUnitComp(parentNode, function()
    local skillId = PVPCollectionDataUtils.GetCollectWeaponSkillId(unitSettleData.tid2)
    return skillId and DT.Skill[skillId].Icon or nil
  end, function()
    return PvpCollectCfgUtils.GetCollectionName(unitSettleData.tid2)
  end, DT.PVPCollect[unitSettleData.tid2].Type, function()
    return PVPCollectionDataUtils.GetCollectionNameFrameImage(unitSettleData.tid2)
  end)
end

function PvpSettleDataView:_AddKeeperUnitCompGroup(parentNode, unitSettleData)
  self:_AddUnitComp(parentNode, function()
    return PVPCollectionDataUtils.GetCollectionPotrait(unitSettleData.tid1)
  end, function()
    return PvpCollectCfgUtils.GetCollectionName(unitSettleData.tid1)
  end, DT.PVPCollect[unitSettleData.tid1].Type, function()
    return PVPCollectionDataUtils.GetCollectionNameFrameImage(unitSettleData.tid1)
  end)
  self:_AddUnitComp(parentNode, function()
    return PVPCollectionDataUtils.GetCollectionPotrait(unitSettleData.tid2)
  end, function()
    return PvpCollectCfgUtils.GetCollectionName(unitSettleData.tid2)
  end, DT.PVPCollect[unitSettleData.tid2].Type, function()
    return PVPCollectionDataUtils.GetCollectionNameFrameImage(unitSettleData.tid2)
  end)
end

function PvpSettleDataView:_AddUnitComp(parentNode, iconFunc, nameFunc, collectionType, nameFrameFunc, showFavorFunc)
  local itemData = {
    iconFunc = iconFunc,
    nameFunc = nameFunc,
    collectionType = collectionType,
    nameFrameFunc = nameFrameFunc,
    showFavorFunc = showFavorFunc
  }
  local uiRes = PoolManager.Instance:GetItemUIResouce(UI_Pvp_Item_DispositionResource)
  UIManager.InitUIPos(parentNode, uiRes.uiNode)
  ClearAllTextInPrefab(uiRes.uiNode)
  self:AddViewComponent(uiRes.uiNode, PvpSettleUnitItem, itemData, uiRes)
end

function PvpSettleDataView:_RefreshConfirmBtn()
  self:SetButtonState(self.ui.UI_Common_Btn_Level1, Z1ButtonState.High)
  self:SetButtonText(self.ui.UI_Common_Btn_Level1, LT.Text("UniversalConfirmButton"))
end

function PvpSettleDataView:_RefreshSocialElement()
  local isAI = self._enermyInfo.isAI
  self.ui.Btn_Commend:SetActive(not self._battleRecordData)
  self.ui.Btn_Attention:SetActive(not self._battleRecordData)
  self._commendBtnState = Z1ButtonState.Normal
  self:SetButtonState(self.ui.Btn_Commend, self._commendBtnState)
  self._attentionBtnState = SocialDataUtils.CheckIsAttentionRelation(self._enermyInfo.relation) and Z1ButtonState.Unclickable or Z1ButtonState.Normal
  if isAI then
    self._attentionBtnState = Z1ButtonState.Unclickable
  end
  self:SetButtonState(self.ui.Btn_Attention, self._attentionBtnState)
end

function PvpSettleDataView:_RefreshMoreGameBtn()
  if self._enermyInfo.isAI then
    self._moreGameState = PvPMoreGameState.AiOpponent
  end
  self.ui.UI_Common_Btn_Level2:SetActive(true)
  self:SetButtonText(self.ui.UI_Common_Btn_Level2, LT.Text("PvPMoreGame"))
  self:_RefreshMoreGameBtnState()
end

function PvpSettleDataView:_RefreshMoreGameBtnState()
  self:SetButtonState(self.ui.UI_Common_Btn_Level2, self:_GetMoreGameBtnState())
end

function PvpSettleDataView:_RefreshCopyBattleRecord()
  if not self.ui.Btn_Copy then
    return
  end
  self.ui.Btn_Copy:SetActive(true)
end

function PvpSettleDataView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:BindEvent(EventMgr.Instance.PvPMatchEnded, System.fn(self, self._OnOneMoreGameStart))
  self:BindEvent(EventMgr.Instance.SocialReceiveGood, System.fn(self, self._ShowEnermyGood))
  self:BindEvent(EventMgr.Instance.PvpMoreGameBeRefuse, System.fn(self, self._OnPvpMoreGameBeRefused))
  self:BindEvent(EventMgr.Instance.PvpMoreGameClickRefuse, System.fn(self, self._OnPvpMoreGameClickRefuse))
end

function PvpSettleDataView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Level1, System.fn(self, self._OnClickConfirm))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Level2, System.fn(self, self._OnClickOneMoreGame))
  self:AddButtonClickListener(self.ui.Btn_Commend, System.fn(self, self._OnClickCommend))
  self:AddButtonClickListener(self.ui.Btn_Attention, System.fn(self, self._OnClickAttention))
  if self.ui.Btn_Copy then
    self:AddButtonClickListener(self.ui.Btn_Copy, System.fn(self, self._OnClickCopy))
  end
end

function PvpSettleDataView:_OnClickConfirm()
  self:_ClosePanel()
end

function PvpSettleDataView:_OnClickCommend()
  if self._commendBtnState == Z1ButtonState.Normal then
    local isAI = self._enermyInfo.isAI
    
    local function callback()
      if not self.ui then
        return
      end
      self:_ShowPlayerGood()
      self._commendBtnState = Z1ButtonState.Unclickable
      self:SetButtonState(self.ui.Btn_Commend, self._commendBtnState)
    end
    
    local targetUid = isAI and 0 or self._enermyInfo.uid
    PvpController.Instance:ReqGoodAi(targetUid, callback)
    if not isAI then
      SocialDataUtils.ReqOnSocialGood(self._enermyInfo.uid, 1, SocialDefine.GoodReason.PVP)
    end
  else
    Alert.ShowStr(LT.Text("PVPGoodBtnUnClickableStateTips"))
  end
end

function PvpSettleDataView:_OnClickAttention()
  if self._enermyInfo.isAI then
    return
  end
  if self._attentionBtnState == Z1ButtonState.Normal then
    SocialDataUtils.ReqOnSocialAttention(self._enermyInfo.uid, function()
      if not self.ui then
        return
      end
      self._attentionBtnState = Z1ButtonState.Unclickable
      self:SetButtonState(self.ui.Btn_Attention, self._attentionBtnState)
    end)
  else
    Alert.ShowStr(LT.Text("PVPAttentionBtnUnClickableStateTips"))
  end
end

function PvpSettleDataView:_OnClickOneMoreGame()
  local tips = MoreGameState2AlertContnetMap[self._moreGameState]
  if tips and "" ~= tips then
    Alert.ShowStr(tips)
    return
  end
  if self._moreGameState ~= PvPMoreGameState.CanPlay then
    return
  end
  PvPSettleDataUtils.ReqLaunchMoreGame(self._enermyInfo.uid, self._enermyInfo.name, nil, function()
    if not self.ui then
      return
    end
    self:_SetMoreGameState(PvPMoreGameState.CantPlay)
  end)
end

function PvpSettleDataView:_OnClickCopy()
  local opponentUid
  local recordData = self._battleRecordData
  recordData = recordData or PvPSettleDataUtils.GetSettleData()
  UIManager.Instance:Reopen(Urls.PvpCopyTeamBtnView, self.ui.Btn_Copy, recordData, opponentUid, Vector3(0, 50))
end

function PvpSettleDataView:_GetMoreGameBtnState()
  return self._moreGameState == PvPMoreGameState.CanPlay and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable
end

function PvpSettleDataView:_SetMoreGameState(gameState)
  self._moreGameState = gameState
  self:_RefreshMoreGameBtnState()
end

function PvpSettleDataView:_ShowPlayerGood()
  self.ui.Image_Own_Respectable:SetActive(true)
  AudioManager.Instance:PostSoundEvent("Play_NTC_PVP_Emoji_Send_GG")
end

function PvpSettleDataView:_ShowEnermyGood()
  self.ui.Image_Respectable:SetActive(true)
  AudioManager.Instance:PostSoundEvent("Play_NTC_PVP_Emoji_Receive_GG")
end

function PvpSettleDataView:_OnOneMoreGameStart()
  UIManager.Instance:CloseByUrl(Urls.AlertConfirm2Panel)
  self:_ClosePanel()
end

function PvpSettleDataView:_OnPvpMoreGameBeRefused()
  self:_SetMoreGameState(PvPMoreGameState.Refuse)
end

function PvpSettleDataView:_OnPvpMoreGameClickRefuse()
  self:_SetMoreGameState(PvPMoreGameState.ClickRefuse)
end

function PvpSettleDataView:_ClosePanel()
  PvPSettleDataUtils.ReqExitPvpSettlePanel()
  if self._closeCb then
    self._closeCb()
    self._closeCb = nil
  end
  self:Close()
end

return PvpSettleDataView
