local this = class("pagePlayerTitle", G_UIPageBase)
local playerTitleTpl = L_GameTpl:getPlayerTitleTpl()

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {
    selectType = 1,
    selectId = 0,
    preTitle = {},
    sufTitle = {},
    preTitleId = 0,
    sufTitleId = 0
  }
  self.titleIdList = {}
end

function this.bind()
  return {
    pre_snapToItemIndex = 0,
    pre_moveToItemIndex = 0,
    loopListPreTitle = {
      moduleName = "pages/PlayerCard/cellPlayerTitle"
    },
    suf_snapToItemIndex = 0,
    suf_moveToItemIndex = 0,
    loopListSufTitle = {
      moduleName = "pages/PlayerCard/cellPlayerTitle"
    },
    allCount = "",
    nowTitle = ""
  }
end

function this.methods()
  return {
    loopListPreTitle = {
      onLoopListClickSelect = function(self, realId)
        self.realPreIndex = realId - 1
        self.bind.pre_snapToItemIndex = self.realPreIndex
      end,
      onClickSelect = function(self, titleId)
        self.data.preTitleId = titleId
      end
    },
    onPreSnapItemFinish = function(self, index)
      if self.isTitleListInit and not self._isRebuildingTitleList then
        self.realPreIndex = index + 1
        self:refreshPreListInfo(self.realPreIndex)
        self.preTitleAudioIndex = index
      end
    end,
    loopListSufTitle = {
      onLoopListClickSelect = function(self, realId)
        self.realSufIndex = realId - 1
        self.bind.suf_snapToItemIndex = self.realSufIndex
      end,
      onClickSelect = function(self, titleId)
        self.data.sufTitleId = titleId
      end
    },
    onSufSnapItemFinish = function(self, index)
      if self.isTitleListInit and not self._isRebuildingTitleList then
        self.realSufIndex = index + 1
        self:refreshSufListInfo(self.realSufIndex)
        self.sufTitleAudioIndex = index
      end
    end,
    onPreSnapNearestChanged = function(self, index)
      if self.isTitleListInit and not self._isRebuildingTitleList and self.preTitleAudioIndex ~= nil and self.preTitleAudioIndex ~= index then
        self.preTitleAudioIndex = index
        L_AudioUtil.playSound("Play_SFX_System_UI_NameCard_Birthday_Slider")
      end
    end,
    onSufSnapNearestChanged = function(self, index)
      if self.isTitleListInit and not self._isRebuildingTitleList and self.sufTitleAudioIndex ~= nil and self.sufTitleAudioIndex ~= index then
        self.sufTitleAudioIndex = index
        L_AudioUtil.playSound("Play_SFX_System_UI_NameCard_Birthday_Slider")
      end
    end,
    onClick_changeBtn = function(self)
      local isHasPreTitle = false
      local isHasSufTitle = false
      isHasPreTitle = self.data.preTitle[self.data.preTitleId] ~= nil
      isHasSufTitle = self.data.sufTitle[self.data.sufTitleId] ~= nil
      if not isHasPreTitle or not isHasSufTitle then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("msg_palyertitle_nothastitle"))
        return
      end
      L_PlayerStore:req_changePlayerTitle({
        type = 1,
        id = self.data.preTitleId
      }, function()
        self:setNowTitle()
        self:refreshCurChoice(1, self.data.preTitleId)
      end)
      L_PlayerStore:req_changePlayerTitle({
        type = 2,
        id = self.data.sufTitleId
      }, function()
        self:setNowTitle()
        self:refreshCurChoice(2, self.data.sufTitleId)
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("msg_palyertitle_changesuccess"))
      end)
    end,
    onClick_closeBtn = function(self)
      L_UI:close(self.pageName)
    end,
    onLeft_Selected = function(self)
      self.isSelectLeft = true
    end,
    onRight_Selected = function(self)
      self.isSelectLeft = false
    end
  }
end

function this:preOpen(options)
  self.isTitleListInit = false
  self.data.preTitleId = L_PlayerStore:getPreTitle()
  self.data.sufTitleId = L_PlayerStore:getLaterTitle()
  self._readList = {}
  self.realPreIndex = 0
  self.realSufIndex = 0
  L_PlayerStore:req_getPlayerTitle(function(rspData)
    self.rspData = rspData
    self:setNowTitle()
    self:setPlayerTitle()
    self:setTitleList()
  end)
  L_ReddotManager:registerReddot(self.bindComponents.reddotPre, L_ReddotManager.DotDef.TitlePre)
  L_ReddotManager:registerReddot(self.bindComponents.reddotSuf, L_ReddotManager.DotDef.TitleSuf)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Down, function()
    self:titleSelectUpLoop()
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Up, function()
    self:titleSelectLoopStop()
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Down, function()
    self:titleSelectDownLoop()
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Up, function()
    self:titleSelectLoopStop()
  end)
  if not self.onEvent_controlSchemeChangeHandle then
    self.onEvent_controlSchemeChangeHandle = handler(self, self.onEvent_controlSchemeChange)
    C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.onEvent_controlSchemeChangeHandle)
  end
