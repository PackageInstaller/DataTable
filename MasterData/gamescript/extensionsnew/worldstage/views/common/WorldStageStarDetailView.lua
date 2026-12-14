local WorldStageStarDetailView, Super = NewClass("WorldStageStarDetailView", BaseView)
WorldStageStarDetailView.uiResCls = UI_Chapter_Popup_YuanxingResource

function WorldStageStarDetailView:ctor(data)
  Super.ctor(self)
  self.data = data
end

function WorldStageStarDetailView:OnBuildView()
end

function WorldStageStarDetailView:RegisterEvents()
  self:AddButtonClickListener(self.ui.btn_close, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
end

function WorldStageStarDetailView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshStarList()
end

function WorldStageStarDetailView:OnExitView()
  Super.OnExitView(self)
end

function WorldStageStarDetailView:_RefreshStarList()
  local info = self.data
  local stageCfg = DT.Stage[info.stageTid]
  for index, taskId in ipairs(stageCfg.PerfectCondition or {}) do
    local uiNode = self.ui["Yuanxing" .. index]
    local taskCfg = DT.Task[taskId]
    self:SetActive(uiNode, nil ~= taskCfg)
    if taskCfg then
      local isGot = index <= info.star
      local uiRes = UI_Chapter_Item_Yuanxing_ListResource(uiNode)
      self.binder:CheckUpdatePanelResource(uiNode, DataCenter.gameData.CurrTextLanguage)
      self:SetActive(uiRes.Image_Icon, isGot)
      local grayColorCfg = DT.ColorConfig.Gray
      self:SetTextColorByHtml(uiRes.Text, isGot and "#ffffff" or grayColorCfg.Dark)
      self:SetText(uiRes.Text, taskCfg.Desc)
    end
  end
  if stageCfg.PerfectCondition == nil then
    Logger.Warn("StageCfg PerfectCondition没配置, StageTid为", info.stageTid)
  end
end

return WorldStageStarDetailView
