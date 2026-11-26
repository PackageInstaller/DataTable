local this = class("pageGuideInfoWindow", G_UIPageBase)
local CriWareStatus = CS.CriWare.CriMana.Player.Status
local _guidePicTpl = L_GameTpl:getGuidePicTpl()
local switchBtnInAnimationName = "anim_guide_guidepage_switch_btn_in"
local csUIStatus = CS.Azur.Gameplay.UI.EUIStatus

local function applyHighlight(text)
  if string.isEmpty(text) then
    return text
  end
  return (string.gsub(text, "{highlight}", "#96f9ff"))
end

function this.bind()
  return {
    desPic = "",
    currentNum = 1,
    totalNum = 9,
    descText = {
      moduleName = "pages/tutorial/moduleTutorialDesc"
    },
    titleText = "",
    active_closeBtn = false,
    sortingOrder_page = 9450,
    txt_closeTip = "",
    active_showTurnBtn = true,
    active_videoBlackMask = false,
    active_tutorialVideo = false,
    active_replayVideo = false,
    enable_tutorialImage = false,
    closeShortCutKeyList = {
      moduleName = "pages/Guide/cellKeyIcon"
    },
    nextShortCutKeyList = {
      moduleName = "pages/Guide/cellKeyIcon"
    },
    previousShortCutKeyList = {
      moduleName = "pages/Guide/cellKeyIcon"
    },
    active_closeShortCutKey = false,
    itemIndexList = {
      moduleName = "pages/guide/cellItemIndex"
    },
    color_video1 = C_Color(1, 1, 1, 0),
    color_video2 = C_Color(1, 1, 1, 0),
    alpha_nextBtn = 1,
    alpha_previousBtn = 1
  }
end

function this.methods()
  return {
    onChangePic = function(self, name)
      if name == "changePic" then
        self.bind.currentNum = self.bind.currentNum + 1
      elseif name == "changePicPrevious" then
        self.bind.currentNum = self.bind.currentNum - 1
      end
      if self.bind.currentNum < 1 then
        self.bind.currentNum = 1
      elseif self.maxPicNum and self.bind.currentNum > self.maxPicNum then
        self.bind.currentNum = self.maxPicNum
      end
      self:realShowPage(self.bind.currentNum)
      self.onSwitchPic = false
    end,
    onClick_nextBtn = function(self)
      if not self:canGuideInput("UI/Click") then
        return
      end
      if self.onSwitchPic or self._inPreheatVideo then
        return
      end
      if self.bind.currentNum < self.maxPicNum then
        local nextPageNum = self.bind.currentNum + 1
        if nextPageNum == self.maxPicNum and self.bind.active_closeBtn == false then
          self:tryShowPage(nextPageNum, function()
            self:stopGuideInfoAnimation()
            self.onSwitchPic = true
            self.bindComponents.guideInfoAnimation:Play("anim_guide_guidepage_switch_btn_in")
          end)
        else
          self:tryShowPage(nextPageNum, function()
            self:stopGuideInfoAnimation()
            self.onSwitchPic = true
            self.bindComponents.guideInfoAnimation:Play("anim_guide_guidepage_switch")
          end)
        end
      end
    end,
    onClick_previousBtn = function(self)
      if not self:canGuideInput("UI/Click") then
        return
      end
      if self.onSwitchPic or self._inPreheatVideo then
        return
      end
      if self.bind.currentNum > 1 then
        self:tryShowPage(self.bind.currentNum - 1, function()
          self:stopGuideInfoAnimation()
          self.onSwitchPic = true
          self.bindComponents.guideInfoAnimation:Play("anim_guide_guidepage_switch_toPrevious")
        end)
      end
    end,
    onClick_closeBtn = function(self)
      self:requestGuideClose("UI/Click")
    end,
    onClick_closeBtn2 = function(self)
      self:requestGuideClose("UI/Click")
    end,
    onClick_replayVideo = function(self)
      if not self:canGuideInput("UI/Click") then
        return
      end
      self:tryShowPage(self.bind.currentNum, function()
        self:realShowPage(self.bind.currentNum)
      end)
    end
  }
