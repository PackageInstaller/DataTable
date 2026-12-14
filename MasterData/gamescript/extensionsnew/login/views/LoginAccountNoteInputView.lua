local LoginAccountNoteInputView, Super = System.NewClass("LoginAccountNoteInputView", BaseView)
LoginAccountNoteInputView.uiResCls = UI_Team_Popup_Tip_ChangeNameResource

function LoginAccountNoteInputView:ctor(record)
  Super.ctor(self)
  self._record = record
  self._note = record and record.note or ""
end

function LoginAccountNoteInputView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self._OnClose))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self._OnClose))
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self._OnConfirm))
  self:AddInputValueChangeListener(self.ui.InputField_Name, System.fn(self, self._OnInputChanged))
end

function LoginAccountNoteInputView:OnEnterView()
  Super.OnEnterView(self)
  self:SetButtonState(self.ui.Btn_Cancel, CommonDefine.BtnType.Unclickable)
  self:SetButtonText(self.ui.Btn_Cancel, LT.Text("UniversalCancelButton"))
  self:SetButtonState(self.ui.Btn_Confirm, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Confirm, LT.Text("UniversalConfirmButton"))
  self:SetText(self.ui.Text_Title, "上传说明（至少4个字）")
  local account = self._record and self._record.account or ""
  local serverName = self._record and self._record.serverName or ""
  self:SetText(self.ui.Text_Old_Name, string.format("账号：%s  %s", account, serverName))
  if self.ui.Placeholder then
    self:SetText(self.ui.Placeholder, "请输入至少4个字的说明")
  end
  self:SetInputText(self.ui.InputField_Name, self._note)
end

function LoginAccountNoteInputView:_OnInputChanged(str)
  self._note = str or ""
end

function LoginAccountNoteInputView:_OnConfirm()
  local note = self:GetInputText(self.ui.InputField_Name) or ""
  note = note:match("^%s*(.-)%s*$") or ""
  local minLen = LoginAccountListHttpUtils.GetNoteMinLength()
  if minLen > StrUtils.GetCharLen(note) then
    Alert.ShowStr(string.format("说明至少需要%d个字符", minLen))
    return
  end
  LoginAccountListController.Instance:ConfirmUploadWithNote(self._record, note)
  self:_OnClose()
end

function LoginAccountNoteInputView:_OnClose()
  self:Close()
end

return LoginAccountNoteInputView
