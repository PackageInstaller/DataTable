local WorldStageMainController = NewClass("WorldStageMainController", BaseController)

function WorldStageMainController:OnInit()
end

function WorldStageMainController:OnReset()
end

function WorldStageMainController:OpenWorldStageMainView(stageGroupId, stageId)
  UIManager.Instance:Reopen(Urls.WorldStageMainView, stageGroupId, stageId)
end

function WorldStageMainController:CloseWorldStageMainView()
  UIManager.Instance:CloseByUrl(Urls.WorldStageMainView)
end

function WorldStageMainController:GetWorldStageMainWindow()
  return UIManager.Instance:GetWindow(Urls.WorldStageMainView)
end

function WorldStageMainController:IsWorldStageMainViewOpen()
  return self:GetWorldStageMainWindow() ~= nil
end

function WorldStageMainController:GetWorldStageMainPanelUrl()
  return Urls.WorldStageMainView
end

function WorldStageMainController:PlayWorldStageMainPanelCloseAnim()
  local window = self:GetWorldStageMainWindow()
  if window and window.ui and window.ui.uiNode then
    local animCtrl = window.ui.uiNode:GetComponent(typeof(CS.Z1Client.UIAnimationController))
    if animCtrl then
      animCtrl:PlayState("UI_Dbgcopy_Panel_Main_New_Close")
    end
  end
end

function WorldStageMainController:GetCardBagWorldPos()
  local window = self:GetWorldStageMainWindow()
  if window and window.GetCardBagWorldPos then
    return window:GetCardBagWorldPos()
  end
  return nil
end

return WorldStageMainController
