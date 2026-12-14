local MainShopDailyFreeGiftBagItem, Super = NewViewComponent("MainShopDailyFreeGiftBagItem", MainShopGiftBagItem)

function MainShopDailyFreeGiftBagItem:ctor(uiNode, view, data, buyFunc)
  Super.ctor(self, uiNode, view, data, buyFunc)
end

function MainShopDailyFreeGiftBagItem:_RefreshNameAndIcon()
  Super._RefreshNameAndIcon(self)
  self:SetActive(self.ui.Image_Currency_Icon, false)
  self:SetActive(self.ui.Group_CoinNormal, false)
end

function MainShopDailyFreeGiftBagItem:_RefreshPrice()
  self:SetText(self.ui.Text_Price, LT.Text("ShopItem_Str_Free"))
  self:SetTextColorType(self.ui.Text_Price, CommonDefine.ColorType.Dark)
  self:SetActive(self.ui.Text_OriginalPrice, false)
  local groupCoinTrams = self.ui.Group_Coin.transform
  CS.Framework.TransformUtil.SetLocalPos(groupCoinTrams, -16.5, groupCoinTrams.localPosition.y, groupCoinTrams.localPosition.z)
end

function MainShopDailyFreeGiftBagItem:_RefreshAdditionalReward()
  self:SetActive(self.ui.Image_Gradient, false)
end

function MainShopDailyFreeGiftBagItem:_RefreshPerGoodsNum()
  local shopTid = self.data.tid
  local shopCfg = DT.Shop[shopTid]
  if not shopCfg then
    return
  end
  self:SetActive(self.ui.Text_PerGoods_num, true)
  local showGoodsNum = shopCfg.Item and shopCfg.Item[2]
  self:SetText(self.ui.Text_PerGoods_num, ItemNumUtils.GetStr(showGoodsNum))
end

function MainShopDailyFreeGiftBagItem:_OnClick()
  local shopTid = self.data.tid
  local shopTypeTid = MainShopDataUtils.GetCfgByField("ShopType", shopTid)
  MainShopDataUtils.ReqOnShopBuyGoods(self.data.uid, shopTypeTid, 1)
end

return MainShopDailyFreeGiftBagItem
