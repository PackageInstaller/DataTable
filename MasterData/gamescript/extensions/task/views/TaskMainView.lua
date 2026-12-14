local L0_1, L1_1, L2_1, L3_1, L4_1, L5_1, L6_1
L0_1 = NewClass
L1_1 = "TaskMainView"
L2_1 = BaseView
L0_1, L1_1 = L0_1(L1_1, L2_1)
L2_1 = UI_Task_Panel_Main_NewResource
L0_1.uiResCls = L2_1
L2_1 = typeof
L3_1 = CS
L3_1 = L3_1.Z1Client
L3_1 = L3_1.UIAnimationController
L2_1 = L2_1(L3_1)
L3_1 = CommonDefine
L3_1 = L3_1.TaskPage
L4_1 = AnimatorUtils
L4_1 = L4_1.AddClipToPlay
L5_1 = 7

function L6_1(A0_2, A1_2, A2_2, A3_2)
  local L4_2, L5_2
  L4_2 = Super.ctor
  L5_2 = A0_2
  L4_2(L5_2)
  A0_2.defaultPage = A1_2
  A0_2.switchCb = A2_2
  A0_2.hideToggles = A3_2
end

L0_1.ctor = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2
  L2_2 = A0_2
  L1_2 = A0_2.RegisterLocalNotify
  L3_2 = NotifyId
  L3_2 = L3_2.OnTaskMainViewPageChanged
  L4_2 = A0_2._OnTaskMainViewPageChanged
  L5_2 = A0_2
  L1_2(L2_2, L3_2, L4_2, L5_2)
  L2_2 = A0_2
  L1_2 = A0_2.BindEvent
  L3_2 = EventMgr
  L3_2 = L3_2.Instance
  L3_2 = L3_2.TaskSwitchPage
  
  function L4_2(A0_3)
    local L1_3, L2_3, L3_3
    L1_3 = self
    L2_3 = L1_3
    L1_3 = L1_3.CheckSwitchPageUnlocked
    L3_3 = A0_3
    L1_3 = L1_3(L2_3, L3_3)
    if not L1_3 then
      L1_3 = self
      L2_3 = L1_3
      L1_3 = L1_3._RevertToCurTab
      L1_3(L2_3)
      return
    end
    L1_3 = TaskModel
    L1_3 = L1_3.Instance
    L2_3 = L1_3
    L1_3 = L1_3.SetCurTaskPage
    L3_3 = A0_3
    L1_3(L2_3, L3_3)
  end
  
  L1_2(L2_2, L3_2, L4_2)
  L2_2 = A0_2
  L1_2 = A0_2.BindEvent
  L3_2 = EventMgr
  L3_2 = L3_2.Instance
  L3_2 = L3_2.TaskShowAnim
  
  function L4_2(A0_3, A1_3)
    local L2_3, L3_3, L4_3, L5_3
    L2_3 = IsNil
    L3_3 = self.uiAnimController
    L2_3 = L2_3(L3_3)
    if not L2_3 then
      L2_3 = self.uiAnimController
      L3_3 = L2_3
      L2_3 = L2_3.PlayMultiState
      L4_3 = A0_3
      L5_3 = A1_3
      L2_3(L3_3, L4_3, L5_3)
    end
  end
  
  L1_2(L2_2, L3_2, L4_2)
  L1_2 = NewbieGuideManager
  L1_2 = L1_2.Instance
  L2_2 = L1_2
  L1_2 = L1_2.RegisterNewbieGo
  L3_2 = "UI_Task_Panel_Main_New(Clone).Btn_Task7"
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task7
  L5_2 = Urls
  L5_2 = L5_2.TaskCareerView
  L1_2(L2_2, L3_2, L4_2, L5_2)
end

L0_1.RegisterNotifications = L6_1

function L6_1(A0_2)
  local L1_2, L2_2
  L2_2 = A0_2
  L1_2 = A0_2._RegisterTabsEvents
  L1_2(L2_2)
end

