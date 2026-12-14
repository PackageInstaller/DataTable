local UIAnimationController = CS.Z1Client.UIAnimationController
local T_ScrollRect = typeof(CS.UnityEngine.UI.ScrollRect)
local TITLEHEIGHT = 50
local SPACE = 15
local LEVEL_DESC_COLOR_KEY_BY_TYPE = {
  [1] = "TalentNumWhite",
  [2] = "TalentNumBlue",
  [3] = "ResonanceGray"
}
local ResonanceDetailComp, Super = NewViewComponent("ResonanceDetailComp")

function ResonanceDetailComp:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Chapter_Popup_Vibes_ListResource(uiNode)
  self._selectResonanceID = ResonanceModel.Instance:GetSelectResonanceID()
  self._contentHeight = 0
  self._effectGos = {}
end

function ResonanceDetailComp:OnEnterComponent()
  self.uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  self:_BuildHeaderItem()
  self:_BuildEffectsView()
  self:_BuildStoryView()
  self:_HideResultTips()
  if self.ui.Btn_Mask then
    self.ui.Btn_Mask:SetActive(false)
  end
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Level1, System.fn(self, self._OnClickUpgradeBtn))
  self:BindTimer(0.1, 0, nil, function()
    CS.Framework.UIUtilTool.RefreshLayoutImmediate(self.ui.Content)
    self._scrollView = self.ui.ScrollView_Exhibit:GetComponent(T_ScrollRect)
    self._scrollView.verticalNormalizedPosition = 1
  end)
  self:_RefreshAll()
end

function ResonanceDetailComp:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnResonanceDataChanged, self._OnResonanceDataChanged, self)
end

function ResonanceDetailComp:RegisterEvents()
  Super.RegisterEvents(self)
  self:BindEvent(EventMgr.Instance.AddItemEvent, System.fn(self, self._OnItemChanged))
  self:BindEvent(EventMgr.Instance.RemoveItemEvent, System.fn(self, self._OnItemChanged))
end

function ResonanceDetailComp:OnExitComponent()
  for _, uiNode in ipairs(self._effectGos) do
    if not IsNil(uiNode) then
      uiNode:SetActive(false)
    end
    CS.UnityEngine.GameObject.Destroy(uiNode)
  end
  self._effectGos = {}
  Super.OnExitComponent(self)
end

function ResonanceDetailComp:_OnResonanceDataChanged()
  self:_RefreshAll()
end

function ResonanceDetailComp:_OnItemChanged(item)
  self:_UpdateItemCost(item.tid)
end

function ResonanceDetailComp:_BuildHeaderItem()
  self:AddViewComponent(self.ui.UI_Chaper_Item_Level_Vibes, ResonanceItem, DT.Resonance[self._selectResonanceID], false)
  self:SetText(self.ui.Text_Name, ResonanceModel.Instance:GetResonanceName(self._selectResonanceID))
  self:SetText(self.ui.Text_Level, ResonanceModel.Instance:GetResonanceLevelProgress(self._selectResonanceID))
end

function ResonanceDetailComp:_BuildEffectsView()
  self:SetActive(self.ui.Tex_Snitch, false)
  self:SetActive(self.ui.Effect_Group, true)
  local resonanceLevelsConfig = ResonanceModel.Instance:GetResonanceLevelsConfig(self._selectResonanceID)
  if not resonanceLevelsConfig then
    return
  end
  local effectGroupHeight = 0
  for index = 1, #resonanceLevelsConfig do
    local uiNode = CS.UnityEngine.GameObject.Instantiate(self.ui.Image_Lv, self.ui.Effect_Group.transform)
    uiNode:SetActive(true)
    local textIntroduce = CS.Framework.GameObjectUtil.FindChildByPath(uiNode, "Text_Introduce")
    self:SetText(textIntroduce, ResonanceModel.Instance:GetResonanceLevelDesc(self._selectResonanceID, index))
    self:_SetDescColor(textIntroduce, index)
    table.insert(self._effectGos, uiNode)
  end
  if #self._effectGos > 0 then
    self:BindTimer(0.05, 0, nil, function()
      for _, uiNode in ipairs(self._effectGos) do
        CS.Framework.TransformUtil.SetAnchoredPos(uiNode.transform, 0, effectGroupHeight * -1)
        local textIntroduce = CS.Framework.GameObjectUtil.FindChildByPath(uiNode, "Text_Introduce")
        local introductionHeight = StrUtils.SetPreferredHeight(textIntroduce)
        effectGroupHeight = effectGroupHeight + introductionHeight + SPACE
        self:_SetItemHeight(uiNode.gameObject, introductionHeight)
      end
      local effectConHeight = effectGroupHeight + TITLEHEIGHT + SPACE
      self:_SetItemHeight(self.ui.Effect_Group.gameObject, effectGroupHeight)
      self._contentHeight = self._contentHeight + effectConHeight
      self:_SetItemHeight(self.ui.Image_Effect.gameObject, effectConHeight)
    end)
  end
