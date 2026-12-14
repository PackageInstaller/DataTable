local SeasonGameplayType = CommonDefine.SeasonGameplayType
local rankCfgs = {}
for _, cfg in pairs(DT.PVPRank) do
  table.insert(rankCfgs, cfg)
end
table.sort(rankCfgs, function(a, b)
  return a.BaseSortID < b.BaseSortID
end)
local PvpLobbyRankItem, Super = NewViewComponent("PvpLobbyRankItem")

function PvpLobbyRankItem:ctor(gameObject, view, data, seasonTid, rankType, tabType)
  Super.ctor(self, gameObject, view)
  self.ui = UI_Pvp_Item_Chess_GameResource(gameObject)
  self._data = data
  self._seasonTid = seasonTid
  self._rankType = rankType
  self._tabType = tabType
end

function PvpLobbyRankItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:LoadAllLangFont(self.ui.Text_Name)
  local rank = self:_GetField("rank", 0)
  local score = self:_GetField("score", 0)
  local name = self:_GetField("name", "")
  local uid = self:_GetField("uid", 0)
  local rewardRankIndex = self:_GetField("rewardRankIndex", 0)
  self:SetText(self.ui.Text_Ranking, rank)
  if not rank or 0 == rank then
    self:SetText(self.ui.Text_Ranking, LT.Text("Unranked"))
  end
  local headRes = UI_Common_HeadResource(self.ui.UI_Common_Head)
  self:SetImage(headRes.Image_Awaker_Head, ItemDataUtils.GetAvatarIcon(self._data.icon))
  self:SetImage(headRes.UI_Common_HeadFrame, ItemDataUtils.GetItemIcon(self._data.avatarFrame))
  self:AddButtonClickListener(headRes.Btn_Click, System.fn(self, self._OnClickHead))
  self:SetText(self.ui.Text_Name, name)
  self:SetText(self.ui.Text_Uid, uid)
  self.ui.Image_Pvp_Score:SetActive(self._tabType == SeasonGameplayType.PvpPreBuilt)
  self.ui.Image_RotationMode_Score:SetActive(self._tabType == SeasonGameplayType.PvpDraft)
  local oldSeasonTid = DT.GetConstant("PVPNewSeasonStart", 0)
  local oldSeasonCfg = DT.PVPSeason[oldSeasonTid]
  local curSeasonCfg = DT.PVPSeason[self._seasonTid]
  local isOldRank = false
  if self._seasonTid and curSeasonCfg and oldSeasonCfg then
    isOldRank = curSeasonCfg.BaseSortID < oldSeasonCfg.BaseSortID
  end
  local isInRank = 0 ~= tonumber(rank)
  self.ui.Image_Old:SetActive(isOldRank and isInRank)
  self.ui.Image_New:SetActive(not isOldRank and isInRank)
  self:SetText(self.ui.Text_Integral, score)
  if isInRank then
    if isOldRank then
      self:_RefreshOldRankInfo(score)
    else
      self:_RefreshNewRankInfo(rewardRankIndex)
    end
    self.ui.Text_C_Symbol_1:SetActive(false)
  else
    self.ui.Text_C_Symbol_1:SetActive(true)
  end
  self.ui.Text_C_Symbol_2:SetActive(false)
end

function PvpLobbyRankItem:_RefreshOldRankInfo(score)
  local rankCfg
  for _, cfg in ipairs(rankCfgs) do
    if score >= cfg.ScoreRequired then
      rankCfg = cfg
    end
  end
  if rankCfg then
    self:SetImage(self.ui.Image_Icon, rankCfg.Icon)
    self:SetImage(self.ui.Image_Grade, CommonDefine.PVPRankStageIcon[rankCfg.Stage])
    self:SetText(self.ui.Text_Level, LT.Text(rankCfg.Name))
    if rankCfg.ID == CommonDefine.HighestPVPRank.ID then
      self.ui.Image_Hoist:SetActive(true)
      local numStars = score - rankCfg.ScoreRequired + 1
      self:SetText(self.ui.Text_Star, numStars)
    else
      self.ui.Image_Hoist:SetActive(false)
    end
  end
end

function PvpLobbyRankItem:_RefreshNewRankInfo(rewardRankIndex)
  local gameplayType
  if self._rankType == RankDefine.RankType.PVP or self._rankType == RankDefine.RankType.SeasonRoPvpPrebuilt or self._rankType == RankDefine.RankType.FriendSeasonRoPvpPrebuilt or self._rankType == RankDefine.RankType.FriendPVP then
    gameplayType = SeasonGameplayType.PvpPreBuilt
  elseif self._rankType == RankDefine.RankType.DraftPVP or self._rankType == RankDefine.RankType.SeasonRoPvpDraft or self._rankType == RankDefine.RankType.FriendSeasonRoPvpDraft or self._rankType == RankDefine.RankType.FriendDraftPVP then
    gameplayType = SeasonGameplayType.PvpDraft
  end
  local playersNum = RankModel.Instance:GetRankParticipantCnt(self._rankType, self._seasonTid) or 0
  local rankRow = gameplayType and rewardRankIndex > 0 and SeasonRotationModel.Instance:GetSeasonRankRewardRowByRewardIndex(self._seasonTid, gameplayType, rewardRankIndex, playersNum)
  if rankRow then
    self.ui.Image_New:SetActive(true)
    self.ui.Text_Positioning:SetActive(true)
    self:SetImage(self.ui.Image_New, rankRow.RankIcon)
    self:SetText(self.ui.Text_Positioning, LT.Text(rankRow.Name))
    ColorUtils.SetRankTitleColor(self, rankRow.RankIcon, self.ui.Text_Positioning)
  else
    local rankCfg = RankModel.Instance:GetRankCfgByRewardIndex(self._rankType, self._seasonTid, rewardRankIndex)
    if rankCfg then
      self.ui.Image_New:SetActive(true)
      self.ui.Text_Positioning:SetActive(true)
      self:SetImage(self.ui.Image_New, rankCfg.RankIcon)
      self:SetText(self.ui.Text_Positioning, LT.Text(rankCfg.Name))
      ColorUtils.SetRankTitleColor(self, rankCfg.RankIcon, self.ui.Text_Positioning)
    else
      self.ui.Image_New:SetActive(false)
      self.ui.Text_Positioning:SetActive(false)
    end
  end
end

function PvpLobbyRankItem:_GetField(key, defaultVal)
  if not self._data then
    return defaultVal
  end
  local getterName = "Get" .. string.upper(string.sub(key, 1, 1)) .. string.sub(key, 2)
  local getter = self._data[getterName]
  if type(getter) == "function" then
    local val = getter(self._data)
    if nil ~= val then
      return val
    end
  end
  return defaultVal
end

function PvpLobbyRankItem:_OnClickHead()
  local uid = self:_GetField("uid", 0)
  SocialDataUtils.OpenPlayerInfoPanel(SocialDefine.PlayerInfoPage.Overview, uid)
end

return PvpLobbyRankItem
