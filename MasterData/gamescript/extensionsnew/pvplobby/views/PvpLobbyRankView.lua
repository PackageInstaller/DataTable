local RankType = RankDefine.RankType
local SeasonGameplayType = CommonDefine.SeasonGameplayType
local TabKeys = {
  Rank = "Rank",
  RankAward = "RankAward",
  Attention = "Attention"
}
local RankTypeMap = {
  [TabKeys.Rank] = {
    [SeasonGameplayType.PvpPreBuilt] = RankType.SeasonRoPvpPrebuilt,
    [SeasonGameplayType.PvpDraft] = RankType.SeasonRoPvpDraft
  },
  [TabKeys.Attention] = {
    [SeasonGameplayType.PvpPreBuilt] = RankType.FriendSeasonRoPvpPrebuilt,
    [SeasonGameplayType.PvpDraft] = RankType.FriendSeasonRoPvpDraft
  }
}
local OldRankTypeMap = {
  [TabKeys.Rank] = {
    [SeasonGameplayType.PvpPreBuilt] = RankType.PVP,
    [SeasonGameplayType.PvpDraft] = RankType.DraftPVP
  },
  [TabKeys.Attention] = {
    [SeasonGameplayType.PvpPreBuilt] = RankType.FriendPVP,
    [SeasonGameplayType.PvpDraft] = RankType.FriendDraftPVP
  }
}
local StrategyMap = {
  [TabKeys.Rank] = {
    [SeasonGameplayType.PvpPreBuilt] = SeasonRankStrategy.PvpPreBuilt,
    [SeasonGameplayType.PvpDraft] = SeasonRankStrategy.PvpDraft
  },
  [TabKeys.Attention] = {
    [SeasonGameplayType.PvpPreBuilt] = SeasonRankStrategy.FriendPvpPreBuilt,
    [SeasonGameplayType.PvpDraft] = SeasonRankStrategy.FriendPvpDraft
  }
}
local Vector3 = CS.UnityEngine.Vector3
local PvpLobbyRankView, Super = System.NewClass("PvpLobbyRankView", RankBaseView)
PvpLobbyRankView.uiResCls = UI_Pvp_Popup_TipsResource

function PvpLobbyRankView:ctor()
  Super.ctor(self)
  self._tabKey = nil
  self._lastReqRankType = nil
  self._pvpGameType = nil
  self._curSeasonTid = 0
  self.histSeasonCfgListByPage = {
    [SeasonGameplayType.PvpPreBuilt] = {},
    [SeasonGameplayType.PvpDraft] = {}
  }
  self.histSeasonCfgList = {}
  SdkMgr.Instance:JfCommitEvent(CommonDefine.SdkJfEventNameType.RankBoard, {
    rankType = RankDefine.RankType.PVP
  })
end

function PvpLobbyRankView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.RankUpdate, System.fn(self, self._OnRankUpdate))
end

function PvpLobbyRankView:RegisterEvents()
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_Rank_Pvp, System.fn(self, self._OnToggleRankPvp))
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_Rank_RotationMode, System.fn(self, self._OnToggleRankRotationMode))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Season, System.fn(self, self._OnClickSeason))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Question, System.fn(self, self._OnClickQuestion))
  self:AddZ1ToggleValueChangedListener(self.ui.Btn_History, function(isOn)
    if isOn then
      self:_SwitchToTab(TabKeys.Rank)
    end
  end)
  self:AddZ1ToggleValueChangedListener(self.ui.Btn_Ranking, function(isOn)
    if isOn then
      self:_SwitchToTab(TabKeys.RankAward)
    end
  end)
  self:AddZ1ToggleValueChangedListener(self.ui.Btn_Attention, function(isOn)
    if isOn then
      self:_SwitchToTab(TabKeys.Attention)
    end
  end)
end

function PvpLobbyRankView:OnBuildView()
  Super.OnBuildView(self)
  self:_InitSeasonState()
  self:_CreateRankTableView()
  self:_CreateRankRewardTableView()
  self:_CreateHistoryTableView()
  self:_SetPvpGameType(SeasonGameplayType.PvpPreBuilt)
  self:_RefreshPvpPageEntry()
  self:_SwitchToTab(TabKeys.Rank)
  self:_CheckAndShowFirstLoadTip()
  self:_ReqRankData()
  self:_RefreshDualSeasonCountdown()
  self:_RefreshRankListSettlementNotice()
  self:BindTimer(1, -1, function()
    self:_RefreshDualSeasonCountdown()
    self:_RefreshRankListSettlementNotice()
  end)
  self.histTableView:ReloadData()