L0_1.RegisterEvents = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2
  L1_2 = A0_2.childrenTapViews
  if not L1_2 then
    return
  end
  L1_2 = A0_2.curTabIndex
  if L1_2 then
    L2_2 = A0_2.childrenTapViews
    L2_2 = L2_2[L1_2]
    if L2_2 then
      goto lbl_19
    end
  end
  L2_2 = TaskModel
  L2_2 = L2_2.Instance
  L3_2 = L2_2
  L2_2 = L2_2.GetUnlockedTaskPage
  L2_2 = L2_2(L3_2)
  L1_2 = L2_2 or L1_2
  if not L2_2 then
    L1_2 = TaskPage.Career
  end
  ::lbl_19::
  L2_2 = A0_2.childrenTapViews
  L2_2 = L2_2[L1_2]
  if L2_2 then
    L2_2 = A0_2.childrenTapViews
    L2_2 = L2_2[L1_2]
    L2_2 = L2_2.toggleObj
  end
  if not L2_2 then
    return
  end
  L4_2 = A0_2
  L3_2 = A0_2.SetZ1Toggle
  L5_2 = L2_2
  L6_2 = true
  L7_2 = true
  L3_2(L4_2, L5_2, L6_2, L7_2)
end

L0_1._RevertToCurTab = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2
  L1_2 = 1
  L2_2 = TOGGLE_COUNT
  L3_2 = 1
  for L4_2 = L1_2, L2_2, L3_2 do
    L5_2 = A0_2.ui
    L6_2 = "Btn_Task"
    L7_2 = L4_2
    L6_2 = L6_2 .. L7_2
    L5_2 = L5_2[L6_2]
    if not L5_2 then
      break
    end
    L7_2 = A0_2
    L6_2 = A0_2.AddZ1ToggleValueChangedListener
    L8_2 = L5_2
    
    function L9_2(A0_3)
      local L1_3, L2_3, L3_3, L4_3, L5_3
      if A0_3 then
        L1_3 = self._isTabSwitchAnimating
        if L1_3 then
          L1_3 = self
          L2_3 = L1_3
          L1_3 = L1_3.SetZ1Toggle
          L3_3 = toggleBtn
          L4_3 = false
          L5_3 = true
          L1_3(L2_3, L3_3, L4_3, L5_3)
          L1_3 = self
          L2_3 = L1_3
          L1_3 = L1_3._RevertToCurTab
          L1_3(L2_3)
          return
        end
        L1_3 = self
        L2_3 = L1_3
        L1_3 = L1_3.CheckSwitchPageUnlocked
        L3_3 = tabIndex
        L1_3 = L1_3(L2_3, L3_3)
        if not L1_3 then
          L1_3 = self
          L2_3 = L1_3
          L1_3 = L1_3.SetZ1Toggle
          L3_3 = toggleBtn
          L4_3 = false
          L5_3 = true
          L1_3(L2_3, L3_3, L4_3, L5_3)
          L1_3 = self
          L2_3 = L1_3
          L1_3 = L1_3._RevertToCurTab
          L1_3(L2_3)
          return
        end
        L1_3 = TaskModel
        L1_3 = L1_3.Instance
        L2_3 = L1_3
        L1_3 = L1_3.SetCurTaskPage
        L3_3 = tabIndex
        L1_3(L2_3, L3_3)
      end
    end
    
    L6_2(L7_2, L8_2, L9_2)
  end
end

L0_1._RegisterTabsEvents = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2
  L1_2 = Super.OnEnterView
  L2_2 = A0_2
  L1_2(L2_2)
  L1_2 = A0_2.ui
  L1_2 = L1_2.uiNode
  L2_2 = L1_2
  L1_2 = L1_2.GetComponent
  L3_2 = T_UIAnimationController
  L1_2 = L1_2(L2_2, L3_2)
  A0_2.uiAnimController = L1_2
  L2_2 = A0_2
  L1_2 = A0_2.AddViewComponent
  L3_2 = A0_2.ui
  L3_2 = L3_2.UI_Common_Btn_Back3
  L4_2 = UICompBtnCloseItem
  
  function L5_2()
    local L0_3, L1_3
    L0_3 = self.clickClose
    if not L0_3 then
      L0_3 = self
      L1_3 = L0_3
      L0_3 = L0_3.OnClickClose
      L0_3(L1_3)
    end
  end
  
  L1_2 = L1_2(L2_2, L3_2, L4_2, L5_2)
  A0_2.compBtnClosed = L1_2
  L2_2 = A0_2
  L1_2 = A0_2.SetText
  L3_2 = A0_2.ui
  L3_2 = L3_2.Text_Title
  L4_2 = LT
  L4_2 = L4_2.Text
  L5_2 = "Main_Title_3"
  L4_2, L5_2 = L4_2(L5_2)
  L1_2(L2_2, L3_2, L4_2, L5_2)
  L2_2 = A0_2
  L1_2 = A0_2._InitTabsInfo
  L1_2(L2_2)
