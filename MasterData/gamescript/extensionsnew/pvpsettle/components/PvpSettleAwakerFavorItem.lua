local BASE_MULTI_NUM = 1
local TextMeshProUGUI = CS.TMPro.TextMeshProUGUI
local PvpSettleAwakerFavorItem, Super = NewViewComponent("PvpSettleAwakerFavorItem")

function PvpSettleAwakerFavorItem:ctor(uiNode, view, awakerFavor, isShowDetailBtn)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Common_Awaker_FavorResource(uiNode)
  self._awakerFavor = awakerFavor
  self._isShowDetailBtn = isShowDetailBtn
  self._contentTmpComp = self.ui.Text_Name:GetComponent(typeof(TextMeshProUGUI))
end

function PvpSettleAwakerFavorItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self.ui.Image_Adapt:SetActive(false)
  local _, awakerFavorReward = table.next(self._awakerFavor)
  self.ui.uiNode:SetActive(nil ~= awakerFavorReward)
  if not awakerFavorReward then
    return
  end
  self._awakerList = PvPSettleDataUtils.GetStatsData()[DataCenter.playerData.DRole.uid].awakerList
  table.reverse(self._awakerList)
  self:_CreateAwakerTable()
  self:_RefreshDetailBtn()
end

function PvpSettleAwakerFavorItem:OnExitComponent()
  self._tableView = nil
  Super.OnExitComponent(self)
end

function PvpSettleAwakerFavorItem:_CreateAwakerTable()
  local cellTrans = self.ui.WuPin_Type.transform
  local width, height = cellTrans.sizeDelta.x, cellTrans.sizeDelta.y
  self._tableView = self:CreateTableview(self.ui.ScrollView_Awaker, function()
    return #self._awakerList
  end, function(tableView, index)
    local cell = tableView:DequeueCell()
    cell = cell or tableView:AddChild(self.ui.WuPin_Type)
    self:_RefreshAwakerCell(cell.gameObject, index)
    return cell
  end, function()
    return width, height
  end)
  self._tableView:ReloadData()
end

function PvpSettleAwakerFavorItem:_RefreshAwakerCell(cellGo, index)
  local itemUi = UI_Common_Item_WuPin_Type2Resource(cellGo)
  local statsData = self._awakerList[index]
  local awakerTid = PvpCollectCfgUtils.GetAwakerTidByCollectTid(statsData.awakers.tid)
  local icon = AwakerDataUtils.GetLittleIcon(awakerTid)
  self:SetImage(itemUi.Icon_Common, icon)
  self:_RefreshAwakerLike(itemUi, awakerTid)
end

function PvpSettleAwakerFavorItem:_RefreshAwakerLike(itemUi, awakerTid)
  local favorNum = self:_GetPVPPrizeNum()
  local awakerData = AwakerDataUtils.GetAwakerData(awakerTid)
  self:SetActive(itemUi.Group_Homology, true)
  self:SetText(itemUi.Text_Homology_Lv, LT.Text(awakerData.likeLevel))
  local imgProgress = itemUi.Image_Homology:GetComponent(typeof(CS.UnityEngine.UI.Image))
  local isMaxLikeLevel = AwakerFavorabilityCfgUtils.IsMaxAwakerLikeLevel(awakerData.tid, awakerData.likeLevel)
  if isMaxLikeLevel then
    self:SetText(itemUi.Text_Article_Number, string.format("+%s", 0))
    imgProgress.fillAmount = 1
  else
    local awakerFavorFixPer = DataCenter.copiesData and DataCenter.copiesData.copiesSettleData and DataCenter.copiesData.copiesSettleData.awakerFavorFixPer
    local fixPer = awakerFavorFixPer and awakerFavorFixPer[awakerTid] or 0
    local likeDelta = math.ceil(favorNum * (100 + fixPer) / 100)
    likeDelta = math.max(likeDelta, 0)
    self:SetText(itemUi.Text_Article_Number, string.format("+%s", likeDelta or 0))
    local expLimit = AwakerDataUtils.GetAwakerLikeExpRequire(awakerData.tid)
    imgProgress.fillAmount = awakerData.like / expLimit
  end
end

function PvpSettleAwakerFavorItem:_RefreshDetailBtn()
  local showDatas = self:_GetAwakerFavorSourceShowDatas()
  local needShowDetailBtn = self._isShowDetailBtn and table.next(showDatas)
  self.ui.Btn_Favor_Detail:SetActive(needShowDetailBtn)
  if needShowDetailBtn then
    self:AddButtonClickListener(self.ui.Btn_Favor_Detail, function()
      PublicUIController.Instance:OnOpenPropertiesTipsView({
        showDatas = showDatas,
        lockNode = self.ui.Node_Detail_Tips
      })
    end)
  end
