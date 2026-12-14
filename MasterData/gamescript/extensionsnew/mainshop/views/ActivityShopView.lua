local ActivityShopView, Super = NewClass("ActivityShopView", BaseView)
local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local TYPEOF_Z1ToggleGroup = typeof(CS.Z1Client.Z1ToggleGroup)
local TYPEOF_UIAnimationController = typeof(CS.Z1Client.UIAnimationController)
local MainShopTypeTag = CommonDefine.MainShopTypeTag
ActivityShopView.uiResCls = UI_Recharge_Panel_Main_OptimizedResource

function ActivityShopView:ctor(activityTid, targetShopTypeTid)
  Super.ctor(self)
  self:_SetCurSelectShopType(targetShopTypeTid)
  self.activityTid = activityTid
  self.textObj2TimerMap = {}
end

function ActivityShopView:OnBuildView()
  local featureNotUnlocked = self.curShopTypeTag and not MainShopDataUtils.GetFeatrueUnlockByMainShopTypeTag(self.curShopTypeTag)
  local notShopData = self.curShopTypeTag and not MainShopDataUtils.GetShopDataByTag(self.curShopTypeTag)
  if featureNotUnlocked or notShopData then
    self:_CloseOfUnOpenedShopType()
    return
  end
  self.compCloseBtn = self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, System.fn(self, self.Close))
  self.uiAnimationController = self.ui.uiNode:GetComponent(TYPEOF_UIAnimationController)
  self.shopTypeRelativeUIInfos = {}
  self.goodsItemClsMap = {
    [MainShopTypeTag.GoldShop] = MainShopGoldGoodsItem
  }
  self.z1ToggleGroup = self.ui.Group_Toggle:GetComponent(TYPEOF_Z1ToggleGroup)
end

function ActivityShopView:OnEnterView()
  self:_RefreshTabTableView(true)
  self:_RefreshView()
  self:_PlayTabsOpenAnimation()
  self:_RefreshShopTitle()
  self:_RefreshBgImage()
  if self.ui.Image_Shop_Black then
    self.ui.Image_Shop_Black:SetActive(self.curShopTypeTag == MainShopTypeTag.ReturnCoinShop)
  end
end

function ActivityShopView:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnMainShopSelectShopTypeChanged, System.fn(self, self._OnSelectShopTypeChanged))
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateShopGoodsList, System.fn(self, self._OnUpdateShopGoodsList))
end

function ActivityShopView:RegisterEvents()
  Super.RegisterEvents(self)
  self:BindEvent(EventMgr.Instance.UpdateBagEvent, System.fn(self, self._OnItemChanged))
  self:_CreateShopTypeTableView()
  self:_CreateGoodsTableView()
end

function ActivityShopView:OnExitView()
  self.shopTypeTableView.reloadFinishCallback = nil
  Super.OnExitView(self)
end

function ActivityShopView:Close()
  Super.Close(self)
end

function ActivityShopView:_CloseOfUnOpenedShopType()
  local unopenedTipsId = 10207
  Alert.Show(unopenedTipsId)
  self:SetRendered(false)
  self:BindTimer(0, 0, nil, function()
    self:Close()
  end)
end

function ActivityShopView:_RefreshShopTitle()
  local title = self:_GetShopTitle()
  self:SetText(self.ui.Text_Shop_Title, title)
end

function ActivityShopView:_GetShopTitle()
  local shopTypeConfig = ShopExtModel.Instance:GetShopTypeConfig(self.curShopTypeTid)
  if not shopTypeConfig then
    return LT.Text("ShopNameDefault")
  end
  local key = "ShopName_" .. shopTypeConfig.TypeTag
  return LT.Text(key)
end

function ActivityShopView:_RefreshBgImage()
  local bgPath = self:_GetShopBg()
  if bgPath then
    self:SetImageSync(self.ui.Image_Shop_Bg, bgPath)
  end
end

function ActivityShopView:_GetShopBg()
  local shopTypeConfig = ShopExtModel.Instance:GetShopTypeConfig(self.curShopTypeTid)
  return shopTypeConfig and shopTypeConfig.BackgroundImage
end