end

function PvpLobbyRankView:OnExitView()
  Super.OnExitView(self)
  RankModel.Instance:ResetRankType(RankDefine.RankType.PVP)
  RankModel.Instance:ResetRankType(RankDefine.RankType.DraftPVP)
  RankModel.Instance:ResetRankType(RankDefine.RankType.FriendSeasonRoPvpPrebuilt, self._curSeasonTid)
  RankModel.Instance:ResetRankType(RankDefine.RankType.FriendSeasonRoPvpDraft, self._curSeasonTid)
  RankModel.Instance:ResetRankType(RankDefine.RankType.FriendPVP, self._curSeasonTid)
  RankModel.Instance:ResetRankType(RankDefine.RankType.FriendDraftPVP, self._curSeasonTid)
end

function PvpLobbyRankView:_OnClickSeason()
  self:_RefreshSeasonEntry(not self.ui.ScrollView_Seasons.activeSelf)
end

function PvpLobbyRankView:_OnClickQuestion()
  local strategy = self:_GetCurStrategy()
  if not strategy then
    return
  end
  UIManager.Instance:Reopen(Urls.CommonillustrateView, LT.Text(strategy.ruleTitle), LT.Text(strategy.ruleDesc))
end

function PvpLobbyRankView:_GetCurStrategy()
  local strategyMap = StrategyMap[self._tabKey] or StrategyMap[TabKeys.Rank]
  return strategyMap[self._pvpGameType]
end

function PvpLobbyRankView:_OnToggleRankPvp(isOn)
  if isOn then
    self:_SetPvpGameType(SeasonGameplayType.PvpPreBuilt)
  end
end

function PvpLobbyRankView:_OnToggleRankRotationMode(isOn)
  if isOn then
    self:_SetPvpGameType(SeasonGameplayType.PvpDraft)
  end
end

function PvpLobbyRankView:_CheckAndShowFirstLoadTip()
  local rankType = self:_GetCurRankType()
  local rankList = RankModel.Instance:GetRankListData(rankType, self._curSeasonTid)
  if not rankList or 0 == #rankList then
    self.ui.Group_Null_Black:SetActive(true)
    if self.ui.Text_C_NoTask then
      self:SetText(self.ui.Text_C_NoTask, LT.Text("RankDataFirstLoadTip"))
    end
    if self.ui.Text_Time then
      self.ui.Text_Time:SetActive(false)
    end
    self.ui.Image_Myself:SetActive(false)
  end
end

function PvpLobbyRankView:_RefreshSeasonLabel(seasonData)
  local seasonName = seasonData and seasonData.Name or ""
  self:SetText(self.ui.Label_Season, LT.Text(seasonName))
end

function PvpLobbyRankView:_RefreshDualSeasonCountdown()
  local preBuiltSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpPreBuilt)
  local draftSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpDraft)
  if self.ui.Text_Time_Pvp then
    self:SetText(self.ui.Text_Time_Pvp, SeasonRotationCfgUtils.GetLeftTimeTextColored(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt))
  end
  if self.ui.Text_Time_RotationMode then
    self:SetText(self.ui.Text_Time_RotationMode, SeasonRotationCfgUtils.GetLeftTimeTextColored(draftSeasonId, SeasonGameplayType.PvpDraft))
  end
  if self.ui.Icon_CountDown_Pvp then
    self:SetActive(self.ui.Icon_CountDown_Pvp, true)
    self:SetImage(self.ui.Icon_CountDown_Pvp, SeasonRotationCfgUtils.GetLeftTimeHourglassIcon(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt))
  end
  if self.ui.Icon_CountDown_RotationMode then
    self:SetActive(self.ui.Icon_CountDown_RotationMode, true)
    self:SetImage(self.ui.Icon_CountDown_RotationMode, SeasonRotationCfgUtils.GetLeftTimeHourglassIcon(draftSeasonId, SeasonGameplayType.PvpDraft))
  end
