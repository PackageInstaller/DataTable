local this = class("moduleActivitySurvey", G_UIModuleBase)
local _GameEventTpl = L_GameTpl:getGameEventsTpl()
local _GameEventsKiboSurveyTpl = L_GameTpl:getGameEventsKiboSurveyTpl()
local _GameEventRewardTpl = L_GameTpl:getGameEventsRewardTpl()
local _petTpl = L_GameTpl:getPetTpl()
local LabelColors = {
  1,
  2,
  3
}
local OffsetX = 60
local GAMEPAD_PAGE_NAME = "pageGameAct"
local GAMEPAD_MODULE_NAME = "moduleActivitySurvey"
local GAMEPAD_AREA_TIP = "TipArea"
local GAMEPAD_AREA_Right = "RightArea"
local GAMEPAD_AREA_DEFAULT = "Default"
local GAMEPAD_MODULE_AREA_R3_REWARD = "ActivitySurveyR3RewardArea"

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {}
  self.actId = 0
end

function this.bind()
  return {
    textDate = "",
    textDesc = "",
    listReward = {
      moduleName = "pages/gameAct/cellActivitySurveyAward"
    },
    listTab = {
      moduleName = "pages/gameAct/cellActivitySurveyDay"
    },
    listKibo = {
      moduleName = "pages/gameAct/cellActivitySurveyKibo"
    },
    boxDetaillList = {
      moduleName = "pages/activityTask/cellStatusRewardItem"
    },
    txt_dayScore = "",
    txt_dayScore1 = ""
  }
end

function this.methods()
  return {
    onClick_help = function(self)
      if math.isEmpty(self.helpGroupId) then
        return
      end
      L_UI:open("PageCommonIntroductionNew", {
        groupId = self.helpGroupId
      })
    end,
    listTab = {
      onClick_select = function(self, selectId)
        if self.selectId == selectId then
          return
        end
        self.selectId = selectId
        self:refreshSelect(true)
      end
    },
    listReward = {
      onGamepadOpenBox = function(self, dropCid, cellGameObject)
        if not self:_ShowBoxDetailList(cellGameObject, dropCid) then
          return
        end
        C_UIPageAreaStateMachine.instance:RequireSwitchArea(self:getModulePageName(), GAMEPAD_AREA_TIP)
      end
    }
  }
end

function this:setActId(id)
  local isInitialized = self.actId == id and self.m_init
  self.actId = id
  if isInitialized then
    local curDay = self._gameEvent:GetCurDay()
    if self._curDay ~= curDay then
      self:init()
    else
      self:_RefreshAll()
    end
    return
  end
  self:init()
end

function this:closeFx()
end

function this:init()
  self.m_init = false
  self.tpl = _GameEventTpl:getTplById(self.actId)
  self:initBg()
  self._data = L_GameEventStore:getGameEventData(self.actId)
  self._gameEvent = self._data:getGameEvent()
  self.bind.textDesc = L_Lang:get(_GameEventTpl:getDesc(self.tpl))
  self.helpGroupId = _GameEventTpl:getHelp(self.tpl)
  self.rewardPreviewRect = self.bindComponents.active_tips
  self:disposeTimer()
  self:initTabList()
  self.endTime = C_CommonTimerMgr.GetEndTime(_GameEventTpl:getTimeLimit(self.tpl))
  self:repeatShowTime()
  local EndTime = self.endTime - L_TimeUtil.getServerTime()
  if 0 < EndTime then
    self.timer = L_GameTimer.repeated(1, self.repeatShowTime, self)
  end
  self:setNodeLayout(self.bindComponents.list)
  self:setNodeLayout(self.bindComponents.xongmao)
  self:setNodeLayout(self.bindComponents.hudie)
  self:setNodeLayout(self.bindComponents.title)
end

