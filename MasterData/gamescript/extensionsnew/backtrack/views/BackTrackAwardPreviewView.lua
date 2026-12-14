local BackTrackAwardPreviewView, Super = NewClass("BackTrackAwardPreviewView", BaseView)
BackTrackAwardPreviewView.uiResCls = UI_Awaker_Popup_Preview_TipResource

function BackTrackAwardPreviewView:ctor(itemList)
  Super.ctor(self)
  self._itemList = itemList
  self._awardTableView = nil
end

function BackTrackAwardPreviewView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
end

function BackTrackAwardPreviewView:OnEnterView()
  Super.OnEnterView(self)
  self:_BuildAwardListView()
end

function BackTrackAwardPreviewView:OnExitView()
  Super.OnExitView(self)
end

function BackTrackAwardPreviewView:_BuildAwardListView()
  local prefab = self.ui.UI_Common_Item_WuPin_Type2
  local cellW, cellH = prefab.transform.sizeDelta.x, prefab.transform.sizeDelta.y
  self._awardCellPrefab = prefab
  self._awardTableView = self:CreateTableview(self.ui.ScrollView, function()
    return #(self._itemList or {})
  end, function(view, idx)
    return self:_OnAwardCellAtIndex(view, idx)
  end, function()
    return cellW, cellH
  end)
  
  function self._awardTableView.reloadFinishCallback()
    self._awardTableView.reloadFinishCallback = nil
    self:CenterTableviewContentIfNeeded(self.ui.ScrollView, self._awardTableView, #(self._itemList or {}), cellW)
  end
  
  self._awardTableView:ReloadData()
end

function BackTrackAwardPreviewView:_OnAwardCellAtIndex(view, idx)
  local itemData = self._itemList[idx]
  if not itemData then
    return nil
  end
  local cell = self:DequeueCell(view, self._awardCellPrefab)
  self:AddViewComponentOnce(cell.gameObject, CompPublicIconItemType2, itemData)
  return cell
end

return BackTrackAwardPreviewView
