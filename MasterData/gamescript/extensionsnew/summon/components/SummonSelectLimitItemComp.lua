local SummonSelectLimitItemComp, Super = NewViewComponent("SummonSelectLimitItemComp")
SummonSelectLimitItemComp.uiResCls = UI_Summon_Item_SelectLimitResource

function SummonSelectLimitItemComp:ctor(uiNode, view, itemTid, showWeapon)
  Super.ctor(self, uiNode, view)
  self.ui = SummonSelectLimitItemComp.uiResCls(uiNode)
  self._itemTid = itemTid
  self._showWeapon = true == showWeapon
  self._weaponItemTid = nil
end

function SummonSelectLimitItemComp:OnEnterComponent()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClick))
  self:_BindWeaponClick()
  self:_RefreshView()
end

function SummonSelectLimitItemComp:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonSelectLimitItemComp:_OnClick()
  SummonUiUtils.ShowAwakerDetailByItemTid(self._itemTid)
end

function SummonSelectLimitItemComp:_BindWeaponClick()
  if not self._showWeapon or not self.ui.Image_Weapon then
    return
  end
  if not self:_EnsureWeaponButton() then
    return
  end
  self.ui.Image_Weapon.transform:SetAsLastSibling()
  self:AddButtonClickListener(self.ui.Image_Weapon, System.fn(self, self._OnClickWeapon))
end

function SummonSelectLimitItemComp:_EnsureWeaponButton()
  local owner = self.ui.Image_Weapon
  local buttonComp = owner:GetComponent(typeof(CS.UnityEngine.UI.Button))
  if not buttonComp then
    buttonComp = CS.Framework.GameObjectUtil.AddComponentOnce(owner, typeof(CS.UnityEngine.UI.Button))
    if buttonComp then
      buttonComp.transition = CS.UnityEngine.UI.Selectable.Transition.None
    end
  end
  return nil ~= buttonComp
end

function SummonSelectLimitItemComp:_OnClickWeapon()
  if not self._weaponItemTid then
    return
  end
  ItemDataUtils.ShowItemDetailTips(self.binder, self.ui.Image_Weapon, nil, self._weaponItemTid)
end

function SummonSelectLimitItemComp:_RefreshView()
  self:_RefreshAwakerIcon()
  self:_RefreshWeaponIcon()
end

function SummonSelectLimitItemComp:_RefreshAwakerIcon()
  if not self._itemTid or not self.ui then
    return
  end
  local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(self._itemTid)
  local iconPath = AwakerDataUtils.GetAwakerBust(awakerTid, 0)
  if self.ui.Image_Awaker then
    self:SetImage(self.ui.Image_Awaker, iconPath)
  end
end

function SummonSelectLimitItemComp:_RefreshWeaponIcon()
  if not self.ui.Image_Weapon then
    return
  end
  self._weaponItemTid = nil
  if not self._showWeapon or not self._itemTid then
    self:_SetWeaponRaycastTarget(false)
    self:SetActive(self.ui.Image_Weapon, false)
    return
  end
  local weaponItemTid = SummonCategorySelectDataUtils.GetRecommendWeaponItemTid(self._itemTid)
  self._weaponItemTid = weaponItemTid
  local hasWeapon = nil ~= weaponItemTid
  self:_SetWeaponRaycastTarget(hasWeapon)
  self:SetActive(self.ui.Image_Weapon, hasWeapon)
  if not hasWeapon then
    return
  end
  self:SetImage(self.ui.Image_Weapon, ItemDataUtils.GetItemIcon(weaponItemTid))
  self.ui.Image_Weapon.transform:SetAsLastSibling()
end

function SummonSelectLimitItemComp:_SetWeaponRaycastTarget(enable)
  if not self.ui.Image_Weapon then
    return
  end
  local imageComp = self.ui.Image_Weapon:GetComponent(typeof(CS.UnityEngine.UI.Image))
  if imageComp then
    imageComp.raycastTarget = true == enable
  end
end

function SummonSelectLimitItemComp:UpdateItemTid(itemTid)
  self._itemTid = itemTid
  self:_RefreshView()
end

return SummonSelectLimitItemComp
