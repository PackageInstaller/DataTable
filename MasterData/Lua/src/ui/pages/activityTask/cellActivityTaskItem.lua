local item = class("cellActivityTaskItem", G_UIModuleBase)
local _achievementTpl = L_GameTpl:getAchievementTpl()
local qualityList = {
  "BRONZE",
  "SILVER",
  "GOLD",
  "PLATINUM"
}

function item.bind()
  return {
    taskDescribe = "",
    currentCount = "",
    totalCount = "",
    txt_rewardNum = "",
    txt_rewardNum1 = "",
    txt_rewardNum2 = "",
    currentPercent = 0,
    finishBg = false,
    finishIcon = false,
    rewardList = L_Const.ModuleInfo.CellIconBag,
    show_receiveBtn = false,
    show_progressing = false,
    txt_progress = L_WordsTpl:getValue("ui_cellNoviceTaskItem_03"),
    show_goto = false,
    taskNumBg = true,
    taskDescGo = true,
    taskFinishBg = true,
    txt_receive = L_WordsTpl:getValue("ui_cellNoviceTaskItem_06"),
    go_sel = false,
    go_achieveDes = false,
    txt_achieveTitle = "",
    txt_achieveDes = "",
    go_Achievefinish = false,
    txt_finishTime = "",
    go_track = false,
    go_trophy = false,
    img_trophy = "",
    txt_quality = ""
  }
end

function item.methods()
  return {
    onClick_receive = function(self)
      self:emit("onClick_receive", self.bind)
      self:onClick()
    end,
    onClick_goto = function(self)
      L_JumpMgr:jumpTo(self.bind.systemId)
    end,
    onClick = function(self)
      self:emit("onClick", self.bind.index)
    end
  }
end

function item:hide()
  if self._dropTween then
    self._dropTween:Kill()
    self._dropTween = nil
  end
end

function item:close()
  if self._dropTween then
    self._dropTween:Kill()
    self._dropTween = nil
  end
  local gamepadBtn = self.bindComponents.gamepad_button
  if gamepadBtn then
    if self._onGamepadClickHandle then
      gamepadBtn.onClick:RemoveListener(self._onGamepadClickHandle)
    end
    if self._onGamepadSelectHandle then
      gamepadBtn.onSelected:RemoveListener(self._onGamepadSelectHandle)
    end
    if self._onGamepadDeselectHandle then
      gamepadBtn.onDeselected:RemoveListener(self._onGamepadDeselectHandle)
    end
    self._onGamepadClickHandle = nil
    self._onGamepadSelectHandle = nil
    self._onGamepadDeselectHandle = nil
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.controlSchemeChangeHandle)
    self.controlSchemeChangeHandle = nil
  end
end

function item:open()
  local gamepadBtn = self.bindComponents.gamepad_button
  if gamepadBtn ~= nil then
    self._onGamepadClickHandle = self._onGamepadClickHandle or handler(self, self.onGamepadButtonClick)
    self._onGamepadSelectHandle = self._onGamepadSelectHandle or handler(self, self.onGamepadButtonSelect)
    self._onGamepadDeselectHandle = self._onGamepadDeselectHandle or handler(self, self.onGamepadButtonDeselect)
    gamepadBtn.onClick:AddListener(self._onGamepadClickHandle)
    gamepadBtn.onSelected:AddListener(self._onGamepadSelectHandle)
    gamepadBtn.onDeselected:AddListener(self._onGamepadDeselectHandle)
    gamepadBtn.gameObject:SetActive(C_InputManager.IsEnableGamePad)
    self.controlSchemeChangeHandle = self.controlSchemeChangeHandle or handler(self, self.onControlSchemeChange)
    C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.controlSchemeChangeHandle)
  end
end

function item:refresh()
  if self.bind.bAchieve then
    self.bind.taskDescGo = false
    self.bind.go_achieveDes = true
    self.bind.finishBg = false
    self:resfreshAchieveData()
  else
    self.bind.taskDescGo = true
    self.bind.go_achieveDes = false
    self:updateTaskData()
  end
end

