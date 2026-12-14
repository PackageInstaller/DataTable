local WorldStageShopConfirmView, Super = NewClass("WorldStageShopConfirmView", BaseView)
WorldStageShopConfirmView.uiResCls = UI_Dbgcopy_Popup_SureResource

function WorldStageShopConfirmView:ctor(relic, callback, btnConfirmFunc, btnGiveUpFunc, loadEndCallback, forbidCntTip)
  Super.ctor(self)
  self.relic = relic
  self.callback = callback
  self.btnConfigrmFunc = btnConfirmFunc
  self.btnGiveUpFunc = btnGiveUpFunc
  self.isOpenDetail = false
  self.config = nil
  if self.relic.itemType == CommonDefine.WorldStageShopItemType.Relic then
    self.config = DT.RelicConfig[self.relic.relicTid]
  end
  if self.relic.itemType == CommonDefine.WorldStageShopItemType.Enchant then
    self.config = DT.EnchantConfig[self.relic.relicTid]
  end
  if self.relic.itemType == CommonDefine.WorldStageShopItemType.Item then
    self.config = DT.Item[self.relic.relicTid]
  end
  assert(self.config ~= nil, "there is no such relic in Item")
  self.playingAnim = false
  self.isNotPlayAnim = false
  self.forbidCntTip = forbidCntTip
  self:SetOpenEndCallback(loadEndCallback)
end

function WorldStageShopConfirmView:OnEnterView()
  Super.OnEnterView(self)
  self:_Refresh()
end

function WorldStageShopConfirmView:_Refresh()
  local relicTypeMap = CommonDefine.GetRelicTypeNameMap()
  local enchantTypeMap = CommonDefine.GetEnchantTypeNameMap()
  self:SetText(self.ui.Text_Special, self.config.StoryDesc or "")
  self:SetText(self.ui.Text_Introduce, self:GetItemDesc(), nil, nil, {
    lockParentNode = self.ui.KeyWordTips_Node
  })
  StrUtils.SetPreferredHeight(self.ui.Text_Special)
  StrUtils.SetPreferredHeight(self.ui.Text_Introduce)
  local enchantmentText = ""
  if self.relic.itemType == CommonDefine.WorldStageShopItemType.Relic then
    enchantmentText = relicTypeMap[self.config.Quality] or ""
  elseif self.relic.itemType == CommonDefine.WorldStageShopItemType.Enchant then
    enchantmentText = enchantTypeMap[self.config.Quality] or ""
  end
  self:SetText(self.ui.Text_Enchantment, enchantmentText)
  self:SetText(self.ui.Text_Title, self.config.Name or "")
  self:SetImage(self.ui.Image_Icon, self.config.Icon)
  self:SetButtonState(self.ui.Btn_Sure, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Sure, LT.Text("StoreBuyConfirm"))
  self:AddButtonClickListener(self.ui.Btn_Sure, System.fn(self, self.OnConfirmClick))
  self:SetButtonState(self.ui.Btn_Cancel, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Cancel, LT.Text("StoreBuyCancel"))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self.Close))
  if self.relic.uid then
    local price = math.modf(ShopDataUtils.GetShopItem(self.relic.uid).price)
    local haveMoney = DataCenter.playerData.DMoney.gold or 0
    local icon = 100 == DataCenter.itemData.Coin and DT.GetOriginalConstant("PhiloStone")[2] or DT.Item[DataCenter.itemData.Coin].SmallIcon
    self:SetText(self.ui.Text_Price, price)
    self:SetImage(self.ui.Image_Coin_Icon, icon)
    local originColor = StrUtils.GetWordsEffectColor(DT.WordsEffectConfig.Shop1)
    local notEnoughColor = StrUtils.GetWordsEffectColor(DT.WordsEffectConfig.Shop3)
    self:SetTextColorByHtml(self.ui.Text_Price, price > haveMoney and notEnoughColor or originColor)
  end
end

function WorldStageShopConfirmView:GetItemDesc()
  local ok, out = pcall(function()
    if self.relic.itemType == CommonDefine.WorldStageShopItemType.Relic then
      return RelicDataUtils.GetRelicDesc(self.relic.relicTid, DataCenter.playerData.DRole.level) or ""
    end
    return SkillUtils.GetEnchantDesc(self.relic.relicTid) or ""
  end)
  if ok and type(out) == "string" then
    return out
  end
  return ""
end

function WorldStageShopConfirmView:OnConfirmClick()
  local function cb()
    AudioManager.Instance:PostSoundEvent("SHOP_BUY_ITEM")
  end
  
  if self.btnConfigrmFunc then
    self.btnConfigrmFunc(cb)
  end
  Super.Close(self)
end

function WorldStageShopConfirmView:Close()
  if self.btnGiveUpFunc then
    self.btnGiveUpFunc()
  end
  Super.Close(self)
end

return WorldStageShopConfirmView
