local typeof = _ENV.typeof
local Slider = CS.UnityEngine.UI.Slider
local MainShopTypeTag = CommonDefine.MainShopTypeTag
local AddClipToPlay = AnimatorUtils.AddClipToPlay
local UIAnimationController = CS.Z1Client.UIAnimationController
local MINBUYCOUNT = 1
local MAXBUYCOUNT = 9999999
local ShopBulkBuyConfirmThresholdKey = "ShopBulkBuyConfirmThreshold"

local function _GetWeaponCapacityRemain(itemTid)
  return DT.GetConstant("UnLockExtraSSRWeaponLv") + 1 - ItemDataUtils.GetWeaponAllRefineLevelByTid(itemTid)
end

local MainShopSingleBuyConfirmView, Super = NewClass("MainShopSingleBuyConfirmView", BaseView)
MainShopSingleBuyConfirmView.uiResCls = UI_Shop_Popup_TipsResource

function MainShopSingleBuyConfirmView:ctor(viewData)
  Super.ctor(self)
  self._viewData = viewData
  self._addNum = MINBUYCOUNT
  self._remainCount = 0
  self._cost = nil
  self._maxBuyCount = MAXBUYCOUNT
  self._shopUnlockType2FuncMap = nil
end

function MainShopSingleBuyConfirmView:OnBuildView()
  Super.OnBuildView(self)
end

function MainShopSingleBuyConfirmView:OnEnterView()
  Super.OnEnterView(self)
  self:_SetViewData(self._viewData)
  self:_RefreshText()
  self:_RefreshImage()
  self:_RefreshVisible()
  self:_RefreshSlider()
  local lock = MainShopDataUtils.GetShopItemLockedReason(self._viewData.shopItemData.tid)
  self:_OnSellOutLockChange(lock)
  self:SetText(self.ui.Text_NotUnlocked, LT.Text("MainShopSingleBuyConfirmPanel_Lock"))
  self:_RefreshCurrency()
  self:_RefreshItem()
  self:CreateComfirmAndCancelButton()
  self._uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  local clipsToPlay = ""
  self._uiAnimController:PlayMultiState(AddClipToPlay(clipsToPlay, "UI_Shop_Popup_Tips_Open"), nil)
end

function MainShopSingleBuyConfirmView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Help, System.fn(self, self._ShowItemTips))
  self:AddButtonClickListener(self.ui.Btn_Add, System.fn(self, self._OnAddClick))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Max, System.fn(self, self._OnMaxClick))
  self:AddButtonClickListener(self.ui.Btn_Subtract, System.fn(self, self._OnReduceClick))
  self:AddSliderListener(self.ui.Slider_Buy, System.fn(self, self._OnSliderValueChange))
end

function MainShopSingleBuyConfirmView:OnExitView()
  Super.OnExitView(self)
  self._uiAnimController:PlayMultiState(AddClipToPlay("", "UI_Shop_Popup_Tips_Close"), nil)
end

function MainShopSingleBuyConfirmView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterLocalNotify(NotifyId.OnMainShopSingleBuyDataChanged, self._OnBuyDataChanged, self)
  self:RegisterNotify(NotifyId.OnBagItemDataChanged, self._OnBagItemDataChanged, self)
end

function MainShopSingleBuyConfirmView:_OnBagItemDataChanged(_, tid)
  if not self._viewData then
    return
  end
  if tid ~= self._viewData.itemId then
    return
  end
  self:_RefreshMaxBuyCount()
  self:_RefreshText()
  self:_RefreshVisible()
  self:_RefreshSlider()
  self:_RefreshCurrency()
end

function MainShopSingleBuyConfirmView:_OnBuyDataChanged()
  self:_RefreshText()
  self:_RefreshVisible()
end

function MainShopSingleBuyConfirmView:_OnSellOutLockChange(lock)
  self.ui.Image_Lock:SetActive(lock)
  local str = self:_GetSellOutContent()
  self:SetText(self.ui.Text_SellOut, str)
