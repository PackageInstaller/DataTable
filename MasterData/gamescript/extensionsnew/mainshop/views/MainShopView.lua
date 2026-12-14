local MainShopView, Super = NewClass("MainShopView", BaseView)
local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local TYPEOF_Z1ToggleGroup = typeof(CS.Z1Client.Z1ToggleGroup)
local TYPEOF_UIAnimationController = typeof(CS.Z1Client.UIAnimationController)
local T_ScrollRect = typeof(CS.UnityEngine.UI.ScrollRect)
local Vector2 = CS.UnityEngine.Vector2
local MainShopTypeTag = CommonDefine.MainShopTypeTag
local DeepFindChild = CS.Framework.GameObjectUtil.DeepFindChild
local Illustrates = {
  [MainShopTypeTag.GoldShop] = "ExchangeShopRules",
  [MainShopTypeTag.AdvanceDC] = "ExchangeShopRules",
  [MainShopTypeTag.MainCopyShop] = "ExchangeShopRules",
  [MainShopTypeTag.TowerShop] = "ExchangeShopRules",
  [MainShopTypeTag.DailyChallenge] = "ExchangeShopRules"
}
local QuickBuyShopTypes = {
  CommonDefine.MainShopTypeTag.GoldShop,
  CommonDefine.MainShopTypeTag.AdvanceDC,
  CommonDefine.MainShopTypeTag.MainCopyShop,
  CommonDefine.MainShopTypeTag.TowerShop,
  CommonDefine.MainShopTypeTag.DailyChallenge
}
MainShopView.uiResCls = UI_Recharge_Panel_Main_OptimizedResource

function MainShopView:ctor(jumpShopType, closeCb)
  Super.ctor(self)
  self.jumpShopType = jumpShopType
  self.closeCb = closeCb
  self.textObj2TimerMap = {}
end

function MainShopView:OnBuildView()
  self:_CheckJumpShopTypeValid()
  self.uiAnimationController = self.ui.uiNode:GetComponent(TYPEOF_UIAnimationController)
  self:_InitCloseButton()
  self:_InitTitle()
  self:_InitShopTypeRelativeUIInfos()
  self:_InitMonthCardButtons()
  self:_InitGoldShopButtons()
  self:_InitBattlePassButton()
  self:_InitOnekeyPurchaseButton()
  self:_InitQuestionButton()
  self.z1ToggleGroup = self.ui.Group_Toggle:GetComponent(TYPEOF_Z1ToggleGroup)
end

function MainShopView:OnEnterView()
  Super.OnEnterView(self)
  ShopDataUtils.initMainAnim = false
  ShopExtModel.Instance:RequestMonthCardInfo(CommonDefine.MonthCardType.Diamond)
  self:_RefreshTabTableView(true)
  self:_RefreshView()
  self:_ResetGiftBagTableViewToTop()
  self:_PlayTabsOpenAnimation()
  self:_RefreshShopTitle()
  self:BindTimer(60, -1, nil, System.fn(self, self._RefreshBattlePassUI))
end

function MainShopView:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnMainShopSelectShopTypeChanged, System.fn(self, self._OnSelectShopTypeChanged))
  self:RegisterLocalNotify(NotifyId.OnMainShopGroupChanged, System.fn(self, self._OnShopTypeGroupChanged))
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateShopGoodsList, System.fn(self, self._OnUpdateShopGoodsList))
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateMonthCardData, System.fn(self, self._RefreshMonthCardUI))
  self:RegisterLocalNotify(NotifyId.OnMainShopBattlePassDataChanged, System.fn(self, self._RefreshBattlePassUI))
end

function MainShopView:RegisterEvents()
  Super.RegisterEvents(self)
  self:BindEvent(EventMgr.Instance.UpdateBagEvent, System.fn(self, self._OnItemChanged))
  self:BindEvent(EventMgr.Instance.MainShopUpdateEvent, System.fn(self, self._OnMainShopUpdateEvent))
  self:_CreateShopTypeTableView()
  self:_CreateGoodsTableViews()
  self:_CreateGiftBagTableView()
end

function MainShopView:OnExitView()
  if self.shopTypeTableView then
    self.shopTypeTableView.reloadFinishCallback = nil
  end
  if self.giftBagTableView then
    self.giftBagTableView.reloadFinishCallback = nil
  end
  self:_UnbindGiftBagScrollSnap()
  self:ClearTimer()
  self:_ClearMonthCardTimer()
  self._limitGiftBoxActivityList = nil
  self.giftBagList = nil
  self._lastGiftBagShopTypeTag = nil
  Super.OnExitView(self)
end

function MainShopView:Close()
  Super.Close(self)
  UIManager.Instance:CloseByUrl(Urls.MainShopLimitView)
  if self.closeCb then
    self.closeCb()
  end
end

function MainShopView:_CheckJumpShopTypeValid()
  if not self.jumpShopType then
    return
  end
  local realTypeTag = self:_ResolveRealShopTypeTag(self.jumpShopType)
  local featureNotUnlocked = not MainShopDataUtils.GetFeatrueUnlockByMainShopTypeTag(realTypeTag)
  local notShopData = not MainShopDataUtils.GetShopDataByTag(realTypeTag)
  if featureNotUnlocked or notShopData then
    self:_CloseOfUnOpenedShopType()
  end
end

function MainShopView:_CloseOfUnOpenedShopType()
  local unopenedTipsId = 10207
  Alert.Show(unopenedTipsId)
  self:SetRendered(false)
  self:BindTimer(0, 0, nil, function()
    self:Close()
  end)
end

function MainShopView:_InitCloseButton()
  self.compCloseBtn = self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, System.fn(self, self.Close))
end

function MainShopView:_InitTitle()
  local DEFAULT_TITLE_WIDTH = 230
  self:SetText(self.ui.Text_Title, LT.Text("ShopNameDefault"))
  local width = StrUtils.SetPreferredWidth(self.ui.Text_Title)
  local fitter = self.ui.Text_Title:GetComponent(typeof(CS.UnityEngine.UI.ContentSizeFitter))
  if DEFAULT_TITLE_WIDTH < width then
    if fitter then
      fitter.enabled = false
    end
    self.ui.Text_Title.transform.sizeDelta = CS.UnityEngine.Vector2(DEFAULT_TITLE_WIDTH, self.ui.Text_Title.transform.sizeDelta.y)
  elseif fitter then
    fitter.enabled = true
  end
end