end

function PvpLobbyRankView:_GetCurrentSeasonTid()
  local strategy = self:_GetCurStrategy()
  local currentSeasonTid = SeasonRankStrategy.GetCurrentSeasonTid(strategy)
  currentSeasonTid = currentSeasonTid or SeasonRotationModel.Instance:GetFirstRotationId()
  return currentSeasonTid
end

function PvpLobbyRankView:_RefreshRankListSettlementNotice()
  local isRewardTab = self._tabKey == TabKeys.RankAward
  if self.ui.Text_RankTip then
    local showRankTip = false
    if not isRewardTab then
      local currentSeasonTid = self:_GetCurrentSeasonTid()
      showRankTip = self._curSeasonTid == currentSeasonTid
    end
    self.ui.Text_RankTip:SetActive(showRankTip)
  end
  if self.ui.Text_C_Hint then
    self.ui.Text_C_Hint:SetActive(isRewardTab)
  end
end

local targetRankTypes = {
  RankDefine.RankType.PVP,
  RankDefine.RankType.DraftPVP,
  RankDefine.RankType.SeasonRoPvpPrebuilt,
  RankDefine.RankType.SeasonRoPvpDraft,
  RankDefine.RankType.FriendSeasonRoPvpPrebuilt,
  RankDefine.RankType.FriendSeasonRoPvpDraft,
  RankDefine.RankType.FriendPVP,
  RankDefine.RankType.FriendDraftPVP
}

function PvpLobbyRankView:_OnRankUpdate(targetType, subTid)
  if not table.contains(targetRankTypes, targetType) then
    return
  end
  if targetType ~= self:_GetCurRankType() or subTid ~= self._curSeasonTid then
    return
  end
  local rankList = RankModel.Instance:GetRankListData(targetType, subTid)
  if not rankList then
    return
  end
  self.rankTableView:ReloadData()
  self:_ScheduleInvalidRankRefresh()
  if self.ui.Text_C_NoTask then
    self:SetText(self.ui.Text_C_NoTask, "")
  end
  if self.ui.Text_Time then
    self.ui.Text_Time:SetActive(true)
  end
  self:_UpdateSelfRank()
  self:_CheckIsShowNull()
end

function PvpLobbyRankView:_SwitchToTab(tabKey)
  if self._tabKey == tabKey then
    return
  end
  local preTab = self._tabKey
  self._tabKey = tabKey
  local isRank = RankTypeMap[tabKey]
  local isReward = tabKey == TabKeys.RankAward
  local isModeSwitch = false
  if isRank then
    local curRankType = self:_GetCurRankType()
    isModeSwitch = self._lastReqRankType ~= curRankType
    if isModeSwitch then
      RankModel.Instance:ClearRank(curRankType, self._curSeasonTid)
      self:_ResetRankPagination()
    end
  end
  self.ui.Group_Rank:SetActive(isRank)
  self.ui.Group_RankReward:SetActive(isReward)
  self:_UpdateSelfRank()
  self.ui.Image_Season:SetActive(not isReward)
  self.ui.ScrollView_Seasons:SetActive(false)
  self.cachedRankTableOffset = self.cachedRankTableOffset or {}
  if preTab then
    self.cachedRankTableOffset[preTab] = self.rankTableView:GetOffset()
  end
  if isRank then
    self.rankTableView:ReloadData()
    local offset = self.cachedRankTableOffset[tabKey]
    if offset then
      self.rankTableView:SetOffset(offset, false)
    end
  elseif isReward then
    self.rankRewardTableView:ReloadData()
    self.ui.ScrollView_RankReward:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect)).content.transform.anchoredPosition = CS.UnityEngine.Vector2(0, 0)
  end
  self:_CheckIsShowNull()
  if isModeSwitch then
    self:_CheckAndShowFirstLoadTip()
    self:_RequestRankPage()
    self.rankTableView:ReloadData()
    self:_ResetRankScroll(self.rankTableView)
  end
  self:_RefreshRankListSettlementNotice()
end

