local PvpSettleVictoryView, Super = System.NewClass("PvpSettleVictoryView", PvpSettleResultBaseView)
PvpSettleVictoryView.uiResCls = UI_Pvp_Popup_VictoryResource

function PvpSettleVictoryView:ctor(closeCb)
  Super.ctor(self)
  self._closeCb = closeCb
  AudioManager.Instance:PostSoundEvent("Play_NTC_Ft_FightWin")
end

function PvpSettleVictoryView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClickConfirm))
end

function PvpSettleVictoryView:_OnClickConfirm()
  if self._closeCb then
    self._closeCb()
    self._closeCb = nil
  end
  self:Close()
end

return PvpSettleVictoryView
