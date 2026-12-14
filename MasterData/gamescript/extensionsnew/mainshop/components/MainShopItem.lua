local MainShopItem, Super = NewViewComponent("MainShopItem")

function MainShopItem:ctor(uiNode, view, data, buyFunc)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Shop_Item_CommodityResource(uiNode)
  self.data = data
  self.buyFunc = buyFunc
  self.shopConfig = ShopExtModel.Instance:GetShopConfig(self.data.tid)
end

function MainShopItem:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateShopGoodsList, System.fn(self, self._Refresh))
end

function MainShopItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Pay, System.fn(self, self._OnBtnBuyClick))
end

function MainShopItem:OnEnterComponent()
  self:_Refresh()
end

function MainShopItem:OnExitComponent()
  self:_ClearTimer()
  Super.OnExitComponent(self)
end

function MainShopItem:_Refresh()
  self.shopConfig = ShopExtModel.Instance:GetShopConfig(self.data.tid)
  self:_RefreshBaseInfo()
  self:_RefreshPrice()
  self:_RefreshOriginalPrice()
  self:_RefreshSoldOut()
  self:_RefreshLimitBuy()
  self:_RefreshTagRes()
  self:_RefreshRedPoint()
  self:_RefreshTime()
  self:_RefreshPotencyMax()
  self:_RefreshLockState()
  self:_RefreshPlayerAvatarHead()
  self:_RefreshTimeColor()
end

function MainShopItem:_RefreshBaseInfo()
  local itemTid = self.data.itemList[1]
  local itemCfg = itemTid and DT.Item[itemTid]
  self:SetText(self.ui.Text_Name, ItemDataUtils.GetItemName(itemTid))
  StrUtils.SetPreferedWidthFontSize(self.ui.Text_Name, 32, 260)
  self:SetText(self.ui.Text_Quantity, LT.Textf(ItemNumUtils.GetStr(self.data.num)))
  self:SetActive(self.ui.Text_Quantity, 1 ~= self.data.num)
  local quality = itemCfg and itemCfg.Quality
  local qualityCfg = quality and DT.ItemQuality[quality]
  self:SetImage(self.ui.Image_Bg1, qualityCfg and qualityCfg.MainShopGoodsBgColor or "")
  self:SetImage(self.ui.Image_Quality, qualityCfg and qualityCfg.ShopItemQualityRes or "")
  local currencyTid = self.shopConfig and self.shopConfig.Price[1]
  self:SetImage(self.ui.Image_Icon, currencyTid and ItemDataUtils.GetIcon(currencyTid) or "", false)
  if not self:_IsPlayerAvatarItem() then
    self:SetImage(self.ui.Image_Item, itemCfg and itemCfg.Icon or "")
  end
  local showPlayerAvatar = itemCfg and itemCfg.SubType == CommonDefine.ItemSubType.PlayerAvatar
  self:SetActive(self.ui.Image_PlayerAvatar, showPlayerAvatar)
  CS.Framework.UIUtilTool.RefreshLayout(self.ui.Group_Text)
end

function MainShopItem:_RefreshPrice()
  local itemData = self.data
  self:SetText(self.ui.Text_Price, UICurrencyUtils.FormatTradeNum(itemData.price))
  local totalCurrency = ItemDataUtils.GetItemNum(MainShopDataUtils.GetShopCurrency(itemData.tid)) or 0
  local priceColor = totalCurrency < itemData.price and DT.ColorConfig.Red.Light or DT.ColorConfig.UXDefault.Light
  self:SetTextColorByHtml(self.ui.Text_Price, priceColor)
  CS.Framework.UIUtilTool.RefreshLayout(self.ui.Text_Price)
end

function MainShopItem:_RefreshOriginalPrice()
  local showOri = self.shopConfig and self.shopConfig.OriginalPrice ~= nil
  self:SetActive(self.ui.Text_OriginalPrice, showOri)
  if showOri then
    self:SetText(self.ui.Text_OriginalPrice, UICurrencyUtils.FormatTradeNum(self.shopConfig.OriginalPrice))
    CS.Framework.UIUtilTool.RefreshLayout(self.ui.Text_OriginalPrice)
  end
end

function MainShopItem:_RefreshTime()
  local itemData = self.data
  local isLimitByMaxPotency = ShopCfgUtils.IsLimitByMaxPotency({shopItemData = itemData})
  local showTime = not isLimitByMaxPotency and itemData.refreshTime and itemData.refreshTime > 0
  self:SetActive(self.ui.Group_Time, showTime)
  self:_ClearTimer()
  if showTime then
    self:_OnTimeFixedUpdate()
    self.cntDownTimer = self:BindTimer(1, -1, System.fn(self, self._OnTimeFixedUpdate))
  end
end

function MainShopItem:_OnTimeFixedUpdate()
  local refreshTime = self.data and self.data.refreshTime
  if refreshTime and refreshTime > TimeUtils.GetServerTime() then
    self:SetActive(self.ui.Text_Time, true)
    self:SetText(self.ui.Text_Time, MainShopDataUtils.GetNextFreshTime(refreshTime))
  else
    self:SetText(self.ui.Text_Time, "")
    self:SetActive(self.ui.Text_Time, false)
    self:_ClearTimer()
  end
