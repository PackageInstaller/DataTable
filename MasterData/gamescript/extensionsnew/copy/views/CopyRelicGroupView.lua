local RelicGroupTabType = CommonDefine.RelicGroupTabType
local CreationsNumPerLine = 7
local TagCreation_Title = 100
local TagCreation_Item = 101
local TableCellType = {CreationTitle = 1, CreationItem = 2}
local CellsGameObject = {
  [TableCellType.CreationTitle] = {
    tag = TagCreation_Title,
    go = "Item_Creation_Title"
  },
  [TableCellType.CreationItem] = {
    tag = TagCreation_Item,
    go = "Item_Creation"
  }
}
local CopyRelicGroupView, Super = NewClass("CopyRelicGroupView", BaseView)
CopyRelicGroupView.uiResCls = UI_Chaper_Popup_DetailedResource

function CopyRelicGroupView:ctor(stageTid, relicGroupList)
  Super.ctor(self)
  self.stageTid = stageTid
  self.relicGroupList = relicGroupList or MainCopyDataUtils.GetRelicGroups(stageTid)
  self.enchantGroupList = MainCopyDataUtils.GetEnchantGroups(stageTid)
  self.showTab = RelicGroupTabType.RELIC
  self.currSelectRelicTid = 0
  self.currSelectEnchantTid = 0
  self._enchantGroupComps = {}
end

function CopyRelicGroupView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self._OnClickClose))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self._OnClickClose))
  self:AddButtonClickListener(self.ui.Btn_Creation, System.fn(self, self._OnClickTabRelic))
  self:AddButtonClickListener(self.ui.Btn_Enchantment, System.fn(self, self._OnClickTabEnchant))
  self:AddUICustomInputlistener(self.ui.Text_Introduce_2, System.fn(self, self._OnHoverRelicDesc))
end

function CopyRelicGroupView:OnBuildView()
  Super.OnBuildView(self)
  self:_CreateCreationTableview()
  self:_InitEnchantExpandList()
end

function CopyRelicGroupView:OnEnterView()
  Super.OnEnterView(self)
  self.ui.Group_Keyword_Creation:SetActive(false)
  self.ui.Group_Keyword_Enchant:SetActive(false)
  self:_RefreshTabStatus()
  self:_RefreshRelicInformation()
  self:_RefreshEnchantInformation()
  self:_RefreshCreationList()
  self:_SetChooseFirstRelic()
end

function CopyRelicGroupView:OnExitView()
  if self.enchantExpandListView then
    self.enchantExpandListView:ResetAll()
    self.enchantExpandListView = nil
  end
  self._enchantGroupComps = {}
  Super.OnExitView(self)
end

function CopyRelicGroupView:_OnClickClose()
  self:Close()
end

function CopyRelicGroupView:_OnClickTabRelic()
  self.showTab = RelicGroupTabType.RELIC
  self:_RefreshTabStatus()
  self:_SetChooseFirstRelic()
end

function CopyRelicGroupView:_OnClickTabEnchant()
  self.showTab = RelicGroupTabType.ENCHANT
  self:_RefreshTabStatus()
  self:_SetChooseFirstEnchant()
end

function CopyRelicGroupView:_OnHoverRelicDesc(hover)
  if not hover then
    self.ui.Group_Keyword_Creation:SetActive(false)
  end
end

function CopyRelicGroupView:_RefreshTabStatus()
  local isShowRelic = self.showTab == RelicGroupTabType.RELIC
  local isRelicGroupEmpty = #self.relicGroupList <= 0
  local isEnchantGroupEmpty = #self.enchantGroupList <= 0
  self:SetActive(self.ui.Image_Creation, isShowRelic)
  self:SetActive(self.ui.Image_Enchantment, not isShowRelic)
  self:SetActive(self.ui.Image_Creation_Empty, isRelicGroupEmpty)
  self:SetActive(self.ui.Image_Enchantment_Empty, isEnchantGroupEmpty)
  self:SetActive(self.ui.Image_Show_Creation, not isRelicGroupEmpty)
  self:SetActive(self.ui.Image_Show_Enchantment, not isEnchantGroupEmpty)
  self:SetButtonChosen(self.ui.Btn_Creation, isShowRelic)
  self:SetButtonChosen(self.ui.Btn_Enchantment, not isShowRelic)
