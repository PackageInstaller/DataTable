local UIAnimationController = CS.Z1Client.UIAnimationController
local SummonResultItemQualityR, Super = NewViewComponent("SummonResultItemQualityR")

function SummonResultItemQualityR:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Popup_Show_RLogoResource(uiNode)
end

function SummonResultItemQualityR:Display(_, onEndOfAnimation)
  local animController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  animController:PlayMultiState("UI_Summon_Popup_Show_RLogo", function()
    onEndOfAnimation()
  end, 1, false)
end

function SummonResultItemQualityR:StopDisplay()
  local animController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  animController:ClearCompleteCb()
  animController:StopPlayableGraph()
end

return SummonResultItemQualityR
