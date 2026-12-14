local CompCommonEnchantItem, Super = NewViewComponent("CompCommonEnchantItem")

function CompCommonEnchantItem:ctor(uiNode, view, enchantTid, clickFunc, selectFunc)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Chaper_Item_Level_EnchantmentResource(uiNode)
  self._enchantTid = enchantTid or 0
  self._clickFunc = clickFunc
  self._selectFunc = selectFunc
end

function CompCommonEnchantItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClick))
end

function CompCommonEnchantItem:OnEnterComponent()
  self:_RefreshIcon()
  self:RefreshSelectState()
end

function CompCommonEnchantItem:_OnClick()
  if self._clickFunc then
    self._clickFunc()
  end
end

function CompCommonEnchantItem:_RefreshIcon()
  self:SetImage(self.ui.Image_Icon, EnchantDataUtils.GetEnchantIcon(self._enchantTid))
end

function CompCommonEnchantItem:RefreshSelectState()
  local isChosen = false
  if self._selectFunc then
    isChosen = self._selectFunc()
  end
  self:SetButtonChosen(self.ui.Btn_Click, isChosen)
end

function CompCommonEnchantItem:UpdateTid(enchantTid)
  enchantTid = enchantTid or 0
  if self._enchantTid == enchantTid then
    return
  end
  self._enchantTid = enchantTid
  self:_RefreshIcon()
end

function CompCommonEnchantItem:UpdateClickFunc(clickFunc)
  self._clickFunc = clickFunc
end

function CompCommonEnchantItem:UpdateSelectFunc(selectFunc)
  self._selectFunc = selectFunc
end

function CompCommonEnchantItem:SetActive(active)
  self.view:SetActive(self.ui.uiNode, active)
end

function CompCommonEnchantItem:OnExitComponent()
  if self._itemUiRes and self.ui and not IsNil(self.ui.uiNode) then
    local uiExport = self.ui.uiNode:GetComponent(typeof(CS.FrameWork.UIExport))
    if not Main.isAppDestroyed then
      pcall(uiExport.ResetObjActive, uiExport)
      PoolManager.Instance:FreeItemUI(self._itemUiRes)
    end
  end
  self._itemUiRes = nil
  Super.OnExitComponent(self)
end

return CompCommonEnchantItem