end

function CopyRelicGroupView:_SetCurrSelectRelicTid(relicTid)
  relicTid = relicTid or 0
  if self.currSelectRelicTid == relicTid then
    return
  end
  self.currSelectRelicTid = relicTid
  self:_RefreshRelicInformation()
  self.creationTableview:Refresh()
end

function CopyRelicGroupView:_OnClickRelic(relicTid)
  self:_SetCurrSelectRelicTid(relicTid)
end

function CopyRelicGroupView:_IsRelicChoosed(_, relicTid)
  return self.currSelectRelicTid == relicTid
end

function CopyRelicGroupView:_SetChooseFirstRelic()
  if #self.relicGroupList > 0 then
    local groupId = self.relicGroupList[1]
    local list = RelicDataUtils.GetRelicListByGroup(groupId)
    if #list > 0 then
      self:_SetCurrSelectRelicTid(list[1])
    end
  end
end

function CopyRelicGroupView:_RefreshRelicInformation()
  local relicTid = self.currSelectRelicTid
  self:SetText(self.ui.Text_Creation, RelicDataUtils.GetTypeName(relicTid))
  self:SetText(self.ui.Text_Title, RelicDataUtils.GetRelicName(relicTid))
  self:SetText(self.ui.Text_Introduce_2, self:_GetRelicDesc(relicTid), nil, nil, true)
  self:SetText(self.ui.Text_Match, RelicDataUtils.GetStoryDesc(relicTid))
  self:SetImage(self.ui.Image_Icon_2, RelicDataUtils.GetRelicIcon(relicTid))
  CS.Framework.UIUtilTool.RefreshLayoutImmediate(self.ui.Content_Creation)
end

function CopyRelicGroupView:_GetRelicDesc(relicTid)
  if not relicTid then
    return
  end
  local desc = RelicDataUtils.GetRelicDesc(relicTid, nil, self.stageTid)
  return desc and LT.Text(desc) or ""
end

function CopyRelicGroupView:_SetCurrSelectEnchantTid(enchantTid)
  enchantTid = enchantTid or 0
  if self.currSelectEnchantTid == enchantTid then
    return
  end
  self.currSelectEnchantTid = enchantTid
  self:_RefreshEnchantInformation()
  self:_RefreshEnchantItemSelected()
end

function CopyRelicGroupView:_OnClickEnchant(enchantTid)
  self:_SetCurrSelectEnchantTid(enchantTid)
end

function CopyRelicGroupView:_SetChooseFirstEnchant()
  if #self.enchantGroupList > 0 then
    local groupId = self.enchantGroupList[1]
    local list = EnchantDataUtils.GetEnchantListByGroup(groupId)
    if #list > 0 then
      self:_SetCurrSelectEnchantTid(list[1])
    end
  end
end

function CopyRelicGroupView:_RefreshEnchantInformation()
  local enchantTid = self.currSelectEnchantTid
  self:SetText(self.ui.Text_Qualitytitle, EnchantDataUtils.GetEnchantName(enchantTid))
  self:SetText(self.ui.Text_Introduce_1, SkillUtils.GetEnchantDesc(enchantTid, self.stageTid), nil, nil, true)
  self:SetText(self.ui.Text_Enchantment, EnchantDataUtils.GetTypeName(enchantTid))
  self:SetImage(self.ui.Image_Icon_1, EnchantDataUtils.GetEnchantIcon(enchantTid))
  CS.Framework.UIUtilTool.RefreshLayoutImmediate(self.ui.Content_Enchantment)
end

function CopyRelicGroupView:_RefreshEnchantItemSelected()
  for _, comp in pairs(self._enchantGroupComps) do
    comp:RefreshSelectState()
  end
end

function CopyRelicGroupView:_CreateCreationTableview()
  self.creationTableview = self:CreateTableview(self.ui.ScrollView_Creation, System.fn(self, self._GetCreationViewDataCount), System.fn(self, self._OnCreationCellAtIndex), System.fn(self, self._OnCreationCellSizeForIndex))
end