end

L0_1.OnEnterView = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2
  L2_2 = A0_2
  L1_2 = A0_2.SetCanvasGroup
  L3_2 = A0_2.ui
  L3_2 = L3_2.uiNode
  L4_2 = 0
  L1_2(L2_2, L3_2, L4_2)
  L1_2 = TaskModel
  L1_2 = L1_2.Instance
  L2_2 = L1_2
  L1_2 = L1_2.GetUnlockedTaskPage
  L1_2 = L1_2(L2_2)
  L2_2 = A0_2.defaultPage
  if L2_2 then
    L2_2 = TaskModel
    L2_2 = L2_2.Instance
    L3_2 = L2_2
    L2_2 = L2_2.SetCurTaskPage
    L4_2 = A0_2.defaultPage
    L2_2(L3_2, L4_2)
    L2_2 = TaskModel
    L2_2 = L2_2.Instance
    L3_2 = L2_2
    L2_2 = L2_2.IsPageUnlocked
    L4_2 = A0_2.defaultPage
    L2_2 = L2_2(L3_2, L4_2)
    if L2_2 then
      L3_2 = A0_2
      L2_2 = A0_2.SetZ1Toggle
      L4_2 = A0_2.childrenTapViews
      L5_2 = A0_2.defaultPage
      L4_2 = L4_2[L5_2]
      L4_2 = L4_2.toggleObj
      L5_2 = true
      L2_2(L3_2, L4_2, L5_2)
      L3_2 = A0_2
      L2_2 = A0_2.SwitchPage
      L4_2 = A0_2.defaultPage
      L2_2(L3_2, L4_2)
    else
      L3_2 = A0_2
      L2_2 = A0_2.SwitchPage
      L4_2 = L1_2
      L2_2(L3_2, L4_2)
      L3_2 = A0_2
      L2_2 = A0_2._RevertToCurTab
      L2_2(L3_2)
    end
    A0_2.defaultPage = nil
  else
    L3_2 = A0_2
    L2_2 = A0_2.SwitchPage
    L4_2 = L1_2
    L2_2(L3_2, L4_2)
  end
end

