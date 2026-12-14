local ResonanceResetConfirmView, Super = NewClass("ResonanceResetConfirmView", BaseView)
ResonanceResetConfirmView.uiResCls = UI_Chapter_Popup_ChapterResource

function ResonanceResetConfirmView:ctor(resonanceGroupId)
  Super.ctor(self)
  self._resonanceGroupId = resonanceGroupId
end

function ResonanceResetConfirmView:OnEnterView()
  Super.OnEnterView(self)
  self:BindTimer(0.01, 0, nil, function()
    self:_RefreshCost()
  end)
  self:_BindConfirmTips()
end

function ResonanceResetConfirmView:_RefreshCost()
  local itemId, itemNum = ResonanceDataUtils.GetResonanceResetCost(self._resonanceGroupId)
  self:SetText(self.ui.Text_Description, string.format(LT.Text("ResonanceResetCostConfirm"), DT.ColorConfig.TalentNumGreen.Light, itemNum, ItemDataUtils.GetName(itemId)))
  self:SetImage(self.ui.Image_Coin_Icon, ItemDataUtils.GetIcon(itemId))
  local ownedNum = ItemDataUtils.GetItemNum(itemId)
  local numStr
  if itemNum > ownedNum then
    numStr = string.format("<color=%s>%d</color>/%d", DT.ColorConfig.Red.Light, ownedNum, itemNum)
  else
    numStr = ownedNum .. "/" .. itemNum
  end
  self:SetText(self.ui.Text_Coin_Count, numStr)
end

function ResonanceResetConfirmView:_BindConfirmTips()
  local confirmBtnTipsData = {
    clickFunc = System.fn(self, self._OnClickConfirm),
    text = "Shop_Confirm_Buy_Btn_Sure",
    stateFunc = function()
      return CommonDefine.BtnType.High
    end
  }
  local cancelBtnTipsData = {
    clickFunc = System.fn(self, self._OnClickCancel),
    text = "Shop_Confirm_Buy_Btn_Back",
    stateFunc = function()
      return CommonDefine.BtnType.High
    end
  }
  local commonPopupConfirmTipsData = {
    sizeType = CommonDefine.ConfirmTipsType.S,
    confirmBtnTipsData = confirmBtnTipsData,
    cancelBtnTipsData = cancelBtnTipsData,
    textTitleCN = "ResonanceReset"
  }
  self:AddViewComponent(self.ui.UI_Common_Popup_Tips_Confirm_S, UICompCommonPopupConfirmTips, commonPopupConfirmTipsData)
end

function ResonanceResetConfirmView:_OnClickConfirm()
  local itemId, itemNum = ResonanceDataUtils.GetResonanceResetCost(self._resonanceGroupId)
  local ownedItemNum = ItemDataUtils.GetItemNum(itemId)
  if itemNum > ownedItemNum then
    Alert.Show(10561)
    return
  end
  ResonanceController.Instance:ReqResetResonance(self._resonanceGroupId, function()
    self:Close()
    Alert.Show(10563)
  end)
end

function ResonanceResetConfirmView:_OnClickCancel()
  self:Close()
end

return ResonanceResetConfirmView