function this:setNodeLayout(node)
  local aNodeName = node.name .. "A"
  local bNodeName = node.name .. "B"
  if not self._layOut then
    self._layOut = {}
  end
  if not self._layOut[aNodeName] then
    local parent = node.transform.parent
    if parent.name == aNodeName or parent.name == bNodeName then
      parent = parent.parent
    end
    self._layOut[aNodeName] = parent:Find(aNodeName)
    self._layOut[bNodeName] = parent:Find(bNodeName)
  end
  local showNode = self._layOut[aNodeName]
  local ratio = Unity.Screen.width / Unity.Screen.height
  if ratio <= 1 then
    showNode = self._layOut[bNodeName]
  end
  node.parent = showNode
  node.localScale = C_Vector3(1, 1, 1)
  node.localPosition = C_Vector3(0, 0, 0)
end

function this:initTabList(selectId)
  local systemId = _GameEventTpl:getSystemId(self.tpl)
  self.systemId = systemId
  self.groupData = _GameEventsKiboSurveyTpl:getGroupData(systemId)
  local curDay = self._gameEvent:GetCurDay()
  self._curDay = curDay
  local tabData = {}
  for i, v in ipairs(self.groupData) do
    local state = self._gameEvent:GetDayRewardState(v.id)
    tabData[i] = {
      id = v.id,
      systemId = systemId,
      name = v.name,
      name2 = v.name,
      isLock = i > curDay,
      state = state,
      isFinish = state == L_Const.ActivityRewardState.ARS_REWARDED,
      isNewFlag = i <= curDay and not self._gameEvent:getHasAward(v.id) and not L_ReddotManager:haveNew(L_ReddotManager.DotDef.GameAct_Events_Survey_New, v.id)
    }
  end
  self.bind.listTab:clear()
  self.bind.listTab:insert_array(tabData)
  if not selectId then
    self.selectId = self:GetDaySelectId(tabData)
  end
  self:refreshSelect()
  self.updateTimer = Timer.repeated(0.02, handler(self, self.update))
  self.m_init = true
end

function this:GetDaySelectId(tabData)
  local curDay = self._gameEvent:GetCurDay()
  local selectId = 0
  for _, info in ipairs(tabData) do
    if info.isLock == false and info.state == L_Const.ActivityRewardState.ARS_FINISH then
      selectId = info.id
      break
    end
  end
  if selectId == 0 then
    for _, info in ipairs(tabData) do
      if info.isLock == false and not info.isFinish then
        selectId = info.id
        break
      end
    end
  end
  if selectId == 0 then
    for _, info in ipairs(tabData) do
      if info.isLock == false and info.isNewFlag then
        selectId = info.id
        break
      end
    end
  end
  if 0 < selectId then
    return selectId
  else
    return self.groupData[curDay].id
  end
end

function this:refreshSelect(refreshOuterRedDot)
  for i = 1, #self.bind.listTab do
    local cell = self.bind.listTab:getItemCls(i)
    cell:refreshSelect(self.selectId)
  end
  self:updateKiboList()
  self:updateRewards()
  L_ReddotManager:setDirty(L_ReddotManager.DotDef.GameAct_Events_Survey_New, true)
  L_ReddotManager:setDirty(L_ReddotManager.DotDef.GameAct_Events_Survey_Award, true)
  L_ReddotManager:markNew(L_ReddotManager.DotDef.GameAct_Events_Survey_New, self.selectId, true)
  L_ReddotManager:setDirty(L_ReddotManager.DotDef.GameAct_New, true)
  if refreshOuterRedDot then
    L_GameEventStore:call(L_GameEventStore.event.gameEventRedDot)
  end
end

