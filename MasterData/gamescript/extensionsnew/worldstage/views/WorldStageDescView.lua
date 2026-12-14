local ShowingAchieveState = {
  Normal = 1,
  Red = 2,
  Green = 3,
  Hide = 4
}
local showingState2ColorType = {
  [ShowingAchieveState.Normal] = CommonDefine.ColorType.Normal,
  [ShowingAchieveState.Red] = CommonDefine.ColorType.Dark,
  [ShowingAchieveState.Green] = CommonDefine.ColorType.Light
}
local WorldStageDescView, Super = NewClass("WorldStageDescView", BaseView)
WorldStageDescView.uiResCls = UI_Dbgcopy_Item_Target_TitleResource

function WorldStageDescView:ctor(data)
  Super.ctor(self)
  self._stageId = data.stageId
  self._stageCfg = DT.Stage[self._stageId]
  self._stageNumber = CopyDataUtils.GetStageNameNumber(self._stageId)
  self._stageName = self._stageCfg.Name
  self._achieveList = self._stageCfg.LevelAchieve
  self._stageGroupId = data.stageGroupId
  self._taskList = data.taskList or {}
end

function WorldStageDescView:OnBuildView()
  Super.OnBuildView(self)
  self:_InitUIBothSidesUI()
end

function WorldStageDescView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.OnStoryStart, System.fn(self, self._OnStoryStart))
  self:BindEvent(EventMgr.Instance.OnStoryEnd, System.fn(self, self._OnStoryEnd))
  self:BindEvent(EventMgr.Instance.OnSyncStageInfoEvent, System.fn(self, self._OnStageDataChanged))
  self:RegisterLocalNotify(NotifyId.OnWorldStageAchievementDataChanged, System.fn(self, self._OnAchievementDataChanged))
end

function WorldStageDescView:RegisterEvents()
end

function WorldStageDescView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshAll()
  self:_NeedScroll()
end

function WorldStageDescView:_GetIntroduceText()
  local stageGroupCfg = DT.StageGroup[self._stageGroupId]
  local showBossTargetStageType = DT.GetOriginalConstant("BossObject", {})
  if stageGroupCfg and table.contains(showBossTargetStageType, stageGroupCfg.Type) then
    return self:_GetBossTargetDesc()
  end
  local ok, intro = pcall(function()
    return LT.Text(self:_GetCurTaskDesc())
  end)
  if ok and intro and "" ~= intro then
    return intro
  end
  return self:_GetMappedRelatedNormalIntro() or ""
end

function WorldStageDescView:_GetMappedRelatedNormalIntro()
  local shouldBorrow, normalStageId = CopyDataUtils.ShouldBorrowRelatedNormalPlot(self._stageId)
  if not shouldBorrow or not normalStageId then
    return
  end
  local normalCfg = DT.Stage[normalStageId]
  local levelTaskId = normalCfg and table.unpack(normalCfg.LevelObjective or {})
  if not levelTaskId then
    return
  end
  local taskCfg = DT.Task[levelTaskId]
  if not taskCfg or not taskCfg.Desc then
    return
  end
  return LT.Text(taskCfg.Desc)
end

function WorldStageDescView:_GetCurTaskCfg()
  local taskId = self:_GetCurTaskId()
  local taskCfg = DT.Task[taskId]
  return taskCfg or {}
end

function WorldStageDescView:_GetCurTaskDesc()
  local taskCfg = self:_GetCurTaskCfg()
  return taskCfg.Desc or ""
end

function WorldStageDescView:_GetCurTaskId()
  local TaskState = CommonDefine.TaskState
  for _, v in pairs(self._taskList) do
    if not v.lock and (v.state == TaskState.UnDone or v.state == TaskState.Doing) then
      return v.tid
    end
  end
end

function WorldStageDescView:_GetBossTargetDesc()
  local levelTaskId = table.unpack(self._stageCfg.LevelObjective or {})
  if levelTaskId then
    local taskCfg = DT.Task[levelTaskId] or {}
    local bossId = WorldStageManager.Instance:GetBossId()
    if taskCfg and bossId and DT.MonsterConfig[bossId] then
      local bossCfg = DT.MonsterConfig[bossId]
      return LT.Textf(taskCfg.Desc, LT.Text(bossCfg.MonsterName))
    end
  end
  return ""
end

