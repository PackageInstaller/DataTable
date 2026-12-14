local CS = _ENV.CS
local typeof = _ENV.typeof
local RectTransform = CS.UnityEngine.RectTransform
local CopyEnchantGroupItem, Super = NewViewComponent("CopyEnchantGroupItem")

function CopyEnchantGroupItem:ctor(uiNode, view, groupTid, onClickEnchant)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Chapter_Item_EnchantmentResource(uiNode)
  self.groupTid = groupTid
  self._onClickEnchant = onClickEnchant
  self._enchantItemList = {}
end

function CopyEnchantGroupItem:OnEnterComponent()
  self:SetText(self.ui.Text_Overview, EnchantDataUtils.GetEnchantGroupName(self.groupTid))
  self:_SetEnchantList()
  local rectTransform = self.ui.uiNode:GetComponent(typeof(RectTransform))
  rectTransform.sizeDelta = self.binder:GetPreferredSize(self.ui.uiNode)
end

function CopyEnchantGroupItem:RefreshSelectState()
  for _, item in pairs(self._enchantItemList) do
    item:RefreshSelectState()
  end
end

function CopyEnchantGroupItem:_SetEnchantList()
  local list = EnchantDataUtils.GetEnchantListByGroup(self.groupTid)
  for i = 1, #list do
    local enchantTid = list[i]
    local item = self._enchantItemList[i]
    if not item then
      item = self:_CreateEnchantItem(enchantTid)
      self._enchantItemList[i] = item
    else
      local onClick, onSelect = self:_BuildItemFuncs(enchantTid)
      item:UpdateTid(enchantTid)
      item:UpdateClickFunc(onClick)
      item:UpdateSelectFunc(onSelect)
    end
    item:SetActive(true)
  end
  if #self._enchantItemList > #list then
    for i = #list + 1, #self._enchantItemList do
      local item = self._enchantItemList[i]
      if item then
        item:SetActive(false)
      end
    end
  end
end

function CopyEnchantGroupItem:_BuildItemFuncs(enchantTid)
  local function _OnClick()
    if self._onClickEnchant then
      self._onClickEnchant(enchantTid)
    end
  end
  
  local function _OnSelect()
    return self.view.currSelectEnchantTid == enchantTid
  end
  
  return _OnClick, _OnSelect
end

function CopyEnchantGroupItem:_CreateEnchantItem(enchantTid)
  local onClick, onSelect = self:_BuildItemFuncs(enchantTid)
  local uiRes = PoolManager.Instance:GetItemUIResouce(UI_Chaper_Item_Level_EnchantmentResource)
  local uiNode = uiRes.uiNode
  UIManager.InitUIPos(self.ui.Content, uiNode)
  CS.Framework.UIUtilTool.ClearAllTextInPrefab(uiNode)
  uiNode:SetActive(true)
  local comp = self:AddViewComponentOnce(uiNode, CompCommonEnchantItem, enchantTid, onClick, onSelect)
  comp._itemUiRes = uiRes
  return comp
end

return CopyEnchantGroupItem