function this:updateKiboList()
  local surveyTpl = _GameEventsKiboSurveyTpl:getTplById(self.selectId)
  local kiboMission = _GameEventsKiboSurveyTpl:getKiboMission(surveyTpl)
  local kiboPicParams = surveyTpl.kiboPicParam
  local kiboData = {}
  local state = self._gameEvent:GetDayRewardState(self.selectId)
  local minScore = -1
  local maxScore = 0
  for i, v in ipairs(kiboMission) do
    local cid = v[1]
    local maxCount = v[2]
    local score = v[3]
    local tpl = _petTpl:getTplById(cid)
    local petCardPath = _petTpl:getPetTalkIcon(tpl, false)
    local curNum = self._gameEvent:GetKiboCount(self.selectId, cid)
    local maxNum = maxCount
    curNum = math.min(curNum, maxNum)
    local text = curNum .. "/" .. maxNum
    local offsetPos = C_Vector3(0, 0, 0)
    local localScale = C_Vector3(1, 1, 1)
    if kiboPicParams then
      local kiboPicParam = kiboPicParams[i]
      offsetPos = C_Vector3(kiboPicParam[1], kiboPicParam[2], 0)
      local scale = kiboPicParam[3]
      if 0 < scale then
        localScale = C_Vector3(scale, scale, scale)
      end
    end
    if minScore > score or minScore < 0 then
      minScore = score
    end
    if maxScore < score then
      maxScore = score
    end
    kiboData[i] = {
      id = cid,
      image = petCardPath,
      isFinish = maxNum <= curNum,
      num = tostring(text),
      score = tostring(score),
      state = state,
      offsetPos = offsetPos,
      localScale = localScale,
      colorIndex = LabelColors[3],
      isInit = self.m_init
    }
  end
  for _, info in pairs(kiboData) do
    if tonumber(info.score) == minScore then
      info.colorIndex = LabelColors[1]
    elseif tonumber(info.score) == maxScore then
      info.colorIndex = LabelColors[2]
    end
  end
  self.bind.listKibo:clear()
  self.bind.listKibo:insert_array(kiboData)
end

function this:_ShowBoxDetailList(node, dropCid)
  local dayCfg = _GameEventsKiboSurveyTpl:getTplById(self.selectId)
  local isCurrentDayReward = false
  for _, rewardId in ipairs(dayCfg.rewardid or {}) do
    if rewardId == dropCid then
      isCurrentDayReward = true
      break
    end
  end
  if not isCurrentDayReward then
    return false
  end
  if self._gameEvent:GetDropRewardState(dropCid) == L_Const.ActivityRewardState.ARS_FINISH then
    self:GetAllReward()
    return false
  end
  node = node.transform
  local rewards = _GameEventRewardTpl:getTplById(dropCid).rewardShow or {}
  local itemList = {}
  for _, v in ipairs(rewards or {}) do
    table.insert(itemList, {
      itemId = v[2],
      itemType = v[1],
      itemNum = v[3]
    })
  end
  self.rewardPreviewRect.gameObject:SetActive(true)
  local wPos = node.parent:TransformPoint(node.localPosition)
  local localPos = self.rewardPreviewRect.parent:InverseTransformPoint(wPos)
  localPos.y = localPos.y + node.rect.height * 0.5 * node.localScale.y
  self.rewardPreviewRect.localPosition = localPos
  self.bind.boxDetaillList:clear()
  self.bind.boxDetaillList:insert_array(itemList)
  return true
end

