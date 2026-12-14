local EmojiPickerView, Super = NewClass("EmojiPickerView", BaseView)
EmojiPickerView.uiResCls = UI_Social_Tip_AddEmojiResource
local TAB = {Recent = 1, All = 2}

function EmojiPickerView:ctor(viewData)
  Super.ctor(self)
  self._onPick = viewData and viewData.onPick or nil
  self._curTab = TAB.All
  self._pickList = {}
  self._allEmojiList = {}
end

function EmojiPickerView:OnBuildView()
  self:_CreateTableView()
end

function EmojiPickerView:OnEnterView()
  Super.OnEnterView(self)
  self._allEmojiList = self:_BuildAllEmojiList()
  local defaultRecent = EmojiModel.Instance:HasRecentEmoji()
  self._curTab = defaultRecent and TAB.Recent or TAB.All
  self:SetZ1Toggle(self.ui.Toggle_Recent, defaultRecent, true)
  self:SetZ1Toggle(self.ui.Toggle_All, not defaultRecent, true)
  self:_RefreshToggleTextColor()
  self:_RefreshList()
end

function EmojiPickerView:OnExitView()
  Super.OnExitView(self)
  EmojiModel.Instance:SaveRecentEmoji()
end

function EmojiPickerView:RegisterEvents()
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_Recent, System.fn(self, self._OnToggleRecent))
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_All, System.fn(self, self._OnToggleAll))
  if self.ui.Btn_Mask then
    self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  end
end

function EmojiPickerView:_OnToggleRecent(isOn)
  if not isOn then
    return
  end
  self._curTab = TAB.Recent
  self:_RefreshToggleTextColor()
  self:_RefreshList()
end

function EmojiPickerView:_OnToggleAll(isOn)
  if not isOn then
    return
  end
  self._curTab = TAB.All
  self:_RefreshToggleTextColor()
  self:_RefreshList()
end

function EmojiPickerView:_OnClickEmojiItem(tid)
  if not tid then
    return
  end
  EmojiModel.Instance:AddRecentEmoji(tid)
  if self._onPick then
    self._onPick(tid)
  end
  self:Close()
end

function EmojiPickerView:_CreateTableView()
  self.tableView = self:CreateTableview(self.ui.EmojiView, function()
    return #self._pickList
  end, function(view, index)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(self.ui.UI_Pvp_Item_Expression)
    self:AddViewComponentOnce(cell.gameObject, EmojiItemWidget, self._pickList[index], UI_Pvp_Item_ExpressionResource)
    return cell
  end)
end

function EmojiPickerView:_RefreshToggleTextColor()
  local recentOn = self._curTab == TAB.Recent
  self:SetZ1ToggleTextColorType(self.ui.Toggle_Recent, recentOn and CommonDefine.ColorType.Light or CommonDefine.ColorType.Dark)
  self:SetZ1ToggleTextColorType(self.ui.Toggle_All, recentOn and CommonDefine.ColorType.Dark or CommonDefine.ColorType.Light)
end

function EmojiPickerView:_RefreshList()
  local list
  if self._curTab == TAB.Recent then
    list = self:_BuildRecentList()
  else
    list = self._allEmojiList
  end
  local clickCB = System.fn(self, self._OnClickEmojiItem)
  for _, data in ipairs(list) do
    data.clickCB = clickCB
    data.showGray = false
  end
  self._pickList = list
  self.tableView:ReloadData()
end

function EmojiPickerView:_BuildAllEmojiList()
  local list = {}
  for _, itemData in ipairs(EmojiModel.Instance:GetOwnEmojiList()) do
    table.insert(list, {
      iconId = itemData.tid
    })
  end
  return list
end

function EmojiPickerView:_BuildRecentList()
  local allMap = {}
  for _, item in ipairs(self._allEmojiList) do
    allMap[item.iconId] = item
  end
  local list = {}
  for _, tid in ipairs(EmojiModel.Instance:GetRecentEmoji()) do
    local item = allMap[tonumber(tid)]
    if item then
      table.insert(list, item)
    end
  end
  return list
end

return EmojiPickerView
