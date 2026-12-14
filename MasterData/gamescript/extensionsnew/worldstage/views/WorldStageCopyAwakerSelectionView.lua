local WorldStageCopyAwakerSelectionView, Super = NewClass("WorldStageCopyAwakerSelectionView", BaseView)
WorldStageCopyAwakerSelectionView.uiResCls = UI_Dbgcopy_Panel_Select_AwakenResource
local MaxAwakerCount = 4

function WorldStageCopyAwakerSelectionView:ctor(selectData, callback, userData)
  Super.ctor(self)
  self.awakerComps = {}
  self.selectData = selectData or {}
  self.callback = callback
  self.userData = userData or {}
  if self.userData.selectCount and 0 ~= self.userData.selectCount then
    self.selectCount = self.userData.selectCount
  else
    self.selectCount = 1
  end
  self.titleDesc = self.userData.desc
  self.isAllChoose = self.userData.isAllChoose or false
  self.selectTab = {}
  self.selectOne = nil
  self.selectIndex = 0
end

function WorldStageCopyAwakerSelectionView:OnBuildView()
  self:_InitTitle()
  self:_InitAwakerList()
  self:_RefreshConfirmButton()
end

function WorldStageCopyAwakerSelectionView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Item_Btn_2, System.fn(self, self._OnConfirmClick))
end

function WorldStageCopyAwakerSelectionView:_InitTitle()
  local titleKey = self.titleDesc or "Formation_SelectRole_Title_String"
  self:SetText(self.ui.Text_Desc, LT.Text(titleKey))
end

function WorldStageCopyAwakerSelectionView:_InitAwakerList()
  local count = #self.selectData
  for index = 1, MaxAwakerCount do
    local awakerUINode = self.ui["Creation_" .. index]
    if awakerUINode then
      awakerUINode:SetActive(index <= count)
    end
  end
  for index, awaker in ipairs(self.selectData) do
    local awakerUINode = self.ui["Creation_" .. index]
    if awakerUINode then
      local comp = self:AddViewComponent(awakerUINode, WorldStageAwakerSelectItem, awaker, index, System.fn(self, self._OnAwakerClick))
      comp:SetSelected(false)
      comp:SetSelectedCancelable(self.selectCount > 1)
      self.awakerComps[index] = comp
    end
  end
end

function WorldStageCopyAwakerSelectionView:_OnAwakerClick(uid, index)
  local comp = self.awakerComps[index]
  if not comp then
    return
  end
  if 1 == self.selectCount then
    if self.selectOne == uid then
      self.selectOne = nil
      self.selectIndex = 0
      comp:SetSelected(false)
    else
      if 0 ~= self.selectIndex then
        local lastComp = self.awakerComps[self.selectIndex]
        if lastComp then
          lastComp:SetSelected(false)
        end
      end
      self.selectOne = uid
      self.selectIndex = index
      comp:SetSelected(true)
    end
  else
    local found = false
    for idx, v in ipairs(self.selectTab) do
      if v == uid then
        table.remove(self.selectTab, idx)
        comp:SetSelected(false)
        found = true
        break
      end
    end
    if not found then
      if #self.selectTab >= self.selectCount then
        Alert.Show("SelectedAwakensAndCardsExceedLimit")
      else
        table.insert(self.selectTab, uid)
        comp:SetSelected(true)
      end
    end
    self.selectIndex = #self.selectTab
  end
  self:_RefreshConfirmButton()
end

function WorldStageCopyAwakerSelectionView:_RefreshConfirmButton()
  local state = self:_GetConfirmBtnState()
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, state)
  self:SetButtonText(self.ui.UI_Common_Item_Btn_2, LT.Text("UniversalConfirmButton"))
end

function WorldStageCopyAwakerSelectionView:_GetConfirmBtnState()
  if 0 == #self.selectData or not self.isAllChoose then
    return CommonDefine.BtnType.High
  end
  if 1 == self.selectCount then
    if 0 == self.selectIndex then
      return CommonDefine.BtnType.Unclickable
    else
      return CommonDefine.BtnType.High
    end
  elseif 0 == self.selectIndex then
    return CommonDefine.BtnType.Unclickable
  elseif self.selectIndex >= self.selectCount or self.selectIndex >= #self.selectData then
    return CommonDefine.BtnType.High
  else
    return CommonDefine.BtnType.Unclickable
  end
end

function WorldStageCopyAwakerSelectionView:_OnConfirmClick()
  if 0 == #self.selectData then
    self:Close()
    if self.callback then
      self.callback()
    end
    return
  end
  if self.isAllChoose then
    if 1 == self.selectCount then
      if self.selectOne then
        self:Close()
        if self.callback then
          self.callback(self.selectOne)
        end
      else
        Alert.ShowStr(LT.Text("Formation_SelectRole_Title_String"))
      end
    elseif #self.selectTab >= self.selectCount or #self.selectTab >= #self.selectData then
      self:Close()
      if self.callback then
        self.callback(self.selectTab)
      end
    else
      Alert.ShowStr(LT.Textf("SelectedSpecNumAwakers", self.selectCount))
    end
  elseif 1 == self.selectCount then
    self:Close()
    if self.callback then
      self.callback(self.selectOne)
    end
  else
    self:Close()
    if self.callback then
      self.callback(self.selectTab)
    end
  end
end

return WorldStageCopyAwakerSelectionView