function this:updateRewards()
  local cur = self._gameEvent:GetDayOwnerScore(self.selectId)
  local max = self._gameEvent:GetDayMaxScore(self.selectId)
  local lcur = math.min(cur, max)
  local line = self.bindComponents.img_line:GetComponent(typeof(C_LSlider))
  line.value = lcur / max
  self.bind.txt_dayScore = tostring(cur)
  self.bind.txt_dayScore1 = tostring(max)
  local width = self.bindComponents.img_line.rect.width
  local commonItemTpl = L_GameTpl:getCommonItemTpl()
  local dayCfg = _GameEventsKiboSurveyTpl:getTplById(self.selectId)
  local rewardsData = {}
  for _, dropCid in ipairs(dayCfg.rewardid) do
    local reward = _GameEventRewardTpl:getTplById(dropCid).rewardShow or {}
    local firstReward = reward[1]
    local itemInfo = L_ItemManager:parseItem(firstReward[1], firstReward[2])
    local icon = itemInfo.icon
    local stypeType = 1
    if 1 < #reward then
      icon = ""
      stypeType = 2
    end
    local count = 0
    for _, values in pairs(reward) do
      count = count + values[3]
    end
    local state = self._gameEvent:GetDropRewardState(dropCid)
    table.insert(rewardsData, {
      id = dropCid,
      icon = icon,
      state = state,
      num = count,
      isShowNum = true,
      stypeType = stypeType,
      score = self._gameEvent:GetDropScore(dropCid),
      posx = self._gameEvent:GetDropScore(dropCid) / max * width,
      clickCall = function(gb, dropCid)
        if not self:_ShowBoxDetailList(gb, dropCid) then
          return
        end
        C_UIPageAreaStateMachine.instance:RequireSwitchArea(self:getModulePageName(), GAMEPAD_AREA_TIP)
      end
    })
  end
  local lastData = rewardsData[#rewardsData]
  lastData.posx = lastData.posx + OffsetX
  lastData.isShowNum = false
  if self.m_init then
    for i, v in ipairs(rewardsData) do
      self.bind.listReward:change(i, v)
    end
  else
    self.bind.listReward:clear()
    self.bind.listReward:insert_array(rewardsData)
  end
  self:registerReddot(self.bindComponents.reddotNormal, string.format(L_ReddotManager.DotDef.GameAct_Events_Survey_Award, self.selectId))
end

function this:initBg()
end

function this:GetAllReward()
  local ids = self._gameEvent:GetCanGetRewards()
  L_GameEventStore:req_CsProtoActivityReward(self.actId, ids, function(rspData)
    self:showRewardResult(rspData)
  end)
end

function this:showRewardResult(rspData)
  if not rspData or not rspData.rewards then
    return
  end
  local rewards = require("ui.manager.reward.rewardData").new()
  rewards.rewardShowType = L_Const.rewardShowType.full
  local data = L_DataUtil.parseRewardConfig(rspData.rewards, true, true)
  rewards:constructList(data)
  L_RewardManager:ShowReward(rewards)
end

function this:_RefreshAll()
  self:updateKiboList()
  self:updateRewards()
  L_ReddotManager:setDirty(L_ReddotManager.DotDef.GameAct_Events_Survey_New, true)
  L_ReddotManager:setDirty(L_ReddotManager.DotDef.GameAct_Events_Survey_Award, true)
  L_ReddotManager:markNew(L_ReddotManager.DotDef.GameAct_Events_Survey_New, self.selectId, true)
  L_ReddotManager:setDirty(L_ReddotManager.DotDef.GameAct_New, true)
end

function this:initRedPoint()
end

function this:preOpen(options)
  self._data = {}
  self.timer = nil
  self.helpGroupId = 1
  self.isUnlock = false
  self._curDay = nil
  self._onGamepadL1Handle = nil
  self._onGamepadR1Handle = nil
  self._onNavAreaChangeHandler = nil
end

function this:open()
  self._onGamepadL1Handle = self._onGamepadL1Handle or L_CommonUtil.handle(self.onGamepadL1Handle, self)
  self._onGamepadR1Handle = self._onGamepadR1Handle or L_CommonUtil.handle(self.onGamepadR1Handle, self)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self:getModulePageName(), GAMEPAD_AREA_Right, C_InputManager_KeyType.EGamepadUI_L1, self._onGamepadL1Handle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self:getModulePageName(), GAMEPAD_AREA_Right, C_InputManager_KeyType.EGamepadUI_R1, self._onGamepadR1Handle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self:getModulePageName(), GAMEPAD_AREA_DEFAULT, C_InputManager_KeyType.EGamepadUI_L1, self._onGamepadL1Handle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self:getModulePageName(), GAMEPAD_AREA_DEFAULT, C_InputManager_KeyType.EGamepadUI_R1, self._onGamepadR1Handle)
  local uiNavBinding = self.bindComponents.UINavigationBinding
  if uiNavBinding then
    self._onNavAreaChangeHandler = self._onNavAreaChangeHandler or L_CommonUtil.handle(self.onNavAreaChange, self)
    uiNavBinding:OnNavAreaChangeDelegate("+", self._onNavAreaChangeHandler)
  end
end

function this:show()
end

