local RedDotShopTypeTabWork, Super = System.NewPoolClass("RedDotShopTypeTabWork", RedDotSingleFlow)

function RedDotShopTypeTabWork:ctor(shopTypeTid)
  Super.ctor(self, "商店类型Tab红点")
  self.shopTypeTid = shopTypeTid
end

function RedDotShopTypeTabWork:Execute()
  local shopTypeConfig = ShopExtModel.Instance:GetShopTypeConfig(self.shopTypeTid)
  if not shopTypeConfig then
    return false
  end
  return RedDotDefine.OldRedAttrType2RedDotTypeDict[RedPointDataUtils.GetShopTagRedData(shopTypeConfig.TypeTag, self.shopTypeTid)]
end

return RedDotShopTypeTabWork