function MainShopView:_InitMonthCardButtons()
  self:AddButtonClickListener(self.ui.Button_Question, function()
    local title = LT.Text("RuleTipsTitle")
    local content = LT.Text("MonthCardRuleText")
    UIManager.Instance:Reopen(Urls.CommonillustrateView, title, content)
  end)
  self:AddButtonClickListener(self.ui.Btn_Buy_Moon_Card, System.fn(self, self._PurchaseMonthCard))
end

function MainShopView:_InitGoldShopButtons()
end

function MainShopView:_InitBattlePassButton()
  self:AddButtonClickListener(self.ui.Btn_To, System.fn(self, self._OnClickBattlePassBtn))
end

function MainShopView:_InitOnekeyPurchaseButton()
  local btn = self:_GetOnekeyPurchaseButton()
  if IsNil(btn) then
    return
  end
  self:AddButtonClickListener(btn, System.fn(self, self._OnClickOnekeyPurchase))
end

function MainShopView:_GetOnekeyPurchaseButton()
  if not IsNil(self.ui.Btn_OnekeyPurchase) then
    return self.ui.Btn_OnekeyPurchase
  end
  return self.ui.Btn_OnekeyPurchase_Mul
end

function MainShopView:_GetGameObjectFromUIRes(uiRes)
  if IsNil(uiRes) then
    return nil
  end
  if not IsNil(uiRes.gameObject) then
    return uiRes.gameObject
  end
  if not IsNil(uiRes.uiNode) then
    return uiRes.uiNode
  end
  return uiRes
end

function MainShopView:_SetNodeActive(owner, isActive)
  if IsNil(owner) then
    return
  end
  local go = self:_GetGameObjectFromUIRes(owner)
  if IsNil(go) then
    return
  end
  if go.activeSelf ~= isActive then
    go:SetActive(isActive)
  end
end

function MainShopView:_InitQuestionButton()
  if IsNil(self.ui.UI_Common_Btn_Question) then
    return
  end
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Question, System.fn(self, self._OnClickQuestionButton))
end

function MainShopView:_InitShopTypeRelativeUIInfos()
  self.shopTypeRelativeUIInfos = {
    [MainShopTypeTag.MoonCard] = {
      relativeUI = self.ui.Group_Card,
      refreshFunc = System.fn(self, self._RefreshMonthCardUI),
      openAnim = System.fn(self, self._OpenMonthCard)
    },
    [MainShopTypeTag.BattlePassReview] = {
      relativeUI = self.ui.Group_Instructions,
      refreshFunc = System.fn(self, self._RefreshBattlePassUI),
      openAnim = System.fn(self, self._OpenBattlePassReview)
    },
    [MainShopTypeTag.GiftBag] = {
      relativeUI = self.ui.Group_GiftBag,
      refreshFunc = System.fn(self, self._RefreshGiftBagUI),
      openAnim = System.fn(self, self._OpenGiftBag)
    },
    [MainShopTypeTag.ClothersShop] = {
      relativeUI = self.ui.Group_GiftBag,
      refreshFunc = System.fn(self, self._RefreshGiftBagUI),
      openAnim = System.fn(self, self._OpenGiftBag)
    },
    [MainShopTypeTag.LimitedTimeGiftBox] = {
      relativeUI = nil,
      refreshFunc = System.fn(self, self._OpenLimitedTimeGiftBox)
    },
    [MainShopTypeTag.ChangeShop] = {
      relativeUI = self.ui.ScrollView_Multi_Bag
    }
  }
  self:_InitMultiTabs()
end

function MainShopView:_RefreshShopTitle()
  local title = self:_GetShopTitle()
  self:SetText(self.ui.Text_Title, title)
end

function MainShopView:_GetShopTitle()
  return LT.Text("ShopNameDefault")
end

function MainShopView:_CreateShopTypeTableView()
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

local shopItemPrototypeMap = {}

function MainShopView:_CreateGoodsTableViews()
  self.goodsTableViewMap = {}
  self.goodsTableViewMap[self.ui.ScrollView_Bag_Material] = self:_CreateGoodsTableView(self.ui.ScrollView_Bag_Material)
  self.goodsTableViewMap[self.ui.ScrollView_Multi_Bag] = self:_CreateGoodsTableView(self.ui.ScrollView_Multi_Bag)
end

function MainShopView:_CreateGoodsTableView(scrollView)
  return self:CreateTableview(scrollView, function()
    if not self.goodsList then
      return 0
    end
    return #self.goodsList
  end, function(view, index)
    return self:_ShopItemCellAtIndex(view, index)
  end)
end

function MainShopView:_ShopItemCellAtIndex(view, index)
  local goods = self.goodsList[index]
  local cell = self:DequeueCell(view, self.ui.UI_Shop_Item_Commodity)
  local goodsItemCls = shopItemPrototypeMap[self.curShopTypeTag] or MainShopItem
  self:RemoveViewComponentOnce(cell.gameObject, MainShopItem)
  self:AddViewComponentOnce(cell.gameObject, goodsItemCls, goods, System.fn(self, self._OnShopItemBuyClick))
  return cell
end

function MainShopView:_RefreshGoodsTableView(reloadDataList)
  local relativeUIInfo = self:_GetRelativeUIInfo(self.curShopTypeTag)
  local relativeUI = relativeUIInfo.relativeUI or self.ui.ScrollView_Bag_Material
  local targetTableView = self.goodsTableViewMap[relativeUI]
  if not targetTableView then
    return
  end
  if reloadDataList then
    local goodsList = MainShopDataUtils.GetShopItemList(self.curShopTypeTag) or {}
    local needReloadView = #(self.goodsList or {}) ~= #goodsList
    self.goodsList = goodsList
    if needReloadView then
      targetTableView:ReloadData()
    else
      targetTableView:Refresh()
    end
  else
    targetTableView:Refresh()
  end
end

function MainShopView:_ResetGoodsTableViewToTop()
  local relativeUIInfo = self:_GetRelativeUIInfo(self.curShopTypeTag)
  if relativeUIInfo.refreshFunc then
    return
  end
  local relativeUI = relativeUIInfo.relativeUI or self.ui.ScrollView_Bag_Material
  local tableView = self.goodsTableViewMap[relativeUI]
  if not tableView then
    return
  end
  
  local function _ResetToTop()
    if #(self.goodsList or {}) > 0 then
      local offset = tableView:GetOffsetByIndex(0)
      tableView:SetOffset(offset, false)
    end
  end
  
  if tableView.isReady then
    _ResetToTop()
  else
    local oldCb = tableView.reloadFinishCallback
    
    function tableView.reloadFinishCallback()
      tableView.reloadFinishCallback = oldCb
      if oldCb then
        oldCb()
      end
      _ResetToTop()
    end
  end
