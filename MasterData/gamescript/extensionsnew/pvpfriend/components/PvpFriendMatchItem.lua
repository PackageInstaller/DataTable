local TYPEOF_Slider = typeof(CS.UnityEngine.UI.Slider)
local Ease = CS.DG.Tweening.Ease
local PvpFriendMatchItem, Super = NewViewComponent("PvpFriendMatchItem")

function PvpFriendMatchItem:ctor(gameObject, view, inviteData)
  Super.ctor(self, gameObject, view)
  self.ui = UI_Social_Item_FriendlyInviteResource(gameObject)
  self._inviteData = inviteData
  self._isExited = false
end

function PvpFriendMatchItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self._isExited = false
  self:LoadAllLangFont(self.ui.Text_Name)
  self:_RefreshPlayerInfo()
  self:_RefreshInviteStatus()
  self:_StartLeftTimeTween()
end

function PvpFriendMatchItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Accept, System.fn(self, self._OnClickAccept))
  self:AddButtonClickListener(self.ui.Btn_Refuse, System.fn(self, self._OnClickRefuse))
end

function PvpFriendMatchItem:OnExitComponent()
  self._isExited = true
  self:_ClearLeftTimeTween()
  Super.OnExitComponent(self)
end

function PvpFriendMatchItem:_RefreshPlayerInfo()
  local facade = FriendMatchMgr.Instance:GetFriendData(self._inviteData.friendRelateUid, function()
    if not self._isExited then
      self:_RefreshPlayerInfo()
    end
  end)
  if not facade then
    return
  end
  local headRes = UI_Common_HeadResource(self.ui.UI_Common_Head)
  self:SetImage(headRes.Image_Awaker_Head, ItemDataUtils.GetAvatarIcon(facade.icon))
  self:SetImage(headRes.UI_Common_HeadFrame, ItemDataUtils.GetItemIcon(facade.avatarFrame))
  self:SetText(self.ui.Text_Lv, LT.Text(string.format("（Lv.%s）", facade.level)))
  self:SetText(self.ui.Text_Name, LT.Text(SocialDataUtils.GetPlayerName(facade)))
  local note = facade.note
  if not note or "" == note then
    note = LT.Text("SocialSystemIntroductionNone")
  end
  self:SetText(self.ui.Text_Synopsis, LT.Text(note))
  self:SetText(self.ui.Text_State, self:_GetPlayerStateDesc())
  if SocialDataUtils.CheckOffLineState(facade.state) then
    self:SetImage(self.ui.Image_StateIcon, SocialDefine.SocialOnlineStateIconPath.OutLineIcon)
  else
    self:SetImage(self.ui.Image_StateIcon, SocialDataUtils.GetPlayerStateIcon(facade.state))
  end
  local isCorrelations = facade.relation == SocialDefine.SocialRelationType.Cor
  local isFollowers = facade.relation == SocialDefine.SocialRelationType.MyFans
  self.ui.Image_Mutual.gameObject:SetActive(isCorrelations)
  self.ui.Image_Love.gameObject:SetActive(not isCorrelations and isFollowers)
end

function PvpFriendMatchItem:_GetPlayerStateDesc()
  if self._inviteData.pvpType == PvpDefine.PvpType.PreBuilt then
    return LT.Text("FriendGameInviteTipsNormal")
  else
    return LT.Text("FriendGameInviteTipsDraft")
  end
end

function PvpFriendMatchItem:_RefreshInviteStatus()
  local status = self._inviteData.friendGameStatus
  local isInviting = status == cd.FriendMatchStatus.Inviting
  self.ui.Slider_Cutdown.gameObject:SetActive(isInviting)
  self.ui.Group_Btn.gameObject:SetActive(isInviting)
  if not isInviting then
    self:_ClearLeftTimeTween()
  end
  local invalidText = self:_GetInvalidText(status)
  self.ui.Image_Cancel.gameObject:SetActive(nil ~= invalidText)
  if invalidText then
    self:SetText(self.ui.Text_Cancel, invalidText)
  end
end

function PvpFriendMatchItem:_GetInvalidText(status)
  if status == cd.FriendMatchStatus.Timeout then
    return LT.Text("TimeoutText")
  elseif status == cd.FriendMatchStatus.Refused then
    return LT.Text("RefusedText")
  elseif status == cd.FriendMatchStatus.Close then
    return LT.Text("CanceledText")
  end
end

function PvpFriendMatchItem:_StartLeftTimeTween()
  self:_ClearLeftTimeTween()
  local curValue, leftTime = self:_GetCurSliderValue()
  self:SetSliderValue(self.ui.Slider_Cutdown, curValue)
  local slider = self.ui.Slider_Cutdown:GetComponent(TYPEOF_Slider)
  if curValue > 0 and leftTime > 0 then
    self._leftTimeTw = slider:DOValue(0, leftTime):SetEase(Ease.Linear):OnComplete(function()
      self:_OnTimeout()
    end)
  elseif curValue <= 0 then
    self:_OnTimeout()
  end
end

function PvpFriendMatchItem:_OnTimeout()
  if self._inviteData.friendGameStatus == cd.FriendMatchStatus.Inviting then
    self._inviteData.friendGameStatus = cd.FriendMatchStatus.Timeout
    self:_RefreshInviteStatus()
  end
end

function PvpFriendMatchItem:_ClearLeftTimeTween()
  if self._leftTimeTw then
    self._leftTimeTw:Kill()
    self._leftTimeTw = nil
  end
end

function PvpFriendMatchItem:_GetCurSliderValue()
  local ts = self._inviteData.ts
  local countDown = DT.GetConstant("FriendlyMatchInvitationCountdown", 60)
  local endTime = ts + countDown
  local curTime = TimeUtils.GetServerTime()
  local leftTime = endTime - curTime
  local slide = math.max(0, math.min(1, leftTime / countDown))
  return slide, leftTime
end

function PvpFriendMatchItem:_OnClickAccept()
  PVPCollectionDataUtils.ReqServerData(function()
    if self._isExited then
      return
    end
    if self._inviteData and self._inviteData.friendRelateUid then
      FriendMatchMgr.Instance:AcceptInvite(self._inviteData.friendRelateUid)
    end
  end)
end

function PvpFriendMatchItem:_OnClickRefuse()
  FriendMatchMgr.Instance:RefuseInvite(self._inviteData.friendRelateUid, function()
    if self._isExited then
      return
    end
    self._inviteData.friendGameStatus = cd.FriendMatchStatus.Refused
    self:_RefreshInviteStatus()
  end)
end

return PvpFriendMatchItem