function ActivityShopView:_CreateShopTypeTableView()
  local cellRT = self.ui.UI_Shop_Item_Toggle:GetComponent(TYPEOF_RectTransform)
  local width, height = cellRT.sizeDelta.x, cellRT.sizeDelta.y
  self.shopTypeTableView = self:CreateTableview(self.ui.ScrollView, function()
    if not self.shopTypeList then
      return 0
    end
    return #self.shopTypeList
  end, function(view, index)
    return self:_ShopTypeCellAtIndex(view, index)
  end, function()
    return width, height
  end)
end

function ActivityShopView:_ShopTypeCellAtIndex(view, index)
  local shopTypeTid = self.shopTypeList[index]
  local cell = view:DequeueCell()
  cell = cell or view:AddChild(self.ui.UI_Shop_Item_Toggle)
  local shopTypeCfg = ShopExtModel.Instance:GetShopTypeConfig(shopTypeTid)
  local relativeUIInfo = self:_GetRelativeUIInfo(shopTypeCfg.TypeTag)
  if not relativeUIInfo or not relativeUIInfo.relativeUI then
    return cell
  end
  local toggleItem = self:AddViewComponentOnce(cell.gameObject, MainShopTypeToggleItem, shopTypeTid, relativeUIInfo.relativeUI, relativeUIInfo.openAnim, self.z1ToggleGroup)
  if shopTypeTid == self.curShopTypeTid then
    toggleItem:SetToggleOn(true)
    RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.Shop, RedPointDataUtils.RedAttrType.IsNew, shopTypeTid)
  end
  return cell
end

function ActivityShopView:_RefreshTabTableView(reloadDataList)
  self.shopTypeList = self:_GetShopTypeList()
  if not self.curShopTypeTid then
    local shopTypeTid = self.shopTypeList and self.shopTypeList[1]
    self:_SetCurSelectShopType(shopTypeTid)
  end
  if reloadDataList then
    self.shopTypeTableView:ReloadData()
  else
    self.shopTypeTableView:Refresh()
  end
end

function ActivityShopView:_PlayTabsOpenAnimation()
  if self.shopTypeTableView.isReady then
    self:PlayTableViewFadeInAnim(self.ui.ScrollView)
  else
    function self.shopTypeTableView.reloadFinishCallback()
      self.shopTypeTableView.reloadFinishCallback = nil
      
      self:PlayTableViewFadeInAnim(self.ui.ScrollView)
    end
  end
end

function ActivityShopView:_GetShopTypeList()
  return ShopExtModel.Instance:GetShopTypeListByActivityTid(self.activityTid)
end

function ActivityShopView:_RefreshCurrencyList()
  self.currencyList = self:_GetCurrencyList()
  self:AddViewComponentOnce(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, self.currencyList, nil, nil, nil, System.fn(self, self._IsNearPriceCurrency))
end

function ActivityShopView:_IsNearPriceCurrency(tid)
  local goodsList = self:_GetGoodsList(self.curShopTypeTid, true) or {}
  for _, shopItemData in pairs(goodsList) do
    local goodsConfig = DT.Shop[shopItemData.tid]
    local costItemId = goodsConfig and goodsConfig.Price and goodsConfig.Price[1]
    if costItemId == tid then
      local ownNum = ItemDataUtils.GetItemNum(tid)
      if math.abs(ownNum - (shopItemData.price or 0)) < 1000 then
        return true
      end
    end
  end
  return false
end

function ActivityShopView:_GetCurrencyList()
  local shopTypeConfig = ShopExtModel.Instance:GetShopTypeConfig(self.curShopTypeTid)
  return shopTypeConfig and shopTypeConfig.ShowMoney or {}
end

function ActivityShopView:_CreateGoodsTableView()
  self.goodsTableView = self:CreateTableview(self.ui.ScrollView_Bag_Material, function()
    if not self.goodsList then
      return 0
    end
    return #self.goodsList
  end, function(view, index)
    return self:_GoodsCellAtIndex(view, index)
  end)
end

function ActivityShopView:_GoodsCellAtIndex(view, index)
  local goods = self.goodsList[index]
  local cell = view:DequeueCell()
  cell = cell or view:AddChild(self.ui.UI_Shop_Item_Commodity)
  local goodsItemCls = self:_GetGoodsItemCls(self.curShopTypeTag)
  self:AddViewComponentOnce(cell.gameObject, goodsItemCls, goods, System.fn(self, self._OnShopItemBuyClick))
  return cell
end

