local CopyAchieveView, Super = NewClass("CopyAchieveView", BaseView)
CopyAchieveView.uiResCls = UI_Chapter_Popup_AchievementResource
local FixedSlotCount = 3

function CopyAchieveView:ctor(achieveList, stageId, fromStage)
  Super.ctor(self)
  self._achieveList = achieveList
  self._stageId = stageId
  self._fromStage = fromStage
  self._dynamicItems = {}
end

function CopyAchieveView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  if self.ui.UI_Common_Btn_Back1 then
    self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  end
end

function CopyAchieveView:OnEnterView()
  Super.OnEnterView(self)
  self:_InitPopupTips()
  self:_InitAchieveItems()
end

function CopyAchieveView:OnExitView()
  self:_ClearDynamicItems()
  Super.OnExitView(self)
end

function CopyAchieveView:_InitPopupTips()
  local isLargeTips = self.ui.UI_Common_Popup_Tips_L ~= nil
  local tipsNode = isLargeTips and self.ui.UI_Common_Popup_Tips_L or self.ui.UI_Common_Popup_Tips_S
  if not tipsNode then
    return
  end
  local popupTipsData = {
    sizeType = isLargeTips and CommonDefine.PopupTipsType.L or CommonDefine.PopupTipsType.S,
    textTitleCN = nil,
    clickFunc = System.fn(self, self.Close)
  }
  self:AddViewComponentOnce(tipsNode, UICompCommonPopupTips, popupTipsData)
end

function CopyAchieveView:_ClearDynamicItems()
  for _, go in ipairs(self._dynamicItems or {}) do
    if not IsNil(go) then
      GameObject.Destroy(go)
    end
  end
  self._dynamicItems = {}
end

function CopyAchieveView:_InitAchieveItems()
  self:_ClearDynamicItems()
  if self:_InitFixedSlotAchieveItems() then
    return
  end
  self:_InitListAchieveItems()
end

function CopyAchieveView:_InitFixedSlotAchieveItems()
  if not self.ui.UI_Task_Item_Achievement_List1 then
    return false
  end
  for i = 1, FixedSlotCount do
    local uiNode = self.ui["UI_Task_Item_Achievement_List" .. i]
    if uiNode then
      local taskId = self._achieveList and self._achieveList[i]
      self:_FillAchieveItem(uiNode, self._stageId, i, taskId, self._fromStage)
    end
  end
  return true
end

function CopyAchieveView:_InitListAchieveItems()
  local contentGo = self.ui.Content
  local listTemplate = self.ui.UI_Chapter_Item_Achievement_List
  if not contentGo or not listTemplate then
    return
  end
  local scrollView = self.ui.ScrollView
  if scrollView then
    local tableview = scrollView:GetComponent(typeof(CS.UITableview))
    if tableview then
      tableview.enabled = false
    end
  end
  local sections = self:_BuildAchieveSections()
  if 0 == #sections then
    listTemplate:SetActive(false)
    if self.ui.UI_Chapter_Item_AchievementTitle then
      self.ui.UI_Chapter_Item_AchievementTitle:SetActive(false)
    end
    return
  end
  listTemplate:SetActive(false)
  local titleTemplate = self.ui.UI_Chapter_Item_AchievementTitle
  if titleTemplate then
    titleTemplate:SetActive(false)
  end
  local layoutCells = {}
  local showTitle = #sections > 1 and nil ~= titleTemplate
  for _, section in ipairs(sections) do
    if showTitle then
      local titleGo = GameObject.Instantiate(titleTemplate, contentGo.transform)
      titleGo:SetActive(true)
      table.insert(self._dynamicItems, titleGo)
      table.insert(layoutCells, titleGo)
      self:_FillSectionTitle(titleGo, section.title)
    end
    for i, taskId in ipairs(section.achieveList) do
      local itemGo = GameObject.Instantiate(listTemplate, contentGo.transform)
      itemGo:SetActive(true)
      table.insert(self._dynamicItems, itemGo)
      table.insert(layoutCells, itemGo)
      self:_FillAchieveItem(itemGo, section.stageId, i, taskId, self._fromStage)
    end
  end
  self:_LayoutListCells(contentGo, layoutCells)