L0_1.OnEnterViewFinished = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2
  L1_2 = {}
  L2_2 = TaskPage.Career
  L3_2 = {}
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task1
  L3_2.toggleObj = L4_2
  L4_2 = Urls
  L4_2 = L4_2.TaskCareerView
  L3_2.UIUrl = L4_2
  L3_2.UINodeName = "UI_Task_Popup_Career"
  L4_2 = TaskModel
  L4_2 = L4_2.Instance
  L5_2 = L4_2
  L4_2 = L4_2.GetPageServerIndex
  L6_2 = TaskPage.Career
  L4_2 = L4_2(L5_2, L6_2)
  L3_2.serverIdx = L4_2
  L3_2.viewInstance = nil
  L3_2.labelNameLangKey = "Task_Tab_Career"
  L3_2.Name = "TaskCareerView"
  L1_2[L2_2] = L3_2
  L2_2 = TaskPage.PlayerLevel
  L3_2 = {}
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task2
  L3_2.toggleObj = L4_2
  L4_2 = Urls
  L4_2 = L4_2.TaskPlayerLevelView
  L3_2.UIUrl = L4_2
  L3_2.UINodeName = "UI_Task_Popup_PlayerLevel"
  L4_2 = TaskModel
  L4_2 = L4_2.Instance
  L5_2 = L4_2
  L4_2 = L4_2.GetPageServerIndex
  L6_2 = TaskPage.PlayerLevel
  L4_2 = L4_2(L5_2, L6_2)
  L3_2.serverIdx = L4_2
  L3_2.viewInstance = nil
  L3_2.labelNameLangKey = "PlayerLevelTaskLabel"
  L3_2.Name = "TaskPlayerLevelView"
  L1_2[L2_2] = L3_2
  L2_2 = TaskPage.School
  L3_2 = {}
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task3
  L3_2.toggleObj = L4_2
  L4_2 = Urls
  L4_2 = L4_2.TaskSchoolView
  L3_2.UIUrl = L4_2
  L3_2.UINodeName = "UI_Task_Popup_School"
  L4_2 = TaskModel
  L4_2 = L4_2.Instance
  L5_2 = L4_2
  L4_2 = L4_2.GetPageServerIndex
  L6_2 = TaskPage.School
  L4_2 = L4_2(L5_2, L6_2)
  L3_2.serverIdx = L4_2
  L3_2.viewInstance = nil
  L3_2.labelNameLangKey = "SchoolTaskLabel"
  L3_2.Name = "TaskSchoolView"
  L1_2[L2_2] = L3_2
  L2_2 = TaskPage.Achievement
  L3_2 = {}
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task4
  L3_2.toggleObj = L4_2
  L4_2 = Urls
  L4_2 = L4_2.TaskHomeAchievementView
  L3_2.UIUrl = L4_2
  L3_2.UINodeName = "UI_Task_Popup_Challenge2"
  L4_2 = TaskModel
  L4_2 = L4_2.Instance
  L5_2 = L4_2
  L4_2 = L4_2.GetPageServerIndex
  L6_2 = TaskPage.Achievement
  L4_2 = L4_2(L5_2, L6_2)
  L3_2.serverIdx = L4_2
  L3_2.viewInstance = nil
  L3_2.labelNameLangKey = "Task_SubTab_Achievement"
  L3_2.Name = "TaskAchievementView"
  L1_2[L2_2] = L3_2
  L2_2 = TaskPage.Tutorial
  L3_2 = {}
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task5
  L3_2.toggleObj = L4_2
  L4_2 = Urls
  L4_2 = L4_2.TutorialMainView
  L3_2.UIUrl = L4_2
  L3_2.UINodeName = "UI_Course_Panel_Main"
  L3_2.viewInstance = nil
  L3_2.labelNameLangKey = "TutorialTaskLabel"
  L4_2 = {}
  L5_2 = cd
  L5_2 = L5_2.FeatureId
  L5_2 = L5_2.Tutorial
  L4_2[1] = L5_2
  L3_2.feature = L4_2
  L4_2 = RedPointDataUtils
  L4_2 = L4_2.IsTutorialRedPoint
  L3_2.redFunc = L4_2
  
  function L4_2()
    local L0_3, L1_3, L2_3
    L0_3 = RedPointDataUtils
    L0_3 = L0_3.ReqRemoveData
    L1_3 = RedPointDataUtils
    L1_3 = L1_3.RedType
    L1_3 = L1_3.Tutorial
    L2_3 = RedPointDataUtils
    L2_3 = L2_3.RedAttrType
    L2_3 = L2_3.IsNew
    L0_3(L1_3, L2_3)
  end
  
  L3_2.callback = L4_2
  L3_2.Name = "TutorialMainView"
  L1_2[L2_2] = L3_2
  L2_2 = TaskPage.AwakerTrial
  L3_2 = {}
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task6
  L3_2.toggleObj = L4_2
  L4_2 = Urls
  L4_2 = L4_2.FreeTrialView
  L3_2.UIUrl = L4_2
  L3_2.UINodeName = "UI_Dungeons_Panel_Try"
  L3_2.viewInstance = nil
  L3_2.labelNameLangKey = "FreeTrialTitle"
  L4_2 = {}
  L5_2 = cd
  L5_2 = L5_2.FeatureId
  L5_2 = L5_2.ResidentTrial
  L4_2[1] = L5_2
  L3_2.feature = L4_2
  L4_2 = RedPointDataUtils
  L4_2 = L4_2.HasFreeTrialAward
  L3_2.redFunc = L4_2
  L3_2.Name = "FreeTrialView"
  L1_2[L2_2] = L3_2
  L2_2 = TaskPage.BattleTeaching
  L3_2 = {}
  L4_2 = A0_2.ui
  L4_2 = L4_2.Btn_Task7
  L3_2.toggleObj = L4_2
  L4_2 = Urls
  L4_2 = L4_2.DungeonBattleTeachingView
  L3_2.UIUrl = L4_2
  L3_2.UINodeName = "UI_Dungeons_BattleTeaching_View"
  L3_2.viewInstance = nil
  L3_2.labelNameLangKey = "BattleTeachingLabel"
  L4_2 = {}
  L5_2 = cd
  L5_2 = L5_2.FeatureId
  L5_2 = L5_2.BattleTeaching
  L4_2[1] = L5_2
  L3_2.feature = L4_2
  L4_2 = RedPointDataUtils
  L4_2 = L4_2.IsShowBattleTeachingEntryRed
  L3_2.redFunc = L4_2
  L3_2.Name = "DungeonBattleTeachingView"
  L1_2[L2_2] = L3_2
  A0_2.childrenTapViews = L1_2
