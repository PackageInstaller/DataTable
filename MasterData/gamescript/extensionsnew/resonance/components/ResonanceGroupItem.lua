local DragGesture = CS.Z1Client.General.DragGesture
local TypeOfScrollRect = typeof(CS.UnityEngine.UI.ScrollRect)
local ResonanceGroupItem, Super = NewViewComponent("ResonanceGroupItem")

function ResonanceGroupItem:ctor(uiNode, view, uiResCls, selectResonancePos, selectResonanceScrollVPos)
  Super.ctor(self, uiNode, view)
  self.ui = uiResCls(uiNode)
  self._selectResonancePos = selectResonancePos
  self._selectResonanceScrollVPos = selectResonanceScrollVPos
  self._resonanceItems = {}
  self._tidToLineGoList = {}
end

function ResonanceGroupItem:OnEnterComponent()
  self:_BindResonanceListView()
  self:_CollectLinkedLines()
  self:_RefreshLinkedLines()
  self:_BindScrollViewGesture()
  self:_AutoSelectFirstResonance()
end

function ResonanceGroupItem:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnResonanceSelectChanged, self._OnResonanceSelectChanged, self)
  self:RegisterNotify(NotifyId.OnResonanceDataChanged, self._OnResonanceDataChanged, self)
end

function ResonanceGroupItem:OnExitComponent()
  self:_UnbindScrollViewGesture()
  self:StopTweenContent()
  Super.OnExitComponent(self)
end

function ResonanceGroupItem:_OnResonanceSelectChanged(selectId)
  self:_ScrollToSelected(selectId)
end

function ResonanceGroupItem:_OnResonanceDataChanged()
  self:_RefreshLinkedLines()
end

function ResonanceGroupItem:_BindResonanceListView()
  local resonances = ResonanceModel.Instance:GetResonancesList()
  local firstResonance = resonances[1]
  if firstResonance then
    ResonanceDataUtils.ActiveFirstResonance(firstResonance.ID)
  end
  local index = 1
  while true do
    local uiNode = self.ui["UI_Chaper_Item_Level_Vibes" .. index - 1]
    if not uiNode then
      break
    end
    local resonanceCfg = resonances[index]
    if not resonanceCfg then
      uiNode:SetActive(false)
    else
      uiNode:SetActive(true)
      local comp = self:AddViewComponent(uiNode, ResonanceItem, resonanceCfg, true)
      self._resonanceItems[resonanceCfg.ID] = {
        index = index - 1,
        resonanceItem = comp
      }
    end
    index = index + 1
  end
  self.ui.Content.transform.localPosition = CS.UnityEngine.Vector3(-940, 0, 0)
end

function ResonanceGroupItem:_CollectLinkedLines()
  self._tidToLineGoList = {}
  local contentTf = self.ui.Group_Content.transform
  for i = 0, contentTf.childCount - 1 do
    local child = contentTf:GetChild(i)
    local lineGo = child.gameObject
    local curIndex, _ = child.name:match("Image_vessel_(%d+)_(%d+)")
    if curIndex then
      local tid = self:_GetResonanceTidByIndex(tonumber(curIndex))
      if tid then
        self._tidToLineGoList[tid] = self._tidToLineGoList[tid] or {}
        table.insert(self._tidToLineGoList[tid], lineGo)
      end
    end
  end
end

function ResonanceGroupItem:_RefreshLinkedLines()
  for tid, lineGoList in pairs(self._tidToLineGoList) do
    local isActive = ResonanceDataUtils.IsResonanceActive(tid)
    for i = 1, #lineGoList do
      local lineGo = lineGoList[i]
      local noActiveLine = lineGo.transform:GetChild(0)
      local activeLine = lineGo.transform:GetChild(1)
      noActiveLine.gameObject:SetActive(not isActive)
      activeLine.gameObject:SetActive(isActive)
    end
  end
end

function ResonanceGroupItem:_GetResonanceTidByIndex(index)
  for tidCur, v in pairs(self._resonanceItems) do
    if v.index == index then
      return tidCur
    end
  end
end

function ResonanceGroupItem:_BindScrollViewGesture()
  self._gesture = self.ui.ScrollView:GetComponent(typeof(DragGesture))
  self._gesture:onDrag("+", System.fn(self, self._OnDragScrollview))
  self._gesture:onPointerDown("+", System.fn(self, self._OnPointerDownUpponScrollview))
  self._gesture:onPointerClick("+", System.fn(self, self._OnPointerClickScrollview))
end

function ResonanceGroupItem:_UnbindScrollViewGesture()
  if not self._gesture then
    return
  end
  self._gesture:onDrag("-", System.fn(self, self._OnDragScrollview))
  self._gesture:onPointerDown("-", System.fn(self, self._OnPointerDownUpponScrollview))
  self._gesture:onPointerClick("-", System.fn(self, self._OnPointerClickScrollview))
  self._gesture = nil
end

function ResonanceGroupItem:_OnPointerDownUpponScrollview()
  self._isDragScrollview = false
end

function ResonanceGroupItem:_OnDragScrollview()
  self:StopTweenContent()
  self._isDragScrollview = true
end

function ResonanceGroupItem:_OnPointerClickScrollview()
  if self._isDragScrollview then
    return
  end
  ResonanceModel.Instance:SetSelectResonanceID(0)
end

function ResonanceGroupItem:_ScrollToSelected(newId)
  if 0 == newId then
    return
  end
  local itemData = self._resonanceItems[newId]
  if not itemData then
    return
  end
  self:_StopScrollRectMotion()
  self:StopTweenContent()
  local node = itemData.resonanceItem.ui.uiNode
  local changePos = self._selectResonancePos.transform.position
  local deltaX = changePos.x - node.transform.position.x
  local lPos = self.ui.Content.transform.position
  self._tweenContent = self.ui.Content.transform:DOMoveX(lPos.x + deltaX, math.min(0.5, math.abs(deltaX) / 60))
end

function ResonanceGroupItem:StopTweenContent()
  if self._tweenContent then
    self._tweenContent:Kill()
    self._tweenContent = nil
  end
end

function ResonanceGroupItem:_StopScrollRectMotion()
  local scrollRect = self.ui.ScrollView:GetComponent(TypeOfScrollRect)
  scrollRect:StopMovement()
end

function ResonanceGroupItem:_AutoSelectFirstResonance()
  local resonances = ResonanceModel.Instance:GetResonancesList()
  for i = #resonances, 1, -1 do
    if ResonanceDataUtils.IsResonanceActive(resonances[i].ID) then
      ResonanceModel.Instance:SetSelectResonanceID(resonances[i].ID)
      return
    end
  end
  if resonances[1] then
    ResonanceModel.Instance:SetSelectResonanceID(resonances[1].ID)
  end
end

return ResonanceGroupItem