end

function CopyAchieveView:_FillSectionTitle(titleGo, title)
  if not titleGo then
    return
  end
  local titleUI = UI_Chapter_Item_AchievementTitleResource(titleGo)
  if titleUI and titleUI.Text_Title then
    self:SetText(titleUI.Text_Title, title or "")
  end
end

function CopyAchieveView:_FillAchieveItem(uiNode, stageId, index, taskId, fromStage)
  if not uiNode then
    return
  end
  if not taskId then
    uiNode:SetActive(false)
    return
  end
  uiNode:SetActive(true)
  local stageData = MainCopyDataUtils.GetStageData(stageId) or {}
  local itemData = {
    stageId = stageId,
    index = index,
    taskId = taskId,
    achieveState = stageData.achivement and stageData.achivement[taskId],
    fromStage = fromStage
  }
  self:AddViewComponent(uiNode, CopyAchieveItem, itemData)
end

function CopyAchieveView:_LayoutListCells(contentGo, cells)
  if not (contentGo and cells) or 0 == #cells then
    return
  end
  local layout = contentGo:GetComponent(typeof(CS.UnityEngine.UI.VerticalLayoutGroup))
  if layout then
    return
  end
  local posY = 0
  local totalHeight = 0
  for _, cellGo in ipairs(cells) do
    local tf = cellGo.transform
    CS.Framework.TransformUtil.SetAnchoredPos(tf, tf.anchoredPosition.x, posY)
    local height = tf.sizeDelta.y
    posY = posY - height
    totalHeight = totalHeight + height
  end
  self:_SetNodeHeight(contentGo, totalHeight)
end

function CopyAchieveView:_SetNodeHeight(go, height)
  if not go or height <= 0 then
    return
  end
  local sizeDelta = go.transform.sizeDelta
  go.transform.sizeDelta = CS.UnityEngine.Vector2(sizeDelta.x, height)
end

function CopyAchieveView:_BuildAchieveSections()
  local sections = {}
  local curSection = self:_BuildSectionByStage(self._stageId, self._achieveList)
  if curSection then
    table.insert(sections, curSection)
  end
  local curGroupId = MainCopyDataUtils.GetStageGroupID(self._stageId)
  local curDifficulty = CopyDataUtils.GetMainCopyDifficultyByGroupId(curGroupId)
  if curDifficulty == CommonDefine.Difficulty.Hard then
    local normalStageId = CopyDataUtils.GetRelatedMainCopyStageId(self._stageId, CommonDefine.Difficulty.Normal)
    local normalSection = self:_BuildSectionByStage(normalStageId)
    if normalSection then
      table.insert(sections, normalSection)
    end
  end
  return sections
end

function CopyAchieveView:_BuildSectionByStage(stageId, achieveList)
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
  local list = self:_NormalizeAchieveList(achieveList or stageCfg.LevelAchieve)
  if 0 == #list then
    return
  end
  local groupId = stageCfg.BelongGroup
  local difficulty = CopyDataUtils.GetMainCopyDifficultyByGroupId(groupId) or CommonDefine.Difficulty.Normal
  return {
    stageId = stageId,
    title = CopyDataUtils.GetMainCopyDifficultyTitle(difficulty),
    achieveList = list
  }
end

function CopyAchieveView:_NormalizeAchieveList(list)
  local result = {}
  if not list then
    return result
  end
  for _, taskId in ipairs(list) do
    table.insert(result, taskId)
  end
  if #result > 0 then
    return result
  end
  for _, taskId in pairs(list) do
    if type(taskId) == "number" then
      table.insert(result, taskId)
    end
  end
  return result
end

return CopyAchieveView