end

function this:open()
  self.super.open(self)
  C_InputManager.SetCameraFollowMouse(false)
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  self:bindGuideInputContext(options)
  self.pics = options.pics
  self.maxPicNum = self.pics and #self.pics or 0
  self.bind.active_showTurnBtn = self.maxPicNum > 1
  self.bind.currentNum = 1
  self.bind.totalNum = self.maxPicNum
  self.finishCallback = options.finishCallback
  self.bind.txt_closeTip = L_GameTpl:getWordsTpl():getValue("notice_guide_img_tip")
  L_ShortCutManager:addShortKeyFlag(self, L_Const.gamepadSpecialButtonName.D_PadAndLeftRight, L_Const.AnchorType.Middle, self.bindComponents.rectGamepadCutClosetp)
  L_ShortCutManager:addShortKeyFlag(self, "PageGuideInfoWindow/ShowPreviousGuideInfo", L_Const.AnchorType.Middle, self.bindComponents.rectPreviousGamepadShortCutKey)
  L_ShortCutManager:addShortKeyFlag(self, "PageGuideInfoWindow/ShowNextGuideInfo", L_Const.AnchorType.Middle, self.bindComponents.rectNextGamepadShortCutKey)
  self.onEvent_controlSchemeChangeHandle = self.onEvent_controlSchemeChangeHandle or handler(self, self.onEvent_controlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.onEvent_controlSchemeChangeHandle)
  self:onEvent_controlSchemeChange()
  self.bind.active_closeBtn = false
  self.bind.active_closeShortCutKey = false
  self.isPicNumMax = false
  self.bind.sortingOrder_page = 9450
  self:initVideo()
  self:refreshBtnAlpha()
  self:tryShowPage(self.bind.currentNum, function()
    self:realShowPage(self.bind.currentNum)
  end)
  self.ability = C_TagStateManager.CreateState(C_TagStateDefine.GuideTip)
  self.ability:TryActive()
end

function this:show()
  if not self.guideInputContext then
    self.guideShown = true
  end
  self:tryGuideReady()
  if L_DeviceTpl:getIsPc() or L_DeviceTpl:getIsMobile() then
    L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.ECloseGuideInfoWindow, function()
      if not self:canGuideInput("PageGuideInfoWindow/CloseGuideInfoWindow") then
        return
      end
      if self.bind.active_closeBtn == false or self.onSwitchPic == true or self._inPreheatVideo then
        return
      end
      self:requestGuideClose("PageGuideInfoWindow/CloseGuideInfoWindow")
    end)
    L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EShowPreviousGuideInfo, function()
      if not self:canGuideInput("PageGuideInfoWindow/ShowPreviousGuideInfo") then
        return
      end
      if self.onSwitchPic or self._inPreheatVideo then
        return
      end
      self:tryShowPage(self.bind.currentNum - 1, function()
        self:stopGuideInfoAnimation()
        if self.bind.currentNum > 1 then
          self.onSwitchPic = true
          self.bindComponents.guideInfoAnimation:Play("anim_guide_guidepage_switch_toPrevious")
        end
      end)
    end)
    L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EShowNextGuideInfo, function()
      if not self:canGuideInput("PageGuideInfoWindow/ShowNextGuideInfo") then
        return
      end
      if self.onSwitchPic or self._inPreheatVideo then
        return
      end
      self:tryShowPage(self.bind.currentNum + 1, function()
        if self.bind.currentNum < self.maxPicNum then
          local nextPageNum = self.bind.currentNum + 1
          if nextPageNum == self.maxPicNum and self.bind.active_closeBtn == false then
            self:tryShowPage(nextPageNum, function()
              self:stopGuideInfoAnimation()
              self.onSwitchPic = true
              self.bindComponents.guideInfoAnimation:Play("anim_guide_guidepage_switch_btn_in")
            end)
          else
            self:tryShowPage(nextPageNum, function()
              self:stopGuideInfoAnimation()
              self.onSwitchPic = true
              self.bindComponents.guideInfoAnimation:Play("anim_guide_guidepage_switch")
            end)
          end
        end
      end)
    end)
    if C_InputManager.IsEnableGamePad or L_DeviceTpl:getIsMobile() then
      return
    end
    self:initShortCutKeyList(self.bind.closeShortCutKeyList, "PageGuideInfoWindow/CloseGuideInfoWindow")
    self:initShortCutKeyList(self.bind.nextShortCutKeyList, "PageGuideInfoWindow/ShowNextGuideInfo")
    self:initShortCutKeyList(self.bind.previousShortCutKeyList, "PageGuideInfoWindow/ShowPreviousGuideInfo")
    self.isInitKeyboard = true
  end
