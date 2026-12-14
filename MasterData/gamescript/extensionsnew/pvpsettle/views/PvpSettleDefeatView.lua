local PvpSettleDefeatView, Super = System.NewClass("PvpSettleDefeatView", PvpSettleResultBaseView)
PvpSettleDefeatView.uiResCls = UI_Pvp_Popup_FailResource

function PvpSettleDefeatView:ctor(closeCb)
  Super.ctor(self)
  self._closeCb = closeCb
  AudioManager.Instance:PostSoundEvent("Play_NTC_Ft_FightLose")
end

function PvpSettleDefeatView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClickConfirm))
end

function PvpSettleDefeatView:_OnClickConfirm()
  if self._closeCb then
    self._closeCb()
    self._closeCb = nil
  end
  self:Close()
end

return PvpSettleDefeatView
