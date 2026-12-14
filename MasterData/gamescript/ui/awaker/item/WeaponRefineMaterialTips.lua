local WeaponRefineMaterialTips, Super = System.NewComponent("WeaponRefineMaterialTips")

function WeaponRefineMaterialTips:ctor(uiNode, mtrl, lockCallback)
  Super.ctor(self)
  self.ui = UI_Awaker_Popup_Trinket_TipResource(uiNode)
  self.mtrl = mtrl
  self.lockCallback = lockCallback
end

function WeaponRefineMaterialTips:OnBind(binder)
  local mtrlTID = self.mtrl.tid
  binder:BindToText(self.ui.Text_Name, function()
    return ItemDataUtils.GetName(mtrlTID)
  end)
  binder:BindToText(self.ui.Text_Type, function()
    return ItemDataUtils.GetItemSubTypeName(mtrlTID)
  end)
  binder:BindToImage(self.ui.Image_Icon, function()
    return ItemDataUtils.GetIcon(mtrlTID)
  end)
  binder:BindToImage(self.ui.Image_Title_Quality, function()
    return ItemDataUtils.GetTitleQualityFramePath(mtrlTID)
  end)
  binder:BindToImage(self.ui.Image_Bg_Quality, function()
    return ItemDataUtils.GetBgQualityFramePath(mtrlTID)
  end)
  self.ui.UI_Common_Btn_Lock:SetActive(false)
  local weaponDetailModel = binder:createModel(WeaponDetailModel, self.mtrl)
  self.ui.Text_Main_Property:SetActive(true)
  self.ui.Textt_Main_Property_Count:SetActive(true)
  self.ui.Group_Weapon_Attrs:SetActive(true)
  self.ui.Group_Weapon:SetActive(true)
  binder:BindToRaw(function(_, attr)
    local uiName = self.ui.Text_Main_Property
    local uiValue = self.ui.Textt_Main_Property_Count
    self:_SetAttr(binder, uiName, uiValue, attr)
  end, function()
    return weaponDetailModel:GetSecondaryAttr()
  end)
  binder:BindToRaw(function(_, primaryAttrs)
    local uiName_1 = self.ui.Text_Prim_Attr_Name_1
    local uiValue_1 = self.ui.Text_Prim_Attr_Value_1
    self:_SetAttr(binder, uiName_1, uiValue_1, primaryAttrs[1])
    local uiName_2 = self.ui.Text_Prim_Attr_Name_2
    local uiValue_2 = self.ui.Text_Prim_Attr_Value_2
    self:_SetAttr(binder, uiName_2, uiValue_2, primaryAttrs[2])
    local uiName_3 = self.ui.Text_Prim_Attr_Name_3
    local uiValue_3 = self.ui.Text_Prim_Attr_Value_3
    self:_SetAttr(binder, uiName_3, uiValue_3, primaryAttrs[3])
  end, function()
    return weaponDetailModel:GetPrimaryAttrs()
  end)
  binder:BindToRaw(function(_, enhanceLevel)
    local enhanceLevelLimit = weaponDetailModel:GetEnhanceLevelLimit()
    binder:SetText(self.ui.Text_Grade, string.format("Lv.%s/%s", enhanceLevel, enhanceLevelLimit))
  end, function()
    return weaponDetailModel:GetEnhanceLevel()
  end)
  binder:BindToRaw(function(_, enhanceLevelLimit)
    local enhanceLevel = weaponDetailModel:GetEnhanceLevel()
    binder:SetText(self.ui.Text_Grade, string.format("Lv.%s/%s", enhanceLevel, enhanceLevelLimit))
  end, function()
    return weaponDetailModel:GetEnhanceLevelLimit()
  end)
  binder:BindToRaw(function(_, breakthroughStar)
    local rootStarsTrans = self.ui.Group_Breakthrough_Stars.transform
    for idx = 0, rootStarsTrans.childCount - 1 do
      local starGO = rootStarsTrans:GetChild(idx).gameObject
      starGO:SetActive(breakthroughStar >= idx + 1)
    end
  end, function()
    return weaponDetailModel:GetBreakthroughStar()
  end)
  binder:BindToText(self.ui.Text_Weapon_Level, function()
    return LT.Textf("WeaponRefineLevel", weaponDetailModel:GetWeaponlevel())
  end)
  binder:BindToRaw(function(_, weaponLevel)
    local rootStarsTrans = self.ui.Group_Stars.transform
    for idx = 0, rootStarsTrans.childCount - 1 do
      local starGO = rootStarsTrans:GetChild(idx).gameObject
      starGO:SetActive(weaponLevel >= idx + 1)
    end
  end, function()
    return weaponDetailModel:GetWeaponlevel()
  end)
  binder:BindToRaw(function(cb, value)
    cb:BindTimer(0.01, 0, nil, function()
      CS.Framework.UIUtilTool.RefreshLayout(self.ui.UI_Awaker_Item_Trinket_Tip_List)
    end)
    if "" == value then
      self.ui.Text_Weapon_Desc_1:SetActive(false)
      return
    end
    self.ui.Text_Weapon_Desc_1:SetActive(true)
    binder:SetText(self.ui.Text_Weapon_Desc_1, value)
  end, function()
    return weaponDetailModel:GetStateDesc()
  end)
  binder:BindToRaw(function(_, value)
    if "" == value then
      self.ui.Text_Weapon_Desc_2:SetActive(false)
      return
    end
    self.ui.Text_Weapon_Desc_2:SetActive(true)
    binder:SetText(self.ui.Text_Weapon_Desc_2, value)
  end, function()
    return weaponDetailModel:GetExclusiveDesc()
  end)
  binder:BindToText(self.ui.Text_Story, function()
    return weaponDetailModel:GetStory()
  end)
end

function WeaponRefineMaterialTips:_SetAttr(binder, uiName, uiValue, attr)
  local attrConfig = DT.ActorAttrType[attr.id]
  local name = LT.Text(attrConfig.Text)
  local value = math.ceil(attr.value)
  value = attrConfig.Percentage and value .. "%" or value
  binder:SetText(uiName, name)
  binder:SetText(uiValue, value)
end

function WeaponRefineMaterialTips:OnUnbind()
  Super.OnUnbind(self)
end

return WeaponRefineMaterialTips
