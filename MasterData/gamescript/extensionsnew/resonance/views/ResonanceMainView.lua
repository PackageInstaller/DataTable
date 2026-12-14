local LargeSubplotStageGroupTypeList = {
  CommonDefine.StageGroupType.LargeSubplotNormal,
  CommonDefine.StageGroupType.LargeSubplotHard,
  CommonDefine.StageGroupType.LargeSubplotCrazy
}
local ResonanceMainView, Super = NewClass("ResonanceMainView", BaseView)
ResonanceMainView.uiResCls = UI_Chapter_ResonanceMain_PanelResource

function ResonanceMainView:ctor(params)
  Super.ctor(self)
  self._resonanceGroupId = params.resonanceGroupId
  self._stageGroupTid = params.stageGroupTid
  self._isActivity = params.isActivity
end

function ResonanceMainView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnResonanceSelectChanged, self._OnResonanceSelectChanged, self)
  self:RegisterNotify(NotifyId.OnResonanceDataChanged, self._OnResonanceDataChanged, self)
end

function ResonanceMainView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Question, System.fn(self, self._OnClickQuestion))
  self:AddButtonClickListener(self.ui.Btn_Reset, System.fn(self, self._OnClickReset))
end

function ResonanceMainView:OnEnterView()
  Super.OnEnterView(self)
  ResonanceModel.Instance:SetContext(self._resonanceGroupId)
  self:SetText(self.ui.Text_Title, LT.Text("ResonanceText"))
  self.ui.Group_Toggle:SetActive(false)
  self.ui.UI_Chapter_Popup_Vibes_List:SetActive(false)
  self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:_OnClose()
  end)
  self:_BuildGroupContent()
  self:_BindCurrency()
  self:_RefreshResetArea()
  PlayerDataUtils.OpenFirstTimeIllustrate("ResonanceMainPanel", nil, LT.Text("ResonanceRules"))
end

function ResonanceMainView:_OnResonanceSelectChanged(selectId)
  if 0 == selectId then
    if self._detailComp then
      self._detailComp.uiAnimController:PlayState("UI_Chapter_Popup_Vibes_List_Exit")
      self._detailComp = nil
    end
    return
  end
  self.ui.UI_Chapter_Popup_Vibes_List:SetActive(true)
  self._detailComp = self:AddViewComponentOnce(self.ui.UI_Chapter_Popup_Vibes_List, ResonanceDetailComp)
  self._detailComp.uiAnimController:PlayState("UI_Chapter_Popup_Vibes_List_Enter")
end

function ResonanceMainView:_OnResonanceDataChanged()
  self:_RefreshResetArea()
end

function ResonanceMainView:_BuildGroupContent()
  local prefabName = CommonDefine.ResonancePrefab[self._resonanceGroupId]
  local res = self:LoadAsset(prefabName)
  local currGroupNode = self:Instantiate(res, self.ui.Group_Content.transform)
  if not currGroupNode then
    return
  end
  local uiResCls = require(CommonDefine.ResonanceRes[self._resonanceGroupId])
  self:AddViewComponent(currGroupNode, ResonanceGroupItem, uiResCls, self.ui.SelectResonancePos, self.ui.SelectResonanceScrollviewPos)
end

function ResonanceMainView:_BindCurrency()
  local coinList = ResonanceDataUtils.GetResonanceGroupAllConsumeMaterials(self._resonanceGroupId)
  self:AddViewComponent(self.ui.UI_Common_Item_Coin_Group, UICompCommonCurrencyGroupItem, coinList)
end

function ResonanceMainView:_RefreshResetArea()
  self:SetText(self.ui.Text_C_Reset, LT.Text("ResonanceReset"))
  self.ui.Btn_Reset:SetActive(false)
  local totalLevel = ResonanceDataUtils.GetResonanceGroupTotalLevel(self._resonanceGroupId)
  if 0 == totalLevel then
    self:SetTextColorByHtml(self.ui.Text_C_Reset, DT.ColorConfig.ResonanceGray.Light)
    self:SetButtonState(self.ui.Btn_Reset, CommonDefine.BtnType.Unclickable)
  else
    self:SetTextColorByHtml(self.ui.Text_C_Reset, DT.ColorConfig.TalentNumWhite.Light)
    self:SetButtonState(self.ui.Btn_Reset, CommonDefine.BtnType.Normal)
  end
end

function ResonanceMainView:_OnClickReset()
  local totalLevel = ResonanceDataUtils.GetResonanceGroupTotalLevel(self._resonanceGroupId)
  if 0 == totalLevel then
    Alert.Show(10560)
    return
  end
  ResonanceController.Instance:OnOpenResonanceResetConfirmView(self._resonanceGroupId)
end

function ResonanceMainView:_OnClickQuestion()
  PlayerDataUtils.OpenIllustrate(nil, self:_GetResonanceRuleText())
end

function ResonanceMainView:_GetResonanceRuleText()
  local RailWayStageGroupTid = DT.GetOriginalConstant("RailWayStageGroupTid")
  local stageGroupId = self._stageGroupTid or ResonanceDataUtils.GetStageGroupIdByResonanceGroupId(self._resonanceGroupId)
  local stageGroupType = StageGroupCfgUtils.GetCfgField("Type", stageGroupId)
  if self._isActivity then
    return LT.Text("ActivityResonanceRules")
  end
  if table.contains(LargeSubplotStageGroupTypeList, stageGroupType) then
    return LT.Text("LargeSubplotResonanceRules")
  end
  if self._resonanceGroupId == ResonanceDataUtils.GetReonanceGroupIdByStageGroupId(RailWayStageGroupTid) then
    return LT.Text("RailWayResonanceRuleContent")
  end
  return LT.Text("ResonanceRules")
end

function ResonanceMainView:_OnClose()
  self:Close()
end

function ResonanceMainView:Close()
  if self._detailComp then
    self._detailComp:StopTween()
    self._detailComp.uiAnimController:PlayState("UI_Chapter_Popup_Vibes_List_Exit")
    self._detailComp = nil
  end
  Super.Close(self)
  EventMgr.Instance.UpdateActivityDupInfo:Dispatch()
end

return ResonanceMainView