end

L0_1._InitTabsInfo = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2
  L1_2 = {}
  L2_2 = TaskModel
  L2_2 = L2_2.Instance
  L3_2 = L2_2
  L2_2 = L2_2.GetTaskPageResUrl
  L4_2 = TaskPage.Career
  L2_2, L3_2, L4_2 = L2_2(L3_2, L4_2)
  L1_2[1] = L2_2
  L1_2[2] = L3_2
  L1_2[3] = L4_2
  return L1_2
end

L0_1.GetTempDependenciesResources = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2
  L1_2 = Super.OnExitView
  L2_2 = A0_2
  L1_2(L2_2)
  L1_2 = TaskModel
  L1_2 = L1_2.Instance
  L2_2 = L1_2
  L1_2 = L1_2.SetCurTaskPage
  L3_2 = TaskPage.Career
  L1_2(L2_2, L3_2)
end

L0_1.OnExitView = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2
  L1_2 = UIManager
  L1_2 = L1_2.Instance
  L2_2 = L1_2
  L1_2 = L1_2.ReShowBehindPanel
  L3_2 = A0_2
  L1_2(L2_2, L3_2)
  A0_2.clickClose = true
  L2_2 = A0_2
  L1_2 = A0_2.PlayCloseAnim
  L1_2(L2_2)
end

L0_1.OnClickClose = L6_1

function L6_1(A0_2, A1_2)
  local L2_2, L3_2, L4_2, L5_2, L6_2, L7_2, L8_2
  L2_2 = A0_2.childrenTapViews
  L2_2 = L2_2[A1_2]
  if not L2_2 then
    L2_2 = false
    return L2_2
  end
  L2_2 = A0_2.childrenTapViews
  L2_2 = L2_2[A1_2]
  L2_2 = L2_2.serverIdx
  L3_2 = nil
  L4_2 = nil
  L5_2 = A0_2.childrenTapViews
  L5_2 = L5_2[A1_2]
  L5_2 = L5_2.feature
  if not L5_2 then
    L5_2 = {}
    L6_2 = CommonDefine
    L6_2 = L6_2.FeatureId
    L6_2 = L6_2.Task
    L7_2 = L2_2
    L5_2[1] = L6_2
    L5_2[2] = L7_2
  end
  if L2_2 then
    L6_2 = PlayerDataUtils
    L6_2 = L6_2.IsFeatureUnlock
    L7_2 = CommonDefine
    L7_2 = L7_2.FeatureId
    L7_2 = L7_2.Task
    L8_2 = L2_2
    L6_2, L7_2 = L6_2(L7_2, L8_2)
    L4_2 = L7_2
    L3_2 = L6_2
  elseif not L2_2 and L5_2 then
    L6_2 = PlayerDataUtils
    L6_2 = L6_2.IsFeatureUnlock
    L7_2 = L5_2[1]
    L8_2 = L5_2[2]
    L6_2, L7_2 = L6_2(L7_2, L8_2)
    L4_2 = L7_2
    L3_2 = L6_2
  end
  if not L4_2 then
    L6_2 = PlayerDataUtils
    L6_2 = L6_2.AlertLockedTips
    L7_2 = L5_2[1]
    L8_2 = L5_2[2]
    L6_2(L7_2, L8_2)
    L6_2 = false
    return L6_2
  end
  L6_2 = true
  return L6_2
end

L0_1.CheckSwitchPageUnlocked = L6_1