end

function MainShopSingleBuyConfirmView:_RefreshText()
  local cfg = ItemDataUtils.GetItemConfig(tonumber(self._viewData.shopItemData.itemTid))
  local itemName = cfg and cfg.Name or ""
  self:SetText(self.ui.Text_Item_Name, itemName)
  if self:_BuyLimitCnt() ~= nil then
    self:SetText(self.ui.Text_Group_No_Money_Residue, LT.Textf("Shop_Buy_Str_BuyLimit", self._remainCount))
    self:SetText(self.ui.Text_Group_Buy_Residue, LT.Textf("Shop_Buy_Str_BuyLimit", self._remainCount))
  end
  local showOwnTxtTypeGroup = DT.GetOriginalConstant("ItemTipsNum")
  if cfg and not MainShopDataUtils.IsAwaker(self._viewData.shopItemData.itemTid) and table.contains(showOwnTxtTypeGroup, cfg.Type) then
    self:SetText(self.ui.Text_Have, LT.Textf("Shop_Now_Num_Goods_Str", UICurrencyUtils.FormatTradeNum(ItemDataUtils.GetItemNum(self._viewData.shopItemData.itemTid))))
  end
  local describe = cfg and cfg.Desc or ""
  self:SetText(self.ui.Text_Describe, describe)
  self:SetText(self.ui.Text_Group_No_Money_Title, LT.Text("ShopExchangeQuantity"))
  self:SetText(self.ui.Text_Group_Buy_Title, LT.Text("ShopExchangeQuantity"))
  self:SetText(self.ui.Text_Min, LT.Text(MINBUYCOUNT))
  self:SetText(self.ui.Text_Max, LT.Text(self._maxBuyCount))
  local itemNum = self:_GetTextItemNum()
  self:SetText(self.ui.Text_Item_Num, LT.Text(itemNum))
  self:SetText(self.ui.Text_Quantity, LT.Text(self._addNum))
  self:SetText(self.ui.Text_Price, UICurrencyUtils.FormatTradeNum(self._cost))
  local ret = CommonDefine.ColorType.Light
  if self._cost > ItemDataUtils.GetItemNum(self._viewData.itemId) then
    ret = CommonDefine.ColorType.Dark
  end
  self:SetTextColorType(self.ui.Text_Price, ret)
  StrUtils.SetPreferredHeight(self.ui.Text_Describe)
end

function MainShopSingleBuyConfirmView:_RefreshImage()
  local itemCfg = ItemDataUtils.GetItemConfig(tonumber(self._viewData.itemId))
  local itemIcon = itemCfg and itemCfg.Icon or ""
  self:SetImage(self.ui.Image_Icon, itemIcon)
end