end

function this:initVideo()
  local context, epoch = self.guideInputContext, self.guideViewEpoch
  self._inPreheatVideo = false
  self._nextShowIndex = nil
  self._preheatVideoCallback = nil
  self._videoFailedArray = {false, false}
  self.curVideoState = CriWareStatus.Stop
  self.waitPlayVideoPath = ""
  self.videoComponent = self.bindComponents.movieController
  
  function self.videoComponent.player.statusChangeCallback(status)
    if self:isGuideViewCurrent(context, epoch) then
      self:statusChangeCallback(status)
    end
  end
  
  self.curShowVideoIndex = 1
  self.curVideoStateArray = {}
  table.insert(self.curVideoStateArray, CriWareStatus.Stop)
  table.insert(self.curVideoStateArray, CriWareStatus.Stop)
  self.videoComponentArray = {}
  table.insert(self.videoComponentArray, self.bindComponents.movieController1)
  table.insert(self.videoComponentArray, self.bindComponents.movieController2)
  self.videoComponentArray[1].player.statusChangeCallback = function(status)
    if self:isGuideViewCurrent(context, epoch) then
      self:statusChangeCallback1(status)
    end
  end
  self.videoComponentArray[2].player.statusChangeCallback = function(status)
    if self:isGuideViewCurrent(context, epoch) then
      self:statusChangeCallback2(status)
    end
  end
  self.waitPlayVideoPathArray = {"", ""}
end

function this:getNextShowVideoIndex()
  local index = self.curShowVideoIndex + 1
  if 2 < index then
    index = index - 2
  end
  return index
end

function this:tryShowPage(index, callback)
  local context, epoch = self.guideInputContext, self.guideViewEpoch
  if not self:isGuideViewCurrent(context, epoch) then
    return
  end
  local originalCallback = callback
  
  function callback()
    if self:isGuideViewCurrent(context, epoch) then
      originalCallback()
    end
  end
  
  if index < 1 then
    return
  elseif index > self.maxPicNum then
    return
  end
  local picId = self.pics[index]
  local guidePicTpl = _guidePicTpl:getTplById(tonumber(picId))
  local displayType = _guidePicTpl:GetDisplayType(guidePicTpl)
  if displayType == 2 then
    local nextShowVideIndex = self:getNextShowVideoIndex()
    local videoPath = _guidePicTpl:GetVideoPath(guidePicTpl)
    self:preheatVideo(nextShowVideIndex, videoPath, callback)
  else
    callback()
  end
end

function this:stopGuideInfoAnimation()
  local animation = self.bindComponents.guideInfoAnimation
  if animation:IsPlaying(switchBtnInAnimationName) then
    local animationState = animation.get_Item and animation:get_Item(switchBtnInAnimationName)
    if animationState then
      animationState.normalizedTime = 1
      animation:Sample()
    end
  end
  animation:Stop()
end