function L6_1(A0_2, A1_2)
  local L2_2, L3_2, L4_2, L5_2, L6_2, L7_2
  L3_2 = A0_2
  L2_2 = A0_2.CheckSwitchPageUnlocked
  L4_2 = A1_2
  L2_2 = L2_2(L3_2, L4_2)
  if not L2_2 then
    return
  end
  A0_2._isTabSwitchAnimating = true
  L2_2 = A0_2.childrenTapViews
  L2_2 = L2_2[A1_2]
  L2_2 = L2_2.serverIdx
  if L2_2 then
    L3_2 = RedPointDataUtils
    L3_2 = L3_2.ReqRemoveData
    L4_2 = RedPointDataUtils
    L4_2 = L4_2.RedType
    L4_2 = L4_2.Task
    L5_2 = RedPointDataUtils
    L5_2 = L5_2.RedAttrType
    L5_2 = L5_2.IsNew
    L6_2 = L2_2
    L3_2(L4_2, L5_2, L6_2)
    L3_2 = TaskModel
    L3_2 = L3_2.Instance
    L4_2 = L3_2
    L3_2 = L3_2.SetCurServerIndex
    L5_2 = L2_2
    L3_2(L4_2, L5_2)
  end
  L3_2 = A0_2.childrenTapViews
  L3_2 = L3_2[A1_2]
  L3_2 = L3_2.callback
  if L3_2 then
    L3_2 = A0_2.childrenTapViews
    L3_2 = L3_2[A1_2]
    L3_2 = L3_2.callback
    L3_2()
  end
  L3_2 = A0_2.curTabIndex
  A0_2.lastTabIndex = L3_2
  L3_2 = A0_2.curTabIndex
  L4_2 = TaskPage.Tutorial
  if L3_2 == L4_2 then
    L3_2 = A0_2.childrenTapViews
    L4_2 = A0_2.curTabIndex
    L3_2 = L3_2[L4_2]
    L3_2 = L3_2.viewInstance
    L4_2 = L3_2
    L3_2 = L3_2.ReqTutorialFinishReadCb
    L3_2(L4_2)
  end
  L4_2 = A0_2
  L3_2 = A0_2.SetText
  L5_2 = A0_2.ui
  L5_2 = L5_2.Text_Label
  L6_2 = LT
  L6_2 = L6_2.Text
  L7_2 = A0_2.childrenTapViews
  L7_2 = L7_2[A1_2]
  L7_2 = L7_2.labelNameLangKey
  L6_2, L7_2 = L6_2(L7_2)
  L3_2(L4_2, L5_2, L6_2, L7_2)
  A0_2.curTabIndex = A1_2
  L4_2 = A0_2
  L3_2 = A0_2._RefreshTabsStatus
  L3_2(L4_2)
  L4_2 = A0_2
  L3_2 = A0_2.SwitchChildTapView
  L5_2 = A1_2
  L3_2(L4_2, L5_2)
  L3_2 = A0_2.switchCb
  if L3_2 then
    L3_2 = A0_2.switchCb
    L3_2()
    A0_2.switchCb = nil
  end
end

L0_1.SwitchPage = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2, L11_2, L12_2, L13_2, L14_2, L15_2, L16_2, L17_2, L18_2
  L1_2 = 1
  L2_2 = TOGGLE_COUNT
  L3_2 = 1
  for L4_2 = L1_2, L2_2, L3_2 do
    L5_2 = A0_2.ui
    L6_2 = "Btn_Task"
    L7_2 = L4_2
    L6_2 = L6_2 .. L7_2
    L5_2 = L5_2[L6_2]
    if not L5_2 then
      break
    end
    L7_2 = A0_2
    L6_2 = A0_2.FindChild
    L8_2 = L5_2
    L9_2 = "Group_Normal"
    L6_2 = L6_2(L7_2, L8_2, L9_2)
    L8_2 = A0_2
    L7_2 = A0_2.SetActive
    L9_2 = L6_2
    L10_2 = true
    L7_2(L8_2, L9_2, L10_2)
    L8_2 = A0_2
    L7_2 = A0_2.FindChild
    L9_2 = L5_2
    L10_2 = "Group_Selected"
    L7_2 = L7_2(L8_2, L9_2, L10_2)
    L9_2 = L7_2
    L8_2 = L7_2.SetActive
    L10_2 = A0_2.curTabIndex
    L10_2 = L4_2 == L10_2
    L8_2(L9_2, L10_2)
    L8_2 = TaskModel
    L8_2 = L8_2.Instance
    L9_2 = L8_2
    L8_2 = L8_2.IsPageUnlocked
    L10_2 = L4_2
    L8_2 = L8_2(L9_2, L10_2)
    L10_2 = L5_2
    L9_2 = L5_2.SetActive
    L11_2 = A0_2.hideToggles
    L11_2 = L8_2 or L11_2
    if L11_2 or not L8_2 then
      L11_2 = false
    end
    L9_2(L10_2, L11_2)
    L9_2 = A0_2.childrenTapViews
    L9_2 = L9_2[L4_2]
    L9_2 = L9_2.serverIdx
    L11_2 = A0_2
    L10_2 = A0_2.FindChild
    L12_2 = L5_2
    L13_2 = "Com_RedDot"
    L10_2 = L10_2(L11_2, L12_2, L13_2)
    L11_2 = A0_2.childrenTapViews
    L11_2 = L11_2[L4_2]
    L11_2 = L11_2.redFunc
    if L9_2 then
      L13_2 = A0_2
      L12_2 = A0_2.AddViewComponentOnce
      L14_2 = L10_2
      L15_2 = UICompRedDot
      L16_2 = CommonDefine
      L16_2 = L16_2.RedDotType
      L16_2 = L16_2.Dot
      L17_2 = nil
      
      function L18_2()
        local L0_3, L1_3
        L0_3 = RedPointDataUtils
        L0_3 = L0_3.IsShowTaskRedPoint
        L1_3 = serverIdx
        return L0_3(L1_3)
      end
      
      L12_2(L13_2, L14_2, L15_2, L16_2, L17_2, L18_2)
    elseif L11_2 then
      L13_2 = A0_2
      L12_2 = A0_2.AddViewComponentOnce
      L14_2 = L10_2
      L15_2 = UICompRedDot
      L16_2 = CommonDefine
      L16_2 = L16_2.RedDotType
      L16_2 = L16_2.Dot
      L17_2 = nil
      L18_2 = L11_2
      L12_2(L13_2, L14_2, L15_2, L16_2, L17_2, L18_2)
    end
  end