end

function MainShopView:_OnShopItemBuyClick(shopItemData, isAlert)
  local maxNum = shopItemData.maxBuyCount
  local goodsConfig = DT.Shop[shopItemData.tid]
  local costItemId = goodsConfig.Price[1]
  local singleSellItemTid = 2 == #(goodsConfig.Item or {}) and goodsConfig.Item[1]
  local singleSellItemType = singleSellItemTid and ItemDataUtils.GetItemConfigByField("Type", singleSellItemTid)
  local singleSellItemSubType = singleSellItemTid and ItemDataUtils.GetItemConfigByField("SubType", singleSellItemTid)
  if (isAlert or nil == isAlert) and MainShopDataUtils.IsNeedMaxLevelAlert(shopItemData.tid, singleSellItemTid) then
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
  if goodsConfig.ShopType == MainShopDataUtils.GetShopTypeIDByTag(MainShopTypeTag.GiftBag) then
    if singleSellItemSubType == CommonDefine.ItemSubType.MultiSelectChest then
      UIManager.Instance:Reopen(Urls.ChristmasFreeChooseGiftView, singleSellItemTid, goodsConfig, shopItemData.isSell)
      return
    end
    UIManager.Instance:Reopen(Urls.MainShopGiftBagBuyConfirmView, shopItemData, self.curShopTypeTid, self.currencyList)
  elseif singleSellItemType == CommonDefine.ItemType.SkinItem then
    UIManager.Instance:Reopen(Urls.AwakerPaintingView, nil, shopItemData, nil)
  else
    UIManager.Instance:Reopen(Urls.MainShopSingleBuyConfirmView, {
      itemId = costItemId,
      shopItemData = shopItemData,
      shopType = self.curShopTypeTid,
      maxNum = maxNum,
      currencyList = self.currencyList
    })
  end
end

function MainShopView:_CreateGiftBagTableView()
  local cellRT = self.ui.UI_Recharge_Courtesy_Item:GetComponent(TYPEOF_RectTransform)
  local width, height = cellRT.sizeDelta.x, cellRT.sizeDelta.y
  self.giftBagTableView = self:CreateTableview(self.ui.ScrollView_GiftBag, function()
    if not self.giftBagList then
      return 0
    end
    return #self.giftBagList
  end, function(view, index)
    return self:_GiftBagCellAtIndex(view, index)
  end, function()
    return width, height
  end)
  self:_BindGiftBagScrollSnap()
end

function MainShopView:_GiftBagCellAtIndex(view, index)
  local data = self.giftBagList[index]
  local cell = self:DequeueCell(view, self.ui.UI_Recharge_Courtesy_Item)
  self:RemoveViewComponentOnce(cell.gameObject, MainShopGiftBagItem)
  self:RemoveViewComponentOnce(cell.gameObject, MainShopDailyFreeGiftBagItem)
  self:RemoveViewComponentOnce(cell.gameObject, MainShopClothGoodsItem)
  self:RemoveViewComponentOnce(cell.gameObject, MainShopEnergyMonthCardItem)
  if type(data) == "string" and data == CommonDefine.MonthCardType.Energy then
    self:AddViewComponentOnce(cell.gameObject, MainShopEnergyMonthCardItem)
  elseif type(data) == "table" then
    local shopTid = data.tid
    if ShopCfgUtils.IsClothShopType(shopTid) then
      self:AddViewComponentOnce(cell.gameObject, MainShopClothGoodsItem, data, System.fn(self, self._OnShopItemBuyClick))
    else
      local shopTypeTid = MainShopDataUtils.GetCfgByField("ShopType", shopTid)
      local shopTypeTag = shopTypeTid and DT.ShopType[shopTypeTid] and DT.ShopType[shopTypeTid].TypeTag
      if shopTypeTag == CommonDefine.MainShopTypeTag.DailyFreeGiftBagShop then
        self:AddViewComponentOnce(cell.gameObject, MainShopDailyFreeGiftBagItem, data, System.fn(self, self._OnShopItemBuyClick))
      else
        self:AddViewComponentOnce(cell.gameObject, MainShopGiftBagItem, data, System.fn(self, self._OnShopItemBuyClick))
      end
    end
  end
  return cell
end

function MainShopView:_RefreshGiftBagUI(reloadDataList)
  if nil == reloadDataList then
    reloadDataList = true
  end
  if reloadDataList then
    local giftBagList = MainShopDataUtils.GetShopItemList(self.curShopTypeTag) or {}
    local needReloadView = #(self.giftBagList or {}) ~= #giftBagList or self._lastGiftBagShopTypeTag ~= self.curShopTypeTag
    self._lastGiftBagShopTypeTag = self.curShopTypeTag
    self.giftBagList = giftBagList
    if needReloadView then
      self.giftBagTableView:ReloadData()
    else
      self.giftBagTableView:Refresh()
    end
  else
    self.giftBagTableView:Refresh()
  end
end

function MainShopView:_OpenGiftBag()
end

function MainShopView:_ResetGiftBagTableViewToTop()
  if not self.giftBagTableView then
    return
  end
  local relativeUIInfo = self:_GetRelativeUIInfo(self.curShopTypeTag)
  if relativeUIInfo.relativeUI ~= self.ui.Group_GiftBag then
    return
  end
  
  local function _OnReady()
    if #(self.giftBagList or {}) > 0 then
      local offset = self.giftBagTableView:GetOffsetByIndex(0)
      self.giftBagTableView:SetOffset(offset, false)
    end
    self:PlayTableViewFadeInAnim(self.ui.ScrollView_GiftBag)
  end
  
  if self.giftBagTableView.isReady then
    _OnReady()
  else
    local oldCb = self.giftBagTableView.reloadFinishCallback
    
    function self.giftBagTableView.reloadFinishCallback()
      self.giftBagTableView.reloadFinishCallback = oldCb
      if oldCb then
        oldCb()
      end
      _OnReady()
    end
  end
end

function MainShopView:_BindGiftBagScrollSnap()
  local scrollRect = self.ui.ScrollView_GiftBag:GetComponent(T_ScrollRect)
  if not scrollRect then
    return
  end
  
  function self.giftBagScrollSnapFn(_)
    self:_SnapGiftBagScrollContentPos()
  end
  
  scrollRect.onValueChanged:AddListener(self.giftBagScrollSnapFn)