function WorldStageDescView:_GetStageStar()
  local stageData = MainCopyDataUtils.GetStageData(self._stageId)
  if stageData then
    return stageData.star or 0
  else
    local stageGroupType = DT.StageGroup[self._stageGroupId].Type
    if stageGroupType == CommonDefine.StageGroupType.DisposableSchoolTower or stageGroupType == CommonDefine.StageGroupType.AlternationSchoolTower then
      return SchoolTowerDataUtils.GetTowerStageStar(self._stageGroupId, self._stageId)
    end
  end
  return 0
end

function WorldStageDescView:_GetTaskProgressAndLimit(taskId)
  local cfg = DT.Task[taskId]
  local progress = self:_GetTaskStatsCount(taskId) or 0
  local limit = self:_GetCompleteCond(cfg)
  return tonumber(progress), tonumber(limit)
end

function WorldStageDescView:_GetTaskStatsCount(taskId)
  local stageData = WorldStageManager.Instance:GetCurStageData()
  if stageData.achivement and stageData.achivement[taskId] and (stageData.achivement[taskId].count or 0) > 0 then
    return stageData.achivement[taskId].count
  end
  return 0
end

function WorldStageDescView:_GetAchieveShowingState(achieveId, achieveState, showType)
  achieveState = achieveState or CommonDefine.MainCopyAchieveState.NotAchieved
  if achieveState ~= CommonDefine.MainCopyAchieveState.NotAchieved then
    return ShowingAchieveState.Hide
  end
  if not showType then
    return ShowingAchieveState.Normal
  end
  local compareType = TaskDataUtils.GetStageTaskCompareType(achieveId)
  if not compareType then
    return ShowingAchieveState.Normal
  end
  local progress, limit = self:_GetTaskProgressAndLimit(achieveId)
  if compareType == CommonDefine.CompareType.Greater then
    local isGreen = limit <= progress
    return isGreen and ShowingAchieveState.Green or ShowingAchieveState.Normal
  elseif compareType == CommonDefine.CompareType.Less then
    local isGreen = progress <= limit
    return isGreen and ShowingAchieveState.Green or ShowingAchieveState.Red
  end
  return ShowingAchieveState.Normal
end

function WorldStageDescView:_RefreshAll()
  self:_RefreshText()
  self:_RefreshStarDetailGroup()
  self:_RefreshAchieveGroup()
end

function WorldStageDescView:_RefreshText()
  local introduceText = self:_GetIntroduceText()
  self:SetText(self.ui.Text_Introduce, introduceText)
  local layerText = string.format("%s<space=0.4em>%s", LT.Text(self._stageNumber), LT.Text(self._stageName))
  self:SetText(self.ui.Text_Iayer, layerText)
end

function WorldStageDescView:_RefreshStarDetailGroup()
  local star = self:_GetStageStar()
  if not ((not self._stageCfg.DisplayAchieveUI or 0 ~= self._stageCfg.DisplayAchieveUI) and self._stageCfg.PerfectCondition) or 0 == #self._stageCfg.PerfectCondition then
    self.ui.Group_Star:SetActive(false)
    return
  end
  self.ui.Group_Star:SetActive(true)
  local totalHeight = 0
  local space = 9
  for index, taskId in ipairs(self._stageCfg.PerfectCondition or {}) do
    local taskCfg = DT.Task[taskId]
    local uiNode = self.ui["UI_Dbgcopy_Panel_Main_New_Star" .. index]
    uiNode:SetActive(nil ~= taskCfg)
    if taskCfg then
      local isGot = index <= star
      local uiRes = UI_Dbgcopy_Panel_Main_New_StarResource(uiNode)
      uiRes.Image_Icon:SetActive(isGot)
      self:SetText(uiRes.Text_StarInfo, taskCfg.Desc)
      self:SetText(self.ui.Text_Test, taskCfg.Desc)
      CS.Framework.TransformUtil.SetAnchoredPos(uiNode.transform, 0, totalHeight * -1)
      local height = StrUtils.SetPreferredHeight(self.ui.Text_Test)
      self:_SetItemHeight(uiRes.Text_StarInfo, height)
      totalHeight = totalHeight + height + space
    end
  end
  self:_SetItemHeight(self.ui.Group_StarInfo, totalHeight - space)
  totalHeight = totalHeight + 36
  self:_SetItemHeight(self.ui.Group_Star, totalHeight)
end

