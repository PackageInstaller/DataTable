local this = class("pageTutorial", G_UIPageBase)
local CriWareStatus = CS.CriWare.CriMana.Player.Status
local _GameEventTpl = L_GameTpl:getGameEventsTpl()
local _tutorialTypeTpl = L_GameTpl:getTutorialTypeTpl()
local _tutorialTpl = L_GameTpl:getTutorialTpl()
local _guideGroupTpl = L_GameTpl:getGuideGroupTpl()
local _guidePicTpl = L_GameTpl:getGuidePicTpl()
local NAV_AREA_TUTORIAL_LIST = "Default"
local GamepadGroupName = {
  DefaultGroup = "DefaultGroup",
  VideoPlayGroup = "VideoPlayGroup",
  VideoPlayingGroup = "VideoPlayingGroup"
}

local function applyHighlight(text)
  if string.isEmpty(text) then
    return text
  end
  return (string.gsub(text, "{highlight}", "#3266b4"))
end

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {}
end

function this.bind()
  return {
    tutorial_list = {
      moduleName = "pages/tutorial/cellTutorialItem"
    },
    tabList = {
      moduleName = "modulePages/moduleCommonBottomTab"
    },
    tutorialIcon = "",
    tutorialType = "",
    tutorialName = "",
    tutorialDesc = {
      moduleName = "pages/tutorial/moduleTutorialDesc"
    },
    currentTabId = 0,
    info = false,
    empty = false,
    allPage = false,
    last = true,
    lastDisable = false,
    next = true,
    nextDisable = false,
    curIndex = 0,
    maxIndex = 0,
    show_searchMenu = false,
    show_commonMenu = true,
    show_searchButton = true,
    show_cancelButton = false,
    txt_search = "",
    go_newUp = false,
    go_newDown = false,
    go_videoBlackMask = false,
    go_replayVideo = false,
    go_tutorialImage = false,
    go_tutorialVideo = false,
    color_video1 = C_Color(1, 1, 1, 0),
    color_video2 = C_Color(1, 1, 1, 0),
    txt_searchCount = nil
  }
end

function this.methods()
  return {
    tutorial_list = {
      onClick = function(self, bind)
        if self._inPreheatVideo then
          return
        end
        self:clearTutorialJumpNavigation()
        self:refreshTutorialInfo(bind.id, bind.data)
      end
    },
    onClick_next = function(self)
      if self._inPreheatVideo then
        return
      end
      local nextIndex = self.iconIndex + 1
      self:tryRefreshInfoPanel(nextIndex, function()
        self.iconIndex = nextIndex
        self:refreshIndexStatus(1)
        self:realRefreshInfoPanel(self.iconIndex)
      end)
    end,
    onClick_last = function(self)
      if self._inPreheatVideo then
        return
      end
      local lastIndex = self.iconIndex - 1
      self:tryRefreshInfoPanel(lastIndex, function()
        self.iconIndex = lastIndex
        self:refreshIndexStatus(-1)
        self:realRefreshInfoPanel(self.iconIndex)
      end)
    end,
    onClick_input = function(self, value)
      self.searchValue = value
      if string.isEmpty(self.searchValue) then
        self:dealWithButtonActive(true)
        self:initTutorialList(self.bind.currentTabId)
        return
      end
      self:dealWithButtonActive(false)
      self:searchTutorial(self.searchValue)
    end,
    onClick_search = function(self)
      if string.isEmpty(self.searchValue) then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_pageTutorial_02"))
        return
      end
      self:dealWithButtonActive(false)
      self:searchTutorial(self.searchValue)
    end,
    onClick_cancel = function(self)
      self.searchValue = ""
      self.bind.txt_search = ""
      self:dealWithButtonActive(true)
      self:initTutorialList(self.bind.currentTabId)
    end,
    onCellValueChange_tableView = function(self)
      self:updateNotReadNew()
    end,
    onClick_replayVideo = function(self)
      self:tryRefreshInfoPanel(self.iconIndex, function()
        self:realRefreshInfoPanel(self.iconIndex)
      end)
    end
  }
end

function this:check(options, callback)
  if AzurWorld.DungeonMgr:CheckIsDungeonScene() then
    callback(false)
    return
  end
  local result = C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.tutorial)
  callback(result)
end

function this:preOpen(options)
  self:clearTutorialJumpNavigation()
  self.moduleCommonBottomTab = self.modules.tabList
  self:initData()
  L_ReddotManager:setDirty(L_ReddotManager.DotDef.NewTutorialGuide, true)
  self:initVideo()
  self.searchValue = ""
  local targetPicId = options and options.guide_picId
  self._pendingJumpPicId = targetPicId
  self:initMenu()
  if targetPicId then
    self:navigateToGuidePic(targetPicId)
  end
  self._onGamepadL1Handle = self._onGamepadL1Handle or L_CommonUtil.handle(self.onGamepadL1Handle, self)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.EGamepadUI_L1, self._onGamepadL1Handle)
  self._onGamepadR1Handle = self._onGamepadR1Handle or L_CommonUtil.handle(self.onGamepadR1Handle, self)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.EGamepadUI_R1, self._onGamepadR1Handle)