end

function MainShopView:_UnbindGiftBagScrollSnap()
  if not self.giftBagScrollSnapFn then
    return
  end
  if self.ui and not IsNil(self.ui.ScrollView_GiftBag) then
    local scrollRect = self.ui.ScrollView_GiftBag:GetComponent(T_ScrollRect)
    if scrollRect then
      scrollRect.onValueChanged:RemoveListener(self.giftBagScrollSnapFn)
    end
  end
  self.giftBagScrollSnapFn = nil
end

function MainShopView:_SnapGiftBagScrollContentPos()
  local scrollRect = self.ui.ScrollView_GiftBag:GetComponent(T_ScrollRect)
  if not scrollRect or IsNil(scrollRect.content) then
    return
  end
  local contentRt = scrollRect.content
  local pos = contentRt.anchoredPosition
  local x = math.floor(pos.x + 0.5)
  if x == pos.x then
    return
  end
  contentRt.anchoredPosition = Vector2(x, pos.y)
end

function MainShopView:_ShopTypeCellAtIndex(view, index)
  local shopTypeTid = self.shopTypeList[index]
  local cell = view:DequeueCell()
  cell = cell or view:AddChild(self.ui.UI_Shop_Item_Toggle)
  local shopTypeCfg = ShopExtModel.Instance:GetShopTypeConfig(shopTypeTid)
  local relativeUIInfo = self:_GetRelativeUIInfo(shopTypeCfg.TypeTag)
  local toggleItem = self:AddViewComponentOnce(cell.gameObject, MainShopTypeToggleItem, shopTypeTid, relativeUIInfo.relativeUI, relativeUIInfo.openAnim, self.z1ToggleGroup)
  toggleItem:SetCallBack(System.fn(self, self._OnTabSelected))
  if self:_IsLeftTabSelected(shopTypeCfg.TypeTag) then
    toggleItem:SetToggleOn(true)
    RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.Shop, RedPointDataUtils.RedAttrType.IsNew, shopTypeTid)
  end
  return cell
end

function MainShopView:_IsLeftTabSelected(leftTabTypeTag)
  if not self.curShopTypeTid then
    return false
  end
  local curTypeTag = ShopExtModel.Instance:GetShopTypeTag(self.curShopTypeTid)
  local parentTypeTag = self:_GetParentTypeTag(curTypeTag)
  local compareTag = parentTypeTag or curTypeTag
  return leftTabTypeTag == compareTag
end

function MainShopView:_RefreshTabTableView(reloadDataList)
  self.shopTypeList = self:_GetShopTypeList(reloadDataList)
  if not self.curShopTypeTid then
    local shopTypeTid
    if self.jumpShopType then
      local realTypeTag = self:_ResolveRealShopTypeTag(self.jumpShopType)
      shopTypeTid = MainShopDataUtils.GetShopTypeIDByTag(realTypeTag)
    end
    shopTypeTid = shopTypeTid or self.shopTypeList and self.shopTypeList[1]
    self:_SetCurSelectShopType(self:_ResolveRealShopTypeTid(shopTypeTid))
  end
  if reloadDataList then
    self.shopTypeTableView:ReloadData()
  else
    self.shopTypeTableView:Refresh()
  end
end

function MainShopView:_PlayTabsOpenAnimation()
  if self.shopTypeTableView.isReady then
    self:PlayTableViewFadeInAnim(self.ui.ScrollView)
  else
    function self.shopTypeTableView.reloadFinishCallback()
      self.shopTypeTableView.reloadFinishCallback = nil
      
      self:PlayTableViewFadeInAnim(self.ui.ScrollView)
    end
  end
end

function MainShopView:_GetShopTypeList()
  local allList = ShopExtModel.Instance:GetMainShopTypeList(true)
  local multiGroups = MainShopDataUtils.GetMultiUIGroups()
  local childToParentMap = {}
  for parentTypeTag, group in pairs(multiGroups) do
    for _, childTypeTag in ipairs(group) do
      childToParentMap[childTypeTag] = parentTypeTag
    end
  end
  local displayTypeTagSet = {}
  local displayTypeTagList = {}
  for _, shopTypeTid in ipairs(allList) do
    local typeTag = ShopExtModel.Instance:GetShopTypeTag(shopTypeTid)
    local displayTypeTag = childToParentMap[typeTag] or typeTag
    if not displayTypeTagSet[displayTypeTag] then
      displayTypeTagSet[displayTypeTag] = true
      table.insert(displayTypeTagList, displayTypeTag)
    end
  end
  table.sort(displayTypeTagList, function(a, b)
    local aUnlockWeight = MainShopDataUtils.GetFeatrueUnlockByMainShopTypeTag(a) and 1 or 0
    local bUnlockWeight = MainShopDataUtils.GetFeatrueUnlockByMainShopTypeTag(b) and 1 or 0
    local aCfg = MainShopDataUtils.GetShopTypeCfgByTypeTag(a)
    local bCfg = MainShopDataUtils.GetShopTypeCfgByTypeTag(b)
    local aBaseSortId = aCfg and aCfg.BaseSortID or 0
    local bBaseSortId = bCfg and bCfg.BaseSortID or 0
    if aUnlockWeight ~= bUnlockWeight then
      return aUnlockWeight > bUnlockWeight
    end
    return aBaseSortId < bBaseSortId
  end)
  local result = {}
  for _, typeTag in ipairs(displayTypeTagList) do
    local shopTypeTid = MainShopDataUtils.GetShopTypeIDByTag(typeTag)
    if shopTypeTid then
      table.insert(result, shopTypeTid)
    end
  end
  return result
end

function MainShopView:_GetRelativeUIInfo(shopType)
  local info = self.shopTypeRelativeUIInfos[shopType]
  if info then
    return info
  end
  local parentTypeTag = self:_GetParentTypeTag(shopType)
  if parentTypeTag then
    info = self.shopTypeRelativeUIInfos[parentTypeTag]
    if info then
      return info
    end
  end
  return {
    relativeUI = self.ui.ScrollView_Bag_Material
  }
end

function MainShopView:_SetCurSelectShopType(shopTypeTid)
  if not shopTypeTid then
    return
  end
  self.curShopTypeTid = shopTypeTid
  self.curShopTypeTag = ShopExtModel.Instance:GetShopTypeTag(self.curShopTypeTid)
  MainShopModel.Instance:SetCurShopType(self.curShopTypeTag)
