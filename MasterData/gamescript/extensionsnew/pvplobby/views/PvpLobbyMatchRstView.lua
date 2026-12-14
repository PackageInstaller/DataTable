local UIAnimationController = CS.Z1Client.UIAnimationController
local PvpLobbyMatchRstView, Super = System.NewClass("PvpLobbyMatchRstView", BaseView)
PvpLobbyMatchRstView.uiResCls = UI_Pvp_Panel_lineup_ShowResource

function PvpLobbyMatchRstView:ctor()
  Super.ctor(self)
  self.playerData = PvPMatchDataUtils.GetPlayerData()
  self.enermyData = PvPMatchDataUtils.GetEnermyData()
  self.countDownEnd = false
  self.battlePrepared = false
end

function PvpLobbyMatchRstView:OnBuildView()
  Super.OnBuildView(self)
  self.playerAwakersUI = {
    self.ui.Item_lineup_4,
    self.ui.Item_lineup_3,
    self.ui.Item_lineup_2,
    self.ui.Item_lineup_1
  }
  self.enermyAwakersUI = {
    self.ui.Item_lineup_5,
    self.ui.Item_lineup_6,
    self.ui.Item_lineup_7,
    self.ui.Item_lineup_8
  }
  self.uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  self.uiAnimController:PlayState("UI_Pvp_Panel_lineup_Show_Open")
  self:LoadAllLangFont(self.ui.Text_Myself)
  self:LoadAllLangFont(self.ui.Text_Enemy)
  self:_RefreshPlayerInfo()
  self:_RefreshEnermyInfo()
  self:_RefreshPlayerTeam()
  self:_RefreshEnermyTeam()
  self:BindTimer(1, DT.GetConstant("PVPLoadingDisplayTime"), nil, function()
    if PvPSettleDataUtils.GetSettleData() then
      PvpController.Instance:OpenPvpSettlePanels()
      self:Close()
      return
    end
    EventMgr.Instance.PvPEnterBattle:Dispatch()
    self.countDownEnd = true
    self:CheckClose()
  end)
  self:BindTimer(15, 0, nil, function()
    if PvPSettleDataUtils.GetSettleData() then
      PvpController.Instance:OpenPvpSettlePanels()
    else
      EventMgr.Instance.PvPEnterBattle:Dispatch()
    end
    self.countDownEnd = true
    self:Close()
  end)
end

function PvpLobbyMatchRstView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.BattleAssetsLoaded, function()
    self.battlePrepared = true
    self:CheckClose()
  end)
  self:BindEvent(EventMgr.Instance.BattleStart, function()
    self:Close()
  end)
end

function PvpLobbyMatchRstView:_RefreshPlayerInfo()
  local headRes = UI_Common_HeadResource(self.ui.Myself_Head)
  self:SetImage(headRes.Image_Awaker_Head, ItemDataUtils.GetAvatarIcon(self.playerData.icon))
  self:SetImage(headRes.UI_Common_HeadFrame, ItemDataUtils.GetItemIcon(self.playerData.avatarFrame))
  self:SetText(self.ui.Text_Myself, LT.Text(self.playerData.name))
  self:SetText(self.ui.Text_Integral_01, self.playerData.score)
  local isInDraftPvp = PvpDraftModel.Instance:IsInDraftPvp()
  self.ui.Image_MySelf_Pvp:SetActive(not isInDraftPvp)
  self.ui.Image_MySelf_RotationMode:SetActive(isInDraftPvp)
end

function PvpLobbyMatchRstView:_RefreshEnermyInfo()
  local headRes = UI_Common_HeadResource(self.ui.Enemy_Head)
  self:SetImage(headRes.Image_Awaker_Head, ItemDataUtils.GetAvatarIcon(self.enermyData.icon))
  self:SetImage(headRes.UI_Common_HeadFrame, ItemDataUtils.GetItemIcon(self.enermyData.avatarFrame))
  self:SetText(self.ui.Text_Enemy, LT.Text(self.enermyData.name))
  self:SetText(self.ui.Text_Integral_02, self.enermyData.score)
  local isInDraftPvp = PvpDraftModel.Instance:IsInDraftPvp()
  self.ui.Image_Enemy_Pvp:SetActive(not isInDraftPvp)
  self.ui.Image_Enemy_RotationMode:SetActive(isInDraftPvp)
end

function PvpLobbyMatchRstView:_RefreshPlayerTeam()
  for idx, ui in pairs(self.playerAwakersUI) do
    self:_AddPreviewItem(self.playerData.awakerList[idx], ui, true)
  end
end

function PvpLobbyMatchRstView:_RefreshEnermyTeam()
  for idx, ui in pairs(self.enermyAwakersUI) do
    self:_AddPreviewItem(self.enermyData.awakerList[idx], ui, false)
  end
end

function PvpLobbyMatchRstView:_AddPreviewItem(awakerData, ui, isMine)
  local itemData = {awakerData = awakerData, isMine = isMine}
  self:AddViewComponent(ui, PvpLobbyMatchPreviewItem, itemData)
end

function PvpLobbyMatchRstView:CheckClose()
  if self.countDownEnd and self.battlePrepared then
    self:Close()
  end
end

return PvpLobbyMatchRstView
