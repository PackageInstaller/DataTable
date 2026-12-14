local MAX_DISPLAY_COUNT = CommonDefine.MaxNodeOptionNum or 4
local WorldStageEventOptionView, Super = NewClass("WorldStageEventOptionView", BaseView)
WorldStageEventOptionView.uiResCls = UI_Dbgcopy_Panel_ShowResource

function WorldStageEventOptionView:ctor(optionDisplayList)
  Super.ctor(self)
  self._optionDisplayList = optionDisplayList
  self._model = WorldStageEventOptionModel(optionDisplayList)
  self._displayItemUIs = {}
  self._cardComps = {}
end

function WorldStageEventOptionView:OnBuildView()
  self:_InitDisplayListItems()
end

function WorldStageEventOptionView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Click_Down, System.fn(self, self._OnClickNext))
  self:AddButtonClickListener(self.ui.Btn_Click_UP, System.fn(self, self._OnClickPrev))
end

function WorldStageEventOptionView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.CSSendEvent, System.fn(self, self._OnCSEvent))
end

function WorldStageEventOptionView:OnEnterView()
  Super.OnEnterView(self)
  self._model:Init()
  self.ui.ScrollView:SetActive(false)
  self:_RefreshAll()
end

function WorldStageEventOptionView:OnExitView()
  self:_ClearCardComps()
  Super.OnExitView(self)
end

function WorldStageEventOptionView:_InitDisplayListItems()
  for index = 1, MAX_DISPLAY_COUNT do
    local node = self.ui["UI_Dbgcopy_Item_Select_Creation_Quote" .. index]
    if node then
      local itemUI = UI_Dbgcopy_Item_Select_Creation_QuoteResource(node)
      self._displayItemUIs[index] = itemUI
      self:AddButtonClickListener(itemUI.Btn_Click, System.bind(self._OnClickDisplayItem, self, index))
    end
  end
end

function WorldStageEventOptionView:_ClearCardComps()
  for index, comp in pairs(self._cardComps) do
    if comp then
      self:RemoveViewComponentOnce(self.ui["Card_" .. index], CompWorldStageCardSelectItem)
    end
  end
  self._cardComps = {}
end

function WorldStageEventOptionView:_RefreshAll()
  self:_RefreshPageButton()
  self:_RefreshByShowType()
end

function WorldStageEventOptionView:_RefreshPageButton()
  local showCount = self._model:GetDisplayCount()
  local showMulti = showCount > 1
  self.ui.Group_UP:SetActive(showMulti)
  self.ui.Group_Down:SetActive(showMulti)
end

function WorldStageEventOptionView:_RefreshByShowType()
  local showType = self._model:GetCurShowType()
  self.ui.UI_Dbgcopy_Popup_Display_List:SetActive(showType == CommonDefine.WorldEventOptionType.DisplayListPanel)
  self.ui.UI_Dbgcopy_Popup_Display:SetActive(showType == CommonDefine.WorldEventOptionType.DisplayPanel)
  self.ui.UI_Dbgcopy_Popup_Display_Card:SetActive(showType == CommonDefine.WorldEventOptionType.DisplayCardList)
  if showType == CommonDefine.WorldEventOptionType.DisplayListPanel then
    self:_RefreshDisplayListPanel()
  elseif showType == CommonDefine.WorldEventOptionType.DisplayPanel then
    self:_RefreshDisplayPanel()
  elseif showType == CommonDefine.WorldEventOptionType.DisplayCardList then
    self:_RefreshDisplayCardList()
  end
end