end

function MainShopView:_OnTabSelected(typeTag)
  if not typeTag then
    return
  end
  if typeTag == MainShopTypeTag.ChangeShop and Illustrates[self.curShopTypeTag] then
    return
  end
  local targetTypeTag = self:_ResolveRealShopTypeTag(typeTag)
  if targetTypeTag == self.curShopTypeTag then
    return
  end
  local shopTypeTid = MainShopDataUtils.GetShopTypeIDByTag(targetTypeTag)
  if not shopTypeTid then
    return
  end
  self:_SetCurSelectShopType(shopTypeTid)
  RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.Shop, RedPointDataUtils.RedAttrType.IsNew, MainShopDataUtils.GetShopRealType(targetTypeTag))
  if targetTypeTag == MainShopTypeTag.MoonCard then
    RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.MonthCardExpire, "red")
  end
  if targetTypeTag ~= MainShopTypeTag.LimitedTimeGiftBox then
    UIManager.Instance:CloseByUrl(Urls.MainShopLimitView)
  else
    self:_OpenLimitedTimeGiftBox()
  end
  self:_RefreshView()
  self:_ResetGoodsTableViewToTop()
  self:_ResetGiftBagTableViewToTop()
end

function MainShopView:_OnSelectShopTypeChanged(shopTypeTag)
  if not shopTypeTag then
    return
  end
  local targetTypeTag = self:_ResolveRealShopTypeTag(shopTypeTag)
  local shopTypeTid = MainShopDataUtils.GetShopTypeIDByTag(targetTypeTag)
  if not shopTypeTid or shopTypeTid == self.curShopTypeTid then
    return
  end
  self:_SetCurSelectShopType(shopTypeTid)
  RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.Shop, RedPointDataUtils.RedAttrType.IsNew, shopTypeTid)
  if self.curShopTypeTag == MainShopTypeTag.MoonCard then
    RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.MonthCardExpire, "red")
  end
  if self.curShopTypeTag ~= MainShopTypeTag.LimitedTimeGiftBox then
    UIManager.Instance:CloseByUrl(Urls.MainShopLimitView)
  end
  self:_RefreshView()
  self:_ResetGoodsTableViewToTop()
  self:_ResetGiftBagTableViewToTop()
end

function MainShopView:_ResolveRealShopTypeTag(typeTag)
  local multiGroups = MainShopDataUtils.GetMultiUIGroups()
  local childList = multiGroups[typeTag]
  if not childList then
    return typeTag
  end
  for _, childTypeTag in ipairs(childList) do
    local childTid = MainShopDataUtils.GetShopTypeIDByTag(childTypeTag)
    if childTid and MainShopDataUtils.GetFeatrueUnlockByMainShopTypeTag(childTypeTag) and MainShopDataUtils.GetShopDataByTag(childTypeTag) then
      return childTypeTag
    end
  end
  return typeTag
end

function MainShopView:_ResolveRealShopTypeTid(shopTypeTid)
  if not shopTypeTid then
    return nil
  end
  local typeTag = ShopExtModel.Instance:GetShopTypeTag(shopTypeTid)
  local realTypeTag = self:_ResolveRealShopTypeTag(typeTag)
  return MainShopDataUtils.GetShopTypeIDByTag(realTypeTag)
end

function MainShopView:_GetParentTypeTag(typeTag)
  local multiGroups = MainShopDataUtils.GetMultiUIGroups()
  for parentTypeTag, group in pairs(multiGroups) do
    for _, childTypeTag in ipairs(group) do
      if childTypeTag == typeTag then
        return parentTypeTag
      end
    end
  end
  return nil
end

function MainShopView:_InitMultiTabs()
  if not self.ui.Toggle_Sub1 then
    return
  end
  self.multiTabToggleNodes = {}
  self.multiTabLineNodes = {}
  for i = 1, 5 do
    local toggleNode = self.ui["Toggle_Sub" .. i]
    if toggleNode then
      local toggleGo = self:_GetGameObjectFromUIRes(toggleNode)
      if not IsNil(toggleGo) then
        self.multiTabToggleNodes[i] = toggleGo
        self:AddZ1ToggleValueChangedListener(toggleGo, System.bind(self._OnMultiToggleValueChanged, self, i))
      end
    end
    local lineNode = self.ui["Toggle_Line" .. i]
    if lineNode then
      self.multiTabLineNodes[i] = self:_GetGameObjectFromUIRes(lineNode)
    end
  end
end