end

function this:setNowTitle()
  local preTitle = L_PlayerStore:getPreTitle()
  local sufTitle = L_PlayerStore:getLaterTitle()
  local titleA, titleB = self:getAllTitle(preTitle, sufTitle)
  self.bind.nowTitle = table.concat({titleA, titleB})
end

function this:setPlayerTitle()
  L_TimerManager:clearTimer(self)
  if self.rspData == nil then
    return
  end
  local timeInterval = 0
  if self.rspData.infos then
    local serverTime = L_TimeUtil.getServerTime()
    for _, v in ipairs(self.rspData.infos) do
      local titleId = v.id
      local tpl = playerTitleTpl:getTplById(titleId)
      local titleType = playerTitleTpl:getType(tpl)
      local deadTime = v.deadtime and v.deadtime + 1 or 0
      if titleType == 1 then
        self.data.preTitle[titleId] = deadTime
      elseif titleType == 2 then
        self.data.sufTitle[titleId] = deadTime
      end
      if serverTime < deadTime then
        if timeInterval == 0 then
          timeInterval = deadTime - serverTime
        else
          timeInterval = math.min(timeInterval, deadTime - serverTime)
        end
      end
    end
  end
  self:setTimer(timeInterval)
end

function this:setTitleList()
  self.preTitleAudioIndex = nil
  self.sufTitleAudioIndex = nil
  local playerTitleTpl = L_GameTpl:getPlayerTitleTpl()
  self.preTitleIdList = {}
  self.preTitleIdList = playerTitleTpl:getAllId(self.preTitleIdList, 1)
  self.sufTitleIdList = {}
  self.sufTitleIdList = playerTitleTpl:getAllId(self.sufTitleIdList, 2)
  table.sort(self.preTitleIdList, function(a, b)
    local unLockA = 0
    local unLockB = 0
    if self.data.preTitle[a] ~= nil then
      unLockA = 1
    end
    if self.data.preTitle[b] ~= nil then
      unLockB = 1
    end
    if unLockA ~= unLockB then
      return unLockA > unLockB
    end
    return a < b
  end)
  table.sort(self.sufTitleIdList, function(a, b)
    local unLockA = 0
    local unLockB = 0
    if self.data.sufTitle[a] ~= nil then
      unLockA = 1
    end
    if self.data.sufTitle[b] ~= nil then
      unLockB = 1
    end
    if unLockA ~= unLockB then
      return unLockA > unLockB
    end
    return a < b
  end)
  local preTitleData = {}
  local sufTitleData = {}
  self._isRebuildingTitleList = true
  local realId = 1
  local serverTime = L_TimeUtil:getServerTime()
  local timeLimitItemTpl = L_GameTpl:getCommonTimeLimitItemTpl()
  
  local function canShowByTime(titleId, deadTime)
    if deadTime == nil then
      return not timeLimitItemTpl:isUnownedTimeLimitPassed(titleId, L_Const.resType.playerTitle)
    end
    return deadTime == 0 or deadTime > serverTime
  end
  
  for i, v in pairs(self.preTitleIdList) do
    local data = L_ItemManager:parsePlayerTitleData(v)
    local dataCell = {}
    dataCell.titleId = v
    dataCell.id = v
    dataCell.realId = realId
    local tpl = playerTitleTpl:getTplById(v)
    dataCell.txt_title = playerTitleTpl:getName(tpl)
    dataCell.txt_desc = data.desc
    dataCell.choice = self.data.preTitleId == v
    dataCell.isLock = self.data.preTitle[v] == nil
    dataCell.deadTime = self.data.preTitle[v]
    if canShowByTime(v, dataCell.deadTime) and not self:isExclusiveItem(dataCell.id, self.data.preTitle) then
      realId = realId + 1
      table.insert(preTitleData, dataCell)
    end
  end
  self.bind.loopListPreTitle:clear()
  self.bind.loopListPreTitle:insert_array(preTitleData)
  for _, v in pairs(self.modules.loopListPreTitle) do
    if self.data.preTitleId == v.bind.id then
      self.realPreIndex = v.bind.realId
      self.bind.pre_moveToItemIndex = v.bind.realId - 1
      self.bind.pre_snapToItemIndex = self.bind.pre_moveToItemIndex
    end
  end
  self:refreshPreListInfo(self.realPreIndex)
  realId = 1
  for i, v in pairs(self.sufTitleIdList) do
    local data = L_ItemManager:parsePlayerTitleData(v)
    local dataCell = {}
    dataCell.titleId = v
    dataCell.id = v
    dataCell.realId = realId
    local tpl = playerTitleTpl:getTplById(v)
    dataCell.txt_title = playerTitleTpl:getName(tpl)
    dataCell.txt_desc = data.desc
    dataCell.choice = self.data.sufTitleId == v
    dataCell.isLock = self.data.sufTitle[v] == nil
    dataCell.deadTime = self.data.sufTitle[v]
    if canShowByTime(v, dataCell.deadTime) and not self:isExclusiveItem(dataCell.id, self.data.sufTitle) then
      realId = realId + 1
      table.insert(sufTitleData, dataCell)
    end
  end
  self.bind.loopListSufTitle:clear()
  self.bind.loopListSufTitle:insert_array(sufTitleData)
  for _, v in pairs(self.modules.loopListSufTitle) do
    if self.data.sufTitleId == v.bind.id then
      self.realSufIndex = v.bind.realId
      self.bind.suf_moveToItemIndex = v.bind.realId - 1
      self.bind.suf_snapToItemIndex = self.bind.suf_moveToItemIndex
    end
  end
  self:refreshSufListInfo(self.realSufIndex)
  self.preTitleAudioIndex = self.bind.pre_snapToItemIndex
  self.sufTitleAudioIndex = self.bind.suf_snapToItemIndex
  self._isRebuildingTitleList = nil
  self.isTitleListInit = true