end

function this:refreshPageView(options)
  local targetPicId = options and options.guide_picId
  if targetPicId then
    self:navigateToGuidePic(targetPicId)
  end
end

function this:close(options)
  self:clearTutorialJumpNavigation()
  C_InputManager.RemoveKeyListener(C_InputManager_KeyType.EGamepadUI_L1, self._onGamepadL1Handle)
  C_InputManager.RemoveKeyListener(C_InputManager_KeyType.EGamepadUI_R1, self._onGamepadR1Handle)
  L_TimerManager:clearTimer(self)
  self.searchValue = nil
  self._inPreheatVideo = false
  self._nextShowIndex = nil
  self._preheatVideoCallback = nil
  self._pendingJumpPicId = nil
  self.waitPlayVideoPath = ""
  self.videoComponent.player.statusChangeCallback = nil
  self.videoComponent:Stop()
  self.videoComponent = nil
  self.videoComponentArray[1].player.statusChangeCallback = nil
  self.videoComponentArray[1]:Stop()
  self.videoComponentArray[2].player.statusChangeCallback = nil
  self.videoComponentArray[2]:Stop()
  self.videoComponentArray = nil
  self.waitPlayVideoPathArray = nil
  self._videoFailedArray = nil
end

function this:hide()
  self:clearTutorialJumpNavigation()
end

function this:initData()
  self.tutorialData = {}
  self.initData = {}
  self.unlockData = {}
  self.redDotData = {}
  local guideGroupIds = L_GuideStore:getUnlockGuideDataMapIds()
  for i, id in ipairs(guideGroupIds) do
    local tpl = _guideGroupTpl:getTplById(id)
    if tpl then
      local tutorialIds = _guideGroupTpl:getTutorialId(tpl)
      if not table.isEmpty(tutorialIds) then
        for i, v in pairs(tutorialIds) do
          local tutorialTpl = _tutorialTpl:getTplById(v)
          if L_ReddotManager:haveNew(L_ReddotManager.DotDef.NewTutorialGuide, v) then
            table.insert(self.redDotData, tutorialTpl)
          else
            table.insert(self.unlockData, tutorialTpl)
          end
        end
      end
    end
  end
  for i, v in ipairs(_tutorialTpl:getInitTutorialData()) do
    table.insert(self.initData, v)
  end
  self:_sortTable(self.redDotData)
  self:_sortTable(self.unlockData)
  self:_sortTable(self.initData)
end

function this:initMenu()
  local allTpl = _tutorialTypeTpl:getAllType()
  local tabs = {}
  table.insert(tabs, {
    tabId = 0,
    title = L_WordsTpl:getValue("ui_pageTutorial_01"),
    icon = "UI/Atlas/Tutorial/tex_tutorial_icon_quanbu.png"
  })
  for i, tpl in pairs(allTpl) do
    table.insert(tabs, {
      tabId = _tutorialTypeTpl:getId(tpl),
      title = _tutorialTypeTpl:getName(tpl),
      icon = _tutorialTypeTpl:getIcon(tpl)
    })
  end
  table.sort(tabs, function(a, b)
    return a.tabId < b.tabId
  end)
  self.moduleCommonBottomTab:setData({
    tabs = tabs,
    defaultSelectIndex = 1,
    style = "dark",
    onTabSelected = function(luaIndex, tabId)
      self.currentTabIndex = luaIndex
      self:onTabSelected(tabId)
    end
  })
  self.tabDataList = tabs
  self.tabCount = #tabs
end

function this:onTabSelected(tabId)
  self:clearTutorialJumpNavigation()
  local resetNavigation = self.bind.currentTabId ~= tabId and self._pendingJumpPicId == nil
  local navigationBinding = self.bindComponents.UINavigationBinding
  if resetNavigation and navigationBinding then
    navigationBinding:ClearSelectableObj(NAV_AREA_TUTORIAL_LIST)
    C_UIPageAreaStateMachine.instance:ClearPrevSelectable(self.pageName, NAV_AREA_TUTORIAL_LIST)
  end
  self.bind.currentTabId = tabId
  self:initTutorialList(tabId, self._pendingJumpPicId ~= nil)
  if resetNavigation and navigationBinding and #self.bind.tutorial_list > 0 and C_InputManager.IsEnableGamePad and C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, NAV_AREA_TUTORIAL_LIST) then
    self.bindComponents.tutorial_list:FocusItemIndex(0, true, true)
    navigationBinding:ResetCurrentArea(0, 0)
  end