function MainShopView:_RefreshMultiTabs()
  if not self.ui.Group_Shop_Toggle or not self.ui.Toggle_Sub1 then
    return
  end
  local curParentTypeTag = self:_GetParentTypeTag(self.curShopTypeTag)
  local childList = curParentTypeTag and MainShopDataUtils.GetMultiUIGroups()[curParentTypeTag]
  local visible = nil ~= childList and #childList > 0
  self:_SetNodeActive(self.ui.Group_Shop_Toggle, visible)
  if not visible then
    return
  end
  local curIndex = 1
  for index, childTypeTag in ipairs(childList) do
    if childTypeTag == self.curShopTypeTag then
      curIndex = index
      break
    end
  end
  for index, toggleNode in ipairs(self.multiTabToggleNodes) do
    local childTypeTag = childList[index]
    local hasChild = nil ~= childTypeTag
    self:_SetNodeActive(toggleNode, hasChild)
    if hasChild then
      local shopTypeTid = MainShopDataUtils.GetShopTypeIDByTag(childTypeTag)
      local childCfg = shopTypeTid and MainShopDataUtils.GetShopTypeCfg(shopTypeTid)
      if childCfg then
        self:_SetMultiTabToggleContent(toggleNode, childCfg)
      end
      self:SetZ1Toggle(toggleNode, index == curIndex, true)
      self:SetZ1ToggleInteractable(toggleNode, true)
      local unlocked = MainShopDataUtils.GetFeatrueUnlockByMainShopTypeTag(childTypeTag)
      if not MainShopDataUtils.IsShopInOpenTime(shopTypeTid) then
        unlocked = false
      end
      self:SetZ1ToggleUnlock(toggleNode, unlocked)
      self:_BindMultiTabRedDot(toggleNode, shopTypeTid)
    end
    local lineNode = self.multiTabLineNodes[index]
    if lineNode then
      self:_SetNodeActive(lineNode, hasChild and index < #childList)
    end
  end
end

function MainShopView:_BindMultiTabRedDot(toggleNode, shopTypeTid)
  if not shopTypeTid then
    return
  end
  local toggleGo = self:_GetGameObjectFromUIRes(toggleNode)
  if IsNil(toggleGo) then
    return
  end
  local redDotTf = DeepFindChild(toggleGo.transform, "Com_RedDot")
  if IsNil(redDotTf) then
    return
  end
  local shopTypeConfig = ShopExtModel.Instance:GetShopTypeConfig(shopTypeTid)
  local typeTag = shopTypeConfig and shopTypeConfig.TypeTag
  self:AddViewComponentOnce(redDotTf.gameObject, UICompRedDot, nil, nil, function()
    return typeTag and RedPointDataUtils.GetShopTagRedData(typeTag)
  end)
end

function MainShopView:_SetMultiTabToggleContent(toggleRes, childCfg)
  local shopName = childCfg.ShopName and LT.Text(childCfg.ShopName) or ""
  local toggleGo = self:_GetGameObjectFromUIRes(toggleRes)
  self:_SetMultiTabToggleTextByDeepFind(toggleGo, "Text_Toggle_Normal", shopName)
  self:_SetMultiTabToggleTextByDeepFind(toggleGo, "Text_Toggle_Select", shopName)
  self:_SetMultiTabToggleImageByDeepFind(toggleGo, "Image_Icon_Toggle_Normal", childCfg.IconNormal)
  self:_SetMultiTabToggleImageByDeepFind(toggleGo, "Image_Icon_Toggle_Select", childCfg.IconSelect)
end

function MainShopView:_SetMultiTabToggleTextByDeepFind(toggleGo, childName, text)
  if IsNil(toggleGo) or IsNil(toggleGo.transform) then
    return
  end
  local textTf = DeepFindChild(toggleGo.transform, childName)
  if IsNil(textTf) then
    return
  end
  local textGo = textTf.gameObject
  local wasActive = textGo.activeSelf
  textGo:SetActive(true)
  self:SetText(textGo, text)
  textGo:SetActive(wasActive)
end

function MainShopView:_SetMultiTabToggleImageByDeepFind(toggleGo, childName, imagePath)
  if IsNil(toggleGo) or IsNil(toggleGo.transform) then
    return
  end
  local imageTf = DeepFindChild(toggleGo.transform, childName)
  if IsNil(imageTf) then
    return
  end
  self:SetImage(imageTf.gameObject, imagePath)
end

function MainShopView:_OnMultiToggleValueChanged(index, isOn)
  if not isOn then
    return
  end
  local curParentTypeTag = self:_GetParentTypeTag(self.curShopTypeTag)
  if not curParentTypeTag then
    return
  end
  local childList = MainShopDataUtils.GetMultiUIGroups()[curParentTypeTag]
  local childTypeTag = childList and childList[index]
  if not childTypeTag then
    return
  end
  if childTypeTag == self.curShopTypeTag then
    return
  end
  local shopTypeTid = MainShopDataUtils.GetShopTypeIDByTag(childTypeTag)
  if not shopTypeTid then
    return
  end
  if not (MainShopDataUtils.GetFeatrueUnlockByMainShopTypeTag(childTypeTag) and MainShopDataUtils.GetShopDataByTag(childTypeTag)) or not MainShopDataUtils.IsShopInOpenTime(shopTypeTid) then
    local revertIndex = 1
    for i, tag in ipairs(childList) do
      if tag == self.curShopTypeTag then
        revertIndex = i
        break
      end
    end
    local revertToggleNode = self.multiTabToggleNodes[revertIndex]
    if not IsNil(revertToggleNode) then
      self:SetZ1Toggle(revertToggleNode, true, true)
    end
    local lockTip = MainShopDataUtils.GetShopLockTipByMainShopTypeTag(childTypeTag)
    if lockTip then
      Alert.ShowStr(lockTip)
    else
      Alert.Show(10207)
    end
    return
  end
  self:_SetCurSelectShopType(shopTypeTid)
  RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.Shop, RedPointDataUtils.RedAttrType.IsNew, MainShopDataUtils.GetShopRealType(childTypeTag))
  self:_RefreshView()
  self:_ResetGoodsTableViewToTop()
  self:_ResetGiftBagTableViewToTop()
end

function MainShopView:_OnShopTypeGroupChanged(groupIndex)
  self.curShopTypeGroup = groupIndex
  self:_RefreshTabTableView(true)
end

function MainShopView:_OpenLimitedTimeGiftBox()
  if UIManager.Instance:GetWindow(Urls.MainShopLimitView) then
    return
  end
  local popupList = self:_GetLimitGiftBoxActivityList()
  if 0 == #popupList then
    return
  end
  UIManager.Instance:Reopen(Urls.MainShopLimitView, popupList)
end

function MainShopView:_GetLimitGiftBoxActivityList()
  local popupList = ActivityManager.Instance.model:GetPopupLimitGiftActivityList()
  if #popupList > 0 then
    self._limitGiftBoxActivityList = popupList
  end
  return self._limitGiftBoxActivityList or {}
end

function MainShopView:_OnUpdateShopGoodsList(shopTypeTid)
  if not shopTypeTid or shopTypeTid ~= self.curShopTypeTid then
    return
  end
  self:_RefreshView()
end

function MainShopView:_OnItemChanged(items)
  if not items or type(items) ~= "table" then
    return
  end
  local needRefreshView = false
  for _, item in pairs(items) do
    if table.contains(self.currencyList or {}, item.tid) then
      needRefreshView = true
      break
    end
  end
  if not needRefreshView then
    return
  end
  self:_RefreshView()
end

function MainShopView:_OnMainShopUpdateEvent()
  self:_RefreshView()
end

function MainShopView:_RefreshRelativeUIVisible()
  local relativeUIInfo = self:_GetRelativeUIInfo(self.curShopTypeTag)
  local curRelativeUI = relativeUIInfo.relativeUI
  for _, info in pairs(self.shopTypeRelativeUIInfos) do
    if info.relativeUI then
      self:_SetNodeActive(info.relativeUI, false)
    end
  end
  self:_SetNodeActive(self.ui.ScrollView_Bag_Material, false)
  self:_SetNodeActive(self.ui.ScrollView_Multi_Bag, false)
  if curRelativeUI then
    self:_SetNodeActive(curRelativeUI, true)
  end
end

