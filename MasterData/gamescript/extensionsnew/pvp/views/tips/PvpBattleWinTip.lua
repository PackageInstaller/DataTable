local PvpBattleWinTip, Super = NewClass("PvpBattleWinTip", BaseView)
PvpBattleWinTip.uiResCls = UI_Pvp_Popup_SettleResource

function PvpBattleWinTip:ctor(callback)
  Super.ctor(self)
  self.callback = callback
  AudioManager.Instance:PostSoundEvent("FIGHT_WIN_MUSIC")
  if bg.isPVP then
    AudioManager.Instance:PostSoundEvent("Set_State_E_Succeed")
  end
end

function PvpBattleWinTip:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, function()
    if self.callback then
      self.callback()
    end
    self:Close()
  end)
end

function PvpBattleWinTip:OnEnterView()
  Super.OnEnterView(self)
  UIManager.Instance:CloseByUrl(Urls.CopiesAwakerInfoPanelNew)
end

function PvpBattleWinTip:OnExitView()
  Super.OnExitView(self)
end

return PvpBattleWinTip