end

function this:initVideo()
  self.curVideoState = CriWareStatus.Stop
  self.waitPlayVideoPath = ""
  self._inPreheatVideo = false
  self._nextShowIndex = nil
  self._preheatVideoCallback = nil
  self._videoFailedArray = {false, false}
  self.videoComponent = self.bindComponents.movieController
  self.videoComponent.player.statusChangeCallback = handler(self, self.statusChangeCallback)
  self.curShowVideoIndex = 1
  self.curVideoStateArray = {}
  table.insert(self.curVideoStateArray, CriWareStatus.Stop)
  table.insert(self.curVideoStateArray, CriWareStatus.Stop)
  self.videoComponentArray = {}
  table.insert(self.videoComponentArray, self.bindComponents.movieController1)
  table.insert(self.videoComponentArray, self.bindComponents.movieController2)
  self.videoComponentArray[1].player.statusChangeCallback = handler(self, self.statusChangeCallback1)
  self.videoComponentArray[2].player.statusChangeCallback = handler(self, self.statusChangeCallback2)
  self.waitPlayVideoPathArray = {"", ""}
end

function this:setTutorialDesc(text)
  local moduleDesc = self.modules.tutorialDesc
  if moduleDesc then
    moduleDesc:setText(text)
  end
end

function this:getNextShowVideoIndex()
  local index = self.curShowVideoIndex + 1
  if 2 < index then
    index = index - 2
  end
  return index
end

function this:initTutorialList(tabId, deferSelect)
  if not deferSelect then
    self:clearTutorialJumpNavigation()
  end
  local cellList = {}
  for i, tpl in ipairs(self.tutorialData) do
    local reddot = L_ReddotManager:haveNew(L_ReddotManager.DotDef.NewTutorialGuide, _tutorialTpl:getId(tpl)) and true or false
    if not math.isEmpty(tabId) then
      if _tutorialTpl:getTutorialTypeId(tpl) == tabId then
        table.insert(cellList, {
          tutorial_name = _tutorialTpl:getTutorialName(tpl),
          tutorialName_selected = _tutorialTpl:getTutorialName(tpl),
          data = tpl,
          reddotName = reddot and string.format(L_ReddotManager.DotDef.NewTutorialGuide, _tutorialTpl:getId(tpl)) or "",
          id = _tutorialTpl:getId(tpl),
          index = i
        })
      end
    else
      table.insert(cellList, {
        tutorial_name = _tutorialTpl:getTutorialName(tpl),
        tutorialName_selected = _tutorialTpl:getTutorialName(tpl),
        data = tpl,
        reddotName = reddot and string.format(L_ReddotManager.DotDef.NewTutorialGuide, _tutorialTpl:getId(tpl)) or "",
        id = _tutorialTpl:getId(tpl),
        index = i
      })
    end
  end
  self.bind.tutorial_list:clear()
  self.bind.tutorial_list:insert_array(cellList)
  if 0 < #cellList then
    if not deferSelect then
      self:refreshTutorialInfo(cellList[1].id, cellList[1].data, true)
    end
    self.bind.info = true
    if self.bind.empty == true then
      self.bindComponents.listAnim:Stop()
      self.bindComponents.listAnim:Play("anim_tutorial_cell_show")
    end
    self.bind.empty = false
  else
    self.bind.info = false
    self.bind.empty = true
  end
end

function this:refreshTutorialInfo(id, data, isInit, startIndex)
  self:initInfoPanel(data, startIndex)
  for i = 1, #self.bind.tutorial_list do
    if self.bind.tutorial_list:getValue(i, "id") == id then
      local isSelect = self.bind.tutorial_list:getValue(i, "select_icon")
      self.bind.tutorial_list:change(i, {select_icon = true})
      if not isSelect and not isInit then
        self.bind.tutorial_list:getItemCls(i):playSelectAnim()
      end
    else
      self.bind.tutorial_list:change(i, {select_icon = false})
    end
  end
end

function this:initInfoPanel(data, startIndex)
  self.iconList = {}
  self.iconIndex = 1
  local picIds = _tutorialTpl:getGuidePicId(data)
  for i, v in ipairs(picIds) do
    local tpl = _guidePicTpl:getTplById(v)
    if tpl then
      local itemInfo = {
        title = _guidePicTpl:getTitle(tpl),
        desc = _guidePicTpl:getDesc(tpl)
      }
      itemInfo.displayType = _guidePicTpl:GetDisplayType(tpl)
      if itemInfo.displayType == 1 then
        itemInfo.icon = _guidePicTpl:getIcon(tpl)
      elseif itemInfo.displayType == 2 then
        itemInfo.video = _guidePicTpl:GetVideoPath(tpl)
      end
      table.insert(self.iconList, itemInfo)
    end
  end
  if not startIndex or startIndex < 1 or startIndex > #self.iconList then
    startIndex = 1
  end
  self.iconIndex = startIndex
  self:tryRefreshInfoPanel(self.iconIndex, function()
    self:realRefreshInfoPanel(self.iconIndex)
  end)
  self.bind.allPage = #self.iconList > 1 and true or false
  if self.bind.allPage then
    self:refreshIndexStatus()
    self.bind.maxIndex = #self.iconList
  end
