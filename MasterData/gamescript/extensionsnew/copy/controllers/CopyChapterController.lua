local CopyChapterController, Super = NewClass("CopyChapterController", BaseController)

function CopyChapterController:OnInit()
  self:OnReset()
end

function CopyChapterController:OnReset()
end

function CopyChapterController:OnOpenCopyChapterView(stageGroupId, defaultStageData, noShowDetail, difficulty)
  UIManager.Instance:Reopen(Urls.CopyChapterView, stageGroupId, defaultStageData, noShowDetail, difficulty)
end

function CopyChapterController:OnCloseCopyChapterView()
  UIManager.Instance:CloseByUrl(Urls.CopyChapterView)
end

return CopyChapterController
