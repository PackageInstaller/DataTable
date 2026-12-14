local PvPSettleRewardDataType = CommonDefine.PvPSettleRewardDataType
local PvpSettleResultBaseView, Super = System.NewClass("PvpSettleResultBaseView", BaseView)

function PvpSettleResultBaseView:ctor()
  Super.ctor(self)
  self._normalReward = PvPSettleDataUtils.GetSettleRewardByType(PvPSettleRewardDataType.PVP)
  self._battleStyleReward = PvPSettleDataUtils.GetSettleRewardByType(PvPSettleRewardDataType.PVPStyle)
end

function PvpSettleResultBaseView:OnBuildView()
  Super.OnBuildView(self)
  self:_RefreshRewards()
end

function PvpSettleResultBaseView:_RefreshRewards()
  self:SetText(self.ui.Text_Quantity_1, self._normalReward and self._normalReward.num or "")
  self:SetText(self.ui.Text_Quantity_2, self._battleStyleReward and self._battleStyleReward.num or "")
  self:SetText(self.ui.Text_Currency, self:_GetTotalRewardDesc())
  self:SetImage(self.ui.Image_Currency, self:_GetCurrencyImage())
  self.ui.Image_Currency:SetActive(self._normalReward ~= nil)
  self.ui.Image_Reward_1:SetActive(self._normalReward ~= nil)
  self.ui.Image_Reward_2:SetActive(self._normalReward ~= nil)
end

function PvpSettleResultBaseView:_GetCurrencyImage()
  if not self._normalReward then
    return ""
  end
  return ItemDataUtils.GetItemIcon(self._normalReward.tid)
end

function PvpSettleResultBaseView:_GetTotalRewardDesc()
  if not self._normalReward then
    return ""
  end
  local battleStyleNum = self._battleStyleReward and self._battleStyleReward.num or 0
  return LT.Text(string.format("+%s%s", self._normalReward.num + battleStyleNum, ItemDataUtils.GetItemName(self._normalReward.tid)))
end

return PvpSettleResultBaseView