end

function this:tryRefreshInfoPanel(index, callback)
  if table.isEmpty(self.iconList) or math.isEmpty(self.iconIndex) or self.iconList[index] == nil then
    return
  end
  if self.curVideoState == nil then
    return
  end
  if self.iconList[index].displayType == 2 then
    local nextShowVideIndex = self:getNextShowVideoIndex()
    self:preheatVideo(nextShowVideIndex, self.iconList[index].video, callback)
  else
    callback()
  end
end

function this:realRefreshInfoPanel(index)
  self._inPreheatVideo = false
  if table.isEmpty(self.iconList) or math.isEmpty(self.iconIndex) or self.iconList[index] == nil then
    return
  end
  if self.iconList[index].displayType == 1 then
    self.bind.tutorialIcon = self.iconList[index].icon
    self.bind.go_videoBlackMask = false
    self.bind.go_replayVideo = false
    self.bind.go_tutorialImage = true
    self.bind.go_tutorialVideo = false
    self.bind.color_video1 = C_Color(1, 1, 1, 0)
    self.bind.color_video2 = C_Color(1, 1, 1, 0)
    if self.curVideoState ~= nil then
      self.videoComponentArray[1]:Stop()
      self.videoComponentArray[2]:Stop()
    end
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadGroupName.DefaultGroup, C_UIInputActionBinding.DEFAULT_AREA_NAME, true)
  elseif self.iconList[index].displayType == 2 then
    if self.curVideoState ~= nil then
      self.videoComponentArray[self.curShowVideoIndex]:Stop()
      local nextShowVideoIndex = self:getNextShowVideoIndex()
      self.bind.go_videoBlackMask = false
      self.bind.go_replayVideo = false
      self.bind.go_tutorialImage = false
      self.bind.go_tutorialVideo = not self._videoFailedArray[nextShowVideoIndex]
      self.curShowVideoIndex = nextShowVideoIndex
      if not self.bind.go_tutorialVideo then
        self:hideVideoDisplay()
      elseif self.curShowVideoIndex == 1 then
        self.bind.color_video1 = C_Color(1, 1, 1, 1)
        self.bind.color_video2 = C_Color(1, 1, 1, 0)
      else
        self.bind.color_video1 = C_Color(1, 1, 1, 0)
        self.bind.color_video2 = C_Color(1, 1, 1, 1)
      end
    end
    if self.bind.go_tutorialVideo then
      self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadGroupName.VideoPlayingGroup, C_UIInputActionBinding.DEFAULT_AREA_NAME, true)
    end
  end
  self.bind.tutorialName = self.iconList[index].title
  local desc = self.iconList[index].desc
  desc = string.gsub(desc, "#%w+[^%>]", "#3266b4")
  self:setTutorialDesc(applyHighlight(desc))
end

function this:preheatVideo(index, videoPath, callback)
  self._inPreheatVideo = true
  self._nextShowIndex = index
  self._preheatVideoCallback = callback
  self._videoFailedArray[index] = false
  self.waitPlayVideoPathArray[index] = ""
  if string.isEmpty(videoPath) then
    self:handleVideoError(index)
    return
  end
  local videoState = self.videoComponentArray[index].player.status
  if videoState == CriWareStatus.PlayEnd then
    self.videoComponentArray[index].player:SetFile(nil, videoPath)
    self.videoComponentArray[index]:Play()
  elseif videoState == CriWareStatus.StopProcessing then
    self.waitPlayVideoPathArray[index] = videoPath
  elseif videoState ~= CriWareStatus.Stop then
    self.waitPlayVideoPathArray[index] = videoPath
    self.videoComponentArray[index]:Stop()
  else
    self.videoComponentArray[index].player:SetFile(nil, videoPath)
    self.videoComponentArray[index]:Play()
  end
end

function this:finishPreheatVideo(index, success)
  if not self._inPreheatVideo or self._nextShowIndex ~= index then
    return
  end
  self._videoFailedArray[index] = not success
  if index == 1 then
    self.bind.color_video1 = C_Color(1, 1, 1, 0)
  else
    self.bind.color_video2 = C_Color(1, 1, 1, 0)
  end
  local callback = self._preheatVideoCallback
  self._inPreheatVideo = false
  self._nextShowIndex = nil
  self._preheatVideoCallback = nil
  if callback then
    callback()
  end