function MainShopView:_RefreshView()
  self:_RefreshCurrencyList()
  self:_RefreshCountdownUI()
  self:_RefreshMultiTabs()
  self:_RefreshRelativeUIVisible()
  self:_RefreshOnekeyPurchaseButton()
  self:_RefreshQuestionButtonVisible()
  local shopTypeTag = self.curShopTypeTag
  local relativeUIInfo = self:_GetRelativeUIInfo(shopTypeTag)
  if relativeUIInfo.refreshFunc then
    relativeUIInfo.refreshFunc()
    return
  end
  self:_RefreshGoodsTableView(true)
end

function MainShopView:_RefreshCurrencyList()
  self.currencyList = self:_GetCurrencyList()
  self:AddViewComponentOnce(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, self.currencyList, nil, nil, nil, System.fn(self, self._IsNearPriceCurrency))
end

function MainShopView:_IsNearPriceCurrency(tid)
  local goodsList = MainShopDataUtils.GetShopItemList(self.curShopTypeTag) or {}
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

function MainShopView:_GetCurrencyList()
  local shopTypeConfig = ShopExtModel.Instance:GetShopTypeConfig(self.curShopTypeTid)
  return shopTypeConfig and shopTypeConfig.ShowMoney or {}
end

function MainShopView:_RefreshCountdownUI()
  local shopData = MainShopDataUtils.GetShopData(self.curShopTypeTid)
  local hasCloseTime = shopData and (shopData.closeTs or 0) > 0
  local isGoldShop = self.curShopTypeTag == MainShopTypeTag.GoldShop
  if not IsNil(self.ui.UI_Common_Btn_Type1) then
    self.ui.UI_Common_Btn_Type1:SetActive(false)
  end
  if not IsNil(self.ui.Group_CloseTime) then
    self.ui.Group_CloseTime:SetActive(hasCloseTime and not isGoldShop)
  end
  if hasCloseTime then
    local closeTs = shopData.closeTs or 0
    self:_BindCloseTimer(closeTs)
  end
end

function MainShopView:_BindCloseTimer(closeTs)
  self:_CloseTimerFixUpdate(closeTs)
  self:ClearTimer(self.ui.Text_CloseTime)
  if closeTs <= 0 then
    return
  end
  local closeTimer = self:BindTimer(1, -1, System.bind(self._CloseTimerFixUpdate, self, closeTs))
  self.textObj2TimerMap[self.ui.Text_CloseTime] = closeTimer
end

function MainShopView:_CloseTimerFixUpdate(closeTs)
  local timeText = ""
  local countdown = closeTs - TimeUtils.GetServerTime()
  if countdown > 0 then
    timeText = TimeUtils.ActivityCountDownFormat(countdown)
  else
    self:ClearTimer(self.ui.Text_CloseTime)
  end
  self:SetText(self.ui.Text_CloseTime, timeText)
end

function MainShopView:ClearTimer(textObj)
  if textObj and self.textObj2TimerMap[textObj] then
    self:StopTimer(self.textObj2TimerMap[textObj])
    self.textObj2TimerMap[textObj] = nil
    return
  end
  for obj, timerId in pairs(self.textObj2TimerMap or {}) do
    self:StopTimer(timerId)
    self.textObj2TimerMap[obj] = nil
  end
end

function MainShopView:_RefreshMonthCardUI()
  local monthCardData = ShopExtModel.Instance:GetMonthCardData(CommonDefine.MonthCardType.Diamond)
  if not monthCardData then
    return
  end
  local state = monthCardData.state
  local isInEffect = state == CommonDefine.MonthCardState.InEffect
  self:_SetNodeActive(self.ui.Group_Effecting, isInEffect)
  self:_SetNodeActive(self.ui.Group_Expired, false)
  self:_SetNodeActive(self.ui.Text_C_Today, monthCardData.rewardsReceivedState == CommonDefine.RewardState.Received)
  local tipCfg = DT.PanelText.UI_Recharge_Panel_Main_Text_C_RewardTip1
  if tipCfg then
    local tipTf = DeepFindChild(self.ui.Group_Card.transform, "Text_C_RewardTip1")
    if tipTf then
      self:SetText(tipTf.gameObject, LT.Text(tipCfg.Content))
    end
  end
  self:_RefreshMonthCardCountdown(monthCardData.expiredTimestamp)
  self:_RefreshMonthCardRewards()
  self:_RefreshMonthCardPrice()
  self:SetButtonState(self.ui.Btn_Buy_Moon_Card, CommonDefine.BtnType.Normal)
  self:SetButtonText(self.ui.Btn_Buy_Moon_Card, LT.Text("Shop_Buy_Btn"))
end

function MainShopView:_RefreshMonthCardCountdown(expiredTimestamp)
  self:_ClearMonthCardTimer()
  local countdown = expiredTimestamp - TimeUtils.GetServerTime()
  self:_SetMonthCardCountdown(countdown)
  if countdown <= 0 then
    return
  end
  self.monthCardTimer = self:BindTimer(1, -1, function()
    countdown = countdown - 1
    self:_SetMonthCardCountdown(countdown)
    if countdown <= 0 then
      self:_ClearMonthCardTimer()
    end
  end)
end

function MainShopView:_SetMonthCardCountdown(countdown)
  local remainingDays = 0
  if countdown > 0 then
    remainingDays = TimeUtils.SecsToDays(countdown)
  end
  local code = DT.ColorConfig.MonthCard and DT.ColorConfig.MonthCard.Light or "FFFFFF"
  local str = string.format("<color=%s>%s</color>", code, remainingDays)
  self:SetText(self.ui.Text_Effecting, LT.Textf("MonthCardLeftDaysText", str))
end

function MainShopView:_RefreshMonthCardRewards()
  local itemInfo = MainShopDataUtils.GetMonthCardItemInfo()
  if not itemInfo then
    return
  end
  local buyItemCfg = DT.Item[itemInfo.buyItem.tid]
  if buyItemCfg then
    self:SetText(self.ui.Text_Get1_Name, ItemNumUtils.GetNameStr(LT.Text(buyItemCfg.Name)))
    self:SetText(self.ui.Text_Get1_Num, ItemNumUtils.GetStr(itemInfo.buyItem.count))
    self:SetImage(self.ui.Image_Get1_Icon, buyItemCfg.Icon)
  end
  local dailyItemCfg = DT.Item[itemInfo.dailyItem.tid]
  if dailyItemCfg then
    self:SetText(self.ui.Text_Get2_Name, ItemNumUtils.GetNameStr(LT.Text(dailyItemCfg.Name)))
    self:SetText(self.ui.Text_Get2_Num, ItemNumUtils.GetStr(itemInfo.dailyItem.count))
    self:SetImage(self.ui.Image_Get2_Icon, dailyItemCfg.Icon)
  end
