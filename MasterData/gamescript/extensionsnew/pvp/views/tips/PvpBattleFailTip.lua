local PvpBattleFailTip, Super = NewClass("PvpBattleFailTip", BaseView)
PvpBattleFailTip.uiResCls = UI_Pvp_Popup_FailResource

function PvpBattleFailTip:ctor(callback)
  Super.ctor(self)
  self.callback = callback
  AudioManager.Instance:PostSoundEvent("Play_NTC_Ft_FightLose")
  if bg.isPVP then
    AudioManager.Instance:PostSoundEvent("Set_State_E_Fail")
  end
end

function PvpBattleFailTip:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, function()
    if self.callback then
      self.callback()
    end
    self:Close()
  end)
end

function PvpBattleFailTip:OnEnterView()
  Super.OnEnterView(self)
  UIManager.Instance:CloseByUrl(Urls.CopiesAwakerInfoPanelNew)
end

function PvpBattleFailTip:OnExitView()
  Super.OnExitView(self)
end

return PvpBattleFailTip