end

function this:refreshPreListInfo(realIndex)
  for _, v in ipairs(self.modules.loopListPreTitle) do
    v:refreshInfo(realIndex)
    if v.bind.realId == realIndex then
      self.data.preTitleId = v.bind.titleId
      v:clearReddot()
    end
  end
end

function this:refreshSufListInfo(realIndex)
  for _, v in ipairs(self.modules.loopListSufTitle) do
    v:refreshInfo(realIndex)
    if v.bind.realId == realIndex then
      self.data.sufTitleId = v.bind.titleId
      v:clearReddot()
    end
  end
end

function this:refreshCurChoice(selectType, id)
  if selectType == 1 then
    for i, v in pairs(self.modules.loopListPreTitle) do
      v:refreshCurChoice(id)
    end
  else
    for i, v in pairs(self.modules.loopListSufTitle) do
      v:refreshCurChoice(id)
    end
  end
end

function this:rightInfoData()
  local titleA, titleB = self:getAllTitle(self.data.preTitleId, self.data.sufTitleId)
  local preText = self.data.preTitle[self.data.preTitleId] ~= nil and titleA or L_GameUtil.fillColor(titleA, "#8B8C8F")
  local suText = self.data.sufTitle[self.data.sufTitleId] ~= nil and titleB or L_GameUtil.fillColor(titleB, "#8B8C8F")
  self.bind.preSelect = self.data.selectType == 1
  self.bind.sufSelect = self.data.selectType == 2
  self.bind.selText = table.concat({
    preText,
    "   ",
    suText
  })
  local preTitle = L_PlayerStore:getPreTitle()
  local sufTitle = L_PlayerStore:getLaterTitle()
  if self.data.selectType == 1 then
    if self.data.preTitleId == preTitle then
      self:showUnlockButton(false, L_WordsTpl:getValue("ui_palyertitle_nowselecttitle"))
      return
    end
    if self.data.preTitle[self.data.preTitleId] == nil then
      self:showUnlockButton(false, L_WordsTpl:getValue("ui_palyertitle_notunlocktitle"))
      return
    end
    self:showUnlockButton(true, L_WordsTpl:getValue("ui_palyertitle_changpretitle"))
  elseif self.data.selectType == 2 then
    if self.data.sufTitleId == sufTitle then
      self:showUnlockButton(false, L_WordsTpl:getValue("ui_palyertitle_nowselecttitle"))
      return
    end
    if self.data.sufTitle[self.data.sufTitleId] == nil then
      self:showUnlockButton(false, L_WordsTpl:getValue("ui_palyertitle_notunlocktitle"))
      return
    end
    self:showUnlockButton(true, L_WordsTpl:getValue("ui_palyertitle_changsuftitle"))
  end
end

function this:getAllTitle(preId, sufId)
  local aTitle, bTitle
  local playerTitleTpl = L_GameTpl:getPlayerTitleTpl()
  local tplA = playerTitleTpl:getTplById(preId)
  local tplB = playerTitleTpl:getTplById(sufId)
  local specialA = playerTitleTpl:getSpecial(tplA)
  local specialB = playerTitleTpl:getSpecial(tplB)
  if specialA == 1 and specialB == 1 then
    aTitle = ""
    bTitle = L_WordsTpl:getValue("ui_palyertitle_titlenotselect")
  elseif specialA == 1 and specialB ~= 1 then
    aTitle = ""
    bTitle = playerTitleTpl:getName(tplB)
  elseif specialA ~= 1 and specialB == 1 then
    aTitle = playerTitleTpl:getName(tplA)
    bTitle = ""
  else
    aTitle = playerTitleTpl:getName(tplA)
    bTitle = playerTitleTpl:getName(tplB)
  end
  return aTitle, bTitle
