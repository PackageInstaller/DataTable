local originColor = "#FFFFFF"
local notEnoughColor
local NOT_ENOUGHT_COLOR_KEY = "Shop3"
local WorldStageNewShopView, Super = NewClass("WorldStageNewShopView", BaseView)
WorldStageNewShopView.uiResCls = UI_Dbgcopy_Panel_ActionResource

function WorldStageNewShopView:ctor(shopUid, callback, gearItemType, shopName)
  Super.ctor(self)
  self._shopUid = shopUid
  self._shopName = shopName
  self._callback = callback
  self._gearItemType = gearItemType
  self._saleCards = {}
  self._relieveCardInfos = {}
  self._relics = {}
  self._enchants = {}
  self._relicComp = {}
  self._enchantComp = {}
  self._shopData = ShopDataUtils.GetShopData(shopUid)
  notEnoughColor = StrUtils.GetWordsEffectColor(DT.WordsEffectConfig[NOT_ENOUGHT_COLOR_KEY])
end

function WorldStageNewShopView:OnBuildView()
  Super.OnBuildView(self)
end

function WorldStageNewShopView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.OnWorldStageShopPurchased, System.fn(self, self._OnShopPurchased))
end

function WorldStageNewShopView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Blackseal, System.fn(self, self._SellCard))
  self:AddButtonClickListener(self.ui.Btn_Awaken, System.fn(self, self._AwakeRole))
  self:AddButtonClickListener(self.ui.Btn_Flushed, System.fn(self, self._OnRefresh))
  self:AddButtonClickListener(self.ui.Btn_Closure, System.fn(self, self._Close))
end

function WorldStageNewShopView:OnEnterView()
  Super.OnEnterView(self)
  self:_SetShopData()
  self:_RefreshShopInfo()
  self:_CreateShop()
  BarrierDataUtils.SetTopInfoShow(true, true, true)
  WorldStageUtils.BindCommonBtnVibesMVC(self, self.ui.UI_Common_Btn_Vibes, self._shopUid)
end

function WorldStageNewShopView:OnExitView()
  Super.OnExitView(self)
  EventMgr.Instance.GuideEvent:Dispatch(CommonDefine.GuideEvent.GuideCloseShop)
end

