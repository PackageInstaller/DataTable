local GuideNoteDailyTaskView, Super = NewClass("GuideNoteDailyTaskView", GuideNoteTaskViewBase)
GuideNoteDailyTaskView.uiResCls = "UI/UI_GuideNote/UI_GuideNote_Prefab/UI_GuideNote_Panel_Task.prefab"

function GuideNoteDailyTaskView:ctor()
  Super.ctor(self)
end

return GuideNoteDailyTaskView
