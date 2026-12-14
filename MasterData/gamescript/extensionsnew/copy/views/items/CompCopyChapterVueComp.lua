local CompCopyChapterVueComp, Super = NewViewComponent("CompCopyChapterVueComp")
local cd = CommonDefine

function CompCopyChapterVueComp:ctor(uiNode, view, stageId, isShowRound)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Common_Btn_StageChapterResource(uiNode)
  self.stageId = stageId
  self.isShowRound = isShowRound
end

function CompCopyChapterVueComp:OnEnterComponent()
  self:_RefreshAll()
end

function CompCopyChapterVueComp:RegisterNotifications()
  if self.isShowRound then
    self:RegisterLocalNotify(NotifyId.OnCopyChapterRailWayChanged, System.fn(self, self._OnRailWayChanged))
  end
end

function CompCopyChapterVueComp:RegisterEvents()
  if self.ui.Btn_Click then
    self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self.OnBtnClick))
  end
end

function CompCopyChapterVueComp:_RefreshAll()
  local stageChapter = CopyDataUtils.GetStageChapter(self.stageId)
  if not stageChapter then
    self:SetActive(self.ui.uiNode, false)
  else
    self:SetActive(self.ui.uiNode, true)
    local text, index = CopyDataUtils.GetStageChapterTextAndIdx(self.stageId)
    if not self.isShowRound then
      self:SetText(self.ui.Text_ChapterName, text)
    else
      self:_RefreshRailWayInfo()
    end
    if index then
      for i = 1, 5 do
        if self.ui["Image_Bg" .. i] then
          self:SetActive(self.ui["Image_Bg" .. i], index == i)
        end
      end
    end
  end
  self:CheckIsHide()
end

function CompCopyChapterVueComp:_RefreshRailWayInfo()
  local nowPhase, curIndex, totalIndex = RailWayDataUtils.GetRailWayStageNow(self.stageId)
  if nowPhase and curIndex and totalIndex then
    self:SetActive(self.ui.Text_ChapterName, true)
    self:SetText(self.ui.Text_ChapterName, nowPhase .. "-" .. curIndex .. "/" .. totalIndex)
    self:SetActive(self.ui.ChapterNameView, true)
  elseif curIndex and totalIndex then
    self:SetActive(self.ui.Text_ChapterName, true)
    self:SetText(self.ui.Text_ChapterName, curIndex .. "/" .. totalIndex)
    self:SetActive(self.ui.ChapterNameView, true)
  else
    self:SetText(self.ui.Text_ChapterName, "")
    self:SetActive(self.ui.ChapterNameView, false)
  end
end

function CompCopyChapterVueComp:_OnRailWayChanged()
  if self.isShowRound then
    self:_RefreshRailWayInfo()
  end
end

function CompCopyChapterVueComp:CheckIsHide()
  local stageCfg = CopyDataUtils.GetStageCfg(self.stageId)
  if stageCfg and stageCfg.MapType == cd.StageMapType.Story then
    self:SetActive(self.ui.uiNode, false)
  else
    self:SetActive(self.ui.uiNode, true)
  end
end

function CompCopyChapterVueComp:OnBtnClick()
  if UIManager.Instance:GetWindow(Urls.CopyChapterDetailView) then
    UIManager.Instance:CloseByUrl(Urls.CopyChapterDetailView)
    return
  end
  UIManager.Instance:Reopen(Urls.CopyChapterDetailView, self.stageId)
end

return CompCopyChapterVueComp
