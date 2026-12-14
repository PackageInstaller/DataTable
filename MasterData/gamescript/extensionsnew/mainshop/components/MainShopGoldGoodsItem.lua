local MainShopGoldGoodsItem, Super = NewViewComponent("MainShopGoldGoodsItem", MainShopItem)

function MainShopGoldGoodsItem:ctor(uiNode, view, data, buyFunc)
  Super.ctor(self, uiNode, view, data, buyFunc)
  self.ui = UI_Shop_Item_CommodityResource(uiNode)
  self.data = data
end

function MainShopGoldGoodsItem:OnEnterComponent()
  Super.OnEnterComponent(self)
end

function MainShopGoldGoodsItem:_RefreshTime()
  self.ui.Group_Time:SetActive(false)
end

return MainShopGoldGoodsItem