function PvpLobbyRankView:_CheckIsShowNull()
  if self._tabKey == TabKeys.Rank or self._tabKey == TabKeys.Attention then
    local rankList = self:_GetRankList() or {}
    local isEmpty = 0 == #rankList
    self.ui.Group_Null_Black:SetActive(isEmpty)
    if isEmpty and self.ui.Text_C_NoTask then
      self:SetText(self.ui.Text_C_NoTask, LT.Text("RankDataNull"))
    end
  else
    self.ui.Group_Null_Black:SetActive(false)
  end
end

function PvpLobbyRankView:_RefreshSeasonEntry(isShow)
  local normalDirection = Vector3(1, 1, 1)
  local oppositeDiretion = Vector3(-1, 1, 1)
  self:SetActive(self.ui.ScrollView_Seasons, isShow)
  if isShow and self.histTableView then
    self.histTableView:ReloadData()
  end
  self.ui.Image_Arrow.transform.localScale = isShow and oppositeDiretion or normalDirection
end

function PvpLobbyRankView:_SetPvpGameType(gamePlayType)
  if self._pvpGameType == gamePlayType then
    return
  end
  self._pvpGameType = gamePlayType
  self:_ResetRankPagination()
  self._curSeasonTid = SeasonRotationModel.Instance:GetSeasonId(gamePlayType)
  if not self._curSeasonTid then
    self._curSeasonTid = SeasonRotationModel.Instance:GetFirstRotationId()
  end
  self:_ReqRankData()
  self.rankTableView:ReloadData()
  self:_ResetRankScroll(self.rankTableView)
  self.histSeasonCfgList = self.histSeasonCfgListByPage[gamePlayType] or {}
  if table.next(self.histSeasonCfgList) then
    local lastSeasonData = self.histSeasonCfgList[1]
    self:_RefreshSeasonLabel(lastSeasonData)
    self:_RefreshSeasonEntry(false)
  end
  if self._tabKey == TabKeys.RankAward then
    self.rankRewardTableView:ReloadData()
    self.ui.ScrollView_RankReward:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect)).content.transform.anchoredPosition = CS.UnityEngine.Vector2(0, 0)
  end
  self:_RefreshRankListSettlementNotice()
end

function PvpLobbyRankView:_GetSortedRankRewardList()
  local strategy = self:_GetCurStrategy()
  local rowList = SeasonRankStrategy.GetRankRewardRowList(strategy, self._curSeasonTid)
  if rowList and #rowList > 0 then
    local list = {}
    for i = 1, #rowList do
      list[i] = rowList[i]
    end
    table.sort(list, function(a, b)
      return (a.RankLowerInterval or 0) < (b.RankLowerInterval or 0)
    end)
    return list
  end
  local list = {}
  for _, cfg in pairs(DT.PVPNewRank or {}) do
    local row = {
      ID = cfg.ID,
      BaseSortID = cfg.ID,
      Name = cfg.Name,
      RankIcon = cfg.RankIcon,
      RankLowerInterval = cfg.RankLowerInterval,
      RankUpperInterval = cfg.RankUpperInterval,
      NewRankReward = {}
    }
    for tid, count in pairs(cfg.CoinReward or {}) do
      row.NewRankReward[tid] = count
    end
    for tid, count in pairs(cfg.GoldReward or {}) do
      row.NewRankReward[tid] = count
    end
    table.insert(list, row)
  end
  table.sort(list, function(a, b)
    return (a.RankLowerInterval or 0) < (b.RankLowerInterval or 0)
  end)
  return list
end

function PvpLobbyRankView:_GetRankList()
  local rankType = self:_GetCurRankType()
  return RankModel.Instance:GetRankListData(rankType, self._curSeasonTid)
end

function PvpLobbyRankView:_GetCurRankType()
  local gameType = self._pvpGameType or SeasonGameplayType.PvpPreBuilt
  local realTypeMap = RankTypeMap
  if RankTypeMap[self._tabKey] and SeasonRotationModel.Instance:IsOldPVPSeason(self._curSeasonTid) then
    realTypeMap = OldRankTypeMap
  end
  local typeMap = realTypeMap[self._tabKey] or realTypeMap[TabKeys.Rank]
  return typeMap[gameType]
end

function PvpLobbyRankView:_GetRankTableView()
  return self.rankTableView
end

function PvpLobbyRankView:_GetRankRefreshContext()
  return self:_GetCurRankType(), self._curSeasonTid
end

