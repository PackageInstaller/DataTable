local SummonListItem, Super = NewViewComponent("SummonListItem")

function SummonListItem:ctor(uiNode, view, showPoolData, clickCb)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Item_ListResource(uiNode)
  self._showPoolData = showPoolData
  self._poolTidList = showPoolData.poolTidList
  self._clickCb = clickCb
  self._firstPoolId = showPoolData.poolTidList[1]
  self._firstPoolCfg = SummonDataUtils.GetSummonConfig(self._firstPoolId)
end

function SummonListItem:OnEnterComponent()
  self:_RefreshSelect()
  if self.ui.Image_Mask_UnSelect then
    self.ui.Image_Mask_UnSelect:SetActive(false)
  end
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnButtonClick))
  self:SetText(self.ui.Text_Name, self:_GetPoolTitle())
  local comp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Name, 0, 0, 0, nil, true)
  if comp then
    comp:SetBtn(self.ui.Btn_Click)
  end
  self:SetImage(self.ui.Image_D_Image, self._firstPoolCfg.ListImage)
  self:SetImage(self.ui.Image_Novice_Dark, self._firstPoolCfg.ListBackgroundImage)
  self:SetImage(self.ui.Image_Novice_Light, self._firstPoolCfg.ListBackgroundImage)
  self:SetImage(self.ui.Image_Mask_UnSelect, self._firstPoolCfg.ListBGImageUnSelect)
  self:AddRedPoint(self.ui.Com_RedDot, RedDotDefine.DynamicRedDotID.SummonPoolListItem, {
    poolTidList = self._poolTidList
  })
  self._redDotComp = self:GetViewComponent(self.ui.Com_RedDot, UICompRedDotNew)
  local isLuckyBagPool = SummonDataUtils.IsLuckyBagPool(self._firstPoolId)
  if SummonDataUtils.CheckDiscountSummon(self._firstPoolId) then
    self:_RefreshHintVisible(isLuckyBagPool)
    self:UpdateLocalizedTextAndResouce()
  elseif isLuckyBagPool then
    self:_RefreshHintVisible(true)
    self:SetText(self.ui.Text_C_Recommend, LT.Text("LuckyBagRedDotText"))
  else
    self:SetActive(self.ui.UI_Common_Item_Hint, false)
  end
  self:RegisterLocalNotify(NotifyId.OnSummonPoolIdChanged, self._OnPoolIdChanged, self)
  self:RegisterNotify(NotifyId.OnRemoveRedData, self._OnRemoveRedData, self)
  self:RegisterNotify(NotifyId.OnSummonLuckyBagHintChanged, self._OnLuckyBagHintChanged, self)
  if self._firstPoolCfg.Type == cd.SummonPoolType.NewbiePool then
    NewbieGuideManager.Instance:RegisterNewbieGo("GuideGo_NormalSummonBtn", self.ui.Guide_Image, Urls.SummonPanel)
  end
end

function SummonListItem:_RefreshSelect()
  local isSelected = self:_IsSelected()
  self:SetActive(self.ui.UI_Vx_Common_Goods_Select_04, isSelected)
  self:SetActive(self.ui.Image_Select, isSelected)
  self:SetTextColorType(self.ui.Text_Name, isSelected and CommonDefine.ColorType.Light or CommonDefine.ColorType.Dark)
  self:SetActive(self.ui.Image_Novice_Light, isSelected)
  self:SetActive(self.ui.Image_Novice_Dark, not isSelected)
  local spriteComp = AddLuaCompOnce(self.ui.Image_Novice_Dark, LuaUISprite2TexTexcoord)
  if spriteComp then
    spriteComp:Update()
  end
end

function SummonListItem:_RefreshHintVisible(isLuckyBagPool)
  local playerStatsType = SummonDataUtils.GetRedTypeByPoolId(self._firstPoolId)
  local hintVisible
  if isLuckyBagPool then
    hintVisible = RedPointDataUtils.GetRedPointState(playerStatsType) == false and SummonDataUtils.CheckPoolListItemIsHint(self._poolTidList)
  else
    hintVisible = RedPointDataUtils.GetRedPointState(playerStatsType) ~= false
  end
  self:SetActive(self.ui.UI_Common_Item_Hint, hintVisible)
  if SummonDataUtils.CheckDiscountSummon(self._firstPoolId) then
    self:SetActive(self.ui.Com_RedDot, RedPointDataUtils.GetRedPointState(playerStatsType) == false)
  end
end

function SummonListItem:_OnRemoveRedData()
  if SummonDataUtils.CheckDiscountSummon(self._firstPoolId) or SummonDataUtils.IsLuckyBagPool(self._firstPoolId) then
    self:_RefreshHintVisible(SummonDataUtils.IsLuckyBagPool(self._firstPoolId))
    if self._redDotComp then
      self._redDotComp:UpdateRedPointStatus()
    end
  end
end

function SummonListItem:_OnLuckyBagHintChanged()
  if SummonDataUtils.IsLuckyBagPool(self._firstPoolId) then
    self:_RefreshHintVisible(true)
  end
end

function SummonListItem:_OnPoolIdChanged()
  self:_RefreshSelect()
end

function SummonListItem:_OnButtonClick()
  if self._clickCb then
    local lastSelectedPoolId = SummonDataUtils.GetDefaultPoolTidByGroup(self._poolTidList)
    self._clickCb(lastSelectedPoolId)
  end
end

function SummonListItem:_IsSelected()
  local model = SummonPanelModel.Instance
  local selectedPoolCfg = SummonDataUtils.GetSummonConfig(model:GetCurPoolId())
  if selectedPoolCfg.Type == cd.SummonPoolType.NormalAwaker and self._firstPoolCfg.Type == cd.SummonPoolType.NormalAwaker then
    local SummonCareerSelectList = DT.GetOriginalConstant("SummonCareerSelectList")
    return table.contains(SummonCareerSelectList, model:GetCurPoolId())
  end
  return table.contains(self._poolTidList, model:GetCurPoolId())
end

function SummonListItem:_GetPoolTitle()
  local groupId = self._showPoolData.poolGroupId
  if groupId then
    return LT.Text("PoolGroupTitle_" .. groupId)
  end
  return self._firstPoolCfg.Title
end

return SummonListItem