end

function ResonanceDetailComp:_BuildStoryView()
  local story = ResonanceModel.Instance:GetResonanceStory(self._selectResonanceID)
  self.ui.Image_Story:SetActive(not string.isempty(story))
  self:SetText(self.ui.Tex_Story, story)
  self:BindTimer(0.05, 0, nil, function()
    local storyHeight = StrUtils.SetPreferredHeight(self.ui.Tex_Story)
    local storyConHeight = storyHeight + TITLEHEIGHT + SPACE
    self:_SetItemHeight(self.ui.Image_Story, storyConHeight)
    self._contentHeight = self._contentHeight + storyConHeight
  end)
end

function ResonanceDetailComp:_HideResultTips()
  self.ui.Image_Fail_Tips:SetActive(false)
  self.ui.Image_Succeed_Tips:SetActive(false)
  self.ui.Image_Fail_Tips_Text:SetActive(false)
  self.ui.Image_Succeed_Tips_Text:SetActive(false)
end

function ResonanceDetailComp:_RefreshAll()
  self:_RefreshLockTip()
  self:_RefreshUpgradeButton()
  self:_RefreshUpgradeCostVisible()
  self:_UpdateItemCost()
end

function ResonanceDetailComp:_RefreshLockTip()
  local unlocked = ResonanceDataUtils.IsResonanceUnLocked(self._selectResonanceID)
  self.ui.Image_Gradient_1:SetActive(not unlocked)
  local lock = not unlocked
  self.ui.Text_LockTip:SetActive(lock)
  local taskLockDesc = self:_GetTaskLockTaskDesc(lock)
  if taskLockDesc then
    self:SetText(self.ui.Text_LockTip, taskLockDesc)
    return
  end
  local list = ResonanceDataUtils.GetPreResonanceIds(self._selectResonanceID)
  local desc = ""
  local unlockCommon = ResonanceDataUtils.GetResonanceUnlockCommon(self._selectResonanceID)
  for i, v in ipairs(list) do
    local name = ResonanceDataUtils.GetResonanceName(v)
    name = string.format(LT.Text("ResonanceTipsName"), name)
    if i ~= #list then
      desc = desc .. name .. ResonanceDataUtils.GetResonanceUnlockConditionText(unlockCommon)
    else
      desc = desc .. name
    end
  end
  local tips = LT.Textf("ResonanceUnlockTips", desc)
  self:SetText(self.ui.Text_LockTip, tips)
end

function ResonanceDetailComp:_GetTaskLockTaskDesc(isLock)
  if not isLock then
    return
  end
  local data = ResonanceCfgUtils.GetCfg(self._selectResonanceID, 1)
  if not data then
    return
  end
  local taskId = data.ConsumeType
  if taskId and TaskDataUtils.GetTaskConfigByTid(taskId) then
    local taskCfg = TaskDataUtils.GetTaskConfigByTid(taskId)
    return taskCfg.UnlockCondDesc
  end
end

function ResonanceDetailComp:_RefreshUpgradeButton()
  self:SetButtonState(self.ui.UI_Common_Btn_Level1, ResonanceModel.Instance:CheckResonanceUpgradeButtonState(self._selectResonanceID))
  self:SetButtonText(self.ui.UI_Common_Btn_Level1, ResonanceModel.Instance:GetResonanceUpgradeButtonStateText(self._selectResonanceID))
end