function this:hide()
  this.super.hide(self)
  self.m_init = false
  self:disposeTimer()
  if self.rewardPreviewRect then
    self.rewardPreviewRect.gameObject:SetActive(false)
  end
end

function this:repeatShowTime()
  self.bind.textDate = C_TimeUtility.LeftCountdownShow(self.endTime, C_TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD)
end

function this:close()
  self:disposeTimer()
  self._gameEvent:SetDataUpdateCall(nil)
  if self.rewardPreviewRect then
    self.rewardPreviewRect.gameObject:SetActive(false)
  end
  self.selectId = nil
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self:getModulePageName(), GAMEPAD_AREA_Right, C_InputManager_KeyType.EGamepadUI_L1, self._onGamepadL1Handle)
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self:getModulePageName(), GAMEPAD_AREA_Right, C_InputManager_KeyType.EGamepadUI_R1, self._onGamepadR1Handle)
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self:getModulePageName(), GAMEPAD_AREA_DEFAULT, C_InputManager_KeyType.EGamepadUI_L1, self._onGamepadL1Handle)
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self:getModulePageName(), GAMEPAD_AREA_DEFAULT, C_InputManager_KeyType.EGamepadUI_R1, self._onGamepadR1Handle)
  local uiNavBinding = self.bindComponents.UINavigationBinding
  if uiNavBinding and self._onNavAreaChangeHandler then
    uiNavBinding:OnNavAreaChangeDelegate("-", self._onNavAreaChangeHandler)
    self._onNavAreaChangeHandler = nil
  end
end

function this:disposeTimer()
  if self.timer ~= nil then
    self.timer:stop()
    Timer.remove(self.timer)
    self.timer = nil
  end
  if self.updateTimer then
    Timer.remove(self.updateTimer)
    self.updateTimer = nil
  end
end

function this:update()
  if self.rewardPreviewRect ~= nil and self.rewardPreviewRect.gameObject.activeInHierarchy and Unity.Input.GetMouseButtonDown(0) then
    local rect = self.bindComponents.tips_node
    local mousePositionV2 = C_Vector2(Unity.Input.mousePosition.x, Unity.Input.mousePosition.y)
    local isUI = Unity.RectTransformUtility.RectangleContainsScreenPoint(rect, mousePositionV2, C_CameraManager.uiCamera)
    if not isUI then
      for i = 1, #self.bind.boxDetaillList do
        local cell = self.bind.boxDetaillList:getItemCls(i)
        if cell and Unity.RectTransformUtility.RectangleContainsScreenPoint(cell.gameObject.transform, mousePositionV2, C_CameraManager.uiCamera) then
          isUI = true
          break
        end
      end
    end
    if not isUI then
      self.rewardPreviewRect.gameObject:SetActive(false)
      return
    end
  end
end

function this:onGamepadL1Handle()
  if not self.gameObject then
    return
  end
  if not self.gameObject.activeInHierarchy then
    return
  end
  if not self.groupData then
    return
  end
  local curIdx = 0
  for i, v in ipairs(self.groupData) do
    if v.id == self.selectId then
      curIdx = i
      break
    end
  end
  if 1 < curIdx then
    local cell = self.bind.listTab:getItemCls(curIdx - 1)
    if cell and cell.PerformClick then
      cell:PerformClick()
    end
  end
end

function this:onGamepadR1Handle()
  if not self.gameObject then
    return
  end
  if not self.gameObject.activeInHierarchy then
    return
  end
  if not self.groupData then
    return
  end
  local curIdx = 0
  for i, v in ipairs(self.groupData) do
    if v.id == self.selectId then
      curIdx = i
      break
    end
  end
  if 0 < curIdx and curIdx < #self.groupData then
    local cell = self.bind.listTab:getItemCls(curIdx + 1)
    if cell and cell.PerformClick then
      cell:PerformClick()
    end
  end
end

function this:onNavAreaChange(areaName)
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if C_UIPageAreaStateMachine.instance.isPopping and areaName == GAMEPAD_MODULE_AREA_R3_REWARD and self.rewardPreviewRect then
    self.rewardPreviewRect.gameObject:SetActive(false)
  end
end

return this