function WorldStageDescView:_RefreshAchieveGroup()
  local stageData = MainCopyDataUtils.GetStageData(self._stageId)
  local isHideByEmptyAchieve = not self._achieveList or 0 == #self._achieveList
  local isHideByDisplayAchieveUI = self._stageCfg.DisplayAchieveUI and 0 == self._stageCfg.DisplayAchieveUI
  if not stageData or isHideByEmptyAchieve or isHideByDisplayAchieveUI then
    self.ui.Group_Achievement:SetActive(false)
    return
  end
  if self.ui.UI_Dbgcopy_Item_Group_Achievement then
    self:_RefreshAchieveGroupByDifficulty()
    return
  end
  self:_RefreshAchieveGroupLegacy()
end

function WorldStageDescView:_RefreshAchieveGroupByDifficulty()
  self:_ClearDynamicAchieveGroups()
  for i = 1, 3 do
    local oldNode = self.ui["UI_Dbgcopy_Panel_Main_New_Achievement" .. i]
    if oldNode then
      oldNode:SetActive(false)
    end
  end
  local sections = self:_BuildAchieveGroupSections()
  local needShow = false
  local template = self.ui.UI_Dbgcopy_Item_Group_Achievement
  local parent = template.transform.parent
  self:_ClearAchieveItemsInGroup(UI_Dbgcopy_Item_Group_AchievementResource(template))
  local groupGos = {}
  for index, _ in ipairs(sections) do
    local groupGo = template
    if index > 1 then
      groupGo = GameObject.Instantiate(template, parent)
      table.insert(self._dynamicAchieveGroups, groupGo)
    end
    groupGos[index] = groupGo
  end
  for index, section in ipairs(sections) do
    local groupGo = groupGos[index]
    groupGo:SetActive(true)
    local groupUI = UI_Dbgcopy_Item_Group_AchievementResource(groupGo)
    local hasVisible = self:_FillAchieveGroupUI(groupUI, section, groupGo)
    needShow = needShow or hasVisible
    if not hasVisible then
      groupGo:SetActive(false)
    end
  end
  if 0 == #sections then
    template:SetActive(false)
  end
  self.ui.Group_Achievement:SetActive(needShow)
  if needShow then
    CS.Framework.UIUtilTool.RefreshLayoutImmediate(self.ui.Content)
  end
  print("contentSizeDelta.y", self.ui.Content.gameObject.transform.sizeDelta.y, "WorldStageDescView:_RefreshAchieveGroupByDifficulty", needShow)
end

function WorldStageDescView:_ClearDynamicAchieveGroups()
  for groupGo, items in pairs(self._groupAchieveItemMap or {}) do
    for _, go in ipairs(items) do
      if not IsNil(go) then
        GameObject.Destroy(go)
      end
    end
  end
  self._groupAchieveItemMap = {}
  for _, go in ipairs(self._dynamicAchieveGroups or {}) do
    if not IsNil(go) then
      GameObject.Destroy(go)
    end
  end
  self._dynamicAchieveGroups = {}
end

function WorldStageDescView:_ClearAchieveItemsInGroup(groupUI)
  if not groupUI then
    return
  end
  local itemTemplate = groupUI.UI_Dbgcopy_Panel_Main_New_Achievement
  local infoRoot = groupUI.Group_AchievementInfo or itemTemplate and itemTemplate.transform.parent
  if not infoRoot then
    return
  end
  local parentTf = infoRoot.transform or infoRoot
  for i = parentTf.childCount - 1, 0, -1 do
    local child = parentTf:GetChild(i).gameObject
    if child ~= itemTemplate then
      GameObject.DestroyImmediate(child)
    end
  end
  if itemTemplate then
    itemTemplate:SetActive(false)
  end
end

function WorldStageDescView:_BuildAchieveGroupSections()
  local sections = {}
  local curSection = self:_BuildAchieveGroupSection(self._stageId, self._achieveList)
  if curSection then
    table.insert(sections, curSection)
  end
  local curDifficulty = CopyDataUtils.GetMainCopyDifficultyByGroupId(self._stageGroupId)
  if curDifficulty == CommonDefine.Difficulty.Hard then
    local normalStageId = CopyDataUtils.GetRelatedMainCopyStageId(self._stageId, CommonDefine.Difficulty.Normal)
    local normalSection = self:_BuildAchieveGroupSection(normalStageId)
    if normalSection then
      table.insert(sections, normalSection)
    end
  end
  return sections
end