function item:resfreshAchieveData()
  local tpl = _achievementTpl:getTplById(self.bind.id)
  self.bind.txt_achieveTitle = _achievementTpl:getAchiName(tpl)
  local desc = _achievementTpl:getAchiDesc(tpl)
  local progress
  local AchiveInfo = L_AchievementUtil.getAchievementItem(self.bind.id)
  self.bind.txt_rewardNum = tostring(_achievementTpl:getAchiPoint(tpl))
  if self.bind.txt_rewardNum2 then
    self.bind.txt_rewardNum2 = tostring(_achievementTpl:getAchiPoint(tpl))
  end
  if self.bind.txt_rewardNum1 then
    self.bind.txt_rewardNum1 = tostring(_achievementTpl:getAchiPoint(tpl))
  end
  self:refreshSel(self.bind.index == self.bind.selIndex)
  local reward = L_DataUtil.parseRangeRewardConfig(_achievementTpl:getReward(tpl))
  local finish = L_AchievementUtil.getStore():GetIsAchievementCompleted(self.bind.id)
  if finish then
    self.bind.show_progressing = false
    self.bind.go_Achievefinish = true
    local timeStr = L_TimeUtil.getDisplayTime(L_AchievementUtil.getStore():GetFinishTime(self.bind.id), L_TimeUtil.TimeFormat.YMD)
    timeStr = string.gsub(timeStr, "-", ".")
    self.bind.txt_finishTime = timeStr
    for key, value in pairs(reward) do
      value.isReceived = true
    end
  else
    self.bind.go_Achievefinish = false
    self:refreshTrack(self.bind.bTrack)
    for key, value in pairs(reward) do
      value.isReceived = false
    end
  end
  if finish then
    self.bind.currentPercent = tpl.param / tpl.param
    progress = "(" .. tpl.param .. "/" .. tpl.param .. ")"
  elseif AchiveInfo then
    local achieveCount = 0
    local finishCondition = tpl.finishCondition or ""
    if string.find(finishCondition, "&&") then
      for _, v in ipairs(AchiveInfo.count) do
        achieveCount = achieveCount + (v or 0)
      end
    elseif string.find(finishCondition, "||") then
      for _, v in ipairs(AchiveInfo.count) do
        if achieveCount < (v or 0) then
          achieveCount = v
        end
      end
    else
      achieveCount = AchiveInfo.count[1] or 0
    end
    self.bind.currentPercent = achieveCount / tpl.param
    progress = "(" .. achieveCount .. "/" .. tpl.param .. ")"
  else
    self.bind.currentPercent = 0
    progress = "(" .. "0" .. "/" .. tpl.param .. ")"
  end
  self.bind.txt_achieveDes = desc .. progress
  self.bind.rewardList:clear()
  self.bind.rewardList:insert_array(reward)
  self.bind.go_trophy = true
  self.bind.img_trophy = "Page/Achievement/tex_icon_achievement_quality" .. tpl.achiLevel
  if self.bind.txt_quality then
    self.bind.txt_quality = qualityList[tpl.achiLevel]
  end
  if self.bind.bRecentAchieve then
    self.bind.currentPercent = 0
  end
end

function item:refreshSel(bSel)
  self.bind.go_sel = bSel
end

function item:refreshTrack(bTrack)
  self.bind.go_track = bTrack
  if bTrack then
    self.bind.show_progressing = false
  else
    self.bind.show_progressing = true
  end
end

