local MainShopOneKeyPurchaseView, Super = NewClass("MainShopOneKeyPurchaseView", BaseView)
MainShopOneKeyPurchaseView.uiResCls = UI_Recharge_OnekeyPurchaseResource

function MainShopOneKeyPurchaseView:ctor(shopTypeId, defaultShopItemList)
  Super.ctor(self)
  self._showShopItemList = {}
  self._shopItemList = {}
  self._shopTypeId = 0
  self._totalCostNum = 0
  self:_SetShopTypeId(shopTypeId)
  self:_SetDefaultShopItemList(defaultShopItemList)
end

function MainShopOneKeyPurchaseView:OnBuildView()
  Super.OnBuildView(self)
  self:InitShopItemListView()
end

function MainShopOneKeyPurchaseView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self.OnClickConfirm))
end

function MainShopOneKeyPurchaseView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnBagItemDataChanged, self._OnBagItemDataChanged, self)
end

function MainShopOneKeyPurchaseView:OnEnterView()
  Super.OnEnterView(self)
  self:BindCurrency(self.ui.UI_Common_Item_Coin_Group, ShopTypeDataUtils.GetCfgByField(self:_GetShopTypeId()) or {}, nil, nil, "trade")
  self:SetButtonText(self.ui.Btn_Cancel, LT.Text("UniversalCancelButton"))
  self:SetButtonText(self.ui.Btn_Confirm, LT.Text("Shop_Buy_Btn"))
  self:SetImage(self.ui.Image_GoldShop, ItemDataUtils.GetItemIcon(self:_GetCostCurrencyTid()))
  local currencyList = {
    self:_GetCostCurrencyTid()
  }
  self:AddViewComponentOnce(self.ui.UI_Common_Item_Coin_Group, UICompCommonCurrencyGroupItem, currencyList, nil, nil, nil, "trade")
  self:RefreshView()
end

function MainShopOneKeyPurchaseView:OnExitView()
  Super.OnExitView(self)
end

function MainShopOneKeyPurchaseView:RefreshView()
  self.rewardListView:ReloadData()
  self:SetText(self.ui.Text_Cost_Num, UICurrencyUtils.FormatTradeNum(self:_GetTotalCostNum()))
  self:_RefreshCoinCost()
end

function MainShopOneKeyPurchaseView:_RefreshCoinCost()
  self:SetTextColorByHtml(self.ui.Text_Cost_Num, self:_CheckCurrencyEnough() and "#ffffff" or DT.ColorConfig.Red.Light)
end

function MainShopOneKeyPurchaseView:_OnBagItemDataChanged(_, tid)
  if self:_GetCostCurrencyTid() == tid then
    self:_RefreshCoinCost()
  end
end

function MainShopOneKeyPurchaseView:InitShopItemListView()
  self.rewardListView = self:CreateTableview(self.ui.ScrollView, function()
    if not self:_GetShowShopItemList() then
      return 0
    end
    return #self:_GetShowShopItemList()
  end, function(view, index)
    return self:_ShopItemCellAtIndex(view, index)
  end)
  self.rewardListView:ReloadData()
end

function MainShopOneKeyPurchaseView:_ShopItemCellAtIndex(view, index)
  local cell = view:DequeueCell()
  cell = cell or view:AddChild(self.ui.UI_Common_Item_WuPin_Type1)
  local shopItemData = self:_GetShowShopItemList()[index]
  local tid = MainShopDataUtils.GetShopGoodTid(shopItemData)
  local isSelect = self:_IsInShopItemList(shopItemData)
  local viewData = {
    num = MainShopDataUtils.GetGoodRemaining(shopItemData),
    tid = tid,
    hideRefineInfo = true,
    callback = function()
      if self:_IsInShopItemList(shopItemData) then
        self:_RemoveShopItemList(shopItemData)
      else
        self:_AddShopItemList(shopItemData)
      end
      self:RefreshView()
      self:SaveSelectItems()
    end,
    btnSubFunc = function()
      self:_RemoveShopItemList(shopItemData)
      self:RefreshView()
      self:SaveSelectItems()
    end,
    longPressCallback = function()
      ItemDataUtils.ShowItemDetailTips(self.binder, cell.gameObject, nil, tid)
    end,
    clickFrameShowFunc = function()
      return isSelect
    end,
    selectedFunc = function()
      return isSelect
    end,
    showSubBtn = isSelect
  }
  self:AddViewComponentOnce(cell.gameObject, CompPublicIconItemType1, viewData)
  return cell
end

function MainShopOneKeyPurchaseView:OnClickConfirm()
  if not self:_CheckCurrencyEnough() then
    Alert.ShowStr(LT.Textf(DT.TipsType[10709].Desc, ItemDataUtils.GetItemName(self:_GetCostCurrencyTid())))
    return
  end
  local sendTbl = self:_GetGoodTid2NumMap()
  if not table.next(sendTbl) then
    self:Close()
    return
  end
  local costNum = self:_GetTotalCostNum()
  local shopTypeId = self:_GetShopTypeId()
  
  local function reqFunc()
    MainShopDataUtils.ReqOnShopOneKeyBuy(shopTypeId, self:_GetGoodTid2NumMap(), System.fn(self, self.Close))
  end
  
  MainShopController.Instance:CheckBulkBuyConfirmForMulti({
    costItemId = self:_GetCostCurrencyTid(),
    totalCost = costNum
  }, reqFunc)
