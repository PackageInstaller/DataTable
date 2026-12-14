local T_UIAnimationController = typeof(CS.Z1Client.UIAnimationController)
local HighDifficultTipsView, Super = NewClass("HighDifficultTipsView", BaseView)
HighDifficultTipsView.uiResCls = UI_High_Difficult_TipsResource
HighDifficultTipsView.titleKey = "StageHighDifficultTipsTitle"
HighDifficultTipsView.contentKey = "StageHighDifficultTipsContent"
HighDifficultTipsView.closeClipName = "UI_Story_Panel_Difficulty_Close"

function HighDifficultTipsView:ctor(callback)
  Super.ctor(self)
  self.callback = callback
end

function HighDifficultTipsView:RegisterNotifications()
end

function HighDifficultTipsView:RegisterEvents()
end

function HighDifficultTipsView:OnEnterView()
  Super.OnEnterView(self)
  GyroscopeManager.Instance:DisableGyroscope()
  self.uiAnimationController = self.ui.uiNode:GetComponent(T_UIAnimationController)
  self:PlayEnterAnim()
  self:SetText(self.ui.Text_Caption3_Title, LT.Text(self.titleKey))
  self:SetText(self.ui.Text_Caption3_Info, LT.Text(self.contentKey))
  self:OnInitBtnMaskClick()
end

function HighDifficultTipsView:PlayEnterAnim()
  local animationInfoList = self.uiAnimationController.animationInfoList
  if 0 == animationInfoList.Count then
    Logger.Error("高难警告界面没有配动画: " .. tostring(self.__name))
    return
  end
  self.uiAnimationController:PlayState(animationInfoList[0].clip.name, System.fn(self, self.Close))
end

local OPEN_MASK_DELAY = 1.5

function HighDifficultTipsView:OnInitBtnMaskClick()
  self.ui.Btn_Mask:SetActive(false)
  self:BindTimer(OPEN_MASK_DELAY, 0, nil, function()
    if self.ui and self.ui.Btn_Mask then
      self.ui.Btn_Mask:SetActive(true)
    end
  end)
  self:AddButtonClickListener(self.ui.Btn_Mask, function()
    self.ui.Btn_Mask:SetActive(false)
    if self.uiAnimationController then
      self.uiAnimationController:ClearCompleteCb()
      self.uiAnimationController:StopPlayableGraph()
      self.uiAnimationController:PlayState(self.closeClipName, System.fn(self, self.Close))
    end
  end)
end

function HighDifficultTipsView:RefreshOnRendered()
end

function HighDifficultTipsView:OnEnterViewFinished()
end

function HighDifficultTipsView:OnExitView()
  if self.callback then
    self.callback()
  end
  Super.OnExitView(self)
end

return HighDifficultTipsView