function item:updateTaskData()
  local tpl = L_GameTpl:getActivityTpl():getTplById(self.bind.curActivityId)
  if self.bindComponents.txt_num then
    self.bindComponents.txt_num.text = tostring(L_GameTpl:getActivityTpl():getReward(tpl))
  end
  if self.bind.txt_rewardNum1 then
    self.bind.txt_rewardNum1 = L_GameTpl:getActivityTpl():getReward(tpl)
  end
  if self.bind.txt_rewardNum2 then
    self.bind.txt_rewardNum2 = L_GameTpl:getActivityTpl():getReward(tpl)
  end
  self.bindComponents.img_rewardIcon.color = C_Color(1, 1, 1, 1)
  if math.isEmpty(self.bind.curActivityId) then
    self.bind.taskNumBg = false
    self.bind.taskDescGo = true
    self.bind.taskDescribe = L_WordsTpl:getValue("ui_cellNoviceTaskItem_04")
    self.bind.taskFinishBg = false
    self.bind.show_progressing = false
    self.bind.show_goto = false
    self.bind.finishBg = false
    self.bind.txt_receive = L_WordsTpl:getValue("ui_cellNoviceTaskItem_05")
    self.bind.show_receiveBtn = true
  else
    if self.bind.finishState == 2 then
      self.bind.finishBg = true
      self.bind.show_receiveBtn = false
      self.bind.show_progressing = false
      self.bind.show_goto = false
      self.bindComponents.img_rewardIcon.color = C_Color(1, 1, 1, 0.4)
    elseif self.bind.finishState == 0 then
      self.bind.finishBg = false
      self.bind.show_receiveBtn = false
      self:checkSystemJump()
    elseif self.bind.finishState == 1 then
      self.bind.show_receiveBtn = true
      self.bind.finishBg = false
      self.bind.show_progressing = false
      self.bind.show_goto = false
    end
    local desc = self.bind.describe
    if self.bind.finishState == 1 then
      self.bind.count = self.bind.targetCount
    end
    local strProgress = string.format("%d/%d", self.bind.count, self.bind.targetCount)
    self.bind.taskDescribe = desc
    self.bindComponents.taskProgressNum.text = strProgress
    self.bind.currentPercent = self.bind.finishState == 2 and 0 or self.bind.count / self.bind.targetCount
  end
  self.bind.finishIcon = self.bind.finishBg
  if self.bindComponents.submit_icon_root ~= nil then
    self.bindComponents.submit_icon_root.gameObject:SetActive(self.bind.show_receiveBtn or self.bind.show_goto)
  end
end

function item:checkSystemJump()
  if math.isEmpty(self.bind.systemId) then
    self.bind.show_goto = false
    self.bind.txt_progress = L_WordsTpl:getValue("ui_cellNoviceTaskItem_03")
    self.bind.show_progressing = true
  elseif L_JumpMgr:checkJumpFuncOpen(self.bind.systemId) then
    self.bind.show_progressing = false
    self.bind.show_goto = true
  else
    self.bind.show_goto = false
    self.bind.txt_progress = L_WordsTpl:getValue("ui_cellNoviceTaskItem_02")
    self.bind.show_progressing = true
  end
end

function item:onClick()
  if not self.isBind then
    return
  end
  if self.bindComponents.cellAni then
    self.bindComponents.cellAni:Stop()
    self.bindComponents.cellAni:Play("anim_AT_cell2_finish")
    self.bind.show_receiveBtn = false
    self.bind.show_progressing = false
    self.bind.show_goto = false
  end
end

function item:PlayGainAni(targetPos, completeFunc)
  if not (self.isBind and self.bindComponents) or not self.bindComponents.curve_expFly then
    return
  end
  if self._dropTween then
    self._dropTween:Kill()
    self._dropTween = nil
  end
  C_AudioManager.Play("Play_SFX_System_UI_Event_Point_Appear")
  local fxTrans = self.bindComponents.Fx_expFly
  fxTrans.position = self.bindComponents.rect_aniStartPos.position
  fxTrans:ActiveTrans(true)
  local curveNode = self.bindComponents.curve_expFly
  local dropCurveX = curveNode.curves[0]
  local dropCurveY = curveNode.curves[1]
  local seq = DOTween.Sequence()
  seq:SetLink(fxTrans.gameObject)
  seq:Join(fxTrans:DOMoveX(targetPos.x, 0.7):SetEase(dropCurveX))
  seq:Join(fxTrans:DOMoveY(targetPos.y, 0.7):SetEase(dropCurveY))
  seq:AppendCallback(function()
    fxTrans:ActiveTrans(false)
    if completeFunc then
      completeFunc()
    end
  end)
  self._dropTween = seq
end

function item:GetId()
  return self.bind.curActivityId
end

function item:onControlSchemeChange()
  self.bindComponents.gamepad_button.gameObject:SetActive(C_InputManager.IsEnableGamePad)
end

function item:onGamepadButtonClick()
  if not self.isBind then
    return
  end
  if self.bind.show_receiveBtn then
    self:emit("onClick_receive", self.bind)
    self:onClick()
  elseif self.bind.show_goto then
    L_JumpMgr:jumpTo(self.bind.systemId)
  end
end

function item:onGamepadButtonSelect()
  self.bindComponents.UIInputActionBinding.enabled = true
end

function item:onGamepadButtonDeselect()
  self.bindComponents.UIInputActionBinding.enabled = false
end

return item