end

L0_1._RefreshTabsStatus = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2
  L1_2 = ""
  L2_2 = A0_2.lastTabIndex
  L3_2 = A0_2.curTabIndex
  if not L2_2 then
    L4_2 = AddClipToPlay
    L5_2 = L1_2
    L6_2 = "UI_Task_Panel_Main_New_Open"
    L4_2 = L4_2(L5_2, L6_2)
    L1_2 = L4_2
  else
    if L2_2 then
      L4_2 = A0_2.childrenTapViews
      L4_2 = L4_2[L2_2]
      L4_2 = L4_2.closeAnimClip
      if L4_2 then
        L4_2 = AddClipToPlay
        L5_2 = L1_2
        L6_2 = A0_2.childrenTapViews
        L6_2 = L6_2[L2_2]
        L6_2 = L6_2.closeAnimClip
        L4_2 = L4_2(L5_2, L6_2)
        L1_2 = L4_2
      end
    end
    if L3_2 then
      L4_2 = A0_2.childrenTapViews
      L4_2 = L4_2[L3_2]
      L4_2 = L4_2.enterAnimClip
      if L4_2 then
        L4_2 = AddClipToPlay
        L5_2 = L1_2
        L6_2 = A0_2.childrenTapViews
        L6_2 = L6_2[L3_2]
        L6_2 = L6_2.enterAnimClip
        L4_2 = L4_2(L5_2, L6_2)
        L1_2 = L4_2
      end
    end
  end
  L4_2 = A0_2.uiAnimController
  L5_2 = L4_2
  L4_2 = L4_2.PlayMultiState
  L6_2 = L1_2
  
  function L7_2()
    local L0_3, L1_3
    self._isTabSwitchAnimating = nil
  end
  
  L4_2(L5_2, L6_2, L7_2)
  L4_2 = A0_2.childrenTapViews
  L5_2 = A0_2.curTabIndex
  L4_2 = L4_2[L5_2]
  L4_2 = L4_2.UIUrl
  L5_2 = UIManager
  L5_2 = L5_2.Instance
  L6_2 = L5_2
  L5_2 = L5_2.GetWindow
  L7_2 = L4_2
  L5_2 = L5_2(L6_2, L7_2)
  if L5_2 then
    L6_2 = L5_2.PlayOpenAnimation
    if L6_2 then
      L7_2 = L5_2
      L6_2 = L5_2.PlayOpenAnimation
      L6_2(L7_2)
    end
  end
end

L0_1.PlaySwitchPageAnim = L6_1

function L6_1(A0_2, A1_2)
  local L2_2, L3_2, L4_2
  L3_2 = A0_2
  L2_2 = A0_2.SwitchPage
  L4_2 = A1_2
  L2_2(L3_2, L4_2)
end