function MainShopSingleBuyConfirmView:_RefreshVisible()
  local isNoMoney = self:_GetGroupNoMoneyVisiable()
  self.ui.Group_No_Money:SetActive(isNoMoney)
  local isGroupBuyVisible = self:_GetGroupBuyVisible()
  self.ui.Group_Buy:SetActive(isGroupBuyVisible)
  self.ui.UI_Common_Btn_Max:SetActive(true)
  local isShow = 1 ~= self._maxBuyCount
  self.ui.Btn_Add:SetActive(isShow)
  self.ui.Btn_Subtract:SetActive(isShow)
  self.ui.Group_Slider:SetActive(isShow)
  self.ui.Image_One_Good:SetActive(not isShow)
  local isSellOut = self:_GetSellOutGroupVisiable()
  self.ui.Group_SellOut:SetActive(isSellOut)
  
  local function IsLock()
    if self:_GetSellOutGroupVisiable() then
      return false
    end
    return MainShopDataUtils.GetShopItemLockedReason(self._viewData.shopItemData.tid)
  end
  
  local isLock = IsLock()
  self.ui.Group_NotUnlocked:SetActive(isLock)
  local addNum = self._addNum
  local addValueEqualMaxCnt = addNum == self._maxBuyCount
  local subValueEqualMinCnt = addNum == MINBUYCOUNT
  self.ui.Add_Group_Normal:SetActive(not addValueEqualMaxCnt)
  self.ui.Add_Group_Unclickable:SetActive(addValueEqualMaxCnt)
  self.ui.Sub_Group_Normal:SetActive(not subValueEqualMinCnt)
  self.ui.Sub_Group_Unclickable:SetActive(subValueEqualMinCnt)
  if self:_BuyLimitCnt() == nil then
    self.ui.Text_Group_No_Money_Residue:SetActive(false)
    self.ui.Text_Group_Buy_Residue:SetActive(false)
  end
  local showOwnTxtTypeGroup = DT.GetOriginalConstant("ItemTipsNum")
  local cfg = ItemDataUtils.GetItemConfig(tonumber(self._viewData.shopItemData.itemTid))
  if cfg and not MainShopDataUtils.IsAwaker(self._viewData.shopItemData.itemTid) and table.contains(showOwnTxtTypeGroup, cfg.Type) then
    self.ui.Text_Have:SetActive(true)
    self.ui.Image_Have:SetActive(true)
    self:SetText(self.ui.Text_Have, LT.Textf("Shop_Now_Num_Goods_Str", UICurrencyUtils.FormatTradeNum(ItemDataUtils.GetItemNum(self._viewData.shopItemData.itemTid))))
  else
    self.ui.Text_Have:SetActive(false)
    self.ui.Image_Have:SetActive(false)
  end
end

function MainShopSingleBuyConfirmView:_RefreshSlider()
  local slider = self.ui.Slider_Buy:GetComponent(typeof(Slider))
  if not slider then
    return
  end
  self:RemoveSliderListener(self.ui.Slider_Buy)
  slider.maxValue = self._maxBuyCount
  if 1 == self._maxBuyCount then
    slider.minValue = MINBUYCOUNT - 1
  else
    slider.minValue = MINBUYCOUNT
  end
  slider.interactable = 1 ~= self._maxBuyCount
  self:SetSliderValue(self.ui.Slider_Buy, math.floor(self._addNum))
  self:AddSliderListener(self.ui.Slider_Buy, System.fn(self, self._OnSliderValueChange))
end

function MainShopSingleBuyConfirmView:_RefreshCurrency()
  self:AddViewComponent(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, self._viewData.currencyList, true, true, nil, "trade")
end

function MainShopSingleBuyConfirmView:_RefreshItem()
  local itemTid = tonumber(self._viewData.shopItemData.itemTid)
  local itemData = {
    itemTid = itemTid,
    clickFunc = function()
      ItemDataUtils.ShowItemDetailTips(self.binder, self.ui.uiNode, nil, itemTid, true, {posX = -1010})
    end
  }
  self:AddViewComponentOnce(self.ui.UI_Common_Item_WuPin_Type2, CompPublicIconItemType2, itemData)
end

function MainShopSingleBuyConfirmView:CreateComfirmAndCancelButton()
  local confirmBtnTipsData = {
    clickFunc = System.fn(self, self.OnConfirmClick),
    text = LT.Text("Shop_Buy_Btn"),
    stateFunc = function()
      local canBuy = self:_MatchCondition2Buy()
      return not (not canBuy or ShopCfgUtils.IsLimitByMaxPotency(self._viewData)) and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable
    end
  }
  local cancelBtnTipsData = {
    clickFunc = function()
      self:OnBtnCancelClick()
    end,
    text = LT.Text("Event_Shop_BuyBtn_N"),
    stateFunc = function()
      return CommonDefine.BtnType.High
    end
  }
  local commonPopupConfirmTipsData = {
    sizeType = CommonDefine.ConfirmTipsType.M,
    confirmBtnTipsData = confirmBtnTipsData,
    cancelBtnTipsData = cancelBtnTipsData,
    textTitleCN = LT.Text("ShopConfirmExchange")
  }
  self:AddViewComponent(self.ui.UI_Common_Popup_Tips_Confirm_M, UICompCommonPopupConfirmTips, commonPopupConfirmTipsData)