function this:refreshBtnAlpha()
  if self.bind.currentNum >= self.maxPicNum then
    self.bind.alpha_nextBtn = 0.3
    self.bind.alpha_previousBtn = 1
  elseif self.bind.currentNum <= 1 then
    self.bind.alpha_nextBtn = 1
    self.bind.alpha_previousBtn = 0.3
  else
    self.bind.alpha_nextBtn = 1
    self.bind.alpha_previousBtn = 1
  end
end

function this:realShowPage(index)
  self._inPreheatVideo = false
  self.bind.currentNum = index
  if self.bind.currentNum < 1 then
    self.bind.currentNum = 1
  elseif self.bind.currentNum > self.maxPicNum then
    self.bind.currentNum = self.maxPicNum
  end
  self:refreshBtnAlpha()
  if not self.isPicNumMax and self.bind.currentNum >= self.maxPicNum then
    self.bind.active_closeBtn = true
    self.bind.active_closeShortCutKey = true
    self.isPicNumMax = true
  end
  local picId = self.pics[self.bind.currentNum]
  local guidePicTpl = _guidePicTpl:getTplById(tonumber(picId))
  local displayType = _guidePicTpl:GetDisplayType(guidePicTpl)
  if displayType == 1 then
    local icon = _guidePicTpl:getIcon(guidePicTpl)
    if icon and icon ~= "" then
      self.bind.desPic = icon
    end
    self.videoComponentArray[1]:Stop()
    self.videoComponentArray[2]:Stop()
    self.bind.active_videoBlackMask = false
    self.bind.active_replayVideo = false
    self.bind.enable_tutorialImage = true
    self.bind.active_tutorialVideo = false
  elseif displayType == 2 then
    self.videoComponentArray[self.curShowVideoIndex]:Stop()
    local nextShowVideoIndex = self:getNextShowVideoIndex()
    self.bind.active_videoBlackMask = false
    self.bind.active_replayVideo = false
    self.bind.enable_tutorialImage = false
    self.bind.active_tutorialVideo = not self._videoFailedArray[nextShowVideoIndex]
    self.curShowVideoIndex = nextShowVideoIndex
    if not self.bind.active_tutorialVideo then
      self:hideVideoDisplay()
    elseif self.curShowVideoIndex == 1 then
      self.bind.color_video1 = C_Color(1, 1, 1, 1)
    else
      self.bind.color_video2 = C_Color(1, 1, 1, 1)
    end
  end
  self.bind.titleText = applyHighlight(_guidePicTpl:getTitle(guidePicTpl) or "")
  self:setDescText(applyHighlight(_guidePicTpl:getDesc(guidePicTpl) or ""))
  self.bind.itemIndexList:clear()
  if 1 < self.maxPicNum then
    local listData = {}
    for i, _ in ipairs(self.pics) do
      table.insert(listData, {
        selected = i == self.bind.currentNum
      })
    end
    self.bind.itemIndexList:insert_array(listData)
  end
  self:onEvent_controlSchemeChange()
  self.guideContentReady = true
  self:tryGuideReady()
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
  if self.curVideoStateArray[index] == CriWareStatus.PlayEnd then
    self.videoComponentArray[index].player:SetFile(nil, videoPath)
    self.videoComponentArray[index]:Play()
  elseif self.curVideoStateArray[index] == CriWareStatus.StopProcessing then
    self.waitPlayVideoPathArray[index] = videoPath
  elseif self.curVideoStateArray[index] ~= CriWareStatus.Stop then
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
  self.bind.active_videoBlackMask = false
  self.bind.active_replayVideo = false
  self.bind.enable_tutorialImage = false
  self.bind.active_tutorialVideo = false
  self.bind.color_video1 = C_Color(1, 1, 1, 0)
  self.bind.color_video2 = C_Color(1, 1, 1, 0)
  self:refreshBottomGamepadCut()
end

