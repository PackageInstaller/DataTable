local SummonAwakerWeaponItem, Super = NewViewComponent("SummonAwakerWeaponItem")
SummonAwakerWeaponItem.uiResCls = UI_Summon_Item_AwakerWeaponResource

function SummonAwakerWeaponItem:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = SummonAwakerWeaponItem.uiResCls(uiNode)
end

function SummonAwakerWeaponItem:RefreshView(itemTid, firstRefresh)
  self._itemTid = itemTid
  self:SetActive(self.ui.UI_Vx_Switch, false)
  local delay = 0.3
  if firstRefresh then
    delay = 0
    self:SetActive(self.ui.AwakerCon, false)
    self:SetActive(self.ui.WeaponCon, false)
  else
    self:SetActive(self.ui.UI_Vx_Switch, true)
    self:SetActive(self.ui.Btn_Click, false)
  end
  self:BindTimer(delay, 0, nil, function()
    self:SetActive(self.ui.Btn_Click, true)
    local itemType = ItemCfgUtils.GetCfgField("Type", self._itemTid)
    if itemType == CommonDefine.ItemType.AwakerItem then
      self:_RefreshAwaker()
      self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClickAwaker))
    elseif itemType == CommonDefine.ItemType.Weapon then
      self:_RefreshWeapon()
      self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClickWeapon))
    end
  end)
end

function SummonAwakerWeaponItem:_RefreshAwaker()
  self:SetActive(self.ui.Image_Career, true)
  self:SetActive(self.ui.AwakerCon, true)
  self:SetActive(self.ui.WeaponCon, false)
  local awakerTid = ItemCfgUtils.GetItemAwakerTid(self._itemTid)
  if not awakerTid then
    return
  end
  local schoolIcon = AwakerCfgUtils.GetAwakerSchoolIcon(awakerTid)
  if schoolIcon then
    self:SetImage(self.ui.Image_Career, schoolIcon)
  end
  if not self._awakerPortraitComp then
    local portraitAlign = CommonDefine.PortraitAlign.Center
    self._awakerPortraitComp = self:AddViewComponent(self.ui.AwakerCon, UICompAwakerPortrait, {
      awakerTid = awakerTid,
      isTestFace = false,
      portraitAlign = portraitAlign
    })
  else
    self._awakerPortraitComp:SetAwakerTid(awakerTid)
  end
end

function SummonAwakerWeaponItem:_RefreshWeapon()
  self:SetActive(self.ui.Image_Career, false)
  self:SetActive(self.ui.AwakerCon, false)
  self:SetActive(self.ui.WeaponCon, true)
  local weaponTid = self._itemTid
  local weaponSpIcon = ItemDataUtils.GetSpIcon(weaponTid)
  self._weaponPrefab = self:AddViewComponentOnce(self.ui.WeaponCon, UICompAwakerWeaponPrefab, weaponSpIcon, 1)
end

function SummonAwakerWeaponItem:_OnClickAwaker()
  local awakerTid = ItemCfgUtils.GetItemAwakerTid(self._itemTid)
  if not awakerTid then
    return
  end
  
  local function panelOpenFunc()
    local awakerBasePanelData = {}
    awakerBasePanelData.jumpPage = CommonDefine.AwakerPage.Detail
    awakerBasePanelData.specialAwakerList = {
      AwakerDataUtils.GetAwakerData(awakerTid)
    }
    UIManager.Instance:Reopen(Urls.AwakerBasePanel, awakerBasePanelData)
  end
  
  FuncJumpManager.JumpToFuncPanel(nil, panelOpenFunc)
end

function SummonAwakerWeaponItem:_OnClickWeapon()
  ItemDataUtils.ShowItemDetailTips(self.binder, self.ui.uiNode, nil, self._itemTid)
end

return SummonAwakerWeaponItem
