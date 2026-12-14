local GameObject = CS.UnityEngine.GameObject
local ClearAllTextInPrefab = CS.Framework.UIUtilTool.ClearAllTextInPrefab
local FORMATION_ITEM_PREFAB_URL = "UI/UI_Pvp/UI_Pvp_Prefab/UI_Pvp_Item_Formation.prefab"
local PvpTeamSelectGroupItem, Super = NewViewComponent("PvpTeamSelectGroupItem")

function PvpTeamSelectGroupItem:ctor(uiNode, view, itemDataGroup)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_EnchantmentResource(uiNode)
  self._itemDataGroup = itemDataGroup
end

function PvpTeamSelectGroupItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self._itemPrefab = self:LoadAsset(FORMATION_ITEM_PREFAB_URL)
  self:_RebuildChildren()
end

function PvpTeamSelectGroupItem:OnExitComponent()
  self:_ClearChildren()
  Super.OnExitComponent(self)
end

function PvpTeamSelectGroupItem:Refresh(itemDataGroup)
  self._itemDataGroup = itemDataGroup
  if self._itemPrefab then
    self:_RebuildChildren()
  end
end

function PvpTeamSelectGroupItem:_ClearChildren()
  if not self._childGos then
    return
  end
  for _, go in ipairs(self._childGos) do
    GameObject.Destroy(go)
  end
  self._childGos = nil
end

function PvpTeamSelectGroupItem:_RebuildChildren()
  self:_ClearChildren()
  self._childGos = {}
  for _, itemData in ipairs(self._itemDataGroup) do
    local go = GameObject.Instantiate(self._itemPrefab, self.ui.Content.transform)
    UIManager.InitUIPos(self.ui.Content, go)
    ClearAllTextInPrefab(go)
    table.insert(self._childGos, go)
    self:AddViewComponentOnce(go, PvpTeamSelectItem, itemData)
  end
end

return PvpTeamSelectGroupItem
