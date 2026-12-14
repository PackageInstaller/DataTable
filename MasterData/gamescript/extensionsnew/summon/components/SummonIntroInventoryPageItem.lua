local SummonIntroInventoryPageItem, Super = NewViewComponent("SummonIntroInventoryPageItem")
local GameObject = CS.UnityEngine.GameObject
local SPACE = 24
local CELLCOUNT_PER_ROW = 9

function SummonIntroInventoryPageItem:ctor(uiNode, view, inventory)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Item_ProbabilityResource(uiNode)
  self._inventory = inventory
  self._cellGoList = {}
end

function SummonIntroInventoryPageItem:OnEnterComponent()
  self:_RefreshView()
end

function SummonIntroInventoryPageItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonIntroInventoryPageItem:_RefreshView()
  self:SetText(self.ui.Text_Title, self._inventory.title)
  self:SetText(self.ui.Text_Desc, self._inventory.desc)
  self.ui.Cell_Template:SetActive(false)
  local cellRootTrans = self.ui.Root_Cells.transform
  local sizeDelta = self.ui.Cell_Template.transform.sizeDelta
  local cellCount = #self._inventory.cells
  for index, cellData in ipairs(self._inventory.cells) do
    local cellGO = self._cellGoList[index]
    if not cellGO then
      cellGO = GameObject.Instantiate(self.ui.Cell_Template, cellRootTrans).gameObject
      table.insert(self._cellGoList, cellGO)
    end
    cellGO:SetActive(true)
    local upTF = cellGO.transform:Find("Text_Up")
    local upGO = upTF and upTF.gameObject
    if upGO then
      upGO:SetActive(cellData.showTagType and 1 == cellData.showTagType or false)
    end
    local limitTF = cellGO.transform:Find("Text_Limit")
    local limitGO = limitTF and limitTF.gameObject
    if limitGO then
      limitGO:SetActive(cellData.showTagType and 2 == cellData.showTagType or false)
      self:SetText(limitGO, LT.Text("SummonLimitDesc"))
    end
    local itemGO = cellGO.transform:Find("Group_Item/Icon_Article").gameObject
    local qualityGO = cellGO.transform:Find("Group_Item/Image_Quality").gameObject
    local rateGO = cellGO.transform:Find("Group_Item/Text_Article_Number").gameObject
    self:SetImage(itemGO, ItemDataUtils.GetIcon(cellData.tid))
    self:SetImage(qualityGO, ItemDataUtils.GetQualityIcon(cellData.tid))
    self:SetText(rateGO, cellData.text)
    self:AddButtonClickListener(cellGO, function()
      ItemDataUtils.ShowItemDetailTips(self.binder, cellGO, nil, cellData.tid)
    end)
    local idx = index - 1
    local row = math.floor(idx / CELLCOUNT_PER_ROW)
    local col = idx % CELLCOUNT_PER_ROW
    CS.Framework.TransformUtil.SetAnchoredPos(cellGO.transform, (sizeDelta.x + SPACE) * col, (sizeDelta.y + SPACE) * row * -1)
  end
  for i = cellCount + 1, #self._cellGoList do
    self._cellGoList[i]:SetActive(false)
  end
  self.ui.Text_Desc.transform.anchoredPosition = CS.UnityEngine.Vector2(0, -self:_GetCellsHeight())
end

function SummonIntroInventoryPageItem:_GetCellsHeight()
  local cellCount = math.ceil(#self._inventory.cells / CELLCOUNT_PER_ROW)
  local cellHeight = self.ui.Cell_Template.transform.sizeDelta.y * cellCount
  local spaceHeight = (cellCount - 1) * SPACE
  return cellHeight + spaceHeight + 113
end

return SummonIntroInventoryPageItem
