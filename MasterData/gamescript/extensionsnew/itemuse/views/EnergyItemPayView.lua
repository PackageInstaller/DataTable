local EnergyItemPayView, Super = NewClass("EnergyItemPayView", ItemUseView)

function EnergyItemPayView:_RefreshItemInfo()
  Super._RefreshItemInfo(self)
  self:SetText(self.ui.Text_Title, LT.Text("ReplenishEnergy_PayViewTitle"))
  self:SetActive(self.ui.Btn_Help, false)
end

function EnergyItemPayView:_RefreshQuantityArea()
  Super._RefreshQuantityArea(self)
  if self.ui.Text_PayCount then
    self:SetActive(self.ui.Text_PayCount, true)
    self:SetText(self.ui.Text_PayCount, ReplenishEnergyModel.Instance:ShowPayCostDesc(self._addNum))
  end
end

function EnergyItemPayView:OnBuildView()
  Super.OnBuildView(self)
  local compUI = UI_Common_Item_WuPin_Type2Resource(self.ui.UI_Common_Item_WuPin_Type2)
  if compUI and compUI.Btn_Click then
    self:SetActive(compUI.Btn_Click, false)
  end
end

function EnergyItemPayView:_CalcEnergyMaxUseCount()
  local _, maxPayCount = PlayerDataUtils.GetCurrentBuyEnergyCost()
  local haveEnergy = ItemDataUtils.GetItemNum(CommonDefine.CurrencyType.Energy)
  local maxEnergy = DT.GetConstant("Energy_Max")
  local perRecoverEnergy = DT.GetConstant("ReplenishEnergyItemRestoreNum")
  return math.min(math.floor((maxEnergy - haveEnergy) / perRecoverEnergy), maxPayCount)
end

function EnergyItemPayView:_OnConfirmClick()
  ReplenishEnergyController.Instance:ReqBuyEnergy(nil, self._addNum)
  if self._afterUseCallback then
    self._afterUseCallback()
  end
  self:Close()
end

return EnergyItemPayView