function WorldStageEventOptionView:_RefreshDisplayListPanel()
  local argList = self._model:GetArgList()
  for index = 1, MAX_DISPLAY_COUNT do
    local itemUI = self._displayItemUIs[index]
    local data = argList[index]
    if itemUI then
      itemUI.uiNode:SetActive(nil ~= data)
    end
    if data and itemUI then
      local cfgName = data.cfgName
      local cfgId = data.cfgId
      self:SetText(itemUI.Text_Creation_Name, self._model:GetDisplayName(cfgName, cfgId))
      self:SetText(itemUI.Text_Creation_Creation, self._model:GetDisplaySubName(cfgName, cfgId))
      self:SetText(itemUI.Text_Creation_Desc, self._model:GetDisplayDescription(cfgName, cfgId))
      self:SetImage(itemUI.Image_Icon, self._model:GetDisplayIcon(cfgName, cfgId) or "")
    end
  end
  local listRes = UIBaseResource(self.ui.UI_Dbgcopy_Popup_Display_List)
  if listRes and listRes.UI_Common_Item_Btn_2 then
    listRes.UI_Common_Item_Btn_2:SetActive(false)
  end
end

function WorldStageEventOptionView:_RefreshDisplayPanel()
  local argList = self._model:GetArgList()
  local data = argList[1]
  if not data then
    return
  end
  local cfgName = data.cfgName
  local cfgId = data.cfgId
  self:SetText(self.ui.Text_Special, self._model:GetDisplaySpecialDesc(cfgName, cfgId))
  self:SetText(self.ui.Text_Introduce, self._model:GetDisplayDescription(cfgName, cfgId))
  self:SetText(self.ui.Text_Enchantment, self._model:GetDisplaySubName(cfgName, cfgId))
  self:SetText(self.ui.Text_Title, self._model:GetDisplayName(cfgName, cfgId))
  self:SetImage(self.ui.Image_Icon, self._model:GetDisplayIcon(cfgName, cfgId) or "")
  self:BindTimer(0.02, 0, nil, function()
    StrUtils.SetPreferredHeight(self.ui.Text_Special)
    StrUtils.SetPreferredHeight(self.ui.Text_Introduce)
  end)
end

function WorldStageEventOptionView:_RefreshDisplayCardList()
  local argList = self._model:GetArgList()
  local nodeIndex = 1
  while true do
    local node = self.ui["Card_" .. nodeIndex]
    local data = argList[nodeIndex]
    if not node then
      break
    end
    if not data then
      node:SetActive(false)
      if self._cardComps[nodeIndex] then
        self:RemoveViewComponentOnce(node, CompWorldStageCardSelectItem)
        self._cardComps[nodeIndex] = nil
      end
    else
      node:SetActive(true)
      local comp = self._cardComps[nodeIndex]
      if not comp or comp.data.cardTid ~= data.cfgId then
        if comp then
          self:RemoveViewComponentOnce(node, CompWorldStageCardSelectItem)
        end
        comp = self:AddViewComponent(node, CompWorldStageCardSelectItem, {
          runeTid = nil,
          cardUid = nil,
          cardTid = data.cfgId
        })
        self._cardComps[nodeIndex] = comp
      end
    end
    nodeIndex = nodeIndex + 1
  end
end

function WorldStageEventOptionView:_OnClickPrev()
  local idx = self._model:GetCurShowIdx() - 1
  self._model:SetCurShowIdx(idx)
  self:_RefreshAll()
end

function WorldStageEventOptionView:_OnClickNext()
  local idx = self._model:GetCurShowIdx() + 1
  self._model:SetCurShowIdx(idx)
  self:_RefreshAll()
end

function WorldStageEventOptionView:_OnClickDisplayItem(index)
  local argList = self._model:GetArgList()
  local data = argList[index]
  if not data then
    return
  end
  local cfgName = data.cfgName
  local cfgId = data.cfgId
  local desc = self._model:GetDisplayDescription(cfgName, cfgId)
  if StrUtils.CheckDescContainKeywords(desc) then
    local itemUI = self._displayItemUIs[index]
    if itemUI then
      UIManager.Instance:Reopen(Urls.CommonCardKeyWorldDescPanel, {desc}, itemUI.uiNode)
    end
  end
end

function WorldStageEventOptionView:_OnCSEvent(eventName, _)
  if "OnStartGrabScreen" ~= eventName then
    return
  end
  self.ui.ScrollView:SetActive(true)
end

return WorldStageEventOptionView