end

function this:hideVideoDisplay()
  self.bind.go_videoBlackMask = false
  self.bind.go_replayVideo = false
  self.bind.go_tutorialImage = false
  self.bind.go_tutorialVideo = false
  self.bind.color_video1 = C_Color(1, 1, 1, 0)
  self.bind.color_video2 = C_Color(1, 1, 1, 0)
  self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadGroupName.DefaultGroup, C_UIInputActionBinding.DEFAULT_AREA_NAME, true)
end

function this:handleVideoError(index)
  self._videoFailedArray[index] = true
  self.waitPlayVideoPathArray[index] = ""
  if self.curShowVideoIndex == index and self.bind.go_tutorialVideo then
    self:hideVideoDisplay()
  end
  self.videoComponentArray[index]:Stop()
  self:finishPreheatVideo(index, false)
end

function this:statusChangeCallback1(status)
  if status == CriWareStatus.Error then
    self.curVideoStateArray[1] = CriWareStatus.Stop
    self:handleVideoError(1)
  elseif status == CriWareStatus.PlayEnd then
    self.curVideoStateArray[1] = CriWareStatus.PlayEnd
    if self.curShowVideoIndex == 1 and self.bind.go_tutorialVideo then
      self.bind.go_videoBlackMask = true
      self.bind.go_replayVideo = true
      self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadGroupName.VideoPlayGroup, C_UIInputActionBinding.DEFAULT_AREA_NAME, true)
    end
  elseif status == CriWareStatus.Playing then
    self.curVideoStateArray[1] = CriWareStatus.Playing
    self:finishPreheatVideo(1, true)
  elseif status == CriWareStatus.StopProcessing then
    self.curVideoStateArray[1] = CriWareStatus.StopProcessing
  elseif status == CriWareStatus.Stop then
    self.curVideoStateArray[1] = CriWareStatus.Stop
    local videoPath = self.waitPlayVideoPathArray[1]
    self.waitPlayVideoPathArray[1] = ""
    if not string.isEmpty(videoPath) then
      self.videoComponentArray[1].player:SetFile(nil, videoPath)
      self.videoComponentArray[1]:Play()
    end
  end
end

function this:statusChangeCallback2(status)
  if status == CriWareStatus.Error then
    self.curVideoStateArray[2] = CriWareStatus.Stop
    self:handleVideoError(2)
  elseif status == CriWareStatus.PlayEnd then
    self.curVideoStateArray[2] = CriWareStatus.PlayEnd
    if self.curShowVideoIndex == 2 and self.bind.go_tutorialVideo then
      self.bind.go_videoBlackMask = true
      self.bind.go_replayVideo = true
      self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadGroupName.VideoPlayGroup, C_UIInputActionBinding.DEFAULT_AREA_NAME, true)
    end
  elseif status == CriWareStatus.Playing then
    self.curVideoStateArray[2] = CriWareStatus.Playing
    self:finishPreheatVideo(2, true)
  elseif status == CriWareStatus.StopProcessing then
    self.curVideoStateArray[2] = CriWareStatus.StopProcessing
  elseif status == CriWareStatus.Stop then
    self.curVideoStateArray[2] = CriWareStatus.Stop
    local videoPath = self.waitPlayVideoPathArray[2]
    self.waitPlayVideoPathArray[2] = ""
    if not string.isEmpty(videoPath) then
      self.videoComponentArray[2].player:SetFile(nil, videoPath)
      self.videoComponentArray[2]:Play()
    end
  end
end

function this:refreshInfoPanel(index)
  if table.isEmpty(self.iconList) or math.isEmpty(self.iconIndex) or self.iconList[index] == nil then
    return
  end
  if self.iconList[index].displayType == 1 then
    self.bind.tutorialIcon = self.iconList[index].icon
    self.bind.go_videoBlackMask = false
    self.bind.go_replayVideo = false
    self.bind.go_tutorialImage = true
    self.bind.go_tutorialVideo = false
    if self.curVideoState ~= nil then
      self.videoComponent:Stop()
    end
  elseif self.iconList[index].displayType == 2 and self.curVideoState ~= nil then
    self.bind.go_videoBlackMask = false
    self.bind.go_replayVideo = false
    self.bind.go_tutorialImage = false
    self.bind.go_tutorialVideo = true
    if self.curVideoState == CriWareStatus.PlayEnd then
      self.videoComponent.player:SetFile(nil, self.iconList[index].video)
      self.videoComponent:Play()
    elseif self.curVideoState ~= CriWareStatus.Stop then
      self.videoComponent:Stop()
      self.waitPlayVideoPath = self.iconList[index].video
    else
      self.videoComponent.player:SetFile(nil, self.iconList[index].video)
      self.videoComponent:Play()
    end
  end
  self.bind.tutorialName = self.iconList[index].title
  local desc = self.iconList[index].desc
  desc = string.gsub(desc, "#%w+[^%>]", "#3266b4")
  self:setTutorialDesc(applyHighlight(desc))