function ResonanceDetailComp:_RefreshUpgradeCostVisible()
  local visible = ResonanceDataUtils.IsResonanceUnLocked(self._selectResonanceID) and not ResonanceModel.Instance:CheckResonanceMaxLevel(self._selectResonanceID)
  self.ui.Image_Require:SetActive(visible)
end

function ResonanceDetailComp:_UpdateItemCost(checkItemId)
  local curLevel = ResonanceDataUtils.GetResonanceLevel(self._selectResonanceID)
  local itemsConfigs = ResonanceDataUtils.GetResonanceLevelCost(self._selectResonanceID, curLevel)
  if not itemsConfigs or not itemsConfigs.itemId then
    self:SetText(self.ui.Text_Coin_Count, "")
    self:SetText(self.ui.Text_Need, "")
    self.ui.Text_ExtraItemsTip:SetActive(false)
    return
  end
  if checkItemId and checkItemId ~= itemsConfigs.itemId then
    return
  end
  self:SetImage(self.ui.Image_Coin_Icon, ItemDataUtils.GetIcon(itemsConfigs.itemId))
  local numStr = ItemNumUtils.GetStr(itemsConfigs.itemNum)
  if itemsConfigs.ownedNum < itemsConfigs.itemNum then
    numStr = string.format("<color=%s>x%d</color>", DT.ColorConfig.Red.Light, itemsConfigs.itemNum)
  end
  self:SetText(self.ui.Text_Coin_Count, numStr)
  self.ui.Text_ExtraItemsTip:SetActive(itemsConfigs.extraItemId)
  if itemsConfigs.extraItemId then
    self:SetText(self.ui.Text_ExtraItemsTip, LT.Textf("ResonanceActiveExtraItem", ItemDataUtils.GetItemName(itemsConfigs.extraItemId)))
  else
    self:SetText(self.ui.Text_ExtraItemsTip, "")
  end
end

function ResonanceDetailComp:_SetDescColor(textNode, level)
  local colorType = ResonanceModel.Instance:GetResonanceLevelDescColorType(self._selectResonanceID, level)
  self:SetTextColorByHtml(textNode, DT.ColorConfig[LEVEL_DESC_COLOR_KEY_BY_TYPE[colorType]].Light)
end

function ResonanceDetailComp:_OnClickUpgradeBtn()
  if not ResonanceDataUtils.IsResonanceUnLocked(self._selectResonanceID) then
    return
  end
  if ResonanceModel.Instance:CheckResonanceMaxLevel(self._selectResonanceID) then
    Alert.Show(10573)
    return
  end
  
  local function DoReqUpdate()
    if not ResonanceModel.Instance:CheckResonanceUpgradeMaterialEnough(self._selectResonanceID) then
      Alert.Show(10571)
      return
    end
    local isActive = ResonanceDataUtils.IsResonanceActive(self._selectResonanceID)
    ResonanceController.Instance:ReqUpgradeResonance(self._selectResonanceID, function()
      if isActive then
        Alert.Show(10574)
      else
        AudioManager.Instance:PostSoundEvent("Play_Popup_GM_Info_POP")
        Alert.Show(10718)
      end
    end)
  end
  
  local curLevel = ResonanceDataUtils.GetResonanceLevel(self._selectResonanceID)
  local itemsConfigs = ResonanceDataUtils.GetResonanceLevelCost(self._selectResonanceID, curLevel)
  if itemsConfigs.extraItemId then
    local tipsId = 20152
    local desc = LT.Textf(DT.TipsType[tipsId].Desc, ItemDataUtils.GetItemName(itemsConfigs.itemId), itemsConfigs.extraItemNum)
    Alert.Show(tipsId, nil, DoReqUpdate, nil, desc)
    return
  end
  DoReqUpdate()
end

function ResonanceDetailComp:_SetItemHeight(go, height)
  if not go then
    return
  end
  local sizeDelta = go.transform.sizeDelta
  local Vector2 = CS.UnityEngine.Vector2(0, 0)
  Vector2.x = sizeDelta.x
  Vector2.y = height
  go.transform.sizeDelta = Vector2
end

function ResonanceDetailComp:StopTween()
  self._isClosingView = true
  if self._uiTween then
    self._uiTween:Kill(true)
  end
end

return ResonanceDetailComp
