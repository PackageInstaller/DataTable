local CopyStarView, Super = NewClass("CopyStarView", BaseView)
CopyStarView.uiResCls = UI_Chapter_Popup_YuanxingResource

function CopyStarView:ctor(stageId)
  Super.ctor(self)
  self.stageId = stageId
end

function CopyStarView:OnBuildView()
end

function CopyStarView:RegisterEvents()
  self:AddButtonClickListener(self.ui.btn_close, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
end

function CopyStarView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshStarList()
end

function CopyStarView:OnExitView()
  Super.OnExitView(self)
end

function CopyStarView:_RefreshStarList()
  local stageCfg = DT.Stage[self.stageId]
  if not stageCfg then
    return
  end
  local stageData = MainCopyDataUtils.GetStageData(self.stageId)
  for index, taskId in ipairs(stageCfg.PerfectCondition or {}) do
    local uiNode = self.ui["Yuanxing" .. index]
    local taskCfg = DT.Task[taskId]
    self:SetActive(uiNode, nil ~= taskCfg)
    if taskCfg then
      local isGot = stageData and 1 == stageData.starInfo[taskId]
      local uiRes = UI_Chapter_Item_Yuanxing_ListResource(uiNode)
      self.binder:CheckUpdatePanelResource(uiNode, DataCenter.gameData.CurrTextLanguage)
      self:SetActive(uiRes.Image_Icon, isGot)
      local grayColorCfg = DT.ColorConfig.Gray
      self:SetTextColorByHtml(uiRes.Text, isGot and "#ffffff" or grayColorCfg.Dark)
      self:SetText(uiRes.Text, taskCfg.Desc)
    end
  end
end

return CopyStarView
