local WorldStageOpeningAnim, Super = NewClass("WorldStageOpeningAnim", BaseView)
WorldStageOpeningAnim.uiResCls = UI_Dbgcopy_WorldStageOpeningAnimResource

function WorldStageOpeningAnim:ctor()
  Super.ctor(self)
end

function WorldStageOpeningAnim:OnEnterView()
  Super.OnEnterView(self)
  self:BindTimer(5, 0, nil, function()
    self:Close()
  end)
end

return WorldStageOpeningAnim