end

function MainShopSingleBuyConfirmView:OnBtnCancelClick()
  self:Close()
end

function MainShopSingleBuyConfirmView:OnConfirmClick(isJumpCheckWeaponLv)
  local addNum = self._addNum
  if self._viewData.customConfirmClick then
    self._viewData.customConfirmClick(addNum)
    self:Close()
    return
  end
  local buyTid = self._viewData.shopItemData.itemTid
  if ItemDataUtils.GetItemType(buyTid) == cd.ItemType.Weapon and not isJumpCheckWeaponLv then
    local buyCount = addNum
    local ownedWeaponItem = ItemDataUtils.GetItemByTid(buyTid)
    local curLevel = ownedWeaponItem and ownedWeaponItem.level + 1 or 0
    local maxLevel = cd.MaxWeaponLevel + 1
    if curLevel < maxLevel and maxLevel < curLevel + buyCount then
      local maxNum = maxLevel - curLevel
      Alert.ShowWithParams(20241, {
        maxNum,
        ItemDataUtils.GetName(buyTid)
      }, nil, function()
        local jumpCheck = true
        self:OnConfirmClick(jumpCheck)
      end)
      return
    end
  end
  local costItemId = self._viewData.itemId
  local threshold = self:_GetBulkBuyThreshold(costItemId)
  if threshold > 0 and threshold <= self._cost then
    local buyCount = addNum
    local costItemName = ItemDataUtils.GetItemName(costItemId)
    local gainItemName = ItemDataUtils.GetItemName(self._viewData.shopItemData.itemTid)
    Alert.ShowWithParams("ShopBulkBuyConfirm", {
      UICurrencyUtils.FormatTradeNum(self._cost),
      costItemName,
      buyCount,
      gainItemName
    }, nil, function()
      self:_DoConfirmBuy(isJumpCheckWeaponLv)
    end)
    return
  end
  self:_DoConfirmBuy(isJumpCheckWeaponLv)
end

function MainShopSingleBuyConfirmView:_OnSliderValueChange(value)
  self:_SetAddNum(math.floor(value))
  self:LocalNotify(NotifyId.OnMainShopSingleBuyDataChanged)
end

function MainShopSingleBuyConfirmView:_OnMaxClick()
  self:SetSliderValue(self.ui.Slider_Buy, math.floor(self._maxBuyCount))
  self:_SetAddNum(self._maxBuyCount)
  self:LocalNotify(NotifyId.OnMainShopSingleBuyDataChanged)
end

function MainShopSingleBuyConfirmView:_OnAddClick()
  local nextNum = math.min(self._maxBuyCount, self._addNum + 1)
  self:SetSliderValue(self.ui.Slider_Buy, math.floor(nextNum))
  self:_SetAddNum(nextNum)
  self:LocalNotify(NotifyId.OnMainShopSingleBuyDataChanged)
end

function MainShopSingleBuyConfirmView:_OnReduceClick()
  local nextNum = math.max(MINBUYCOUNT, self._addNum - 1)
  self:SetSliderValue(self.ui.Slider_Buy, math.floor(nextNum))
  self:_SetAddNum(nextNum)
  self:LocalNotify(NotifyId.OnMainShopSingleBuyDataChanged)
end

function MainShopSingleBuyConfirmView:_ShowItemTips()
  ItemDataUtils.ShowItemDetailTips(self.binder, self.ui.Btn_Help, nil, self._viewData.shopItemData.itemTid)
end

