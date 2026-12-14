local PvpLobbyRankCfgItem, Super = NewViewComponent("PvpLobbyRankCfgItem")

function PvpLobbyRankCfgItem:ctor(gameObject, view, rankRow, selfRewardRankIndex, rangeFrom, rangeTo)
  Super.ctor(self, gameObject, view)
  self.ui = UI_Pvp_Item_RankingResource(gameObject)
  self._rankRow = rankRow
  self._selfRewardRankIndex = selfRewardRankIndex or 0
  self._rangeFrom = rangeFrom or 0
  self._rangeTo = rangeTo or 0
end

function PvpLobbyRankCfgItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:SetText(self.ui.Text_Positioning, LT.Text(self._rankRow.Name))
  self:SetImage(self.ui.Image_Positioning, self._rankRow.RankIcon)
  ColorUtils.SetRankTitleColor(self, self._rankRow.RankIcon, self.ui.Text_Positioning)
  local from = self._rangeFrom
  local to = self._rangeTo
  if from < to then
    self:SetText(self.ui.Text_Ranking_01, LT.Textf("TheNth", from))
    self:SetText(self.ui.Text_Ranking_02, LT.Textf("TheNth", to))
    self:SetText(self.ui.Text_C_Over, "~")
  else
    self:SetText(self.ui.Text_Ranking_01, "")
    self:SetText(self.ui.Text_Ranking_02, "")
    self:SetText(self.ui.Text_C_Over, LT.Textf("TheNth", from))
  end
  local isInTier = from <= self._selfRewardRankIndex and to >= self._selfRewardRankIndex
  self.ui.Image_Current:SetActive(isInTier)
  self:_CreateRewardTable()
end

function PvpLobbyRankCfgItem:_CreateRewardTable()
  local baseGameObj = self.ui.UI_Common_Item_WuPin_Type2
  local sizeDelta = baseGameObj.transform.sizeDelta
  local scaleX = baseGameObj.transform.localScale.x
  local itemW, itemH = sizeDelta.x * scaleX, sizeDelta.y * scaleX
  local rewardList = {}
  local rewardMap = self._rankRow.NewRankReward or {}
  for tid, count in pairs(rewardMap) do
    table.insert(rewardList, {itemTid = tid, itemCount = count})
  end
  self._tableView = self:CreateTableview(self.ui.ScrollView, function()
    return #rewardList
  end, function(view, idx)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(baseGameObj)
    local itemData = rewardList[idx]
    self:AddViewComponentOnce(cell.gameObject, CompPublicIconItemType2, itemData)
    return cell
  end, function()
    return itemW, itemH
  end)
  self._tableView:ReloadData()
end

return PvpLobbyRankCfgItem
