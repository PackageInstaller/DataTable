local originColor = "#FFFFFF"
local WorldStageShopItem, Super = NewViewComponent("WorldStageShopItem")

function WorldStageShopItem:ctor(uiNode, view, itemData)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Dbgcopy_Item_Select_GoodsResource(uiNode)
  self._tid = itemData.tid
  self._uid = itemData.uid
  self._type = itemData.type
  self._callback = itemData.callback
  self._notEnoughColor = StrUtils.GetWordsEffectColor(DT.WordsEffectConfig.Shop3)
end

function WorldStageShopItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Button_Click, System.fn(self, self._OnClick))
end

function WorldStageShopItem:OnEnterComponent()
  self:SetText(self.ui.Text_Title, self:_GetTitleText())
  self:SetText(self.ui.Text_State, self:_GetStateText())
  self:SetImage(self.ui.Image_Icon, self:_GetIconPath())
  self:SetImage(self.ui.Image_Money, DT.GetOriginalConstant("PhiloStone")[2])
  self:Refresh()
end

function WorldStageShopItem:Refresh()
  local shopItem = ShopDataUtils.GetShopItem(self._uid)
  if not shopItem then
    self.ui.uiNode:SetActive(false)
    return
  end
  self.ui.uiNode:SetActive(true)
  self:SetText(self.ui.Text_Money, self:_GetMoneyText())
  self.ui.Image_Mask:SetActive(self:_HaveSell())
end

function WorldStageShopItem:_IsRelicItem()
  return self._type == CommonDefine.WorldStageShopItemType.Relic
end

function WorldStageShopItem:_IsEnchantItem()
  return self._type == CommonDefine.WorldStageShopItemType.Enchant
end

function WorldStageShopItem:_GetTitleText()
  if self._tid <= 0 then
    return ""
  end
  if self:_IsRelicItem() then
    local cfg = DT.RelicConfig[self._tid]
    return cfg and cfg.Name or ""
  elseif self:_IsEnchantItem() then
    local cfg = DT.EnchantConfig[self._tid]
    return cfg and cfg.Name or ""
  end
  return ""
end

function WorldStageShopItem:_GetStateText()
  local relicTypeMap = CommonDefine.GetRelicTypeNameMap()
  local enchantTypeMap = CommonDefine.GetEnchantTypeNameMap()
  if self:_IsRelicItem() then
    local cfg = DT.RelicConfig[self._tid]
    return cfg and relicTypeMap[cfg.Quality or "White"] or ""
  elseif self:_IsEnchantItem() then
    local cfg = DT.EnchantConfig[self._tid]
    return cfg and enchantTypeMap[cfg.Quality or "White"] or ""
  end
  return ""
end

function WorldStageShopItem:_GetIconPath()
  if self._tid <= 0 then
    return ""
  end
  if self:_IsRelicItem() then
    local cfg = DT.RelicConfig[self._tid]
    return cfg and cfg.Icon or ""
  elseif self:_IsEnchantItem() then
    local cfg = DT.EnchantConfig[self._tid]
    return cfg and cfg.Icon or ""
  end
  return ""
end

function WorldStageShopItem:_GetMoneyText()
  local cost = ShopDataUtils.GetShopItem(self._uid).price
  local have = DataCenter.playerData.DMoney.gold or 0
  if 0 == cost then
    local ShopEnchantAsGiftState = DT.GetConstant("ShopEnchantAsGift")
    local layer = StateDataUtils.GetLayer(ShopEnchantAsGiftState)
    if layer > 0 then
      return string.color(LT.Text("ShopEnchantGiftText"), originColor)
    end
  end
  if have < math.abs(cost) then
    return string.color(cost, self._notEnoughColor)
  else
    return string.color(cost, originColor)
  end
end

function WorldStageShopItem:_HaveSell()
  return ShopDataUtils.CheckGoodsSoldOut(self._uid)
end

function WorldStageShopItem:_OnClick()
  if self:_HaveSell() then
    Alert.ShowStr("StoreSoldOut")
  elseif self._callback then
    self._callback(self._uid)
  end
end

return WorldStageShopItem
