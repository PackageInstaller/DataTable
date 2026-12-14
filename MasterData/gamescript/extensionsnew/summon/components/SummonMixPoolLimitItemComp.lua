local SummonMixPoolLimitItemComp, Super = NewViewComponent("SummonMixPoolLimitItemComp")
SummonMixPoolLimitItemComp.uiResCls = UI_Summon_Item_MixPoolLimitResource
local PORTRAIT_POS_Y = 60

function SummonMixPoolLimitItemComp:ctor(uiNode, view, poolId, slot, clickFunc)
  Super.ctor(self, uiNode, view)
  self.ui = SummonMixPoolLimitItemComp.uiResCls(uiNode)
  self._poolId = poolId
  self._slot = slot
  self._clickFunc = clickFunc
  self._itemTid = nil
end

function SummonMixPoolLimitItemComp:OnEnterComponent()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClick))
  self:_RefreshTypeIcon()
  self:_RefreshSlot()
end

function SummonMixPoolLimitItemComp:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonMixPoolLimitItemComp:_OnClick()
  if self._clickFunc then
    self._clickFunc(self._slot)
  end
end

function SummonMixPoolLimitItemComp:_ClearLegacyAwakerImage()
  if not self.ui.AwakerPos then
    return
  end
  local awakerPosGo = self.ui.AwakerPos.gameObject or self.ui.AwakerPos
  local image = awakerPosGo:GetComponent(typeof(CS.UnityEngine.UI.Image))
  if image then
    image.enabled = false
  end
end

function SummonMixPoolLimitItemComp:_ApplyPortraitOffset()
  if not self.ui.AwakerPos then
    return
  end
  local awakerPosGo = self.ui.AwakerPos.gameObject or self.ui.AwakerPos
  local rectTrans = awakerPosGo:GetComponent(typeof(CS.UnityEngine.RectTransform))
  if not rectTrans then
    return
  end
  local pos = rectTrans.anchoredPosition
  rectTrans.anchoredPosition = CS.UnityEngine.Vector2(pos.x, PORTRAIT_POS_Y)
end

function SummonMixPoolLimitItemComp:_RefreshAwakerPortrait(awakerTid)
  if not self.ui.AwakerPos or not awakerTid then
    return
  end
  self:_ClearLegacyAwakerImage()
  self:_ApplyPortraitOffset()
  local portraitAlign = CommonDefine.PortraitAlign.HorizontalCenter
  if not self._awakerPortraitComp then
    self._awakerPortraitComp = self:AddViewComponent(self.ui.AwakerPos, UICompAwakerPortrait, {
      awakerTid = awakerTid,
      isTestFace = false,
      portraitAlign = portraitAlign
    })
  else
    self._awakerPortraitComp:SetAwakerTid(awakerTid)
  end
end

function SummonMixPoolLimitItemComp:_RefreshWeaponIcon()
  if not self.ui.Image_Weapon then
    return
  end
  if not self._itemTid then
    self:SetActive(self.ui.Image_Weapon, false)
    return
  end
  local weaponItemTid = SummonCategorySelectDataUtils.GetRecommendWeaponItemTid(self._itemTid)
  if not weaponItemTid then
    self:SetActive(self.ui.Image_Weapon, false)
    return
  end
  self:SetActive(self.ui.Image_Weapon, true)
  self:SetImage(self.ui.Image_Weapon, ItemDataUtils.GetItemIcon(weaponItemTid))
end

function SummonMixPoolLimitItemComp:_SafeSetImage(imageGo, path)
  if not imageGo then
    return
  end
  if not SummonCategorySelectDataUtils.IsValidImagePath(path) then
    self:SetActive(imageGo, false)
    return
  end
  self:SetActive(imageGo, true)
  self:SetImage(imageGo, path)
end

function SummonMixPoolLimitItemComp:_RefreshTypeIcon()
  local iconPath = SummonCategorySelectDataUtils.GetSelectTypeIcon(self._poolId, self._slot)
  self:_SafeSetImage(self.ui.Image_Type, iconPath)
end

function SummonMixPoolLimitItemComp:_RefreshSlot()
  local hasAwaker = self._itemTid ~= nil
  self:SetActive(self.ui.Group_AwakerEmpty, not hasAwaker)
  self:SetActive(self.ui.Group_AwakerWeapon, hasAwaker)
  if not hasAwaker then
    return
  end
  local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(self._itemTid)
  self:_RefreshAwakerPortrait(awakerTid)
  self:_RefreshWeaponIcon()
end

function SummonMixPoolLimitItemComp:UpdateItemTid(itemTid)
  self._itemTid = itemTid
  if self.ui then
    self:_RefreshSlot()
  end
end

return SummonMixPoolLimitItemComp