function ActivityShopView:_GetGoodsItemCls(shopType)
  local specificGoodsItemCls = self.goodsItemClsMap[shopType]
  return specificGoodsItemCls or MainShopItem
end

function ActivityShopView:_RefreshGoodsTableView(reloadDataList)
  if reloadDataList then
    local goodsList = self:_GetGoodsList(self.curShopTypeTid, true) or {}
    self.goodsList = goodsList
  end
  self.goodsTableView:ReloadData()
end

function ActivityShopView:_ResetGoodsTableViewToTop()
  local relativeUIInfo = self:_GetRelativeUIInfo(self.curShopTypeTag)
  if relativeUIInfo.refreshFunc then
    return
  end
  
  local function _ResetToTop()
    if #(self.goodsList or {}) > 0 then
      local offset = self.goodsTableView:GetOffsetByIndex(0)
      self.goodsTableView:SetOffset(offset, false)
    end
  end
  
  if self.goodsTableView.isReady then
    _ResetToTop()
  else
    local oldCb = self.goodsTableView.reloadFinishCallback
    
    function self.goodsTableView.reloadFinishCallback()
      self.goodsTableView.reloadFinishCallback = oldCb
      if oldCb then
        oldCb()
      end
      _ResetToTop()
    end
  end
end

function ActivityShopView:_GetGoodsList(shopTypeTid, needCalc)
  return ShopExtModel.Instance:GetGoodsList(shopTypeTid, needCalc)
end

function ActivityShopView:_RefreshView()
  self:_RefreshCurrencyList()
  self:_RefreshCountdownUI()
  local shopTypeTag = self.curShopTypeTag
  local relativeUIInfo = self:_GetRelativeUIInfo(shopTypeTag)
  if relativeUIInfo and relativeUIInfo.openAnim then
    relativeUIInfo.openAnim()
  end
  if relativeUIInfo.refreshFunc then
    relativeUIInfo.refreshFunc()
    return
  end
  self:_RefreshGoodsTableView(true)
end

function ActivityShopView:_GetRelativeUIInfo(shopType)
  return self.shopTypeRelativeUIInfos[shopType] or {
    relativeUI = self.ui.ScrollView_Bag_Material
  }
end

function ActivityShopView:_SetCurSelectShopType(shopTypeTid)
  if not shopTypeTid then
    return
  end
  self.curShopTypeTid = shopTypeTid
  self.curShopTypeTag = ShopExtModel.Instance:GetShopTypeTag(self.curShopTypeTid)
end

function ActivityShopView:_OnSelectShopTypeChanged(shopTypeTid)
  if type(shopTypeTid) ~= "number" then
    return
  end
  if not self.shopTypeList or not table.contains(self.shopTypeList, shopTypeTid) then
    return
  end
  if shopTypeTid == self.curShopTypeTid then
    return
  end
  self:_SetCurSelectShopType(shopTypeTid)
  self:_RefreshView()
  self:_ResetGoodsTableViewToTop()
  self:_RefreshShopTitle()
  self:_RefreshBgImage()
end

function ActivityShopView:_OnUpdateShopGoodsList(shopTypeTid)
  if not shopTypeTid then
    return
  end
  if shopTypeTid ~= self.curShopTypeTid then
    return
  end
  local relativeUIInfo = self:_GetRelativeUIInfo(self.curShopTypeTag)
  if relativeUIInfo.refreshFunc then
    relativeUIInfo.refreshFunc(true)
    return
  end
  self:_RefreshGoodsTableView(true)
end

function ActivityShopView:_OnItemChanged(items)
  if not items or type(items) ~= "table" then
    return
  end
  local needRefreshView = false
  for _, item in pairs(items) do
    if table.contains(self.currencyList, item.tid) then
      needRefreshView = true
      break
    end
  end
  if not needRefreshView then
    return
  end
  self:_RefreshView()
end

