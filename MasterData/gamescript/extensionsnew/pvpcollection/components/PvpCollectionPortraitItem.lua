local PVPCollectionType = CommonDefine.PVPCollectionType
local TextAlignmentOptions = CS.TMPro.TextAlignmentOptions
local PvpCollectionPortraitItem, Super = NewViewComponent("PvpCollectionPortraitItem")

function PvpCollectionPortraitItem:ctor(uiNode, view, collectTid, clickCallback)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_Cards_BaseResource(uiNode)
  self._collectTid = collectTid
  self._clickCallback = clickCallback
end

function PvpCollectionPortraitItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.uiNode, System.fn(self, self._OnClick))
end

function PvpCollectionPortraitItem:OnEnterComponent()
  local collectTid = self._collectTid
  local isAwaker = self:_IsTargetCollectionType(PVPCollectionType.Awaker)
  local isWeapon = self:_IsTargetCollectionType(PVPCollectionType.Weapon)
  local isKeeperSkill = self:_IsTargetCollectionType(PVPCollectionType.KeeperSkill)
  self:SetActive(self.ui.Image_Icon, isAwaker)
  self:SetActive(self.ui.Container_Weapon, isWeapon)
  self:SetActive(self.ui.Image_Key, isKeeperSkill)
  if isAwaker then
    self:SetImage(self.ui.Image_Icon, PVPCollectionDataUtils.GetCollectionPotrait(collectTid))
  elseif isWeapon then
    self:SetImage(self.ui.Image_Weapon, PVPCollectionDataUtils.GetCollectionPotrait(collectTid))
  elseif isKeeperSkill then
    self:SetImage(self.ui.Image_Key, PVPCollectionDataUtils.GetCollectionPotrait(collectTid))
  end
  self:SetImage(self.ui.Image_Name_Frame, PVPCollectionDataUtils.GetCollectionNameFrameImage(collectTid))
  self:SetText(self.ui.Text_Name, self:_GetCollectionName())
  local isLocked = not PVPCollectionDataUtils.HasOwnedCollection(collectTid)
  self:SetActive(self.ui.Image_Mask, isLocked)
  self:SetActive(self.ui.TemporaryUnLock, PVPCollectionDataUtils.IsUnlockByBattlePass(collectTid))
  if self.ui.Image_AwakerFavor then
    local awakerTid = PvpCollectCfgUtils.GetCollectAwakerTid(collectTid)
    local showFavor = nil ~= awakerTid and FavorabilityVisualUtils.IsPremiumCardFaceUnlocked(awakerTid, nil, false) or false
    self:SetActive(self.ui.Image_AwakerFavor, showFavor)
  end
  self:_InitAutoAdaptionText()
end

function PvpCollectionPortraitItem:_IsTargetCollectionType(targetType)
  local collectType = PvpCollectCfgUtils.GetCollectionType(self._collectTid)
  if not collectType then
    return false
  end
  return collectType == targetType
end

function PvpCollectionPortraitItem:_GetCollectionName()
  local isKeeperSkill = self:_IsTargetCollectionType(PVPCollectionType.KeeperSkill)
  local isLocked = not PVPCollectionDataUtils.HasOwnedCollection(self._collectTid)
  if isKeeperSkill and isLocked then
    return PvpCollectCfgUtils.GetKeeperSkillPosseUnknowDesc(self._collectTid)
  end
  return PvpCollectCfgUtils.GetCollectionName(self._collectTid)
end

function PvpCollectionPortraitItem:_InitAutoAdaptionText()
  self._autoAdaptionTextComp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Name, 0, 0, 0, nil, true)
  if not self._autoAdaptionTextComp then
    return
  end
  self._autoAdaptionTextComp:SetBtn(self.ui.uiNode)
  local cfgAdaption = {
    fontSize = 34,
    autoSizeCN = true,
    autoSizeOther = true,
    alignmentCN = TextAlignmentOptions.Center,
    alignmentOther = TextAlignmentOptions.Center,
    widthCN = 246,
    widthOther = 246,
    height = 44,
    x = 0,
    y = 0,
    pivotX = 0.5,
    pivotY = 0.5,
    anchorX = 0.5,
    anchorY = 0.5,
    contentSize = 246
  }
  local cfgInit = {
    fontSize = 34,
    autoSizeCN = true,
    autoSizeOther = true,
    alignmentCN = TextAlignmentOptions.Center,
    alignmentOther = TextAlignmentOptions.Left,
    widthCN = 246,
    widthOther = 246,
    height = 44,
    x = 0,
    y = 0,
    pivotX = 0,
    pivotY = 0.5,
    anchorX = 0,
    anchorY = 0.5,
    contentSize = 246
  }
  self._autoAdaptionTextComp:ForceUpdate({
    limitPercent = 1,
    lineLimit = 4,
    miniFontSize = 18,
    maxFontSize = 34,
    initCfg = cfgInit,
    adaptionCfg = cfgAdaption
  })
end

function PvpCollectionPortraitItem:_OnClick()
  if self._clickCallback then
    self._clickCallback()
  end
end

return PvpCollectionPortraitItem