end

function this:statusChangeCallback(status)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("监听 Video 播放状态变化 -> " .. tostring(status) .. "当前帧数：" .. C_Time.frameCount, C_ELogModule.Guide)
  end
  if status == CriWareStatus.Error then
    C_SoulEssenceMovieHelper.StopSoulEssenceMovie()
    self.curVideoState = CriWareStatus.Stop
  elseif status == CriWareStatus.PlayEnd then
    self.curVideoState = CriWareStatus.PlayEnd
    self.bind.go_videoBlackMask = true
    self.bind.go_replayVideo = true
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadGroupName.VideoPlayGroup, C_UIInputActionBinding.DEFAULT_AREA_NAME, true)
  elseif status == CriWareStatus.Playing then
    self.curVideoState = CriWareStatus.Playing
  elseif status == CriWareStatus.Stop then
    self.curVideoState = CriWareStatus.Stop
    if not string.isEmpty(self.waitPlayVideoPath) then
      self.videoComponent.player:SetFile(nil, self.waitPlayVideoPath)
      self.videoComponent:Play()
      self.waitPlayVideoPath = ""
    end
  end
end

function this:replayVideo()
  self.bind.go_videoBlackMask = false
  self.bind.go_replayVideo = false
  self.videoComponent:Play()
end

function this:refreshIndexStatus(aniIndex)
  if self.iconIndex - 1 <= 0 then
    self.iconIndex = 1
    self.bind.lastDisable = true
    self.bind.nextDisable = false
    self.bind.last = false
    self.bind.next = true
  elseif self.iconIndex >= #self.iconList then
    self.iconIndex = #self.iconList
    self.bind.lastDisable = false
    self.bind.nextDisable = true
    self.bind.last = true
    self.bind.next = false
  else
    self.bind.lastDisable = false
    self.bind.nextDisable = false
    self.bind.last = true
    self.bind.next = true
  end
  self.bindComponents.infoAnim:Stop()
  if not math.isEmpty(aniIndex) then
    local ani = aniIndex == 1 and "anim_pageswitch_toNext" or "anim_pageswitch_toPrev"
    self.bindComponents.infoAnim:Play(ani)
    L_TimerManager:newOrResetTimer(self, "infoAnim", function()
      self.bind.curIndex = self.iconIndex
    end, 0.1)
  else
    L_TimerManager:clearTimer(self)
    self.bind.curIndex = self.iconIndex
  end
end

function this:searchTutorial(txt)
  self:clearTutorialJumpNavigation()
  local pattern = txt
  local cellList = {}
  local index = 0
  for i, tpl in ipairs(self.tutorialData) do
    local str = _tutorialTpl:getTutorialName(tpl)
    local start_index, end_index = string.find(str, pattern)
    if not math.isEmpty(start_index) then
      index = index + 1
      local reddot = L_ReddotManager:haveNew(L_ReddotManager.DotDef.NewTutorialGuide, _tutorialTpl:getId(tpl)) and true or false
      table.insert(cellList, {
        tutorial_name = _tutorialTpl:getTutorialName(tpl),
        tutorialName_selected = _tutorialTpl:getTutorialName(tpl),
        data = tpl,
        reddotName = reddot and string.format(L_ReddotManager.DotDef.NewTutorialGuide, _tutorialTpl:getId(tpl)) or "",
        id = _tutorialTpl:getId(tpl),
        index = index
      })
    end
  end
  self.bind.tutorial_list:clear()
  self.bind.tutorial_list:insert_array(cellList)
  if 0 < #cellList then
    self:refreshTutorialInfo(cellList[1].id, cellList[1].data)
    self.bind.info = true
    if self.bind.empty == true then
      self.bindComponents.listAnim:Stop()
      self.bindComponents.listAnim:Play("anim_tutorial_cell_show")
    end
    self.bind.empty = false
    self.bind.show_searchMenu = true
  else
    self.bind.info = false
    self.bind.empty = true
    self.bind.show_searchMenu = true
  end
end

function this:dealWithButtonActive(bool)
  self.bind.show_searchButton = bool
  self.bind.show_cancelButton = not bool
  self.bind.show_searchMenu = not bool
  self.bind.show_commonMenu = bool
  self.moduleCommonBottomTab.gameObject:SetActive(bool)
end

