local this = class("pageEditBirthday", G_UIPageBase)
local Month2DayMap = {
  [1] = 31,
  [2] = 29,
  [3] = 31,
  [4] = 30,
  [5] = 31,
  [6] = 30,
  [7] = 31,
  [8] = 31,
  [9] = 30,
  [10] = 31,
  [11] = 30,
  [12] = 31
}

function this.bind()
  return {
    scrollList_month = {
      moduleName = "pages/playerCard/cellBirthdayDate"
    },
    scrollList_day = {
      moduleName = "pages/playerCard/cellBirthdayDate"
    },
    snapToIndex_day = 1,
    moveToIndex_day = 0,
    snapToIndex_month = 1,
    moveToIndex_month = 0
  }
end

function this.methods()
  return {
    onClick_cancel = function(self)
      if self._startConfirm then
        return
      end
      L_UI:close(self.pageName)
    end,
    onClick_confirm = function(self)
      self.bindComponents.loopList_day.ScrollRect.enabled = false
      self.bindComponents.loopList_day.ScrollRect.enabled = true
      self.bindComponents.loopList_month.ScrollRect.enabled = false
      self.bindComponents.loopList_month.ScrollRect.enabled = true
      self._startConfirm = true
      self._waitFrameTaskId = FrameScheduler.add(function()
        local day = self.bindComponents.loopList_day.CurSnapNearestItemIndex
        self.bind.moveToIndex_day = day - 1
        self._selectDay = day
        local month = self.bindComponents.loopList_month.CurSnapNearestItemIndex
        self.bind.moveToIndex_month = month - 1
        self._selectMonth = month
        self:confirmSelect()
        self._startConfirm = false
      end, 5)
    end,
    onSnapFinished_scrollList_month = function(self, index)
      if self._selectMonth ~= index then
        self._selectMonth = index
        self._recordSelectDay = self._selectDay
        self.playDayAudio = false
        self:initDayList()
      end
    end,
    onSnapFinished_scrollList_day = function(self, index)
      self._selectDay = index
    end,
    onSnapPosition_scrollList_day = function(self, index)
      if self.playDayAudio then
        C_AudioManager.Play("Play_SFX_System_UI_NameCard_Birthday_Slider")
      end
    end,
    onSnapPosition_scrollList_month = function(self, index)
      if self.playDayAudio then
        C_AudioManager.Play("Play_SFX_System_UI_NameCard_Birthday_Slider")
      end
    end,
    onDay_Selected = function(self)
      self.isSelectDay = true
    end,
    onMonth_Selected = function(self)
      self.isSelectDay = false
    end
  }
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  self._selectMonth = 1
  self._selectDay = 1
  self._recordSelectDay = 1
  C_AudioManager.Play("Play_SFX_System_UI_NameCard_Birthday_Open")
  self:initMonthList()
  self:initDayList()
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Down, function()
    self:dateSelectAddLoop()
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Up, function()
    self:dateSelectLoopStop()
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Down, function()
    self:dateSelectDelLoop()
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Up, function()
    self:dateSelectLoopStop()
  end)
  if not self.onEvent_controlSchemeChangeHandle then
    self.onEvent_controlSchemeChangeHandle = handler(self, self.onEvent_controlSchemeChange)
    C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.onEvent_controlSchemeChangeHandle)
  end
end

function this:escHandle()
  if self._startConfirm then
    return
  end
  L_UI:close(self.pageName)
end

function this:close()
  if self._waitFrameTaskId then
    FrameScheduler.remove(self._waitFrameTaskId)
  end
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Down)
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Down)
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Up)
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Up)
  if self.onEvent_controlSchemeChangeHandle then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.onEvent_controlSchemeChangeHandle)
    self.onEvent_controlSchemeChangeHandle = nil
  end
end

function this:initMonthList()
  local tmp = {}
  table.insert(tmp, {})
  for i = 1, 12 do
    table.insert(tmp, {date = i})
  end
  table.insert(tmp, {})
  self.bind.scrollList_month:clear()
  self.bind.scrollList_month:insert_array(tmp)
end

function this:initDayList()
  local tmp = {}
  self.dayCount = Month2DayMap[self._selectMonth]
  local newDay = math.min(self._recordSelectDay, self.dayCount)
  self._selectDay = newDay
  table.insert(tmp, {})
  for i = 1, self.dayCount do
    table.insert(tmp, {date = i})
  end
  table.insert(tmp, {})
  self.bind.scrollList_day:clear()
  self.bind.scrollList_day:insert_array(tmp)
  self.bind.snapToIndex_day = newDay
  self.bind.moveToIndex_day = newDay - 1
  self.playDayAudio = true
end

function this:confirmSelect()
  local curDay = self._selectDay
  local curMonth = self._selectMonth
  local data_tip = {
    txtContent = L_WordsTpl:getValue("ui_playercard_determine_changebirthday", {month = curMonth, day = curDay}),
    txtSubContent = L_WordsTpl:getValue("notice_playercard_changebirthday_cannotalter"),
    confirmCallback = function()
      L_PlayerStore:req_CSProtoChangeBirthday(curMonth, curDay, function()
        L_UI:close(self.pageName)
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_playercard_changebirthday_success"))
      end)
    end
  }
  L_GameUtil.showCommonTip(data_tip)
end

function this:dateSelectDelLoop()
  self:dateSelectDel()
  self._dateSelectDelTimer = Timer.repeated(0.3, function()
    self:dateSelectDel()
  end, self)
end

function this:dateSelectAddLoop()
  self:dateSelectAdd()
  self._dateSelectAddTimer = Timer.repeated(0.3, function()
    self:dateSelectAdd()
  end, self)
end

function this:dateSelectLoopStop()
  if self._dateSelectAddTimer then
    self._dateSelectAddTimer:destroy()
    self._dateSelectAddTimer = nil
  end
  if self._dateSelectDelTimer then
    self._dateSelectDelTimer:destroy()
    self._dateSelectDelTimer = nil
  end
end

function this:dateSelectDel()
  if self.isSelectDay then
    if self.bind.snapToIndex_day < self.dayCount then
      self.bind.snapToIndex_day = self.bind.snapToIndex_day + 1
    end
  elseif self.bind.snapToIndex_month < 12 then
    self.bind.snapToIndex_month = self.bind.snapToIndex_month + 1
  end
end

function this:dateSelectAdd()
  if self.isSelectDay then
    if self.bind.snapToIndex_day > 1 then
      self.bind.snapToIndex_day = self.bind.snapToIndex_day - 1
    end
  elseif 1 < self.bind.snapToIndex_month then
    self.bind.snapToIndex_month = self.bind.snapToIndex_month - 1
  end
end

function this:onEvent_controlSchemeChange()
  if C_InputManager.IsEnableGamePad then
    self.bind.snapToIndex_day = self._selectDay
    self.bind.moveToIndex_day = self._selectDay - 1
    self.bind.snapToIndex_month = self._selectMonth
    self.bind.moveToIndex_month = self._selectMonth - 1
  end
end

return this