function this:handleVideoError(index)
  self._videoFailedArray[index] = true
  self.waitPlayVideoPathArray[index] = ""
  if self.curShowVideoIndex == index and self.bind.active_tutorialVideo then
    self:hideVideoDisplay()
  end
  self.videoComponentArray[index]:Stop()
  self:finishPreheatVideo(index, false)
end

function this:initShortCutKeyList(shortCutKeyList, inputActionPath)
  shortCutKeyList:clear()
  local action = C_InputManager.GetAction(inputActionPath)
  local str = ""
  if action ~= nil then
    str = C_InputManager.GetActionName(action)
    if str ~= "" then
      local keyData = {}
      table.insert(keyData, {keyText = str})
      shortCutKeyList:insert_array(keyData)
    end
  end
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
    self.bind.active_videoBlackMask = true
    self.bind.active_replayVideo = true
    self:refreshBottomGamepadCut()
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

function this:statusChangeCallback1(status)
  if status == CriWareStatus.Error then
    self.curVideoStateArray[1] = CriWareStatus.Stop
    self:handleVideoError(1)
  elseif status == CriWareStatus.PlayEnd then
    self.curVideoStateArray[1] = CriWareStatus.PlayEnd
    if self.curShowVideoIndex == 1 and self.bind.active_tutorialVideo then
      self.bind.active_videoBlackMask = true
      self.bind.active_replayVideo = true
      self:refreshBottomGamepadCut()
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
    if self.curShowVideoIndex == 2 and self.bind.active_tutorialVideo then
      self.bind.active_videoBlackMask = true
      self.bind.active_replayVideo = true
      self:refreshBottomGamepadCut()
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

function this:replayVideo()
  self.bind.active_videoBlackMask = false
  self.bind.active_replayVideo = false
  self:refreshBottomGamepadCut()
  self.videoComponent:Play()
end

function this:setDescText(text)
  local moduleDesc = self.modules.descText
  if moduleDesc then
    moduleDesc:setText(text)
  end
end

function this:escHandle()
  if C_InputManager.IsEnableGamePad then
    self:requestGuideClose("UI/Cancel")
  end
end

function this:onEvent_controlSchemeChange()
  self.bindComponents.rectPreviousGamepadShortCutKey.gameObject:SetActive(C_InputManager.IsEnableGamePad and self.bind.currentNum > 1)
  self.bindComponents.rectNextGamepadShortCutKey.gameObject:SetActive(C_InputManager.IsEnableGamePad and self.bind.currentNum < self.maxPicNum)
  self.bind.active_closeShortCutKey = not C_InputManager.IsEnableGamePad and not self.isPicNumMax and self.bind.currentNum >= self.maxPicNum
  self:refreshBottomGamepadCut()
  local picId = self.pics[self.bind.currentNum]
  local guidePicTpl = _guidePicTpl:getTplById(tonumber(picId))
  self:setDescText(applyHighlight(_guidePicTpl:getDesc(guidePicTpl) or ""))
  if not C_InputManager.IsEnableGamePad and not self.isInitKeyboard and L_DeviceTpl:getIsPc() then
    self:initShortCutKeyList(self.bind.closeShortCutKeyList, "PageGuideInfoWindow/CloseGuideInfoWindow")
    self:initShortCutKeyList(self.bind.nextShortCutKeyList, "PageGuideInfoWindow/ShowNextGuideInfo")
    self:initShortCutKeyList(self.bind.previousShortCutKeyList, "PageGuideInfoWindow/ShowPreviousGuideInfo")
  end
end

function this:refreshBottomGamepadCut()
  local args
  if self.bind.active_replayVideo then
    args = CS.Lens.Gameplay.UI.BottomGamepadCutsEventArgs()
    args.isLuaEvent = true
    args.luaTable = {
      moduleOrPageName = self.pageName
    }
  end
  C_ExternalManager.DispatchEvent(C_EExternalEventType.BottomGamepadCutsGroupChange, args)
end