function WorldStageDescView:_BuildAchieveGroupSection(stageId, achieveList)
  if not stageId then
    return
  end
  local stageCfg = DT.Stage[stageId]
  if not stageCfg then
    return
  end
  if stageId ~= self._stageId and not MainCopyDataUtils.GetStageData(stageId) then
    return
  end
  local list = achieveList or stageCfg.LevelAchieve
  if not list or 0 == #list then
    return
  end
  local difficulty = CopyDataUtils.GetMainCopyDifficultyByGroupId(stageCfg.BelongGroup) or CommonDefine.Difficulty.Normal
  return {
    stageId = stageId,
    title = CopyDataUtils.GetMainCopyDifficultyTitle(difficulty),
    achieveList = list
  }
end

function WorldStageDescView:_FillAchieveGroupUI(groupUI, section, groupGo)
  if not groupUI then
    return false
  end
  if groupUI.Text_Achievement_Title then
    self:SetText(groupUI.Text_Achievement_Title, section.title)
  end
  local template = groupUI.UI_Dbgcopy_Panel_Main_New_Achievement
  local infoRoot = groupUI.Group_AchievementInfo or template and template.transform.parent
  if not template or not infoRoot then
    return false
  end
  self:_ClearAchieveItemsInGroup(groupUI)
  self._groupAchieveItemMap = self._groupAchieveItemMap or {}
  self._groupAchieveItemMap[groupGo] = {}
  local stageData = MainCopyDataUtils.GetStageData(section.stageId) or {}
  local achivement = stageData.achivement or {}
  local needShow = false
  local parentTf = infoRoot.transform or infoRoot
  for _, achieveId in ipairs(section.achieveList) do
    local achieveState = achivement[achieveId]
    local showType = TaskDataUtils.GetStageTaskShowType(achieveId)
    local showingState = self:_GetAchieveShowingState(achieveId, achieveState, showType)
    if showingState ~= ShowingAchieveState.Hide then
      local itemGo = GameObject.Instantiate(template, parentTf)
      itemGo:SetActive(true)
      table.insert(self._groupAchieveItemMap[groupGo], itemGo)
      local uiRes = UI_Dbgcopy_Panel_Main_New_AchievementResource(itemGo)
      local tailDesc = ""
      if nil ~= showType then
        local progressValue, limit = self:_GetTaskProgressAndLimit(achieveId)
        tailDesc = TaskDataUtils.GetStageTaskProgressShowText(achieveId, progressValue, limit)
      end
      local desc = string.format("%s%s", LT.Text(DT.Task[achieveId].Desc), tailDesc)
      self:SetText(self.ui.Text_Test, desc)
      self:SetText(uiRes.Text_Achievement, desc)
      self:SetTextColorType(uiRes.Text_Achievement, showingState2ColorType[showingState])
      uiRes.Image_Win:SetActive(showingState == ShowingAchieveState.Green)
      uiRes.Image_Lose:SetActive(showingState == ShowingAchieveState.Red)
      uiRes.Image_Nor:SetActive(showingState == ShowingAchieveState.Normal)
      local height = StrUtils.SetPreferredHeight(self.ui.Text_Test)
      print("contentSizeDeltaheight", height, desc)
      self:_SetItemHeight(uiRes.Text_Achievement, height)
      self:_SetItemHeight(itemGo, height)
      needShow = true
    end
  end
  return needShow
end

