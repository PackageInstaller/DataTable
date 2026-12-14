local PVPPreconModeRewardExp = DT.GetConstant("PVPPreconModeRewardExp")
local PVPDraftPickModeRewardExp = DT.GetConstant("PVPDraftPickModeRewardExp")
local PvpSettleRewardItem, Super = NewViewComponent("PvpSettleRewardItem")

function PvpSettleRewardItem:ctor(uiNode, view, rewardDatas)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_Out_ObtainResource(uiNode)
  self._rewardDatas = rewardDatas
  self._tid = self._rewardDatas[1] and self._rewardDatas[1].tid
  self._totalNum = 0
  for _, rewardData in pairs(self._rewardDatas) do
    self._totalNum = self._totalNum + rewardData.num
  end
end

function PvpSettleRewardItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  if not self._tid then
    self.ui.uiNode:SetActive(false)
    return
  end
  local itemCfg = DT.Item[self._tid]
  self:SetImage(self.ui.Image_Icon, itemCfg.Icon)
  self:SetText(self.ui.Text_Description, LT.Text(itemCfg.Name))
  self:SetText(self.ui.Text_Obtain, string.format("+%s", self._totalNum))
  if table.contains({PVPPreconModeRewardExp, PVPDraftPickModeRewardExp}, self._tid) then
    self:_AddSettleTextComp(self:_GetSettleDataByReason(CommonDefine.PvPSettleRewardDataType.PVPStyle), LT.Text("PVPBattlePerformance"), 0)
    self:_AddSettleTextComp(self:_GetSettleDataByReason(CommonDefine.PvPSettleRewardDataType.PVP), LT.Text("PvpBattleRewardRankBonus"), 0)
  else
    self:_AddSettleTextComp(self:_GetSettleDataByReason(CommonDefine.PvPSettleRewardDataType.PVP), LT.Text("PVPMatchVictory"), 0)
    self:_AddSettleTextComp(self:_GetSettleDataByReason(CommonDefine.PvPSettleRewardDataType.PVPStyle), LT.Text("PVPBattlePerformance"), 0)
  end
  self:_AddSettleTextComp(self:_GetSettleDataByReason(CommonDefine.PvPSettleRewardDataType.ExpBonus), LT.Text("PVPSettleAccelerateField"))
  if BattlePassDataUtils.IsRoleExp(self._tid) then
    local tempUi = CS.UnityEngine.GameObject.Instantiate(self.ui.UI_Pvp_Out_Manifestation_1, self.ui.UI_Pvp_Out_Manifestation_1.transform.parent)
    tempUi:SetActive(true)
    self:AddViewComponent(tempUi, PvpSettleExpLimitTipsItem)
  end
  self.ui.Group_Tab_Topic:SetActive(false)
  self.ui.Group_Tab_Double:SetActive(self:_HasDoubleActivity())
end

function PvpSettleRewardItem:_HasDoubleActivity()
  return ActivityManager.Instance:IsActivityOpenByType(ActivityDefine.ActivityType.DoubleExp) and self:_IsRoleExp()
end

function PvpSettleRewardItem:_IsRoleExp()
  local cfgList = DT.GetOriginalConstant("PVPandDailyChallengeRewardLimit")
  local expId = cfgList[1]
  return self._tid == expId
end

function PvpSettleRewardItem:_AddSettleTextComp(settleData, name, defaultNum)
  if not settleData and not defaultNum then
    return
  end
  local showNum = settleData and settleData.num or defaultNum or 0
  local go = CS.UnityEngine.GameObject.Instantiate(self.ui.UI_Pvp_Out_Manifestation_1, self.ui.UI_Pvp_Out_Manifestation_1.transform.parent)
  go:SetActive(true)
  local times = 1
  if BattlePassDataUtils.IsRoleExp(self._tid) then
    local hasActivity = ActivityManager.Instance:IsActivityOpenByType(ActivityDefine.ActivityType.DoubleExp)
    local hasPrivilege = false
    times = hasActivity and times * 2 or times
    times = hasPrivilege and times * 2 or times
  end
  local itemData = {
    name = name,
    num = math.floor(showNum / times)
  }
  self:AddViewComponent(go, PvpSettleRewardTextItem, itemData)
end

function PvpSettleRewardItem:_GetSettleDataByReason(reasonType)
  for _, rewardData in pairs(self._rewardDatas) do
    if rewardData.reason == reasonType then
      return rewardData
    end
  end
  return nil
end

return PvpSettleRewardItem
