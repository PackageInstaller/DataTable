local PvpLobbyHistSeasonItem, Super = NewViewComponent("PvpLobbyHistSeasonItem")

function PvpLobbyHistSeasonItem:ctor(gameObject, view, seasonCfg, clickFunc)
  Super.ctor(self, gameObject, view)
  self.ui = UI_Pvp_Item_SeasonResource(gameObject)
  self._seasonCfg = seasonCfg
  self._clickFunc = clickFunc
end

function PvpLobbyHistSeasonItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Select, System.fn(self, self._OnClickSelect))
end

function PvpLobbyHistSeasonItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:SetText(self.ui.Label_Season, LT.Text(self._seasonCfg.Name))
end

function PvpLobbyHistSeasonItem:_OnClickSelect()
  if self._clickFunc then
    self._clickFunc(self._seasonCfg)
  end
end

return PvpLobbyHistSeasonItem