function this:updateNotReadNew()
  local haveNewBottom, haveNewUp = false, false
  local showMinIndex = math.maxinteger
  local showMaxIndex = math.mininteger
  for i, v in ipairs(self.modules.tutorial_list) do
    if v.isBind then
      showMinIndex = math.min(showMinIndex, v.bind.index)
      showMaxIndex = math.max(showMaxIndex, v.bind.index)
    elseif showMinIndex > v.bind.index then
      if L_ReddotManager:haveNew(L_ReddotManager.DotDef.NewTutorialGuide, v.bind.id) then
        haveNewUp = true
      end
    elseif showMaxIndex < v.bind.index and L_ReddotManager:haveNew(L_ReddotManager.DotDef.NewTutorialGuide, v.bind.id) then
      haveNewBottom = true
    end
  end
  self.bind.go_newUp = haveNewUp
  self.bind.go_newDown = haveNewBottom
end

function this:_sortTable(list)
  if not table.isEmpty(list) then
    if 1 < #list then
      table.sort(list, function(a, b)
        return _tutorialTpl:getId(a) < _tutorialTpl:getId(b)
      end)
    end
    for i, v in ipairs(list) do
      local insert = true
      for _, data in pairs(self.tutorialData) do
        if v.id == data.id then
          insert = false
          break
        end
      end
      if insert then
        table.insert(self.tutorialData, v)
      end
    end
  end
end

function this:navigateToGuidePic(guidePicId)
  self:clearTutorialJumpNavigation()
  self._pendingJumpPicId = nil
  local targetTpl
  local targetPicIndex = 0
  for _, tpl in ipairs(self.tutorialData) do
    local picIds = _tutorialTpl:getGuidePicId(tpl)
    for idx, picId in ipairs(picIds or {}) do
      if picId == guidePicId then
        targetTpl = tpl
        targetPicIndex = idx
        break
      end
    end
    if targetTpl then
      break
    end
  end
  if not targetTpl then
    for _, tpl in ipairs(_tutorialTpl:getAllTutorialData()) do
      local picIds = _tutorialTpl:getGuidePicId(tpl)
      for idx, picId in ipairs(picIds or {}) do
        if picId == guidePicId then
          targetTpl = tpl
          targetPicIndex = idx
          break
        end
      end
      if targetTpl then
        break
      end
    end
    if targetTpl then
      table.insert(self.tutorialData, targetTpl)
      table.sort(self.tutorialData, function(a, b)
        return _tutorialTpl:getId(a) < _tutorialTpl:getId(b)
      end)
    end
  end
  if not targetTpl then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("navigateToGuidePic 未在 tutorial 表中找到 guide_picId = " .. tostring(guidePicId), C_ELogModule.Guide)
    end
    self:initTutorialList(self.bind.currentTabId)
    return
  end
  local tabId = _tutorialTpl:getTutorialTypeId(targetTpl)
  local tutorialId = _tutorialTpl:getId(targetTpl)
  local navigationBinding = self.bindComponents.UINavigationBinding
  local navigationArea = navigationBinding and navigationBinding:FindAreaByName(NAV_AREA_TUTORIAL_LIST)
  if navigationArea then
    self._tutorialJumpNavigationArea = navigationArea
    self._tutorialJumpSkipAutoSubmit = navigationArea.skipAutoSubmitOnRestoreSelected
    navigationArea.skipAutoSubmitOnRestoreSelected = true
    navigationBinding:ClearSelectableObj(NAV_AREA_TUTORIAL_LIST)
    C_UIPageAreaStateMachine.instance:ClearPrevSelectable(self.pageName, NAV_AREA_TUTORIAL_LIST)
    self._tutorialJumpTargetId = tutorialId
    self._tutorialJumpNavigationBinding = navigationBinding
    self._tutorialJumpList = self.bindComponents.tutorial_list
    
    function self._onTutorialJumpNavigationReady()
      self:queueTutorialJumpNavigation()
    end
    
    navigationBinding:OnInitCompleted("+", self._onTutorialJumpNavigationReady)
    navigationBinding:OnNavAreaChangeDelegate("+", self._onTutorialJumpNavigationReady)
    self._onTutorialJumpListLoaded = CS.Lens.Framework.UI.RefreshCellsFinish(self._onTutorialJumpNavigationReady)
    local list = self._tutorialJumpList
    if list.refreshCellsFinish then
      list.refreshCellsFinish = list.refreshCellsFinish + self._onTutorialJumpListLoaded
    else
      list.refreshCellsFinish = self._onTutorialJumpListLoaded
    end
    
    function self._onTutorialJumpNavigationInput(axis)
      if C_InputManager.IsEnableGamePad and (axis.x ~= 0 or axis.y ~= 0) and C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, NAV_AREA_TUTORIAL_LIST) then
        self:clearTutorialJumpNavigation()
      end
    end
    
    C_InputManager.AddAxisListener(L_Const.axisType.eNavigate, self._onTutorialJumpNavigationInput)
  end
  self.bind.currentTabId = tabId
  self.moduleCommonBottomTab:selectTabById(tabId, false, false)
  self:initTutorialList(tabId, true)
  self:refreshTutorialInfo(tutorialId, targetTpl, nil, targetPicIndex)
  local targetListIndex = 0
  for i = 1, #self.bind.tutorial_list do
    if self.bind.tutorial_list:getValue(i, "id") == tutorialId then
      targetListIndex = i - 1
      break
    end
  end
  self.bindComponents.tutorial_list:FocusItemIndex(targetListIndex, true, true)
  local targetCell = self.bind.tutorial_list:getItemCls(targetListIndex + 1)
  if navigationArea and targetCell and targetCell.isBind then
    navigationArea.CurrentSelectableObj = targetCell.gameObject
  end
  self:queueTutorialJumpNavigation()