end

function MainShopOneKeyPurchaseView:_SetShopTypeId(num)
  self._shopTypeId = num
end

function MainShopOneKeyPurchaseView:_GetShopTypeId()
  return self._shopTypeId
end

function MainShopOneKeyPurchaseView:_SetDefaultShopItemList(tbl)
  self:_SetShopItemList({})
  self:_SetShowShopItemList(tbl)
  local defaultItems = self:_GetSaveSelectItems()
  if defaultItems then
    local defaultSelectItems = {}
    for i = 1, #tbl do
      local shopItem = tbl[i]
      if table.contains(defaultItems, shopItem.tid) then
        table.insert(defaultSelectItems, shopItem)
      end
    end
    self:_SetShopItemList(defaultSelectItems)
  end
end

function MainShopOneKeyPurchaseView:_SetShopItemList(tbl)
  self._shopItemList = tbl
  self:_UpdateTotalCostNum(self._shopItemList)
end

function MainShopOneKeyPurchaseView:_SetShowShopItemList(tbl)
  self._showShopItemList = table.deepclone(tbl)
end

function MainShopOneKeyPurchaseView:_GetShowShopItemList()
  return self._showShopItemList
end

function MainShopOneKeyPurchaseView:_GetShopItemList()
  return self._shopItemList
end

function MainShopOneKeyPurchaseView:_GetTotalCostNum()
  return self._totalCostNum
end

function MainShopOneKeyPurchaseView:_GetGoodTid2NumMap()
  local rst = {}
  for _, shopItemData in pairs(self._shopItemList) do
    rst[shopItemData.tid] = MainShopDataUtils.GetGoodRemaining(shopItemData)
  end
  return rst
end

function MainShopOneKeyPurchaseView:_IsInShopItemList(shopItemData)
  local rst = self._shopItemList
  for i = 1, #rst do
    local shopItem = rst[i]
    if shopItemData.tid == shopItem.tid then
      return true
    end
  end
  return false
end

function MainShopOneKeyPurchaseView:_CheckCurrencyEnough()
  local haveNum = ItemDataUtils.GetItemNum(self:_GetCostCurrencyTid())
  local totalCostNum = self:_GetTotalCostNum()
  return haveNum >= totalCostNum
end

function MainShopOneKeyPurchaseView:_GetCostCurrencyTid()
  local showMoney = ShopTypeDataUtils.GetCfgByField("ShowMoney", self._shopTypeId)
  return showMoney and showMoney[1] or CommonDefine.CurrencyType.JuniorMoney
end

function MainShopOneKeyPurchaseView:_UpdateTotalCostNum(shopItemList)
  local rst = 0
  for _, shopData in pairs(shopItemList) do
    local remainNum = MainShopDataUtils.GetGoodRemaining(shopData) or 0
    local price = shopData.price or 0
    rst = rst + remainNum * price
  end
  self._totalCostNum = rst
end

function MainShopOneKeyPurchaseView:_RemoveShopItemList(targetData)
  local rst = self._shopItemList
  for i = 1, #rst do
    local shopItem = rst[i]
    if targetData.tid == shopItem.tid then
      table.remove(rst, i)
      break
    end
  end
  self:_SetShopItemList(rst)
end

function MainShopOneKeyPurchaseView:_AddShopItemList(targetData)
  local rst = self._shopItemList
  if not self:_IsInShopItemList(targetData) then
    table.insert(rst, targetData)
  end
  self:_SetShopItemList(rst)
end

function MainShopOneKeyPurchaseView:_GetSaveSelectItems()
  local saveKey = CommonDefine.LocalSaveKey.ShopOneKeyPurchaseSelectMap
  local selectMap = MobileFileDataManager.Instance:GetPlayerFileValue(saveKey)
  if type(selectMap) ~= "table" then
    return nil
  end
  local selectList = selectMap[self._shopTypeId]
  if type(selectList) ~= "table" then
    return nil
  end
  return selectList
end

function MainShopOneKeyPurchaseView:SaveSelectItems()
  local saveKey = CommonDefine.LocalSaveKey.ShopOneKeyPurchaseSelectMap
  local selectMap = MobileFileDataManager.Instance:GetPlayerFileValue(saveKey)
  if type(selectMap) ~= "table" then
    selectMap = {}
  end
  local saveList = {}
  local rst = self._shopItemList
  for i = 1, #rst do
    table.insert(saveList, rst[i].tid)
  end
  selectMap[self._shopTypeId] = saveList
  MobileFileDataManager.Instance:SetPlayerFileValue(saveKey, selectMap)
end

return MainShopOneKeyPurchaseView
