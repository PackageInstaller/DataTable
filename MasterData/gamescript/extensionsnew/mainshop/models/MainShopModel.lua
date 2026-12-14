local MainShopModel = NewClass("MainShopModel", BaseModel)

function MainShopModel:OnInit()
  self:OnReset()
end

function MainShopModel:OnReset()
  self._curShopType = nil
  self._curShopTypeGroup = nil
  self._shopTypeList = nil
  self._tabDict = nil
  self._currencyList = nil
  self._showShopItemList = nil
  self._limitGiftBoxActivityList = nil
end

function MainShopModel:SetCurShopType(shopTypeTag)
  self._curShopType = shopTypeTag
  self:LocalNotify(NotifyId.OnMainShopSelectShopTypeChanged, shopTypeTag)
end

function MainShopModel:GetCurShopType()
  return self._curShopType
end

function MainShopModel:SetCurShopTypeGroup(groupIndex)
  self._curShopTypeGroup = groupIndex
  self:LocalNotify(NotifyId.OnMainShopGroupChanged, groupIndex)
end

function MainShopModel:GetCurShopTypeGroup()
  return self._curShopTypeGroup
end

function MainShopModel:SetShopTypeList(shopTypeList)
  self._shopTypeList = shopTypeList
end

function MainShopModel:GetShopTypeList()
  return self._shopTypeList
end

function MainShopModel:SetTabDict(tabDict)
  self._tabDict = tabDict
end

function MainShopModel:GetTabDict()
  return self._tabDict
end

function MainShopModel:SetCurrencyList(currencyList)
  self._currencyList = currencyList
end

function MainShopModel:GetCurrencyList()
  return self._currencyList
end

function MainShopModel:SetShowShopItemList(showShopItemList)
  self._showShopItemList = showShopItemList
end

function MainShopModel:GetShowShopItemList()
  return self._showShopItemList
end

function MainShopModel:SetLimitGiftBoxActivityList(list)
  self._limitGiftBoxActivityList = list
end

function MainShopModel:GetLimitGiftBoxActivityList()
  return self._limitGiftBoxActivityList
end

function MainShopModel:GetShopTypeGroup(shopTypeTag)
  local cfg = MainShopDataUtils.GetShopTypeCfgByTypeTag(shopTypeTag)
  if not cfg then
    return 1
  end
  return cfg.MainShopType and cfg.MainShopType[1] or 1
end

function MainShopModel:GetParentShopType(shopTypeTag)
  local cfg = MainShopDataUtils.GetShopTypeCfgByTypeTag(shopTypeTag)
  if not cfg then
    return nil
  end
  return cfg.MainShopType and cfg.MainShopType[2]
end

return MainShopModel