function this:close()
  self.guideClosing = true
  if self.guideInputContext and self.guideInputContext.isLive() then
    self.guideInputContext.closing()
  end
  local animation = self.bindComponents.guideInfoAnimation
  if animation and animation:IsPlaying(switchBtnInAnimationName) then
    self:stopGuideInfoAnimation()
  end
  C_TagStateManager.ReleaseState(self.ability)
  if L_DeviceTpl:getIsPc() or L_DeviceTpl:getIsMobile() then
    L_ShortCutManager:removeShortCut(self.pageName)
  end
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
  if self.onEvent_controlSchemeChangeHandle then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.onEvent_controlSchemeChangeHandle)
    self.onEvent_controlSchemeChangeHandle = nil
  end
  L_ShortCutManager:clearShortKeyFlag(self)
  self._inPreheatVideo = false
  self._nextShowIndex = nil
  self._preheatVideoCallback = nil
  self._videoFailedArray = nil
end

function this:bindGuideInputContext(options)
  if self.guideShownHandler then
    L_UI:removeListener(L_UI.pageEvent.showed, self.guideShownHandler)
  end
  if self.guideClosedHandler then
    L_UI:removeListener(L_UI.pageEvent.closed, self.guideClosedHandler)
    if self.guideInputContext then
      self.guideInputContext.closed()
    end
  end
  self.guideInputContext = options.guideInputContext
  self.guideViewEpoch = (self.guideViewEpoch or 0) + 1
  self.guideShown, self.guideContentReady, self.guideClosing = false, false, false
  self.guideFinishRequested = false
  local context, epoch, pageName = self.guideInputContext, self.guideViewEpoch, self.pageName
  if not context then
    return
  end
  local finishCallback = options.finishCallback
  local onClosed, onShown
  
  function onClosed(closedPageName)
    if closedPageName ~= pageName then
      return
    end
    L_UI:removeListener(L_UI.pageEvent.closed, onClosed)
    L_UI:removeListener(L_UI.pageEvent.showed, onShown)
    local isCurrent = self:isGuideViewCurrent(context, epoch)
    local finishRequested = isCurrent and self.guideFinishRequested
    if self.guideClosedHandler == onClosed then
      self.guideClosedHandler = nil
    end
    context.closed()
    if finishRequested and finishCallback then
      finishCallback()
    end
  end
  
  self.guideClosedHandler = onClosed
  L_UI:addListener(L_UI.pageEvent.closed, onClosed)
  
  function onShown(shownPageName)
    if shownPageName ~= pageName then
      return
    end
    L_UI:removeListener(L_UI.pageEvent.showed, onShown)
    if not self:isGuideViewCurrent(context, epoch) then
      return
    end
    self.guideShown = true
    self:tryGuideReady()
  end
  
  self.guideShownHandler = onShown
  L_UI:addListener(L_UI.pageEvent.showed, onShown)
end

function this:isGuideViewCurrent(context, epoch)
  return self.guideViewEpoch == epoch and (not context or self.guideInputContext == context and context.isLive())
end

function this:canGuideInput(action)
  local context = self.guideInputContext
  return not context or not self.guideClosing and context.isLive() and context.canInput(action, nil)
end

function this:tryGuideReady()
  local context, epoch = self.guideInputContext, self.guideViewEpoch
  if not (context and self.guideShown) or not self.guideContentReady then
    return
  end
  Timer.once(0, function()
    if self:isGuideViewCurrent(context, epoch) and not self.guideClosing then
      context.ready(self.pageName)
    end
  end)
end

function this:requestGuideClose(action)
  local context = self.guideInputContext
  if not context then
    if self.finishCallback then
      self.finishCallback()
    end
    L_UI:close(self.pageName)
    return
  end
  if not self:canGuideInput(action) or not context.accept(nil) then
    return
  end
  self.guideClosing = true
  self.guideFinishRequested = true
  context.closing()
  L_UI:close(self.pageName)
end

return this
