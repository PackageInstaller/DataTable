local SummonHistoryContentItem, Super = NewViewComponent("SummonHistoryContentItem")

function SummonHistoryContentItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Item_RankingResource(uiNode)
  self._itemType = data.itemType
  self._poolType = data.poolType
  self._itemTid = data.itemTid
  self._summonTime = data.summonTime
end

function SummonHistoryContentItem:OnEnterComponent()
  self:_RefreshView()
end

function SummonHistoryContentItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonHistoryContentItem:_RefreshView()
  self:SetText(self.ui.Text_Time, self._summonTime)
  local config = ItemDataUtils.GetItemConfig(self._itemTid)
  self:SetText(self.ui.Text_Name, LT.Text(config.Name))
  if config.Quality and config.Quality ~= CommonDefine.CommonQuality.Blue then
    self:SetTextColorByHtml(self.ui.Text_Name, "#" .. DT.ItemQuality[config.Quality].ItemNameColor)
  else
    self:SetTextColorByHtml(self.ui.Text_Name, CommonDefine.TaskConditionTextColor.NotAchieveColor)
  end
  self:SetText(self.ui.Text_Role, self._poolType)
  self:SetText(self.ui.Text_Type, self._itemType)
end

return SummonHistoryContentItem