function ActivityShopView:_RefreshCountdownUI()
  local shopData = MainShopDataUtils.GetShopData(self.curShopTypeTid)
  local hasFlushTime = shopData and (shopData.refreshTime or 0) > 0
  local hasCloseTime = shopData and (shopData.closeTs or 0) > 0
  local isActivityShop = self.curShopTypeTag ~= MainShopTypeTag.GoldShop
  if not IsNil(self.ui.Group_Cost) then
    self.ui.Group_Cost:SetActive(false)
  end
  if not IsNil(self.ui.UI_Common_Btn_Type1) then
    self.ui.UI_Common_Btn_Type1:SetActive(false)
  end
  if not IsNil(self.ui.Btn_Flushed) then
    self.ui.Btn_Flushed:SetActive(false)
  end
  if not IsNil(self.ui.Image_Flushed) then
    self.ui.Image_Flushed:SetActive(hasFlushTime)
  end
  if not IsNil(self.ui.Group_CloseTime) then
    self.ui.Group_CloseTime:SetActive(hasCloseTime and not isActivityShop)
  end
  if hasFlushTime then
    self:_BindRefreshTimer(shopData.refreshTime or 0)
  end
  if hasCloseTime then
    self:_BindCloseTimer(shopData.closeTs or 0)
  end
end

function ActivityShopView:_BindRefreshTimer(nextRefreshTs)
  self:_RefreshTimerFixUpdate(nextRefreshTs)
  self:ClearTimer(self.ui.Text_Flushed)
  if nextRefreshTs <= 0 then
    return
  end
  local refreshTimer = self:BindTimer(1, -1, System.bind(self._RefreshTimerFixUpdate, self, nextRefreshTs))
  self.textObj2TimerMap[self.ui.Text_Flushed] = refreshTimer
end

function ActivityShopView:_RefreshTimerFixUpdate(nextRefreshTs)
  local timeText = ""
  local countdown = nextRefreshTs - TimeUtils.GetServerTime()
  if countdown > 0 then
    local _, m, h, s = TimeUtils.ConvertTime(countdown)
    timeText = LT.Textf("GoldShopRefreshDesc", m, h, s)
  else
    self:ClearTimer(self.ui.Text_Flushed)
  end
  self:SetText(self.ui.Text_Flushed, timeText)
end

function ActivityShopView:_BindCloseTimer(closeTs)
  self:_CloseTimerFixUpdate(closeTs)
  self:ClearTimer(self.ui.Text_CloseTime)
  if closeTs <= 0 then
    return
  end
  local closeTimer = self:BindTimer(1, -1, System.bind(self._CloseTimerFixUpdate, self, closeTs))
  self.textObj2TimerMap[self.ui.Text_CloseTime] = closeTimer
end

function ActivityShopView:_CloseTimerFixUpdate(closeTs)
  local timeText = ""
  local countdown = closeTs - TimeUtils.GetServerTime()
  if countdown > 0 then
    timeText = TimeUtils.ActivityCountDownFormat(countdown)
  else
    self:ClearTimer(self.ui.Text_CloseTime)
  end
  self:SetText(self.ui.Text_CloseTime, timeText)
end

function ActivityShopView:ClearTimer(textObj)
  if textObj and self.textObj2TimerMap[textObj] then
    self:StopTimer(self.textObj2TimerMap[textObj])
    self.textObj2TimerMap[textObj] = nil
    return
  end
  for obj, timerId in pairs(self.textObj2TimerMap) do
    self:StopTimer(timerId)
    self.textObj2TimerMap[obj] = nil
  end
end

function ActivityShopView:_OnShopItemBuyClick(shopItemData, isAlert)
  local maxNum = shopItemData.maxBuyCount
  local goodsConfig = DT.Shop[shopItemData.tid]
  local costItemId = goodsConfig.Price[1]
  local singleSellItemTid = 2 == #(goodsConfig.Item or {}) and goodsConfig.Item[1]
  if (isAlert or nil == isAlert) and (ItemDataUtils.IsHaveMaxLevelWeapon(singleSellItemTid) or MainShopDataUtils.IsMaxPotencyByShopId(shopItemData.tid)) then
    local remainNum = MainShopDataUtils.GetGoodRemaining(shopItemData)
    if remainNum > 0 then
      Alert.ShowWithParams(20229, {
        ItemDataUtils.GetItemName(singleSellItemTid),
        remainNum
      }, nil, function()
        self:_OnShopItemBuyClick(shopItemData, false)
      end)
      return
    end
  end
  UIManager.Instance:Reopen(Urls.MainShopSingleBuyConfirmView, {
    itemId = costItemId,
    shopItemData = shopItemData,
    shopType = self.curShopTypeTid,
    maxNum = maxNum,
    currencyList = self.currencyList
  })
end

return ActivityShopView
