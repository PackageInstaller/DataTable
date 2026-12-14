local TMP_Text = CS.TMPro.TMP_Text
local TextAlignmentOptions = CS.TMPro.TextAlignmentOptions
local PvpSettleUnitItem, Super = NewViewComponent("PvpSettleUnitItem")

function PvpSettleUnitItem:ctor(uiNode, view, data, pooledUiRes)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_DispositionResource(uiNode)
  self._iconFunc = data.iconFunc
  self._nameFunc = data.nameFunc
  self._collectionType = data.collectionType
  self._nameFrameFunc = data.nameFrameFunc
  self._showFavorFunc = data.showFavorFunc
  self._pooledUiRes = pooledUiRes
end

function PvpSettleUnitItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:SetText(self.ui.Text_Name, self._nameFunc())
  self:SetImage(self.ui.Image_Icon, self._iconFunc())
  self:SetImage(self.ui.Image_Skill, self._iconFunc())
  self:SetImage(self.ui.Image_Name, self._nameFrameFunc and self._nameFrameFunc())
  local showWithMask = self:_ShowWithMask(self._collectionType)
  self.ui.Image_Icon:SetActive(not showWithMask)
  self.ui.Image_Mask:SetActive(showWithMask)
  self:SetActive(self.ui.Image_AwakerFavor, self._showFavorFunc ~= nil and self._showFavorFunc() or false)
  local tmp = self.ui.Text_Name.gameObject:GetComponent(typeof(TMP_Text))
  local viewWidth = self.ui.ScrollView.gameObject.transform.sizeDelta.x
  local textWidth = tmp.preferredWidth
  if viewWidth < textWidth then
    tmp.alignment = TextAlignmentOptions.Left
  else
    tmp.alignment = TextAlignmentOptions.Center
  end
  AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Name, 0, 0, 0, nil, true)
end

function PvpSettleUnitItem:OnExitComponent()
  if self._pooledUiRes and not IsNil(self.gameObject) then
    local uiExport = self.gameObject:GetComponent(typeof(CS.FrameWork.UIExport))
    if not Main.isAppDestroyed then
      pcall(uiExport.ResetObjActive, uiExport)
      PoolManager.Instance:FreeItemUI(self._pooledUiRes)
    end
  end
  self._pooledUiRes = nil
  Super.OnExitComponent(self)
end

function PvpSettleUnitItem:_ShowWithMask(collectionType)
  return table.contains({
    CommonDefine.PVPCollectionType.Weapon
  }, collectionType)
end

return PvpSettleUnitItem
