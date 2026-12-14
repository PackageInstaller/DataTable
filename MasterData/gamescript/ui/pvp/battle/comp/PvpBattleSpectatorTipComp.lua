local PvpBattleSpectatorTipComp, Super = System.NewComponent("PvpBattleSpectatorTipComp")
local MAX_LAYOUT_COUNT = 7

function PvpBattleSpectatorTipComp:ctor(uiNode, isRotation)
  Super.ctor(self)
  self.ui = UI_Pvp_Tip_BattleSpectatorsResource(uiNode)
  self._isRotation = isRotation
  self._itemGoList = {}
end

function PvpBattleSpectatorTipComp:OnBind(binder)
  Super.OnBind(self, binder)
  self.binder = binder
  local rectTrans = self.ui.uiNode:GetComponent(typeof(CS.UnityEngine.RectTransform))
  if rectTrans then
    rectTrans.pivot = self._isRotation and CS.UnityEngine.Vector2(0, 1) or CS.UnityEngine.Vector2(0, 0)
  end
  binder:BindButtonClick(self.ui.Btn_AllRemove, System.fn(self, self._OnClickRemove))
  self:_BindTableView()
  ProtoBase.RegisterDispatcher(self, "Role", "OnWatcherListChange", System.fn(self, self._OnWatcherListChange))
  self:Refresh()
end

function PvpBattleSpectatorTipComp:OnUnbind()
  ProtoBase.UnRegisterDispatcher(self, "Role", "OnWatcherListChange", System.fn(self, self._OnWatcherListChange))
  Super.OnUnbind(self)
end

function PvpBattleSpectatorTipComp:Open()
  self.ui.uiNode:SetActive(true)
  self:Refresh()
end

function PvpBattleSpectatorTipComp:Close()
  self.ui.uiNode:SetActive(false)
end

function PvpBattleSpectatorTipComp:IsOpen()
  return self.ui.uiNode.activeSelf
end

function PvpBattleSpectatorTipComp:Refresh()
  local list = self:_ToSortedList(PvpSpectateDataUtils.GetSpectatorList())
  local count = #list
  if 0 == count then
    self:Close()
    return
  end
  self._list = list
  local useLayout = count <= MAX_LAYOUT_COUNT
  if self.ui.BattleSpectatorsCon then
    self.ui.BattleSpectatorsCon:SetActive(useLayout)
  end
  if self.ui.ScrollView_BattleSpectators then
    self.ui.ScrollView_BattleSpectators:SetActive(not useLayout)
  end
  if useLayout then
    self:_RebuildLayoutItems(list)
  elseif self._tableView then
    self._tableView:ReloadData()
  end
end

function PvpBattleSpectatorTipComp:_BindTableView()
  if not (not self._tableView and self.ui.ScrollView_BattleSpectators) or not self.ui.UI_Pvp_Item_BattleSpectators then
    return
  end
  local sizeDelta = self.ui.UI_Pvp_Item_BattleSpectators.transform.sizeDelta
  self._tableView = self:CreateTableview(self.ui.ScrollView_BattleSpectators, function()
    return self._list and #self._list or 0
  end, function(view, idx)
    return self:_CreateCell(view, idx)
  end, function()
    return sizeDelta.x, sizeDelta.y
  end)
end

function PvpBattleSpectatorTipComp:_CreateCell(view, idx)
  local cell = self:DequeueCell(view, self.ui.UI_Pvp_Item_BattleSpectators)
  local data = self._list[idx]
  self:_RenderItem(cell.gameObject, data)
  return cell
end

function PvpBattleSpectatorTipComp:_ToSortedList(map)
  local list = {}
  for _, spectator in pairs(map) do
    list[#list + 1] = spectator
  end
  table.sort(list, function(a, b)
    return (tonumber(a.uid) or 0) < (tonumber(b.uid) or 0)
  end)
  return list
end

function PvpBattleSpectatorTipComp:_RebuildLayoutItems(list)
  local container = self.ui.BattleSpectatorsCon
  local template = self.ui.UI_Pvp_Item_BattleSpectators
  if not container or not template then
    return
  end
  for i = 1, #self._itemGoList do
    CS.UnityEngine.GameObject.Destroy(self._itemGoList[i])
  end
  self._itemGoList = {}
  for i = 1, #list do
    local itemGo = self.binder:Instantiate(template, container.transform)
    itemGo:SetActive(true)
    self._itemGoList[#self._itemGoList + 1] = itemGo
    self:_RenderItem(itemGo, list[i])
  end
end

function PvpBattleSpectatorTipComp:_RenderItem(itemGo, spectator)
  local itemUI = UI_Pvp_Item_BattleSpectatorsResource(itemGo)
  if itemUI.Text_Name then
    self.binder:SetText(itemUI.Text_Name, spectator.name or "")
  end
  if itemUI.Btn_Remove then
    self.binder:BindButtonClick(itemUI.Btn_Remove, function()
      self:_OnClickRemove(spectator)
    end)
  end
end

function PvpBattleSpectatorTipComp:_OnWatcherListChange()
  if self.ui.uiNode.activeSelf then
    self:Refresh()
  end
end

function PvpBattleSpectatorTipComp:_OnClickRemove(spectator)
  if spectator and spectator.uid then
    PvpSpectateDataUtils.ReqKickSpectator(spectator.uid, function()
      self:Refresh()
    end)
  else
    PvpSpectateDataUtils.ReqKickAllSpectator(function()
      self:Refresh()
    end)
  end
end

return PvpBattleSpectatorTipComp
