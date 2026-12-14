local PvpTeamSelectItem, Super = NewViewComponent("PvpTeamSelectItem")

function PvpTeamSelectItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_FormationResource(uiNode)
  self._data = data
end

function PvpTeamSelectItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, function()
    self._data.clickFunc()
  end)
end

function PvpTeamSelectItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  local typeToImageUIMap = {
    [CommonDefine.ItemType.AwakerItem] = {
      ImageNode = self.ui.Image_Awaken,
      RootNode = self.ui.Image_Awaken
    },
    [CommonDefine.ItemType.Weapon] = {
      ImageNode = self.ui.Image_Weapon,
      RootNode = self.ui.Image_Weapon_Mask
    },
    [CommonDefine.ItemType.KeeperSkill] = {
      ImageNode = self.ui.Image_Resonance,
      RootNode = self.ui.Image_Resonance
    }
  }
  for _, ui in pairs(typeToImageUIMap) do
    self:SetActive(ui.RootNode, false)
  end
  local itemType = self._data.itemTypeFunc()
  local mainImageUI = typeToImageUIMap[itemType]
  self:SetActive(mainImageUI.RootNode, true)
  self:SetImage(mainImageUI.ImageNode, self._data.mainIconFunc())
  self:SetText(self.ui.Text_Name, self._data.nameFunc())
  local nameFrameIcon = self._data.nameFrameIconFunc and self._data.nameFrameIconFunc() or nil
  self:SetActive(self.ui.Image_Name_Frame, nil ~= nameFrameIcon)
  if nameFrameIcon then
    self:SetImage(self.ui.Image_Name_Frame, nameFrameIcon)
  end
  self:SetActive(self.ui.Image_Choose, self._data.isChooseFunc())
  self:SetActive(self.ui.Group_Conflict, self._data.isConflictFunc())
  self:SetActive(self.ui.Group_Multi_Select, self._data.isMultiChooseFunc and self._data.isMultiChooseFunc())
  if self._data.showNotOwnedIconFunc then
    self:SetActive(self.ui.Image_NotOwn, self._data.showNotOwnedIconFunc())
  else
    self.ui.Image_NotOwn:SetActive(false)
  end
  self:SetActive(self.ui.TemporaryUnLock, self._data.isUnlockByBattlePassFunc())
  local awakerTid = PvpCollectCfgUtils.GetCollectAwakerTid(self._data.tid)
  local showFavor = nil ~= awakerTid and FavorabilityVisualUtils.IsPremiumCardFaceUnlocked(awakerTid, nil, false) or false
  self:SetActive(self.ui.Image_AwakerFavor, showFavor)
end

return PvpTeamSelectItem