end

function PvpSettleAwakerFavorItem:_GetAwakerFavorSourceShowDatas()
  local favorBaseNum = 0
  local showDatas = {}
  local prizeNum = self:_GetPVPPrizeNum()
  local activityMulti = self:_GetActivityMulti()
  favorBaseNum = math.floor(prizeNum / activityMulti)
  self:_AddShowProperties(showDatas, LT.Text("AwakerFavorImproveBase"), favorBaseNum, true)
  self:_AddShowProperties(showDatas, LT.Text("AwakerFavorImproveActivity"), activityMulti)
  for i = 1, 4 do
    self:_AddAwakerProperties(showDatas, i)
  end
  local maxLikeLevelAwakerTidList = self:_GetMaxLikeLevelAwakerTidList()
  if table.next(maxLikeLevelAwakerTidList) then
    table.insert(showDatas, {
      title = LT.Text("FavorabilityLimit_description_02"),
      isHideFrame = true,
      nameNodeLength = 542
    })
    local showAwakerNames = ""
    for idx, awakerTid in ipairs(maxLikeLevelAwakerTidList) do
      local awakerName = AwakerDataUtils.GetAwakerName(awakerTid)
      showAwakerNames = showAwakerNames .. awakerName
      if idx < #maxLikeLevelAwakerTidList then
        showAwakerNames = showAwakerNames .. "，"
      end
    end
    local showText = showAwakerNames
    local showTextPerLineList = {}
    self._contentTmpComp.text = showText
    self._contentTmpComp:ForceMeshUpdate()
    local loopCount = 5
    while self._contentTmpComp.textInfo.lineCount > 1 and loopCount > 0 do
      do
        local splitStr, remainStr = StrUtils.SplitLineText(self._contentTmpComp)
        table.insert(showTextPerLineList, splitStr)
        showText = remainStr
        self._contentTmpComp.text = showText
        self._contentTmpComp:ForceMeshUpdate()
        loopCount = loopCount - 1
      end
    end
    table.insert(showTextPerLineList, showText)
    for idx, lineText in ipairs(showTextPerLineList) do
      table.insert(showDatas, {
        title = lineText,
        isHideFrame = idx < #showTextPerLineList,
        nameNodeLength = 542
      })
    end
  end
  return showDatas
end

function PvpSettleAwakerFavorItem:_GetMaxLikeLevelAwakerTidList()
  local rst = {}
  for i = 1, 4 do
    local awakerData = CopySettleModel.Instance:Get_SettleAwakerDatasByIndex(i)
    if awakerData and AwakerDataUtils.IsMaxLikeLevel(awakerData.tid) then
      table.insert(rst, awakerData.tid)
    end
  end
  return rst
end

function PvpSettleAwakerFavorItem:_AddAwakerProperties(showDatas, index)
  local awakerData = CopySettleModel.Instance:Get_SettleAwakerDatasByIndex(index)
  if awakerData then
    local property = CopySettleModel.Instance:GetAwakerPropertyByType(awakerData.tid, bc.RoleProperty.gain_like_level_fix_per)
    if property > 0 then
      table.insert(showDatas, {
        title = LT.Textf("LikeBounusTips", AwakerDataUtils.GetAwakerName(awakerData.tid)),
        desc = math.floor(property) .. "%"
      })
    end
  end
end

function PvpSettleAwakerFavorItem:_AddShowProperties(showDatas, title, multiNum, onlyNum)
  if multiNum <= BASE_MULTI_NUM then
    return showDatas
  end
  table.insert(showDatas, {
    title = title,
    desc = onlyNum and multiNum or "*" .. multiNum
  })
  return showDatas
end

function PvpSettleAwakerFavorItem:_GetActivityMulti()
  local rst = BASE_MULTI_NUM
  local activityType = ActivityDefine.ActivityType.HomologyDoubleActivity
  local activityTid = ActivityDataUtils.GetAtitivtyTidByType(activityType)
  if not activityTid then
    return rst
  end
  local activityCfg = DT.Activity[activityTid]
  if activityCfg and ActivityManager.Instance:IsActivityOpenByType(activityType) then
    local improveVal = activityCfg.ActivityPara1 and activityCfg.ActivityPara1[1] or 0
    rst = rst + improveVal
  end
  return rst
end

function PvpSettleAwakerFavorItem:_GetPVPPrizeNum()
  local num = 0
  for _, likeItem in pairs(self._awakerFavor) do
    num = num + likeItem.num
  end
  return num
end

return PvpSettleAwakerFavorItem