function MainShopSingleBuyConfirmView:_DoConfirmBuy(isJumpCheckWeaponLv)
  local costItemId = self._viewData.itemId
  local shopType = self._viewData.shopType
  local uid = self._viewData.shopItemData.uid
  local unlockType = MainShopDataUtils.GetShopItemLockedReason(self._viewData.shopItemData.tid)
  local isSellOut = self:_IsSellOut()
  local isMoneyEnough = self._cost <= ItemDataUtils.GetItemNum(costItemId)
  local shopUnlockType2FuncMap = self._shopUnlockType2FuncMap
  if shopUnlockType2FuncMap[unlockType] and shopUnlockType2FuncMap[unlockType].GetLockAlertStrFunc then
    local showVal = shopUnlockType2FuncMap[unlockType].GetLockAlertStrFunc()
    Alert.ShowStr(showVal)
    self:Close()
    return
  end
  if ShopCfgUtils.IsLimitByMaxPotency(self._viewData) then
    local itemTid = self._viewData.shopItemData.itemList[1]
    local isAwakerChip = ItemDataUtils.IsAwakerChip(itemTid)
    local textKey = isAwakerChip and "MaxPotencyAwakerShopTips" or "MaxLevelWeaponShopTips"
    Alert.ShowStr(LT.Text(textKey))
    self:Close()
    return
  end
  if isSellOut then
    Alert.Show(10710)
    self:Close()
    return
  end
  if MainShopDataUtils.IsPlayerAvatarOwned(self._viewData.shopItemData) then
    Alert.ShowStr(LT.Text("Owned"))
    self:Close()
    return
  end
  if not isMoneyEnough then
    if shopType == MainShopDataUtils.GetShopTypeIDByTag(MainShopTypeTag.DiamondShop) then
      DiamondShopDataUtils.RechargeTips(self._viewData.shopItemData.price - ItemDataUtils.GetItemNum(self._viewData.itemId))
    else
      Alert.ShowStr(LT.Textf(DT.TipsType[10709].Desc, ItemDataUtils.GetItemName(costItemId)))
    end
    self:Close()
    return
  end
  
  local function CheckEnergyOver()
    local buyItemid = self._viewData.shopItemData.itemTid
    local energyItemId = DT.GetConstant("EnergyItemTid")
    if buyItemid == energyItemId then
      local energyItemNum = PlayerDataUtils.GetEnergyRestoreNum(DataCenter.playerData.DRole.level)
      if energyItemNum > 0 then
        return GetEnergyCheckUtils.EnergyIsOverMax(energyItemNum)
      else
        return false
      end
    else
      return false
    end
  end
  
  local function ConfirmBuy()
    local addNum = self._addNum
    MainShopDataUtils.ReqOnShopBuyGoods(uid, shopType, addNum, function(data)
      MainShopDataUtils.OnUpdateShopGoods(data)
    end)
    self:Close()
  end
  
  if CheckEnergyOver() then
    GetEnergyCheckUtils.TipsShow(ConfirmBuy)
  else
    ConfirmBuy()
  end
end

function MainShopSingleBuyConfirmView:_SetAddNum(num)
  self._addNum = num
  self._cost = self._viewData.shopItemData.price * num
end

function MainShopSingleBuyConfirmView:_SetViewData(viewData)
  self._addNum = MINBUYCOUNT
  self._remainCount = 0
  self._viewData = viewData
  self._cost = viewData.shopItemData.price
  self._maxBuyCount = self:_CalcMaxBuyCount()
  self:_CalcRemainCount()
  self._shopUnlockType2FuncMap = {
    [CommonDefine.ShopUnlockType.PlayerLevelCondition] = {
      GetLockAlertStrFunc = System.fn(self, self._GetCommonShowStr)
    },
    [CommonDefine.ShopUnlockType.StageFirstClear] = {
      GetLockAlertStrFunc = System.fn(self, self._GetCommonShowStr)
    },
    [CommonDefine.ShopUnlockType.HaveSpecificItem] = {
      GetLockAlertStrFunc = System.fn(self, self._GetSpecificItemNotEnoughShowStr)
    }
  }
end

