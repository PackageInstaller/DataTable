local SummonHistoryPage, Super = NewViewComponent("SummonHistoryPage")
local ItemType = CommonDefine.ItemType

function SummonHistoryPage:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Popup_Detail_TipResource(uiNode)
  self._model = SummonPanelModel.Instance
end

function SummonHistoryPage:OnEnterComponent()
  self:_RefreshView()
end

function SummonHistoryPage:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonHistoryPage:_RefreshView()
  local model = self._model
  self:SetText(self.ui.Text_Page, model:GetHistoryCurPageNum())
  self:SetText(self.ui.Text_Mtrl_Type, LT.Text("SummonTypeText_" .. (model:GetHistoryCurSummonType() or 0)))
  local isFirstPage = model:GetHistoryCurPageNum() == model:GetHistoryMinPageNum()
  self.ui.Icon_Normal_UP:SetActive(not isFirstPage)
  self.ui.Icon_Disable_UP:SetActive(isFirstPage)
  local isLastPage = model:GetHistoryCurPageNum() == model:GetHistoryMaxPageNum()
  self.ui.Icon_Normal_Down:SetActive(not isLastPage)
  self.ui.Icon_Disable_Down:SetActive(isLastPage)
  local hasCount = 0 ~= SummonDataUtils.GetSummonHistoryCount(model:GetHistoryCurSummonType())
  self.ui.Image_Sort:SetActive(hasCount)
  self.ui.Text_C_Not:SetActive(not hasCount)
  self.ui.ScrollView_Type:SetActive(model:IsHistoryShowTypeList())
  self:AddButtonClickListener(self.ui.Btn_Click_UP, System.fn(self, self._OnBtnClickUp))
  self:AddButtonClickListener(self.ui.Btn_Click_Down, System.fn(self, self._OnBtnClickDown))
  self:AddButtonClickListener(self.ui.Btn_Select_Mtrl_Type, System.fn(self, self._OnTypeListClick))
  self:AddButtonClickListener(self.ui.Btn_Type_List_Mask, System.fn(self, self._OnCloseTypeList))
  self:_RefreshHistoryItems()
  self:_RefreshTypeList()
end

function SummonHistoryPage:_RefreshHistoryItems()
  local model = self._model
  model:SetHistoryCurShowItemGroup(SummonDataUtils.GetSummonHistory(model:GetHistoryCurSummonType(), model:GetHistoryCurPageNum()))
  local showItemGroup = model:GetHistoryCurShowItemGroup()
  local onePageShowNum = model:GetHistoryOnePageShowNum()
  for i = 1, onePageShowNum do
    local obj = self.ui["UI_Summon_Item_Ranking_" .. i]
    local showData = showItemGroup[i]
    if showData then
      local summontype = showData.type
      local itemTid = showData.itemTid
      local itemCfg = DT.Item[itemTid]
      local timeStamp = showData.timestamp
      local itemType = itemCfg.Type == ItemType.AwakerItem and "Awaker" or itemCfg.Type
      local itemData = {
        itemTid = itemTid,
        itemType = LT.Text("ItemType_" .. itemType),
        poolType = LT.Text("SummonTypeText_" .. summontype),
        summonTime = TimeUtils.TimestampToString(timeStamp)
      }
      self:AddViewComponent(obj, SummonHistoryContentItem, itemData)
    end
    obj:SetActive(nil ~= showData)
  end
end

function SummonHistoryPage:_RefreshTypeList()
  local model = self._model
  local summonTypeList = model:GetHistorySummonTypeList()
  if not summonTypeList then
    return
  end
  local selfRef = self
  if not self._typeTableView then
    self._typeTableView = self:CreateTableview(self.ui.ScrollView_Type, function()
      return #summonTypeList
    end, function(view, index)
      local cell = view:DequeueCell()
      cell = cell or view:AddChild(self.ui.UI_Summon_Btn_Suit)
      local summonType = summonTypeList[index]
      local itemData = {
        clickCb = function()
          SummonDataUtils.ReqSummonHistory(summonType, 1, function()
            model:SetHistoryCurSummonType(summonType)
            model:SetHistoryShowTypeList(false)
            selfRef:_RefreshView()
          end)
        end,
        summonType = summonType
      }
      selfRef:AddViewComponent(cell.gameObject, SummonHistoryTypeItem, itemData)
      return cell
    end, function(_, _)
      return 200, 50
    end)
  end
  self._typeTableView:ReloadData()
end

function SummonHistoryPage:_OnTypeListClick()
  local model = self._model
  model:SetHistoryShowTypeList(not model:IsHistoryShowTypeList())
  self:_RefreshView()
end

function SummonHistoryPage:_OnBtnClickUp()
  local model = self._model
  model:SetHistoryCurPageNum(model:GetHistoryCurPageNum() - 1)
  self:_RefreshView()
end

function SummonHistoryPage:_OnBtnClickDown()
  local model = self._model
  if model:GetHistoryCurPageNum() ~= model:GetHistoryMaxPageNum() then
    SummonDataUtils.ReqSummonHistory(model:GetHistoryCurSummonType(), model:GetHistoryCurPageNum() + 1, function()
      model:SetHistoryCurPageNum(model:GetHistoryCurPageNum() + 1)
      self:_RefreshView()
    end)
  end
end

function SummonHistoryPage:_OnCloseTypeList()
  self._model:SetHistoryShowTypeList(false)
  self:_RefreshView()
end

return SummonHistoryPage
