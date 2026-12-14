local RenameView, Super = NewClass("RenameView", BaseView)
RenameView.uiResCls = UI_Common_Popup_Tip_6Resource

function RenameView:ctor()
  Super.ctor(self)
  self._newName = DataCenter.playerData.DRole.name or ""
  self._nameLengthMin, self._nameLengthMax = StrUtils.GetNameLengthRange()
end

function RenameView:OnBuildView()
  self:AddViewComponent(self.ui.UI_Common_Popup_Tips_Confirm_S, UICompCommonPopupConfirmTips, {
    sizeType = CommonDefine.ConfirmTipsType.S,
    maskClickFunc = System.fn(self, self.Close)
  })
end

function RenameView:RegisterEvents()
  self:AddInputValueChangeListener(self.ui.InputField_Account, System.fn(self, self._OnInputValueChanged))
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self._OnClickConfirm))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self.Close))
end

function RenameView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshView()
end

function RenameView:_RefreshView()
  self:LoadAllLangFont(self.ui.Text_Account)
  local sec = DT.GetConstant("NameChangeIntervalTime")
  self:SetText(self.ui.Text_Tips, LT.Textf("NameChangeTips", math.floor(sec / 3600)))
  self:SetInputText(self.ui.InputField_Account, self._newName)
end

function RenameView:_OnInputValueChanged(str)
  local subStr = StrUtils.SubStr(str, self._nameLengthMax)
  if subStr ~= str then
    self:SetInputText(self.ui.InputField_Account, subStr)
  end
  self._newName = subStr
end

function RenameView:_OnClickConfirm()
  if UIUtils.IsHaveMissingCharacter(self.ui.Text_Account) then
    Alert.Show(10804)
    return
  end
  if self._newName == DataCenter.playerData.DRole.name then
    Alert.Show(10628)
    return
  end
  local length = StrUtils.GetCharLen(self._newName)
  if length < self._nameLengthMin or length > self._nameLengthMax then
    local tipCfg = DT.TipsType[10629]
    Alert.ShowStr(LT.Textf(tipCfg.Desc, self._nameLengthMin, self._nameLengthMax))
    return
  end
  local tipCfg = DT.TipsType[10621]
  local title = LT.Text(tipCfg.Title)
  local desc = LT.Textf(tipCfg.Desc, self._newName)
  Alert.SetShowAllLangFont(true)
  Alert.Show(10621, nil, function()
    RenameController.Instance:RequestRename(self._newName, function()
      Alert.Show(10623)
      RenameController.Instance:OnCloseRenameView()
    end)
  end, title, desc)
end

return RenameView