function MainShopSingleBuyConfirmView:_CalcRemainCount()
  local BuyLimit = self:_BuyLimitCnt() or MAXBUYCOUNT
  local left = math.min(self._viewData.maxNum, BuyLimit) - self._viewData.shopItemData.buyCount
  local shopCfgId = self._viewData.shopItemData.tid
  local shopItemCfg = shopCfgId and DT.Shop[shopCfgId] or nil
  if shopItemCfg and 0 ~= shopItemCfg.PricingModel then
    left = 1
  end
  local itemCfg = ItemCfgUtils.GetCfg(self._viewData.shopItemData.itemTid)
  if itemCfg and itemCfg.Type == cd.ItemType.Weapon then
    if MainShopDataUtils.IsMainExchangeShop(shopCfgId) or itemCfg.Quality == CommonDefine.CommonQuality.Orange then
      left = math.min(left, _GetWeaponCapacityRemain(self._viewData.shopItemData.itemTid))
    end
  elseif ItemDataUtils.IsAwakerChip(self._viewData.shopItemData.itemTid) then
    left = math.min(left, ItemDataUtils.GetAwakerChipRemainOwnedNum(self._viewData.shopItemData.itemTid))
  end
  self._remainCount = math.max(MINBUYCOUNT, left)
end

function MainShopSingleBuyConfirmView:_GetAddNum()
  return self._addNum
end

function MainShopSingleBuyConfirmView:_GetTextItemNum()
  if 1 == self._viewData.shopItemData.num then
    return ""
  else
    return LT.Text(ItemNumUtils.GetStr(self._viewData.shopItemData.num))
  end
end

function MainShopSingleBuyConfirmView:_RefreshMaxBuyCount()
  self._maxBuyCount = self:_CalcMaxBuyCount()
  self._addNum = math.min(self._addNum, self._maxBuyCount)
  self._cost = self._viewData.shopItemData.price * self._addNum
end

function MainShopSingleBuyConfirmView:_GetShopUnlockType2FuncMap()
  return self._shopUnlockType2FuncMap
end

function MainShopSingleBuyConfirmView:_CalcMaxBuyCount()
  local price = self._viewData.shopItemData.price
  local BuyLimit = self:_BuyLimitCnt()
  local shopCfgId = self._viewData.shopItemData.tid
  local shopItemCfg = shopCfgId and DT.Shop[shopCfgId] or nil
  if shopItemCfg and 0 ~= shopItemCfg.PricingModel then
    return MINBUYCOUNT
  end
  local buyMaxNum = MAXBUYCOUNT
  if nil ~= BuyLimit then
    buyMaxNum = math.min(self._viewData.maxNum, BuyLimit) - self._viewData.shopItemData.buyCount
  end
  buyMaxNum = nil == BuyLimit and 0 == price and buyMaxNum < 0 and 1 or buyMaxNum
  if 0 == price then
    return math.max(MINBUYCOUNT, buyMaxNum)
  end
  local itemTid = self._viewData.shopItemData.itemTid
  local isAwakerChip = ItemDataUtils.IsAwakerChip(itemTid)
  if isAwakerChip then
    local canBuyChipNum = MainShopDataUtils.GetCanBuyChipNum(itemTid)
    buyMaxNum = buyMaxNum > canBuyChipNum and canBuyChipNum or buyMaxNum
  end
  local itemCfg = ItemCfgUtils.GetCfg(itemTid)
  if itemCfg and itemCfg.Type == cd.ItemType.Weapon and (MainShopDataUtils.IsMainExchangeShop(shopCfgId) or itemCfg.Quality == CommonDefine.CommonQuality.Orange) then
    buyMaxNum = math.min(buyMaxNum, _GetWeaponCapacityRemain(itemTid))
  end
  local haveMoney = ItemDataUtils.GetItemNum(self._viewData.itemId)
  return math.max(MINBUYCOUNT, math.min(math.floor(haveMoney / price), buyMaxNum))
end

function MainShopSingleBuyConfirmView:_GetCommonShowStr()
  local tipCfg = DT.TipsType[10711]
  return tipCfg and LT.Text(tipCfg.Desc) or ""
