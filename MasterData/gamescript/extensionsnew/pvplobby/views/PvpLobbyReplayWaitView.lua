local PvpLobbyReplayWaitView, Super = System.NewClass("PvpLobbyReplayWaitView", BaseView)
PvpLobbyReplayWaitView.uiResCls = UI_Social_Popup_MatchResource

function PvpLobbyReplayWaitView:ctor(title, content, cancelCallback)
  Super.ctor(self)
  self._title = title
  self._content = content
  self._cancelCallback = cancelCallback
end

function PvpLobbyReplayWaitView:OnBuildView()
  Super.OnBuildView(self)
  self.ui.Text_Info:SetActive(false)
  self.ui.Text_C_Waiting:SetActive(false)
  self:SetText(self.ui.Text_Title, self._title)
  self:SetText(self.ui.Text_PlayerName, self._content)
  self:_BindWaitTimer()
end

function PvpLobbyReplayWaitView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self._OnClickCancel))
end

function PvpLobbyReplayWaitView:_BindWaitTimer()
  self._tickTime = 0
  self:SetText(self.ui.Text_Time, self._tickTime .. " s")
  self:BindTimer(1, -1, function()
    self._tickTime = self._tickTime + 1
    self:SetText(self.ui.Text_Time, self._tickTime .. " s")
  end)
end

function PvpLobbyReplayWaitView:_OnClickCancel()
  self:Close()
  if self._cancelCallback then
    self._cancelCallback()
  end
end

return PvpLobbyReplayWaitView