function CopyRelicGroupView:_GenCreationViewData()
  self.creationViewData = {}
  for i = 1, #self.relicGroupList do
    local groupTid = self.relicGroupList[i]
    local relics = RelicDataUtils.GetRelicListByGroup(groupTid)
    if #relics > 0 then
      table.insert(self.creationViewData, {
        tableCellType = TableCellType.CreationTitle,
        groupTid = groupTid
      })
      for k = 1, #relics, CreationsNumPerLine do
        local relicTids = {}
        for j = 0, CreationsNumPerLine - 1 do
          local relicTid = relics[k + j]
          if not relicTid then
            break
          end
          table.insert(relicTids, relicTid)
        end
        if #relicTids > 0 then
          table.insert(self.creationViewData, {
            tableCellType = TableCellType.CreationItem,
            relicTids = relicTids
          })
        end
      end
    end
  end
end

function CopyRelicGroupView:_RefreshCreationList()
  self:_GenCreationViewData()
  self.creationTableview:ReloadData()
end

function CopyRelicGroupView:_GetCreationViewDataCount()
  return #self.creationViewData
end

function CopyRelicGroupView:_OnCreationCellAtIndex(view, index)
  local cellCfg = self.creationViewData[index]
  local cellGoCfg = CellsGameObject[cellCfg.tableCellType]
  local cell = self:DequeueCellByTag(view, cellGoCfg.tag, self.ui[cellGoCfg.go])
  if cellCfg.tableCellType == TableCellType.CreationTitle then
    self:_FillCreationTitleCell(cell, cellCfg)
  elseif cellCfg.tableCellType == TableCellType.CreationItem then
    self:_FillCreationsCell(cell, cellCfg)
  end
  return cell
end

function CopyRelicGroupView:_OnCreationCellSizeForIndex(view, index)
  local cellCfg = self.creationViewData[index]
  if cellCfg.tableCellType == TableCellType.CreationTitle then
    return 980, 80
  elseif cellCfg.tableCellType == TableCellType.CreationItem then
    return 980, 126
  end
end

function CopyRelicGroupView:_FillCreationTitleCell(cell, cellCfg)
  local text_Overview = cell.transform:Find("Text_Overview")
  self:SetText(text_Overview, RelicDataUtils.GetRelicGroupName(cellCfg.groupTid))
end

function CopyRelicGroupView:_FillCreationsCell(cell, cellCfg)
  local relicTids = cellCfg.relicTids
  for i = 1, #relicTids do
    local go = cell.transform:GetChild(i - 1).gameObject
    local itemData = {
      tid = relicTids[i],
      onClick = System.fn(self, self._OnClickRelic),
      isChoosed = System.fn(self, self._IsRelicChoosed),
      isRelic = true,
      hideGroupDown = true
    }
    self:SetIcon(MaterialIconType.CommonIcon, go, itemData)
  end
  for i = #relicTids + 1, CreationsNumPerLine do
    local go = cell.transform:GetChild(i - 1).gameObject
    self:ClearIcon(go)
  end
end

function CopyRelicGroupView:_InitEnchantExpandList()
  local scrollRect = self.ui.ScrollView_Enchantment:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect))
  if scrollRect then
    scrollRect.scrollSensitivity = 50
  end
  self.enchantExpandListView = self.ui.ScrollView_Enchantment:GetComponent(typeof(CS.Z1ScrollView.ExpandListView))
  local count = #self.enchantGroupList
  if count <= 0 then
    return
  end
  self.enchantExpandListView:Init(count, function()
    return "UI_Chapter_Item_Overview"
  end, function(itemObj, index)
    self:_UpdateEnchantGroupItem(itemObj.gameObject, index)
  end, function(index)
    self:_OnRecycleEnchantGroupItem(index)
  end)
end

function CopyRelicGroupView:_UpdateEnchantGroupItem(itemGo, index)
  local groupTid = self.enchantGroupList[index]
  local comp = self:AddViewComponentOnce(itemGo, CopyEnchantGroupItem, groupTid, System.fn(self, self._OnClickEnchant))
  self._enchantGroupComps[index] = comp
end

function CopyRelicGroupView:_OnRecycleEnchantGroupItem(index)
  local comp = self._enchantGroupComps[index]
  if comp then
    self:RemoveViewComponentOnce(comp.gameObject, CopyEnchantGroupItem)
    self._enchantGroupComps[index] = nil
  end
end

return CopyRelicGroupView