end

function MainShopItem:_ClearTimer()
  if self.cntDownTimer then
    self:StopTimer(self.cntDownTimer)
    self.cntDownTimer = nil
  end
end

function MainShopItem:_RefreshTagRes()
  local goodsConfig = self.shopConfig
  local showTag = goodsConfig and goodsConfig.TagRes ~= nil
  self:SetActive(self.ui.Group_Overbalance, showTag)
  if showTag then
    self:SetImage(self.ui.Image_OverBalance, goodsConfig.TagRes)
    self:SetText(self.ui.Text_OverBalance, goodsConfig.TagText)
  end
end

function MainShopItem:_RefreshRedPoint()
  local itemData = self.data
  local showRed = 0 == itemData.price and itemData.isSell == false and false == itemData.lock
  if not self.redCom then
    self.redCom = self:AddViewComponentOnce(self.ui.Com_RedDot, UICompRedDot)
  end
  if self.redCom then
    self.redCom:SetRedDotShow(CommonDefine.RedDotType.Dot, showRed)
  end
end

function MainShopItem:_RefreshSoldOut()
  local isDone = false
  if not MainShopDataUtils.IsMaxPotencyByShopId(self.data.tid) then
    if MainShopDataUtils.IsShopSellOut(self.data) then
      isDone = true
    elseif self:_IsPlayerAvatarOwned() then
      isDone = true
    end
  end
  self:SetActive(self.ui.Group_Done, isDone)
  self:SetButtonInteractable(self.ui.Btn_Pay, not isDone)
  local tipsText = ""
  if MainShopDataUtils.IsShopSellOut(self.data) then
    tipsText = LT.Text("Event_Shop_String_5")
  elseif self:_IsPlayerAvatarOwned() then
    tipsText = LT.Text("Owned")
  end
  self:SetText(self.ui.Text_Tips_Empty, tipsText)
end

function MainShopItem:_RefreshLimitBuy()
  local buyLimitNum = MainShopDataUtils.GetLimitNum(self.data)
  self:SetActive(self.ui.Group_Title, nil ~= buyLimitNum)
  if buyLimitNum then
    local left = MainShopDataUtils.GetGoodRemaining(self.data)
    self:SetText(self.ui.Text_Residue, LT.Textf("Shop_Buy_Str_BuyLimit", math.max(left, 0), 0))
  end
end

function MainShopItem:_RefreshPotencyMax()
  local itemTid = self.data.itemList[1]
  local isAwakerChip = itemTid and ItemDataUtils.IsAwakerChip(itemTid)
  local textKey = isAwakerChip and "MaxPotencyAwakerShopTips" or "MaxLevelWeaponShopTips"
  self:SetText(self.ui.Text_C_Max, LT.Text(textKey))
  local showMax = MainShopDataUtils.IsMaxPotencyByShopId(self.data.tid) and not self.data.lock
  self:SetActive(self.ui.Group_Max, showMax)
end

function MainShopItem:_RefreshLockState()
  local isLock = MainShopDataUtils.GetShopItemLockedReason(self.data.tid)
  self:SetActive(self.ui.Group_Technology, isLock)
  if isLock then
    self:SetText(self.ui.Text_Technology_Desc, MainShopDataUtils.GetLockShopStr(self.data.tid))
  end
end

function MainShopItem:_RefreshPlayerAvatarHead()
  local isPlayerAvatar = self:_IsPlayerAvatarItem()
  self:SetActive(self.ui.Group_Head, isPlayerAvatar)
  self:SetActive(self.ui.Image_Item, not isPlayerAvatar)
  if isPlayerAvatar then
    self:SetActive(self.ui.Group_Awaker, false)
    local itemTid = self:_GetMainItemTid()
    local itemCfg = itemTid and DT.Item[itemTid]
    self:SetImage(self.ui.Image_Head, itemCfg and itemCfg.Icon or "")
  end
end

function MainShopItem:_RefreshTimeColor()
  local colorType = self:_IsLock() and CommonDefine.ColorType.Dark or CommonDefine.ColorType.Light
  self:SetTextColorType(self.ui.Text_Time, colorType)
  local textComp = self:GetTextComp(self.ui.Text_Time)
  local color = textComp and textComp.color
  if color then
    self:SetImageColorRGBA(self.ui.Image_Time, color.r, color.g, color.b, color.a)
  end
end

function MainShopItem:_GetMainItemTid()
  local itemList = self.data and self.data.itemList
  return itemList and itemList[1] or nil
end

function MainShopItem:_IsPlayerAvatarItem()
  local tid = self:_GetMainItemTid()
  if not tid then
    return false
  end
  local itemCfg = DT.Item[tid]
  return nil ~= itemCfg and itemCfg.SubType == CommonDefine.ItemSubType.PlayerAvatar
end

function MainShopItem:_IsPlayerAvatarOwned()
  return MainShopDataUtils.IsPlayerAvatarOwned(self.data)
end

function MainShopItem:_IsLock()
  return MainShopDataUtils.GetShopItemLockedReason(self.data.tid)
end

function MainShopItem:_OnBtnBuyClick()
  if self.buyFunc then
    self.buyFunc(self.data)
  end
end

return MainShopItem
