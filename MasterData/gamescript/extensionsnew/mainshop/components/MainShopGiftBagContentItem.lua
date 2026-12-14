local MainShopGiftBagContentItem, Super = NewViewComponent("MainShopGiftBagContentItem")

function MainShopGiftBagContentItem:ctor(uiNode, view, itemData)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Recharge_Goods_ItemResource(uiNode)
  self._itemData = itemData
  self._itemTid = itemData.itemTid
  self._itemCount = itemData.itemCount
  self._bgType = itemData.bgType
  self._desc = itemData.desc
end

function MainShopGiftBagContentItem:OnEnterComponent()
  self:_RefreshText()
  self:_RefreshVisible()
  self:AddViewComponent(self.ui.UI_Common_Item_WuPin_Type2, CompPublicIconItemType2, self._itemData)
end

function MainShopGiftBagContentItem:_RefreshText()
  local itemCfg = DT.Item[self._itemTid]
  self:SetText(self.ui.Text_Name, LT.Text(itemCfg.Name))
  self:SetText(self.ui.Text_Quantity, ItemNumUtils.GetStr(self._itemCount))
  self:SetText(self.ui.Text_Immediately, self._desc)
  self:SetText(self.ui.Text_Daily, self._desc)
end

function MainShopGiftBagContentItem:_RefreshVisible()
  self.ui.Image_Immediately:SetActive(self._bgType == CommonDefine.MainShopContentItemDescBgType.Blue)
  self.ui.Image_Daily:SetActive(self._bgType == CommonDefine.MainShopContentItemDescBgType.Yellow)
end

function MainShopGiftBagContentItem:OnExitComponent()
  Super.OnExitComponent(self)
end

return MainShopGiftBagContentItem