function WorldStageDescView:_RefreshAchieveGroupLegacy()
  local stageData = MainCopyDataUtils.GetStageData(self._stageId)
  local taskStates = {}
  for i = 1, 3 do
    local achieveId = self._achieveList and self._achieveList[i]
    local uiNode = self.ui["UI_Dbgcopy_Panel_Main_New_Achievement" .. i]
    uiNode:SetActive(achieveId)
    if achieveId then
      local uiRes = UI_Dbgcopy_Panel_Main_New_AchievementResource(uiNode)
      local achivement = stageData.achivement or {}
      local achieveState = achivement[achieveId]
      local showType = TaskDataUtils.GetStageTaskShowType(achieveId)
      local showingState = self:_GetAchieveShowingState(achieveId, achieveState, showType)
      table.insert(taskStates, showingState)
      if showingState == ShowingAchieveState.Hide then
        uiNode:SetActive(false)
      else
        local tailDesc = ""
        if nil ~= showType then
          local progressValue, limit = self:_GetTaskProgressAndLimit(achieveId)
          tailDesc = TaskDataUtils.GetStageTaskProgressShowText(achieveId, progressValue, limit)
        end
        uiRes.Image_Win:SetActive(showingState == ShowingAchieveState.Green)
        uiRes.Image_Lose:SetActive(showingState == ShowingAchieveState.Red)
        uiRes.Image_Nor:SetActive(showingState == ShowingAchieveState.Normal)
        local desc = string.format("%s%s", LT.Text(DT.Task[achieveId].Desc), tailDesc)
        self:SetText(self.ui.Text_Test, desc)
        self:SetText(uiRes.Text_Achievement, desc)
        self:SetTextColorType(uiRes.Text_Achievement, showingState2ColorType[showingState])
        local height = StrUtils.SetPreferredHeight(self.ui.Text_Test)
        self:_SetItemHeight(uiRes.Text_Achievement, height)
        self:_SetItemHeight(uiNode, height)
      end
    end
  end
  local needShowAchievement = false
  for _, taskState in ipairs(taskStates) do
    if taskState ~= ShowingAchieveState.Hide then
      needShowAchievement = true
      break
    end
  end
  self.ui.Group_Achievement:SetActive(needShowAchievement)
end

function WorldStageDescView:_OnStoryStart()
  self.ui.uiNode:SetActive(false)
end

function WorldStageDescView:_OnStoryEnd()
  self.ui.uiNode:SetActive(true)
end

function WorldStageDescView:_OnStageDataChanged()
  if not self.ui then
    return
  end
  self:_RefreshAll()
  self:_NeedScroll()
end

function WorldStageDescView:_OnAchievementDataChanged()
  if not self.ui then
    return
  end
  self:_RefreshAchieveGroup()
  self:_NeedScroll()
end

function WorldStageDescView:_GetCompleteCond(cfg)
  local rst = 0
  if not cfg.CompleteCondPara or not cfg.CompleteCondPara[1] then
    return rst
  end
  if type(cfg.CompleteCondPara[1]) == "string" then
    rst = cfg.CompleteCondPara[2] or 0
  elseif type(cfg.CompleteCondPara[1]) == "number" then
    rst = cfg.CompleteCondPara[1]
  end
  if type(rst) == "string" then
    rst = 0
  end
  return rst
end

function WorldStageDescView:_SetItemHeight(go, height)
  if not go then
    return
  end
  local sizeDelta = go.transform.sizeDelta
  local Vector2 = CS.UnityEngine.Vector2(0, 0)
  Vector2.x = sizeDelta.x
  Vector2.y = height
  go.transform.sizeDelta = Vector2
end

function WorldStageDescView:_NeedScroll()
  local scrollRect = self.ui.InfoView.gameObject:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect))
  local notDrawImage = scrollRect.gameObject:GetComponent(typeof(CS.UnityEngine.UI.NotDrawImage))
  local viewportMask = scrollRect.viewport.gameObject:GetComponent(typeof(CS.UnityEngine.UI.Mask))
  local maskGraphic = scrollRect.viewport.gameObject:GetComponent(typeof(CS.UnityEngine.UI.MaskableGraphic))
  CS.Framework.UIUtilTool.RefreshLayoutImmediate(self.ui.Content)
  local contentSizeDelta = self.ui.Content.gameObject.transform.sizeDelta
  local scrollSizeDelta = scrollRect.gameObject.transform.sizeDelta
  print("contentSizeDelta.y", contentSizeDelta.y, "scrollSizeDelta.y", scrollSizeDelta.y)
  notDrawImage.enabled = contentSizeDelta.y >= scrollSizeDelta.y
  viewportMask.enabled = contentSizeDelta.y >= scrollSizeDelta.y
  maskGraphic.enabled = contentSizeDelta.y >= scrollSizeDelta.y
end

function WorldStageDescView:_InitUIBothSidesUI()
  local leftUIGroup = {
    [self.ui.Image_Empty] = 0
  }
  local rightUIGroup = {}
  leftUIGroup, rightUIGroup = UIManager.Instance:InitBothSidesUIOriPos(leftUIGroup, rightUIGroup)
  UIManager.Instance:UIBothSidesAdaptation(leftUIGroup, rightUIGroup, CommonDefine.BothSideUILimitDeltaLen.WorldStage)
end

function WorldStageDescView:OnExitView()
  self:_ClearDynamicAchieveGroups()
  Super.OnExitView(self)
end

return WorldStageDescView