end

function MainShopView:_RefreshMonthCardPrice()
  local priceCfg = DT.Constant.MonthlyCardPrice and DT.Constant.MonthlyCardPrice.Data
  if not priceCfg then
    return
  end
  local currencyCfg = DT.Item[priceCfg[1]]
  if currencyCfg then
    self:SetImage(self.ui.Image_Awaker_Icon_2, currencyCfg.Icon)
  end
  self:SetText(self.ui.Text_Awaker_Ten, ItemNumUtils.GetStr(priceCfg[2]))
end

function MainShopView:_PurchaseMonthCard()
  local monthCardData = ShopExtModel.Instance:GetMonthCardData(CommonDefine.MonthCardType.Diamond)
  local expiredTimestamp = monthCardData and monthCardData.expiredTimestamp or 0
  local remainingSecs = expiredTimestamp - TimeUtils.GetServerTime()
  local remainingDays = 0
  if remainingSecs > 0 then
    remainingDays = TimeUtils.SecsToDays(remainingSecs)
  end
  local daysLimit = DT.GetConstant("MonthlyCardBuyLimit")
  if remainingDays >= daysLimit then
    local tipCfg = DT.TipsType[10634]
    local desc = tipCfg and LT.Textf(tipCfg.Desc, daysLimit) or ""
    Alert.Show(10634, nil, nil, nil, desc)
    return
  end
  local priceCfg = DT.Constant.MonthlyCardPrice and DT.Constant.MonthlyCardPrice.Data
  if not priceCfg then
    return
  end
  local totalCurrency = ItemDataUtils.GetItemNum(priceCfg[1]) or 0
  if totalCurrency < priceCfg[2] then
    Alert.SetMaskClickClose(true)
    Alert.Show(10635, nil, function()
      ChargeController.Instance:OpenChargeView()
    end)
    return
  end
  Alert.ShowPayMoneyBuyConfirm(priceCfg[2], function()
    MainShopDataUtils.PurchaseMonthCard(function()
      local itemInfo = MainShopDataUtils.GetMonthCardItemInfo()
      if not itemInfo then
        return
      end
      ItemDataUtils.ShowItemGain({
        {
          tid = itemInfo.buyItem.tid,
          changedNum = itemInfo.buyItem.count
        }
      }, function()
        self:_ShowMonthCardReceiveRewardsPanel()
      end)
    end, CommonDefine.MonthCardType.Diamond)
  end)
  local costData = {
    tid = CommonDefine.CurrencyType.PayMoney,
    num = priceCfg[2]
  }
  Alert.ShowCoin({
    CommonDefine.CurrencyType.PayMoney
  }, true, costData)
end

function MainShopView:_ShowMonthCardReceiveRewardsPanel()
  ShopExtModel.Instance:RequestMonthCardInfo(CommonDefine.MonthCardType.Diamond, function()
    local monthCardData = ShopExtModel.Instance:GetMonthCardData(CommonDefine.MonthCardType.Diamond)
    if not monthCardData then
      return
    end
    if monthCardData.rewardsReceivedState == CommonDefine.RewardState.Available then
      UIManager.Instance:Reopen(Urls.MainShopMonthCardRewardView, monthCardData.expiredTimestamp, function()
        MainShopDataUtils.ReceiveRewards(function()
          local itemInfo = MainShopDataUtils.GetMonthCardItemInfo()
          if not itemInfo then
            return
          end
          ItemDataUtils.ShowItemGain({
            {
              tid = itemInfo.dailyItem.tid,
              changedNum = itemInfo.dailyItem.count
            }
          })
        end)
      end)
    end
  end)
end

function MainShopView:_ClearMonthCardTimer()
  if self.monthCardTimer then
    self:StopTimer(self.monthCardTimer)
    self.monthCardTimer = nil
  end
end

function MainShopView:_OpenMonthCard()
  if self.uiAnimationController then
    self.uiAnimationController:PlayState("UI_Recharge_Panel_Main_Card_Open")
  end
end

function MainShopView:_RefreshBattlePassUI()
  if self.ui.UI_Recharge_Instructions and self.binder then
    self.binder:UpdateLocalizedTextAndResouce(self.ui.UI_Recharge_Instructions)
  end
  local countDown = BattlePassDataUtils.GetEndCountDown()
  self:SetText(self.ui.Text_Battle_Pass_Time, countDown or "")
end

function MainShopView:_OpenBattlePassReview()
end

function MainShopView:_OnClickBattlePassBtn()
  local startCountDown = BattlePassDataUtils.GetStartCountDown()
  if startCountDown then
    Alert.ShowStr(LT.Text(startCountDown))
    return
  end
  BattlePassDataUtils.OpenBattlePassPanel()
end

function MainShopView:_RefreshOnekeyPurchaseButton()
  local showBtn = table.contains(QuickBuyShopTypes, self.curShopTypeTag)
  local btn = self:_GetOnekeyPurchaseButton()
  if not IsNil(btn) then
    self:_SetNodeActive(btn, showBtn)
  end
end

function MainShopView:_OnClickOnekeyPurchase()
  local shopDataList = MainShopDataUtils.GetShopItemList(self.curShopTypeTag, true) or {}
  local canBuyList = {}
  for _, shopItemData in pairs(shopDataList) do
    if not MainShopDataUtils.GetShopItemLockedReason(shopItemData.tid) and shopItemData.maxBuyCount and MainShopDataUtils.GetGoodRemaining(shopItemData) > 0 and not MainShopDataUtils.IsExcludeFromOneKeyBuy(shopItemData) then
      table.insert(canBuyList, shopItemData)
    end
  end
  MainShopController.Instance:OpenShopOneKeyPurchaseView(canBuyList, self.curShopTypeTid)
end

function MainShopView:_RefreshQuestionButtonVisible()
  if IsNil(self.ui.UI_Common_Btn_Question) then
    return
  end
  local showBtn = Illustrates[self.curShopTypeTag] ~= nil
  self:_SetNodeActive(self.ui.UI_Common_Btn_Question, showBtn)
end

function MainShopView:_OnClickQuestionButton()
  local illustrateKey = Illustrates[self.curShopTypeTag]
  if not illustrateKey then
    return
  end
  PlayerDataUtils.OpenIllustrate(nil, LT.Text(illustrateKey))
end

return MainShopView