function WorldStageNewShopView:_SetShopData()
  local relics = {}
  local relieveCardInfos = {}
  local saleCards = {}
  local enchants = {}
  local relicSlot = {
    [1] = 2,
    [2] = 3,
    [3] = 4
  }
  local enchantSlot = {
    [1] = 1
  }
  for _, value in pairs(self._shopData.ShopArray) do
    if value.type == CommonDefine.WorldStageShopItemType.Relic then
      local tmpSlot = relicSlot[#relics + 1]
      if tmpSlot then
        table.insert(relics, {
          uid = value.uid,
          tid = value.tid,
          slot = tmpSlot,
          price = value.price
        })
      end
    elseif value.type == CommonDefine.WorldStageShopItemType.Enchant then
      local tmpSlot = enchantSlot[#enchants + 1]
      if tmpSlot then
        table.insert(enchants, {
          uid = value.uid,
          tid = value.tid,
          slot = tmpSlot,
          price = value.price
        })
      end
    elseif value.type == CommonDefine.WorldStageShopItemType.SaleCard and value.notSale ~= true then
      table.insert(saleCards, value)
    elseif value.type == CommonDefine.WorldStageShopItemType.RelieveAbCard then
      table.insert(relieveCardInfos, {
        configId = value.tid,
        uid = value.uid
      })
    end
  end
  self._saleCards = saleCards
  self._relics = relics
  self._enchants = enchants
  relieveCardInfos = CardDataUtils.SortCardsByActorOrder(relieveCardInfos)
  for i = #relieveCardInfos, 1, -1 do
    local uid = relieveCardInfos[i].uid
    local lock = CardDataUtils.GetCardInfo(uid).lock
    if not lock then
      table.remove(relieveCardInfos, i)
    end
  end
  self._relieveCardInfos = relieveCardInfos
end

function WorldStageNewShopView:_RefreshShopInfo()
  self:SetText(self.ui.Text_Title, LT.Text(self._shopName))
  self:SetText(self.ui.Text_Sell, LT.Text("StoreSellCard"))
  self:SetText(self.ui.Text_Awaken, LT.Text("StoreAwakerAwake"))
  local cost = self._shopData.RelieveCardPrice
  local have = DataCenter.playerData.DMoney.gold or 0
  if have < math.abs(cost) then
    self:SetTextColorByHtml(self.ui.Text_Number, notEnoughColor)
  else
    self:SetTextColorByHtml(self.ui.Text_Number, originColor)
  end
  self:SetText(self.ui.Text_Number, LT.Text(string.format("%s%s", cost, LT.Text("PhiloStone"))))
  self:SetText(self.ui.Text_Flushed, LT.Textf("StoreRenewButton", self._shopData.refreshCount, self._shopData.maxRefreshCount or 1))
  local refreshPrice = self._shopData.refreshPrice or 0
  local ownNum = DataCenter.playerData.DMoney.gold or 0
  if refreshPrice > ownNum then
    self:SetText(self.ui.Text_IconNum, self:GetColorText(refreshPrice, NOT_ENOUGHT_COLOR_KEY))
  else
    self:SetText(self.ui.Text_IconNum, tostring(refreshPrice))
  end
  self:SetImage(self.ui.Image_Awaken_Icon, DT.GetOriginalConstant("PhiloStone")[2])
  self.ui.Image_Mask:SetActive(self._shopData.SaleCardCount <= 0)
  self.ui.Image_Sellout:SetActive(self._shopData.RelieveCardCount <= 0)
  self.ui.Image_Currency:SetActive((self._shopData.refreshPrice or 0) > 0 and self._shopData.maxRefreshCount > 0)
  self.ui.Btn_Flushed:SetActive(self._shopData.maxRefreshCount > 0)
end

function WorldStageNewShopView:_CreateShop()
  local MaxRelicGoodsNum = 5
  for i = 1, MaxRelicGoodsNum do
    if self.ui["Goods_" .. i] then
      self.ui["Goods_" .. i]:SetActive(false)
      self:RemoveViewComponentOnce(self.ui["Goods_" .. i], WorldStageShopItem)
    end
  end
  self._relicComp = {}
  self._enchantComp = {}
  for index, value in ipairs(self._relics) do
    local node = self.ui["Goods_" .. value.slot]
    node:SetActive(true)
    local itemData = {
      tid = value.tid,
      uid = value.uid,
      type = CommonDefine.WorldStageShopItemType.Relic,
      callback = function(uid)
        self:_ClickRelicItem(uid)
      end
    }
    self._relicComp[index] = self:AddViewComponent(node, WorldStageShopItem, itemData)
  end
  for index, value in ipairs(self._enchants) do
    local node = self.ui["Goods_" .. value.slot]
    node:SetActive(true)
    local itemData = {
      tid = value.tid,
      uid = value.uid,
      type = CommonDefine.WorldStageShopItemType.Enchant,
      callback = function(uid)
        self:_ClickEnchantItem(uid)
      end
    }
    self._enchantComp[index] = self:AddViewComponent(node, WorldStageShopItem, itemData)
  end
end

function WorldStageNewShopView:_SellCard()
  if self._shopData.SaleCardCount <= 0 then
    Alert.ShowStr(LT.Text("StoreReleaseTimesOut"))
    return
  end
  self:_SetShopData()
  local showCards = {}
  for _, value in ipairs(self._saleCards) do
    table.insert(showCards, value)
  end
  local langInfo = {
    title = LT.Text("StoreSellCardTitle"),
    confirm = LT.Text("StoreSellCardConfirm"),
    cancel = LT.Text("StoreSellCardCancel"),
    costItemId = nil,
    forbidClose = false,
    cost = nil,
    cardSelectPanelType = CommonDefine.CardSelectPanelType.sellCard
  }
  
  local function confirmCallback(uid)
    if not CardDataUtils.GetCardInfo(uid) then
      return
    end
    self._shopData.SaleCardCount = self._shopData.SaleCardCount - 1
    ShopDataUtils.BuyShopItem(uid, System.fn(self, self._OnShopPurchased), CommonDefine.WorldStageShopItemType.SaleCard)
    Alert.ShowStr(LT.Text("SaleSuccessful"))
  end
  
  UIManager.Instance:Reopen(Urls.WorldStageShopCardView, showCards, langInfo, confirmCallback)
end

function WorldStageNewShopView:_AwakeRole()
  if self._shopData.RelieveCardCount <= 0 then
    Alert.ShowStr(LT.Text("StoreReleaseTimesOut"))
    return
  end
  local haveMoney = DataCenter.playerData.DMoney.gold or 0
  if haveMoney < self._shopData.RelieveCardPrice then
    Alert.ShowStr(LT.Text("StorePhiloStoneLack"))
    return
  end
  if #self._relieveCardInfos <= 0 then
    Alert.ShowStr(LT.Text("StoreReleaseNoAwaker"))
    return
  end
  self:_SetShopData()
  
  local function confirmCallback(uid)
    self._shopData.RelieveCardCount = 0
    ShopDataUtils.BuyShopItem(uid, System.fn(self, self._OnShopPurchased), CommonDefine.WorldStageShopItemType.RelieveAbCard)
  end
  
  UIManager.Instance:Reopen(Urls.CardUnlockAbPanel, self._relieveCardInfos, confirmCallback, {
    price = self._shopData.RelieveCardPrice,
    cardType = 1
  })
end

function WorldStageNewShopView:_OnRefresh()
  if self._shopData.refreshCount <= 0 then
    Alert.ShowStr(LT.Text("StoreReleaseTimesOut"))
    return
  end
  Alert.SetMaskClickClose(true)
  Alert.Show(20009, nil, function()
    local refreshPrice = self._shopData.refreshPrice or 0
    local ownNum = DataCenter.playerData.DMoney.gold or 0
    if refreshPrice > ownNum then
      Alert.Show(10320)
      return
    end
    WorldstageReqUtils.ReqOnShopRefresh(nil, function()
      self:_OnShopPurchased()
      self:_CreateShop()
    end)
  end, LT.Text(DT.TipsType[20009].Title) or "", nil, "")
end

function WorldStageNewShopView:_ClickRelicItem(uid)
  WorldStageShopUtils.OnClickRelicGoods(uid)
end

function WorldStageNewShopView:_ClickEnchantItem(uid)
  WorldStageShopUtils.OnClickEnchantGoods(uid)
end

function WorldStageNewShopView:_Close()
  if not self:_IsCanCloseInZeroChapter() then
    Alert.Show(10536)
    return
  end
  BarrierDataUtils.SetTopInfoLastShow()
  Super.Close(self)
  if self._callback then
    self._callback()
  end
end

function WorldStageNewShopView:_IsCanCloseInZeroChapter()
  if IntroductionDataUtils.IsFinish() then
    return true
  end
  local relics = self._relics or {}
  if 1 == #relics then
    local relic = relics[1]
    local item = ShopDataUtils.GetShopItem(relic.uid)
    if not item.use and 1 ~= item.use then
      return false
    end
  end
  return true
end

function WorldStageNewShopView:_OnShopPurchased()
  self._shopData = ShopDataUtils.GetShopData(self._shopUid)
  self:_SetShopData()
  self:_RefreshShopInfo()
  self:_RefreshShopItems()
end

function WorldStageNewShopView:_RefreshShopItems()
  for _, comp in ipairs(self._relicComp) do
    comp:Refresh()
  end
  for _, comp in ipairs(self._enchantComp) do
    comp:Refresh()
  end
end

return WorldStageNewShopView