L0_1._OnTaskMainViewPageChanged = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2
  L1_2 = Super._OnChildTapViewSwitchedFinished
  L2_2 = A0_2
  L1_2(L2_2)
  L1_2 = A0_2.childrenTapViews
  L2_2 = A0_2.curTabIndex
  L1_2 = L1_2[L2_2]
  L1_2 = L1_2.UIUrl
  L2_2 = pairs
  L3_2 = A0_2.childrenTapViews
  L2_2, L3_2, L4_2, L5_2 = L2_2(L3_2)
  for L6_2, L7_2 in L2_2, L3_2, L4_2, L5_2 do
    L8_2 = L7_2.UIUrl
    if L1_2 ~= L8_2 then
      L8_2 = L7_2.viewInstance
      if L8_2 then
        L8_2 = L7_2.viewInstance
        L9_2 = L8_2
        L8_2 = L8_2.SetRendered
        L10_2 = false
        L8_2(L9_2, L10_2)
      else
        L9_2 = A0_2
        L8_2 = A0_2.CloseChildPanel
        L10_2 = L7_2.UIUrl
        L8_2(L9_2, L10_2)
      end
    end
  end
  L3_2 = A0_2
  L2_2 = A0_2.SetCanvasGroup
  L4_2 = A0_2.ui
  L4_2 = L4_2.uiNode
  L5_2 = 1
  L2_2(L3_2, L4_2, L5_2)
  L3_2 = A0_2
  L2_2 = A0_2.PlaySwitchPageAnim
  L2_2(L3_2)
end

L0_1._OnChildTapViewSwitchedFinished = L6_1

function L6_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2
  L1_2 = A0_2.curTabIndex
  if not L1_2 then
    L2_2 = A0_2
    L1_2 = A0_2.Close
    L1_2(L2_2)
    return
  end
  L1_2 = ""
  L2_2 = A0_2.childrenTapViews
  L3_2 = A0_2.curTabIndex
  L2_2 = L2_2[L3_2]
  L2_2 = L2_2.closeAnimClip
  if L2_2 then
    L3_2 = AddClipToPlay
    L4_2 = L1_2
    L5_2 = L2_2
    L3_2 = L3_2(L4_2, L5_2)
    L1_2 = L3_2
  end
  L3_2 = A0_2.childrenTapViews
  L4_2 = A0_2.curTabIndex
  L3_2 = L3_2[L4_2]
  L3_2 = L3_2.viewInstance
  if L3_2 then
    L4_2 = L3_2.Close
    if L4_2 then
      L5_2 = L3_2
      L4_2 = L3_2.Close
      L4_2(L5_2)
    end
  end
  L4_2 = A0_2.compBtnClosed
  L5_2 = L4_2
  L4_2 = L4_2.PlayCloseAnim
  L4_2(L5_2)
  L4_2 = AddClipToPlay
  L5_2 = L1_2
  L6_2 = "UI_Task_Panel_Main_New_Close"
  L4_2 = L4_2(L5_2, L6_2)
  L1_2 = L4_2
  L4_2 = EventMgr
  L4_2 = L4_2.Instance
  L4_2 = L4_2.OpenAnimMask
  L5_2 = L4_2
  L4_2 = L4_2.Dispatch
  L4_2(L5_2)
  L4_2 = A0_2.uiAnimController
  L5_2 = L4_2
  L4_2 = L4_2.StopPlayableGraph
  L4_2(L5_2)
  L4_2 = A0_2.uiAnimController
  L5_2 = L4_2
  L4_2 = L4_2.PlayMultiState
  L6_2 = L1_2
  
  function L7_2()
    local L0_3, L1_3
    L0_3 = self
    L1_3 = L0_3
    L0_3 = L0_3.Close
    L0_3(L1_3)
    L0_3 = EventMgr
    L0_3 = L0_3.Instance
    L0_3 = L0_3.CloseAnimMask
    L1_3 = L0_3
    L0_3 = L0_3.Dispatch
    L0_3(L1_3)
  end
  
  L4_2(L5_2, L6_2, L7_2)
end

L0_1.PlayCloseAnim = L6_1

function L6_1(A0_2)
  local L1_2, L2_2
  L1_2 = Super.Close
  L2_2 = A0_2
  L1_2(L2_2)
  L1_2 = bg
  L1_2 = L1_2.IsInBattle
  L1_2 = L1_2()
  if not L1_2 then
    L1_2 = WorldStageManager
    L1_2 = L1_2.Instance
    L2_2 = L1_2
    L1_2 = L1_2.IsInStage
    L1_2 = L1_2(L2_2)
    if not L1_2 then
      L1_2 = SceneMgr
      L1_2 = L1_2.Instance
      L2_2 = L1_2
      L1_2 = L1_2.EnterTown
      L1_2(L2_2)
    end
  end
end

L0_1.Close = L6_1
return L0_1
