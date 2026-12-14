local InputField = CS.UnityEngine.UI.InputField
local PvpTeamRenameView, Super = System.NewClass("PvpTeamRenameView", BaseView)
PvpTeamRenameView.uiResCls = UI_Team_Popup_Tip_ChangeNameResource

function PvpTeamRenameView:ctor(teamIdx)
  Super.ctor(self)
  self._teamIdx = teamIdx
  self._confirmBtnState = CommonDefine.BtnType.Unclickable
end

function PvpTeamRenameView:OnBuildView()
  Super.OnBuildView(self)
  self:_BuildConfirmTips()
end

function PvpTeamRenameView:RegisterEvents()
  self:SetText(self.ui.Placeholder, LT.Text("Formation_RenameTeam_Recommend_String"))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self._OnClose))
  self:_BindInputValueChange()
end

function PvpTeamRenameView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshOldName()
end

function PvpTeamRenameView:OnExitView()
  self:_UnbindInputValueChange()
  Super.OnExitView(self)
end

function PvpTeamRenameView:_BuildConfirmTips()
  local confirmBtnTipsData = {
    clickFunc = System.fn(self, self._OnConfirmClick),
    stateFunc = function()
      return self._confirmBtnState
    end,
    text = LT.Text("Formation_RenameTeam_Sure_Btn")
  }
  local cancelBtnTipsData = {
    clickFunc = System.fn(self, self._OnClose),
    stateFunc = function()
      return CommonDefine.BtnType.High
    end,
    text = LT.Text("Formation_RenameTeam_Back_Btn")
  }
  local commonPopupConfirmTipsData = {
    sizeType = CommonDefine.ConfirmTipsType.S,
    confirmBtnTipsData = confirmBtnTipsData,
    cancelBtnTipsData = cancelBtnTipsData,
    textTitleCN = LT.Text("Formation_RenameTeam_Title_String")
  }
  self._confirmTipsComp = self:AddViewComponentOnce(self.ui.UI_Common_Popup_Tips_Confirm_S, UICompCommonPopupConfirmTips, commonPopupConfirmTipsData)
end

function PvpTeamRenameView:_BindInputValueChange()
  local inputField = self.ui.InputField_Name:GetComponent(typeof(InputField))
  if inputField then
    inputField.onValueChanged:AddListener(function(value)
      self:_OnInputValueChanged(value)
    end)
  end
end

function PvpTeamRenameView:_UnbindInputValueChange()
  if not self.ui or not self.ui.InputField_Name then
    return
  end
  local inputField = self.ui.InputField_Name:GetComponent(typeof(InputField))
  if inputField then
    inputField.onValueChanged:RemoveAllListeners()
  end
end

function PvpTeamRenameView:_RefreshOldName()
  local teamName = PvPTeamBuildDataUtils.GetTeamNameByIdx(self._teamIdx)
  self:SetText(self.ui.Text_Old_Name, string.format("%s%s", LT.Text("Formation_RenameTeam_CurrentTeam_String"), LT.Text(teamName)))
end

function PvpTeamRenameView:_OnInputValueChanged(newName)
  local model = PvpTeamModel.Instance
  newName = model:LimitTeamNameLength(newName)
  local errTipId = model:ValidateTeamName(newName)
  if errTipId then
    self._confirmBtnState = CommonDefine.BtnType.Unclickable
  else
    self._confirmBtnState = CommonDefine.BtnType.High
  end
  if self._confirmTipsComp then
    self._confirmTipsComp:SetButtonState(self._confirmTipsComp.ui.Btn_Confirm, self._confirmBtnState)
  end
  local inputField = self.ui.InputField_Name:GetComponent(typeof(InputField))
  if inputField then
    inputField.text = newName
  end
end

function PvpTeamRenameView:_OnConfirmClick()
  local inputField = self.ui.InputField_Name:GetComponent(typeof(InputField))
  local newName = inputField and inputField.text or ""
  local model = PvpTeamModel.Instance
  local errTipId = model:ValidateTeamName(newName)
  if errTipId then
    Alert.Show(errTipId)
    return
  end
  newName = model:LimitTeamNameLength(newName)
  PvpTeamController.Instance:ReqTeamRename(self._teamIdx, newName, System.fn(self, self._OnClose))
end

function PvpTeamRenameView:_OnClose()
  self:Close()
end

return PvpTeamRenameView