end

function this:setRead(id)
  self._readList = self._readList or {}
  self._readList[id] = true
end

function this:setTimer(timeInterval)
  if not timeInterval or timeInterval <= 0 then
    return
  end
  self._expireTime = L_TimeUtil.getServerTime() + timeInterval
  L_TimerManager:newOrResetTimer(self, "refreshTitle", function()
    self:refreshTime()
    if L_TimeUtil.getServerTime() >= self._expireTime then
      L_TimerManager:clearTimer(self)
      self.data.preTitleId = L_PlayerStore:getPreTitle()
      self.data.sufTitleId = L_PlayerStore:getLaterTitle()
      self:setNowTitle()
      self:setPlayerTitle()
      self:setTitleList()
    end
  end, 1, -1)
end

function this:refreshTime()
  for _, cell in pairs(self.modules.loopListPreTitle) do
    cell:RefreshOwnedLimitTime()
  end
  for _, cell in pairs(self.modules.loopListSufTitle) do
    cell:RefreshOwnedLimitTime()
  end
end

function this:isExclusiveItem(itemId, possessList)
  local exclusiveTpl = L_GameTpl:getCommonExclusiveItemTpl()
  local serverTime = L_TimeUtil.getServerTime()
  if possessList[itemId] ~= nil then
    local itemList = exclusiveTpl:getGroupHighPriorityItem(itemId)
    for _, higherItemId in ipairs(itemList) do
      local deadTime = possessList[higherItemId]
      if deadTime ~= nil and (deadTime == 0 or serverTime < deadTime) then
        return true
      end
    end
    return false
  end
  local groupItems = exclusiveTpl:getGroupItemsById(itemId)
  if groupItems then
    for otherItemId, _ in pairs(groupItems) do
      if otherItemId ~= itemId then
        local deadTime = possessList[otherItemId]
        if deadTime ~= nil and (deadTime == 0 or serverTime < deadTime) then
          return true
        end
      end
    end
  end
  return exclusiveTpl:hasLowerPriorityItem(itemId)
end

function this:close(options)
  for id, _ in pairs(self._readList) do
    L_ReddotManager:clearNew(L_ReddotManager.DotDef.Title, id)
  end
  table.clear(self._readList)
  L_TimerManager:clearTimer(self)
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Down)
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Down)
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateUp_Up)
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_NavigateDown_Up)
  if self.onEvent_controlSchemeChangeHandle then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.onEvent_controlSchemeChangeHandle)
    self.onEvent_controlSchemeChangeHandle = nil
  end
end

function this:titleSelectDownLoop()
  self:titleSelectDown()
  self._titleSelectDownTimer = Timer.repeated(0.3, function()
    self:titleSelectDown()
  end, self)
end

function this:titleSelectUpLoop()
  self:titleSelectUp()
  self._titleSelectUpTimer = Timer.repeated(0.3, function()
    self:titleSelectUp()
  end, self)
end

function this:titleSelectLoopStop()
  if self._titleSelectDownTimer then
    self._titleSelectDownTimer:destroy()
    self._titleSelectDownTimer = nil
  end
  if self._titleSelectUpTimer then
    self._titleSelectUpTimer:destroy()
    self._titleSelectUpTimer = nil
  end
end

function this:titleSelectDown()
  if self.isSelectLeft then
    if self.bind.pre_snapToItemIndex < #self.modules.loopListPreTitle - 1 then
      self.bind.pre_snapToItemIndex = self.bind.pre_snapToItemIndex + 1
    end
  elseif self.bind.suf_snapToItemIndex < #self.modules.loopListSufTitle - 1 then
    self.bind.suf_snapToItemIndex = self.bind.suf_snapToItemIndex + 1
  end
end

function this:titleSelectUp()
  if self.isSelectLeft then
    if self.bind.pre_snapToItemIndex > 0 then
      self.bind.pre_snapToItemIndex = self.bind.pre_snapToItemIndex - 1
    end
  elseif 0 < self.bind.suf_snapToItemIndex then
    self.bind.suf_snapToItemIndex = self.bind.suf_snapToItemIndex - 1
  end
end

function this:onEvent_controlSchemeChange()
  if C_InputManager.IsEnableGamePad then
    self.bind.pre_snapToItemIndex = self.realPreIndex - 1
    self.bind.pre_moveToItemIndex = self.bind.pre_snapToItemIndex
    self.bind.suf_snapToItemIndex = self.realSufIndex - 1
    self.bind.suf_moveToItemIndex = self.bind.suf_snapToItemIndex
  end
end

return this