function PvpLobbyRankView:_OnInvalidRankRefreshDone()
  if self.rankTableView then
    self.rankTableView:ReloadData()
  end
  self:_UpdateSelfRank()
  self:_CheckIsShowNull()
end

function PvpLobbyRankView:_ReqRankData()
  if self._tabKey == TabKeys.Rank or self._tabKey == TabKeys.Attention then
    self:_RequestRankPage()
  end
end

function PvpLobbyRankView:_DoRequestRankData(startIndex, count, onSuccess, onFail)
  local rankType = self:_GetCurRankType()
  self._lastReqRankType = rankType
  RankController.Instance:QueryRankData(rankType, self._curSeasonTid, startIndex, count, onSuccess, nil, onFail)
end

function PvpLobbyRankView:_GetRankListCount()
  return #(self:_GetRankList() or {})
end

function PvpLobbyRankView:_OnRankPageSuccess()
  if self.rankTableView then
    self.rankTableView:ReloadData()
  end
  if self.ui.Text_C_NoTask then
    self:SetText(self.ui.Text_C_NoTask, "")
  end
  if self.ui.Text_Time then
    self.ui.Text_Time:SetActive(true)
  end
  self:_UpdateSelfRank()
  self:_CheckIsShowNull()
end

function PvpLobbyRankView:_RefreshPvpPageEntry()
  if self._pvpGameType == SeasonGameplayType.PvpPreBuilt then
    self:SetZ1Toggle(self.ui.Toggle_Rank_Pvp, true, true)
  else
    self:SetZ1Toggle(self.ui.Toggle_Rank_RotationMode, true, true)
  end
end

function PvpLobbyRankView:_CreateRankTableView()
  local baseGameObj = self.ui.UI_Pvp_Item_Chess_Game
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self.rankTableView = self:CreateTableview(self.ui.ScrollView_Rank, function()
    return #(self:_GetRankList() or {})
  end, function(view, idx)
    local cell = self:DequeueCell(view, baseGameObj)
    local rankList = self:_GetRankList() or {}
    local rankData = rankList[idx]
    local rankType = self:_GetCurRankType()
    self:AddViewComponentOnce(cell.gameObject, PvpLobbyRankItem, rankData, self._curSeasonTid, rankType, self._pvpGameType)
    return cell
  end, function()
    return itemW, itemH
  end)
  self:_SetupRankScroll(self.rankTableView)
end

function PvpLobbyRankView:_RefreshRankRewardViewContext()
  local rewardList = self:_GetSortedRankRewardList()
  local rankType = self:_GetCurRankType()
  local seasonTid = self._curSeasonTid
  local selfRank = RankModel.Instance:GetSelfRankData(rankType, seasonTid)
  selfRank = selfRank or RankModel.Instance:GetSelfRankData(rankType)
  local selfRewardRankIndex = selfRank and selfRank:GetRewardRankIndex() or 0
  if selfRewardRankIndex <= 0 then
    selfRewardRankIndex = selfRank and selfRank:GetRank() or 0
  end
  local playersNum = RankModel.Instance:GetRankParticipantCnt(rankType, seasonTid) or RankModel.Instance:GetRankParticipantCnt(rankType) or 0
  self._rankRewardViewContext = {
    rewardList = rewardList,
    rankRanges = SeasonRankStrategy.BuildServerAlignedRankRanges(rewardList, playersNum),
    selfRewardRankIndex = selfRewardRankIndex
  }
  return self._rankRewardViewContext
end

function PvpLobbyRankView:_CreateRankRewardTableView()
  local baseGameObj = self.ui.UI_Pvp_Item_Ranking
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self.rankRewardTableView = self:CreateTableview(self.ui.ScrollView_RankReward, function()
    local ctx = self:_RefreshRankRewardViewContext()
    return #(ctx.rewardList or {})
  end, function(view, idx)
    local cell = self:DequeueCell(view, baseGameObj)
    local ctx = self._rankRewardViewContext
    ctx = ctx or self:_RefreshRankRewardViewContext()
    local range = ctx.rankRanges and ctx.rankRanges[idx] or {}
    self:AddViewComponentOnce(cell.gameObject, PvpLobbyRankCfgItem, ctx.rewardList[idx], ctx.selfRewardRankIndex, range.from, range.to)
    return cell
  end, function()
    return itemW, itemH
  end)
