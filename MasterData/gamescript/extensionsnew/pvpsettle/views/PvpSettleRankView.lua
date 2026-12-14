local DOTween = CS.DG.Tweening.DOTween
local Ease = CS.DG.Tweening.Ease
local Vector3 = CS.UnityEngine.Vector3
local AccountExpItemTid = DT.GetConstant("AccountExpItemTid")
local PVPPreconModeRewardExp = DT.GetConstant("PVPPreconModeRewardExp")
local PVPDraftPickModeRewardExp = DT.GetConstant("PVPDraftPickModeRewardExp")
local GoldItemTid = DT.GetConstant("GoldItemTid")
local PvPRankRewardType = CommonDefine.PvPRankRewardType
local PvpSettleRankView, Super = System.NewClass("PvpSettleRankView", BaseView)
PvpSettleRankView.uiResCls = UI_Pvp_Panel_OutResource

function PvpSettleRankView:ctor(isWin, closeCb)
  Super.ctor(self)
  self._isWin = isWin
  self._closeCb = closeCb
  self._battleRstStarNum = PvPSettleDataUtils.GetRankRewardByType(PvPRankRewardType.BattleRst) or 0
end

function PvpSettleRankView:OnBuildView()
  Super.OnBuildView(self)
  local prefab = self:LoadAsset("UI/UI_Pvp/UI_Pvp_Prefab/UI_Vx_Pvp_Popup_Dan_Fx01.prefab")
  self:Instantiate(prefab, self.ui.UI_Vx_Pvp_Popup_Dan_Fx01.transform)
  self:_RefreshWinFailTitle()
  self:_RefreshLeftRankStar()
  self:_RefreshRightSettleData()
  if PvPSettleDataUtils.GetSettleReason() == CommonDefine.PvpSettleReason.GiveUpPrepare then
    self:SetText(self.ui.Text_C_Show, LT.Text("Common_Button_Confirm"))
  end
  self:BindTimer(2, 0, nil, function()
    self:_PlayScoreAnim()
  end)
end

function PvpSettleRankView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:BindEvent(EventMgr.Instance.OnStoryEnd, System.fn(self, self._OnStoryEnd))
end

function PvpSettleRankView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self._ClosePanel))
end

function PvpSettleRankView:OnExitView()
  if self._numTwSequence then
    self._numTwSequence:Kill()
    self._numTwSequence = nil
  end
  Super.OnExitView(self)
end

function PvpSettleRankView:_RefreshWinFailTitle()
  self:SetText(self.ui.Text_Victory, LT.Text("Battle_Win_Title_CHN"))
  self:SetText(self.ui.Text_Fail, LT.Text("Battle_Defeated_Title_CHN"))
  self.ui.Image_Fail:SetActive(not self._isWin)
  self.ui.Image_Fail_Str:SetActive(not self._isWin)
  self.ui.Image_Victory:SetActive(self._isWin)
  self.ui.Image_Victory_Str:SetActive(self._isWin)
  self.ui.Effect_Victory:SetActive(self._isWin)
  self.ui.Effect_Fail:SetActive(not self._isWin)
end

function PvpSettleRankView:_RefreshLeftRankStar()
  local isDraftPvp = PvPSettleDataUtils.GetPvpType() == PvpDefine.PvpType.Draft
  self.ui.Image_Score_Pvp:SetActive(not isDraftPvp)
  self.ui.Image_Score_RotationMode:SetActive(isDraftPvp)
  local showText = self._isWin and LT.Text("PVPMatchVictory") or LT.Text("PVPMatchDefeat")
  local symbol = self._battleRstStarNum > 0 and "+" or "-"
  if 0 == self._battleRstStarNum then
    symbol = self._isWin and "+" or "-"
  end
  self:SetText(self.ui.Text_Result, string.format("%s%s%s", showText, symbol, math.abs(self._battleRstStarNum)))
end

function PvpSettleRankView:_RefreshRightSettleData()
  self.ui.Image_Description:SetActive(not self._isWin)
  self:SetText(self.ui.Text_Tale, LT.Text("PVPFailTips"))
  if PvPSettleDataUtils.GetSettleReason() == CommonDefine.PvpSettleReason.GiveUpPrepare then
    self.ui.Group_Awaker_Favor:SetActive(false)
  else
    self.ui.Group_Awaker_Favor:SetActive(true)
    local likeItems = PvPSettleDataUtils.GetSettleRewardByTid(CommonDefine.CurrencyType.AwakerLike)
    self:AddViewComponent(self.ui.Group_Awaker_Favor, PvpSettleAwakerFavorItem, likeItems, true)
  end
  self:_RefreshRewards()
end