end

function MainShopSingleBuyConfirmView:_GetSpecificItemNotEnoughShowStr()
  local shopCfgId = self._viewData.shopItemData.tid
  local shopItemCfg = shopCfgId and DT.Shop[shopCfgId] or {}
  return MainShopDataUtils.GetHaveSpecificItemLockStr(shopItemCfg)
end

function MainShopSingleBuyConfirmView:_BuyLimitCnt()
  local shopCfgId = self._viewData.shopItemData.tid
  if not shopCfgId then
    return
  end
  local BuyLimit = MainShopDataUtils.GetLimitNum(self._viewData.shopItemData)
  return BuyLimit
end

function MainShopSingleBuyConfirmView:_GetSellOutGroupVisiable()
  if self:_IsSellOut() then
    return true
  end
  if MainShopDataUtils.IsPlayerAvatarOwned(self._viewData.shopItemData) then
    return true
  end
  return ShopCfgUtils.IsLimitByMaxPotency(self._viewData) and not self:_GetGroupNoMoneyVisiable()
end

function MainShopSingleBuyConfirmView:_GetGroupNoMoneyVisiable()
  local noMoney = self._cost > ItemDataUtils.GetItemNum(self._viewData.itemId)
  local hasGoods = self:_MatchCondition2Buy()
  return noMoney and hasGoods
end

function MainShopSingleBuyConfirmView:_IsSellOut()
  local buyCount = self._viewData.shopItemData.buyCount
  local BuyLimit = self:_BuyLimitCnt()
  local isSellOut = BuyLimit and buyCount >= BuyLimit or false
  return isSellOut
end

function MainShopSingleBuyConfirmView:_MatchCondition2Buy()
  local tid = self._viewData.shopItemData.tid
  if not tid then
    return true
  end
  local lock = MainShopDataUtils.GetShopItemLockedReason(tid)
  local sellout = self:_IsSellOut()
  local owned = MainShopDataUtils.IsPlayerAvatarOwned(self._viewData.shopItemData)
  return not lock and not sellout and not owned
end

function MainShopSingleBuyConfirmView:_GetSellOutContent()
  local tid = self._viewData.shopItemData.tid
  if not tid then
    return ""
  end
  local lock = MainShopDataUtils.GetShopItemLockedReason(tid)
  local sellout = self:_IsSellOut()
  local owned = MainShopDataUtils.IsPlayerAvatarOwned(self._viewData.shopItemData)
  if lock then
    return LT.Text("MainShopSingleBuyConfirmPanel_Lock")
  elseif ShopCfgUtils.IsLimitByMaxPotency(self._viewData) then
    local itemTid = self._viewData.shopItemData.itemList[1]
    local isAwakerChip = ItemDataUtils.IsAwakerChip(itemTid)
    local textKey = isAwakerChip and "MaxPotencyAwakerShopTips" or "MaxLevelWeaponShopTips"
    return LT.Text(textKey)
  elseif sellout then
    return LT.Text("MainShopSingleBuyConfirmPanel_SellOut")
  elseif owned then
    return LT.Text("Owned")
  end
  return ""
end

function MainShopSingleBuyConfirmView:_GetBulkBuyThreshold(costItemId)
  local data = DT.GetOriginalConstant(ShopBulkBuyConfirmThresholdKey)
  if not data then
    return 0
  end
  for i = 1, #data do
    local pair = data[i]
    if pair and pair[1] == costItemId then
      return pair[2] or 0
    end
  end
  return 0
end

function MainShopSingleBuyConfirmView:_GetGroupBuyVisible()
  local enoughMoney = self._cost <= ItemDataUtils.GetItemNum(self._viewData.itemId)
  local hasGoods = self:_MatchCondition2Buy()
  return enoughMoney and hasGoods and not ShopCfgUtils.IsLimitByMaxPotency(self._viewData)
end

return MainShopSingleBuyConfirmView