end

function PvpLobbyRankView:_CreateHistoryTableView()
  local baseGameObj = self.ui.UI_Pvp_Item_Season
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self.histTableView = self:CreateTableview(self.ui.ScrollView_Seasons, function()
    return #self.histSeasonCfgList
  end, function(view, idx)
    local cell = self:DequeueCell(view, baseGameObj)
    
    local function clickFunc()
      local seasonData = self.histSeasonCfgList[idx]
      self:_RefreshSeasonLabel(seasonData)
      self._curSeasonTid = seasonData.ID
      self:_ResetRankPagination()
      self:_ReqRankData()
      self.rankTableView:ReloadData()
      self:_ResetRankScroll(self.rankTableView)
      self.ui.ScrollView_Seasons:SetActive(false)
      self:_RefreshRankListSettlementNotice()
    end
    
    self:AddViewComponentOnce(cell.gameObject, PvpLobbyHistSeasonItem, self.histSeasonCfgList[idx], clickFunc)
    return cell
  end, function()
    return itemW, itemH
  end)
end

function PvpLobbyRankView:_UpdateSelfRank()
  local isRank = RankTypeMap[self._tabKey] ~= nil
  local rankType = self:_GetCurRankType()
  local selfRank = RankModel.Instance:GetSelfRankData(rankType, self._curSeasonTid)
  self.ui.Image_Myself:SetActive(isRank and nil ~= selfRank)
  if selfRank then
    self:AddViewComponentOnce(self.ui.Rank_Item_My, PvpLobbyRankItem, selfRank, self._curSeasonTid, rankType, self._pvpGameType)
  end
end

function PvpLobbyRankView:_GetHistSeasonCfgList(gameplayType)
  local firstRotationCfg = SeasonRotationModel.Instance:GetFirstRotationCfg()
  local curSeasonTid = SeasonRotationModel.Instance:GetSeasonId(gameplayType)
  if (not curSeasonTid or 0 == curSeasonTid) and firstRotationCfg and firstRotationCfg.ID then
    curSeasonTid = firstRotationCfg.ID
  end
  if not curSeasonTid or 0 == curSeasonTid then
    return {}
  end
  local firstRotationStartTime = SeasonRotationModel.Instance:GetFirstRotationStartTime()
  local seasonCfgs = {}
  local curSeasonCfg = SeasonRotationCfgUtils.GetSeasonCfg(curSeasonTid)
  if not curSeasonCfg then
    return {}
  end
  for seasonId, seasonCfg in pairs(SeasonRotationCfgUtils.GetSeasonCfgList()) do
    if seasonCfg.BaseSortID <= curSeasonCfg.BaseSortID then
      table.insert(seasonCfgs, {
        ID = seasonId,
        Name = SeasonRotationCfgUtils.GetName(seasonId, gameplayType),
        IsSeasonRotation = true,
        gameplayType = gameplayType,
        BaseSortID = seasonCfg.BaseSortID
      })
    end
  end
  for _, cfg in pairs(DT.PVPSeason or {}) do
    if cfg.StartTime and firstRotationStartTime > cfg.StartTime then
      table.insert(seasonCfgs, {
        ID = cfg.ID,
        Name = cfg.Name,
        IsSeasonRotation = false,
        gameplayType = gameplayType,
        BaseSortID = cfg.BaseSortID
      })
    end
  end
  table.sort(seasonCfgs, function(a, b)
    if a.IsSeasonRotation ~= b.IsSeasonRotation then
      return a.IsSeasonRotation
    end
    local sa = a.BaseSortID or 0
    local sb = b.BaseSortID or 0
    return sa > sb
  end)
  return seasonCfgs
end

function PvpLobbyRankView:_InitSeasonState()
  self.histSeasonCfgListByPage[SeasonGameplayType.PvpPreBuilt] = self:_GetHistSeasonCfgList(SeasonGameplayType.PvpPreBuilt)
  self.histSeasonCfgListByPage[SeasonGameplayType.PvpDraft] = self:_GetHistSeasonCfgList(SeasonGameplayType.PvpDraft)
  self.histSeasonCfgList = self.histSeasonCfgListByPage[self._pvpGameType] or {}
end

return PvpLobbyRankView