end

function this:queueTutorialJumpNavigation()
  if not self._tutorialJumpTargetId or self._tutorialJumpNavigationTaskId then
    return
  end
  self._tutorialJumpNavigationTaskId = FrameScheduler.add(function()
    self._tutorialJumpNavigationTaskId = nil
    self:tryRestoreTutorialJumpNavigation()
  end, 1)
end

function this:tryRestoreTutorialJumpNavigation()
  if not self._tutorialJumpTargetId then
    return
  end
  local nav = self._tutorialJumpNavigationBinding
  local list = self._tutorialJumpList
  if not (self.isBind and nav and nav.IsInitialized) or not nav.navigationEnabled then
    return
  end
  if nav.currentAreaName ~= NAV_AREA_TUTORIAL_LIST then
    self:clearTutorialJumpNavigation()
    return
  end
  if not C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, NAV_AREA_TUTORIAL_LIST) or list:IsReloadingOrRefreshing() then
    return
  end
  local eventSystem = CS.UnityEngine.EventSystems.EventSystem.current
  if not eventSystem or eventSystem.alreadySelecting then
    return
  end
  local area = self._tutorialJumpNavigationArea
  for _, cell in pairs(self.modules.tutorial_list or {}) do
    if cell.isBind and cell.bind.id == self._tutorialJumpTargetId then
      local selectables = area.bindingConfigs[0].cachedSelectables
      for i = 0, selectables.Count - 1 do
        if selectables[i].gameObject == cell.gameObject then
          area.CurrentSelectableObj = cell.gameObject
          if not C_InputManager.IsEnableGamePad then
            return
          end
          area:RestoreSelected(0, i)
          if eventSystem.currentSelectedGameObject == cell.gameObject then
            self:clearTutorialJumpNavigation()
          end
          return
        end
      end
    end
  end
end

function this:clearTutorialJumpNavigation()
  if self._tutorialJumpNavigationTaskId then
    FrameScheduler.remove(self._tutorialJumpNavigationTaskId)
    self._tutorialJumpNavigationTaskId = nil
  end
  local nav = self._tutorialJumpNavigationBinding
  if L_CommonUtil.isValid(nav) and self._onTutorialJumpNavigationReady then
    nav:OnInitCompleted("-", self._onTutorialJumpNavigationReady)
    nav:OnNavAreaChangeDelegate("-", self._onTutorialJumpNavigationReady)
  end
  local list = self._tutorialJumpList
  if L_CommonUtil.isValid(list) and self._onTutorialJumpListLoaded and list.refreshCellsFinish then
    list.refreshCellsFinish = list.refreshCellsFinish - self._onTutorialJumpListLoaded
  end
  if self._tutorialJumpNavigationArea then
    self._tutorialJumpNavigationArea.skipAutoSubmitOnRestoreSelected = self._tutorialJumpSkipAutoSubmit
  end
  if self._onTutorialJumpNavigationInput then
    C_InputManager.RemoveAxisListener(L_Const.axisType.eNavigate, self._onTutorialJumpNavigationInput)
  end
  self._tutorialJumpNavigationArea = nil
  self._tutorialJumpSkipAutoSubmit = nil
  self._tutorialJumpTargetId = nil
  self._tutorialJumpNavigationBinding = nil
  self._tutorialJumpList = nil
  self._onTutorialJumpNavigationReady = nil
  self._onTutorialJumpListLoaded = nil
  self._onTutorialJumpNavigationInput = nil
end

function this:onGamepadL1Handle()
  if not self.currentTabIndex or self.currentTabIndex <= 1 or not self.moduleCommonBottomTab.gameObject.activeSelf then
    return
  end
  self.moduleCommonBottomTab:switchToPrevTab()
end

function this:onGamepadR1Handle()
  if not (self.currentTabIndex and self.tabCount) or not self.moduleCommonBottomTab.gameObject.activeSelf then
    return
  end
  if self.currentTabIndex >= self.tabCount then
    return
  end
  self.moduleCommonBottomTab:switchToNextTab()
end

return this
