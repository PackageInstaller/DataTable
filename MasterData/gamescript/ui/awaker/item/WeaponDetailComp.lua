local WeaponDetailComp, Super = System.NewComponent("WeaponDetailComp")

function WeaponDetailComp:ctor(uiNode, model)
  Super.ctor(self)
  self.ui = UI_Awaker_Item_Weapon_EntranceResource(uiNode)
  self.model = model
end

function WeaponDetailComp:OnBind(binder)
  self.binder = binder
  local model = self.model
  binder:BindToText(self.ui.Text_Weapon_Name, function()
    return model:GetWeaponName()
  end)
  binder:SetActive(self.ui.UI_Common_Btn_Lock, false)
  binder:BindToText(self.ui.Text_Secondary_Attr, function()
    return model:GetWeaponAttrName()
  end)
  binder:BindToText(self.ui.Text_Secondary_Attr_Value, function()
    return model:GetWeapponAttrValue()
  end)
  binder:BindToRaw(function(cb, value)
    cb:BindTimer(0.01, 0, nil, function()
      CS.Framework.UIUtilTool.RefreshLayout(self.ui.UI_Awaker_Item_Trinket_List)
    end)
    if "" == value then
      self.ui.Text_Weapon_Desc_1:SetActive(false)
      return
    end
    self.ui.Text_Weapon_Desc_1:SetActive(true)
    binder:SetText(self.ui.Text_Weapon_Desc_1, value)
  end, function()
    return model:GetStateDesc()
  end)
  binder:BindToRaw(function(_, value)
    if "" == value then
      self.ui.Text_Weapon_Desc_2:SetActive(false)
      return
    end
    self.ui.Text_Weapon_Desc_2:SetActive(true)
    binder:SetText(self.ui.Text_Weapon_Desc_2, value)
  end, function()
    return model:GetExclusiveDesc()
  end)
  binder:BindToText(self.ui.Text_Weapon_Desc_Sec, function()
    return model:GetStory()
  end)
  binder:BindToVisible(self.ui.Group_Awaker_Equip, function()
    return model:HasOwner()
  end)
  binder:BindToImage(self.ui.Icon_Awaker, function()
    return model:GetAwakerIcon()
  end)
  binder:BindToText(self.ui.Text_Weapon_Equip, function()
    return LT.Textf("TipsAwakerEquip", model:GetAwakerName())
  end)
end

function WeaponDetailComp:OnUnbind()
  Super.OnUnbind(self)
end

return WeaponDetailComp