function PvpSettleRankView:_RefreshRewards()
  self._battleRewards = self:_GetBattleRewards()
  local template = self.ui.UI_Pvp_Item_Out_Obtain
  template.gameObject:SetActive(false)
  local contentTf = self.ui.ScrollView_Article_Award:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect)).content
  local cnt = self:ReserveChildren(contentTf, #self._battleRewards, template.gameObject)
  for i = 1, #self._battleRewards do
    local cellGo = contentTf:GetChild(i - 1).gameObject
    cellGo:SetActive(true)
    self:AddViewComponentOnce(cellGo, PvpSettleRewardItem, self._battleRewards[i])
  end
  for i = #self._battleRewards + 1, cnt do
    contentTf:GetChild(i - 1).gameObject:SetActive(false)
  end
end

function PvpSettleRankView:_GetBattleRewards()
  local rst = {}
  local itemTid2RewardDict = {}
  local settleRewards = PvPSettleDataUtils.GetSettleRewards()
  for _, settleReward in pairs(settleRewards) do
    if settleReward.tid == CommonDefine.CurrencyType.AwakerLike then
    else
      if not itemTid2RewardDict[settleReward.tid] then
        itemTid2RewardDict[settleReward.tid] = {}
      end
      table.insert(itemTid2RewardDict[settleReward.tid], settleReward)
    end
  end
  itemTid2RewardDict[AccountExpItemTid] = nil
  local isDraftPvp = PvPSettleDataUtils.GetPvpType() == PvpDefine.PvpType.Draft
  if isDraftPvp and not itemTid2RewardDict[PVPDraftPickModeRewardExp] then
    itemTid2RewardDict[PVPDraftPickModeRewardExp] = {
      {
        num = 0,
        tid = PVPDraftPickModeRewardExp,
        reason = CommonDefine.PvPSettleRewardDataType.PVPStyle,
        type = CommonDefine.PvPSettleRewardDataType.PVPStyle
      }
    }
  elseif not isDraftPvp and not itemTid2RewardDict[PVPPreconModeRewardExp] then
    itemTid2RewardDict[PVPPreconModeRewardExp] = {
      {
        num = 0,
        tid = PVPPreconModeRewardExp,
        reason = CommonDefine.PvPSettleRewardDataType.PVPStyle,
        type = CommonDefine.PvPSettleRewardDataType.PVPStyle
      }
    }
  end
  if not itemTid2RewardDict[GoldItemTid] then
    itemTid2RewardDict[GoldItemTid] = {
      {
        num = 0,
        tid = GoldItemTid,
        reason = CommonDefine.PvPSettleRewardDataType.PVPStyle,
        type = CommonDefine.PvPSettleRewardDataType.PVPStyle
      }
    }
  end
  for _, sameTidRewards in pairs(itemTid2RewardDict) do
    table.insert(rst, sameTidRewards)
  end
  table.sort(rst, function(a, b)
    local aTid = a[1].tid
    local bTid = b[1].tid
    return DT.Item[aTid].BaseSortID > DT.Item[bTid].BaseSortID
  end)
  return rst
end

function PvpSettleRankView:_PlayScoreAnim()
  local preScore = PvPSettleDataUtils.GetPvpPreScore() or 0
  local curScore = DataCenter.pvpSettleData.finalScore
  local preNums = self:_SplitScore(preScore)
  local curNums = self:_SplitScore(curScore)
  local needMoveCount = 0
  if curScore - preScore > 10 then
    needMoveCount = #self:_SplitScore(math.abs(curScore - preScore))
  end
  self:_ResetScoreNums()
  for i = 1, 5 do
    local upperTextObj = self.ui["Text_ScoreUpper" .. i]
    local downTextObj = self.ui["Text_ScoreDown" .. i]
    local isShow = i <= #curNums
    upperTextObj:SetActive(isShow)
    downTextObj:SetActive(isShow)
  end
  local upperCenterGroup = AddLuaCompOnce(self.ui.GroupUpperNumber, LuaCenterGroupComp)
  upperCenterGroup:HorizontalCenterChildren(40, 0)
  local downCenterGroup = AddLuaCompOnce(self.ui.GroupDownNumber, LuaCenterGroupComp)
  downCenterGroup:HorizontalCenterChildren(40, 0)
  for i = 1, #curNums do
    if preScore < curScore then
      self:_PlayIncreaseSingleNumAnim(i, preNums[i] or 0, curNums[i], needMoveCount >= i)
    else
      self:_PlayDecreaseSingleNumAnim(i, preNums[i] or 0, curNums[i], needMoveCount >= i)
    end
  end
end

function PvpSettleRankView:_SplitScore(score)
  local splitNums = {}
  if 0 == score then
    return {0}
  end
  while score > 0 do
    table.insert(splitNums, score % 10)
    score = score // 10
  end
  return splitNums
end

function PvpSettleRankView:_ResetScoreNums()
  local sizeY = self.ui.Text_ScoreUpper1.transform.sizeDelta.y
  for i = 1, 5 do
    local upperTf = self.ui["Text_ScoreUpper" .. i].transform
    local upperPos = upperTf.localPosition
    upperTf.localPosition = Vector3(upperPos.x, sizeY, upperPos.z)
    local downTf = self.ui["Text_ScoreDown" .. i].transform
    local downPos = downTf.localPosition
    downTf.localPosition = Vector3(downPos.x, 0, downPos.z)
  end
  if self._numTwSequence then
    self._numTwSequence:Kill()
    self._numTwSequence = nil
  end
end

function PvpSettleRankView:_PlayDecreaseSingleNumAnim(index, preNum, curNum, isAddCircle)
  local upperTextObj = self.ui["Text_ScoreUpper" .. index]
  local downTextObj = self.ui["Text_ScoreDown" .. index]
  self:SetText(upperTextObj, 9 == preNum and 0 or preNum + 1)
  self:SetText(downTextObj, preNum)
  if preNum == curNum and not isAddCircle then
    return
  end
  local pos = downTextObj.transform.localPosition
  local sizeY = downTextObj.transform.sizeDelta.y
  local rectSizeY = sizeY * 2
  preNum = (isAddCircle or preNum <= curNum) and preNum + 10 or preNum
  local delta = curNum - preNum
  self._numTwSequence = self._numTwSequence or DOTween.Sequence(self)
  self._numTwSequence:Insert(0.3 * (index - 1), DOTween.To(function()
    return 0
  end, function(y)
    local v = (y - sizeY) // rectSizeY
    local num = math.floor(v * 2 + preNum + 2) % 10
    self:SetText(downTextObj, num)
    local upV = y // rectSizeY
    local upNum = math.floor(upV * 2 + preNum + 1) % 10
    self:SetText(upperTextObj, upNum)
    downTextObj.transform.localPosition = Vector3(pos.x, (y + sizeY) % rectSizeY - sizeY, pos.z)
    upperTextObj.transform.localPosition = Vector3(pos.x, y % rectSizeY - sizeY, pos.z)
  end, delta * sizeY, 2.5 - index * 0.6, self):SetEase(Ease.InOutSine):OnStart(function()
    upperTextObj:SetActive(true)
    downTextObj:SetActive(true)
  end))
end

function PvpSettleRankView:_PlayIncreaseSingleNumAnim(index, preNum, curNum, isAddCircle)
  local backupTextObj = self.ui["Text_ScoreUpper" .. index]
  local curTextObj = self.ui["Text_ScoreDown" .. index]
  self:SetText(backupTextObj, 0 == preNum and 9 or preNum - 1)
  self:SetText(curTextObj, preNum)
  if preNum == curNum and not isAddCircle then
    return
  end
  local pos = curTextObj.transform.localPosition
  local sizeY = curTextObj.transform.sizeDelta.y
  local rectSizeY = sizeY * 2
  curNum = (isAddCircle or curNum <= preNum) and curNum + 10 or curNum
  local delta = preNum - curNum
  self._numTwSequence = self._numTwSequence or DOTween.Sequence(self)
  self._numTwSequence:Insert(0.3 * (index - 1), DOTween.To(function()
    return 0
  end, function(y)
    local v = (y - sizeY) // rectSizeY * -1
    local num = math.floor(v * 2 + preNum - 2) % 10
    if num < 0 then
      num = 9
    end
    self:SetText(curTextObj, num)
    local upV = y // rectSizeY * -1
    local upNum = math.floor(upV * 2 + preNum - 1) % 10
    if upNum < 0 then
      upNum = 9
    end
    self:SetText(backupTextObj, upNum)
    y = -y
    curTextObj.transform.localPosition = Vector3(pos.x, (y + sizeY) % rectSizeY - sizeY, pos.z)
    backupTextObj.transform.localPosition = Vector3(pos.x, (y + sizeY + sizeY) % rectSizeY - sizeY, pos.z)
  end, delta * sizeY, 2.5 - index * 0.6, self):SetEase(Ease.InOutSine):OnStart(function()
    backupTextObj:SetActive(true)
    curTextObj:SetActive(true)
  end))
end

function PvpSettleRankView:_OnStoryEnd()
  UIAudioManager.Instance:SetMainSceneMusicState(true)
  UIAudioManager.Instance:SetLastTopFullUI(Urls.MainPanelPVP)
  UIAudioManager.Instance:PlayTopUIAudioEvent()
end

function PvpSettleRankView:_ClosePanel()
  PvpDraftModel.Instance:ClearData()
  if self._closeCb then
    self._closeCb()
    self._closeCb = nil
  end
  self:Close()
end

return PvpSettleRankView
