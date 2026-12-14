local CommonQuality = CommonDefine.CommonQuality
local OpeningVideoDict = CommonDefine.SummonResultOpeningVideo
local QualityVideoDict = CommonDefine.SummonItemQualityVideo
local UIAnimationController = CS.Z1Client.UIAnimationController
local SummonResultView, Super = NewClass("SummonResultView", BaseView)
SummonResultView.uiResCls = UI_Summon_Result_PanelResource

function SummonResultView:ctor(result, poolId, isSingleSummon, onClose, skipOpeningVideo)
  Super.ctor(self)
  self._result = result
  self._poolId = poolId
  self._isSingleSummon = isSingleSummon
  self._onClose = onClose
  self._skipOpeningVideo = skipOpeningVideo
end

function SummonResultView:OnBuildView()
end

function SummonResultView:RegisterNotifications()
end

function SummonResultView:RegisterEvents()
  self:_InitUIElements()
  self:_CreateVideoPlayers()
  self:_CreateStateMachine()
  self:_CreateShareBtnCom()
  ShortCutKeyManager.Instance:Register("ESC", System.fn(self, self._OnClickClose))
  if not self._skipOpeningVideo then
    self.ui.Btn_Skip:SetActive(true)
  end
  self.ui.UI_Common_Btn_Back3:SetActive(false)
  self:AddButtonClickListener(self.ui.Btn_Skip, System.fn(self, self._OnClickClose))
  self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:_OnClickClose()
  end)
  if self._skipOpeningVideo then
    local haveFirstSSR = false
    if SummonUiUtils.isQuickSummon then
      for _, resultData in ipairs(self._result.itemList) do
        if SummonUiUtils.IsShowQuickSummonItem(resultData) then
          haveFirstSSR = true
          break
        end
      end
    end
    if not haveFirstSSR then
      self:_OnClickClose()
    else
      self.ui.Btn_Skip:SetActive(true)
    end
  end
end

function SummonResultView:OnEnterView()
  Super.OnEnterView(self)
end

function SummonResultView:OnExitView()
  ShortCutKeyManager.Instance:UnRegister("ESC", System.fn(self, self._OnClickClose))
  self.openingVideoPlayer.Dispose()
  self.qualityVideoPlayer.Dispose()
  self:_RecycleAwaiters()
  Super.OnExitView(self)
end

function SummonResultView:_InitUIElements()
  self.ui.Mainbg:SetActive(false)
  if self.ui.BlackBg then
    self.ui.BlackBg:SetActive(true)
  end
  self.ui.VideoMask_Black:SetActive(false)
  self.ui.VideoMask_Mainbg:SetActive(false)
  self.ui.WhiteScreen_R:SetActive(false)
  self.ui.WhiteScreen_SR:SetActive(false)
  self.ui.WhiteScreen_SSR:SetActive(false)
  self.ui.Logo_R:SetActive(false)
  self.ui.Logo_SR:SetActive(false)
  self.ui.Logo_SSR:SetActive(false)
  self.ui.Item_R:SetActive(false)
  self.ui.Item_SR:SetActive(false)
  self.ui.Item_SSR:SetActive(false)
  self._uiElementDict = {
    [CommonQuality.Blue] = {
      whiteScreen = self.ui.WhiteScreen_R,
      whiteScreenAnimName = "UI_Summon_Popup_Show_WhiteScreen_R",
      logo = self:AddViewComponent(self.ui.Logo_R, SummonResultItemQualityR),
      item = self:AddViewComponent(self.ui.Item_R, SummonResultItemDetailR)
    },
    [CommonQuality.Purple] = {
      whiteScreen = self.ui.WhiteScreen_SR,
      whiteScreenAnimName = "UI_Summon_Popup_Show_WhiteScreen_SR",
      logo = self:AddViewComponent(self.ui.Logo_SR, SummonResultItemQualitySR),
      item = self:AddViewComponent(self.ui.Item_SR, SummonResultItemDetailSR)
    },
    [CommonQuality.Orange] = {
      whiteScreen = self.ui.WhiteScreen_SSR,
      whiteScreenAnimName = "UI_Summon_Popup_Show_WhiteScreen_SSR",
      logo = self:AddViewComponent(self.ui.Logo_SSR, SummonResultItemQualitySSR),
      item = self:AddViewComponent(self.ui.Item_SSR, SummonResultItemDetailSSR)
    }
  }
end

function SummonResultView:_CreateVideoPlayers()
  self.ui.Summon_R:SetActive(false)
  self.ui.Summon_R_Bak:SetActive(false)
  self.ui.Summon_Front_R:SetActive(false)
  self.ui.Summon_Front_R_Bak:SetActive(false)
  self.openingVideoPlayer = self:_CreateVideoPlayer(self.ui.Summon_R, self.ui.Summon_R_Bak)
  self.qualityVideoPlayer = self:_CreateVideoPlayer(self.ui.Summon_Front_R, self.ui.Summon_Front_R_Bak)
end

function SummonResultView:_CreateVideoPlayer(displayGO, displayGOBak)
  local mediaPlayer = GameVideoPlayer(displayGO, displayGOBak)
  local videoPlayer = {}
  local videoUrl
  
  function videoPlayer.Show()
    displayGO:SetActive(true)
  end
  
  function videoPlayer.Hide()
    displayGO:SetActive(false)
  end
  
  function videoPlayer.OpenMedia(url)
    videoUrl = url
  end
  
  function videoPlayer.CloseMedia()
    mediaPlayer:CloseMedia()
    mediaPlayer:RemoveAllListeners()
  end
  
  function videoPlayer.Play(onBeginPlay, onEndOfVideo)
    mediaPlayer:CloseMedia()
    mediaPlayer:RemoveAllListeners()
    
    function mediaPlayer.preparedCallback()
      onBeginPlay()
      
      function mediaPlayer.finishedCallback()
        mediaPlayer:RemoveAllListeners()
        onEndOfVideo()
      end
      
      mediaPlayer:Rewind(true)
      mediaPlayer:Play()
    end
    
    mediaPlayer:OpenMedia(videoUrl)
  end
  
  function videoPlayer.Dispose()
    mediaPlayer:CloseMedia()
  end
  
  return videoPlayer
end

function SummonResultView:_CreateStateMachine()
  if 1 == #self._result.itemList then
    self:_CreateStateSingleOpeningVideo(self._result, self:_CreateStateDisplaySingleItem(self._result)).Enter()
  else
    self:_CreateStateOpeningVideo(self._result, self:_CreateStateDisplayItems(self._result)).Enter()
  end
end

function SummonResultView:_CreateStateSingleOpeningVideo(result, nextState)
  local state = {}
  local selfRef = self
  
  function state.Enter()
    selfRef._currState = state
    local summonItem = result.itemList[1]
    local itemCfg = DT.Item[summonItem.tid]
    selfRef.ui.VideoMask_Black:SetActive(true)
    local openingVideoURL = OpeningVideoDict[result.highestQuality]
    selfRef.openingVideoPlayer.OpenMedia(openingVideoURL)
    selfRef._singleOpeningVideoAwaiter = Awaiter.Get()
    selfRef.openingVideoPlayer.Play(function()
      selfRef:_ShowMaskForOneFrame(selfRef.ui.VideoMask_Black)
      local soundID = CommonDefine.SummonSoundID.OpeningVideo[result.highestQuality]
      if soundID then
        AudioManager.Instance:PostSoundEvent(soundID)
      end
      local qualityVideoURL = QualityVideoDict[itemCfg.Quality]
      selfRef.qualityVideoPlayer.OpenMedia(qualityVideoURL)
    end, function()
      selfRef.openingVideoPlayer.CloseMedia()
      selfRef.openingVideoPlayer.Hide()
      selfRef._singleOpeningVideoAwaiter:SetCompleted()
    end)
    selfRef._singleOpeningVideoAwaiter:OnCompleted(function()
      local uiElement = selfRef._uiElementDict[itemCfg.Quality]
      selfRef.ui.Mainbg:SetActive(true)
      selfRef:_ShowWhiteScreen(result, function()
        selfRef:_HideWhiteScreen()
      end)
      selfRef.qualityVideoPlayer.Play(function()
        selfRef:_ShowMaskForOneFrame(selfRef.ui.VideoMask_Mainbg)
        selfRef._singleItemLogo = uiElement.logo
        selfRef._singleItemLogo.ui.uiNode:SetActive(true)
        selfRef._singleItemLogo:Display(summonItem.tid, function()
          selfRef._singleItemLogo.ui.uiNode:SetActive(false)
          selfRef._singleItemLogo = nil
          state.Exit()
        end)
        local soundID = CommonDefine.SummonSoundID.ShowQuality[itemCfg.Quality]
        if soundID then
          AudioManager.Instance:PostSoundEvent(soundID)
        end
      end, function()
        selfRef.qualityVideoPlayer.CloseMedia()
        selfRef.qualityVideoPlayer.Hide()
      end)
    end)
  end
  
  function state.Exit(clickClose)
    selfRef.openingVideoPlayer.CloseMedia()
    selfRef.openingVideoPlayer.Hide()
    selfRef.qualityVideoPlayer.CloseMedia()
    selfRef.qualityVideoPlayer.Hide()
    selfRef:_HideWhiteScreen()
    if selfRef._singleOpeningVideoAwaiter then
      selfRef._singleOpeningVideoAwaiter:Recycle()
      selfRef._singleOpeningVideoAwaiter = nil
    end
    if selfRef._singleItemLogo then
      selfRef._singleItemLogo:StopDisplay()
      selfRef._singleItemLogo.ui.uiNode:SetActive(false)
      selfRef._singleItemLogo = nil
    end
    if clickClose then
      local soundID = CommonDefine.SummonSoundID.SkipOpeningVideo
      AudioManager.Instance:PostSoundEvent(soundID)
    end
    nextState.Enter()
  end
  
  return state
end

function SummonResultView:_CreateStateDisplaySingleItem(result)
  local state = {}
  local selfRef = self
  
  function state.Enter()
    selfRef._currState = state
    selfRef.ui.Btn_Skip:SetActive(false)
    selfRef.ui.UI_Common_Btn_Back3:SetActive(true)
    local summonItem = result.itemList[1]
    local itemCfg = DT.Item[summonItem.tid]
    local uiElement = selfRef._uiElementDict[itemCfg.Quality]
    local item = uiElement.item
    item.ui.uiNode:SetActive(true)
    item:Display(summonItem, result.awakerFragmentCount_1, function()
      selfRef:_OnClickClose()
    end)
    local soundID = CommonDefine.SummonSoundID.ShowItemDetail[itemCfg.Quality]
    if soundID then
      AudioManager.Instance:PostSoundEvent(soundID)
    end
    selfRef:CheckShareBtn(itemCfg.Quality)
    selfRef:SetCurShowItemId(summonItem.tid)
  end
  
  function state.Exit()
    selfRef:SetShareBtnStates(false)
    selfRef:Close()
    AudioManager.Instance:PostSoundEvent("SET_STATE_A_INTERFACE_AWAKING")
  end
  
  return state
end

function SummonResultView:_CreateStateOpeningVideo(result, nextState)
  local state = {}
  local selfRef = self
  
  function state.Enter()
    selfRef._currState = state
    local summonItem = result.itemList[1]
    local itemCfg = DT.Item[summonItem.tid]
    selfRef.ui.VideoMask_Black:SetActive(true)
    local openingVideoURL = OpeningVideoDict[result.highestQuality]
    selfRef.openingVideoPlayer.OpenMedia(openingVideoURL)
    selfRef.openingVideoPlayer.Play(function()
      selfRef:_ShowMaskForOneFrame(selfRef.ui.VideoMask_Black)
      local soundID = CommonDefine.SummonSoundID.OpeningVideo[result.highestQuality]
      if soundID then
        AudioManager.Instance:PostSoundEvent(soundID)
      end
      if not selfRef._skipOpeningVideo then
        local qualityVideoURL = QualityVideoDict[itemCfg.Quality]
        selfRef.qualityVideoPlayer.OpenMedia(qualityVideoURL)
      end
    end, function()
      selfRef.ui.Mainbg:SetActive(true)
      state.Exit()
    end)
  end
  
  function state.Exit(clickClose)
    selfRef.openingVideoPlayer.CloseMedia()
    selfRef.openingVideoPlayer.Hide()
    if clickClose then
      local soundID = CommonDefine.SummonSoundID.SkipOpeningVideo
      AudioManager.Instance:PostSoundEvent(soundID)
      if #result.itemList > 1 then
        UIManager.Instance:Reopen(Urls.SummonedAwakerPanel, result, selfRef._poolId)
      end
      selfRef:Close()
    else
      nextState.Enter()
    end
  end
  
  return state
end

function SummonResultView:_CreateStateDisplayItems(result)
  local state = {}
  local selfRef = self
  
  function state.Enter()
    selfRef._currState = state
    selfRef:_ShowWhiteScreen(result, function()
      selfRef:_HideWhiteScreen()
    end)
    state.cancelToken = {canceled = false}
    selfRef:_DisplayItem(result, 1, state.cancelToken, function()
      if #result.itemList > 1 then
        state.Exit()
      end
    end)
  end
  
  function state.Exit()
    state.cancelToken.canceled = true
    if #result.itemList > 1 then
      UIManager.Instance:Reopen(Urls.SummonedAwakerPanel, result, selfRef._poolId)
    end
    selfRef:Close()
  end
  
  return state
end

function SummonResultView:_ShowMaskForOneFrame(mask)
  mask:SetActive(true)
  FrameWaiter.OnNextFrame(function()
    if self.ui then
      mask:SetActive(false)
    end
  end)
end

function SummonResultView:_ShowWhiteScreen(result, onEndOfAnimation)
  local uiElement = self._uiElementDict[result.highestQuality]
  self._onEndOfWhiteScreenAnim = onEndOfAnimation
  self._whiteScreen = uiElement.whiteScreen
  self._whiteScreen:SetActive(true)
  self._whiteScreenAnimCtrl = self._whiteScreen:GetComponent(typeof(UIAnimationController))
  self._whiteScreenAnimCtrl:PlayMultiState(uiElement.whiteScreenAnimName, function()
    if self._onEndOfWhiteScreenAnim then
      self._onEndOfWhiteScreenAnim()
    end
  end, 1, false)
end

function SummonResultView:_HideWhiteScreen()
  self._onEndOfWhiteScreenAnim = nil
  if self._whiteScreenAnimCtrl then
    self._whiteScreenAnimCtrl:ClearCompleteCb()
    self._whiteScreenAnimCtrl:StopPlayableGraph()
  end
  if self._whiteScreen then
    self._whiteScreen:SetActive(false)
  end
end

function SummonResultView:_DisplayItem(result, index, cancelToken, onEndOfDisplay)
  local selfRef = self
  local summonItem = result.itemList[index]
  if self._skipOpeningVideo and not SummonUiUtils.IsShowQuickSummonItem(summonItem) then
    local nextIndex = index + 1
    while nextIndex < #result.itemList and not SummonUiUtils.IsShowQuickSummonItem(result.itemList[nextIndex]) do
      nextIndex = nextIndex + 1
    end
    if nextIndex <= #result.itemList then
      if self._lastDisplayItem then
        self._logoAnimAwaiter:Recycle()
        self._itemAnimAwaiter:Recycle()
        self._lastDisplayItem.ui.uiNode:SetActive(false)
      end
      self:_DisplayItem(result, nextIndex, cancelToken, onEndOfDisplay)
    else
      onEndOfDisplay()
    end
    return
  end
  local itemCfg = DT.Item[summonItem.tid]
  local uiElement = self._uiElementDict[itemCfg.Quality]
  if self._skipOpeningVideo then
    local qualityVideoURL = QualityVideoDict[itemCfg.Quality]
    self.qualityVideoPlayer.OpenMedia(qualityVideoURL)
  end
  self.ui.VideoMask_Mainbg:SetActive(true)
  self._logoAnimAwaiter = Awaiter.Get()
  self.qualityVideoPlayer.Play(function()
    selfRef:SetShareBtnStates(false)
    selfRef:SetCurShowItemId(summonItem.tid)
    selfRef:_ShowMaskForOneFrame(selfRef.ui.VideoMask_Mainbg)
    local logo = uiElement.logo
    logo.ui.uiNode:SetActive(true)
    logo:Display(summonItem.tid, function()
      selfRef:CheckShareBtn(itemCfg.Quality)
      logo.ui.uiNode:SetActive(false)
      selfRef._logoAnimAwaiter:SetCompleted()
    end)
    local soundID = CommonDefine.SummonSoundID.ShowQuality[itemCfg.Quality]
    if soundID then
      AudioManager.Instance:PostSoundEvent(soundID)
    end
  end, function()
    selfRef.ui.VideoMask_Mainbg:SetActive(true)
  end)
  self._itemAnimAwaiter = Awaiter.Get()
  self._logoAnimAwaiter:OnCompleted(function()
    local item = uiElement.item
    item.ui.uiNode:SetActive(true)
    item:Display(summonItem, result.awakerFragmentCount_1, function()
      selfRef._itemAnimAwaiter:SetCompleted()
    end)
    selfRef._lastDisplayItem = item
    local soundID = CommonDefine.SummonSoundID.ShowItemDetail[itemCfg.Quality]
    if soundID then
      AudioManager.Instance:PostSoundEvent(soundID)
    end
    if not selfRef._skipOpeningVideo and index < #result.itemList then
      local nextSummonItem = result.itemList[index + 1]
      local nextItemCfg = DT.Item[nextSummonItem.tid]
      local qualityVideoURL = QualityVideoDict[nextItemCfg.Quality]
      selfRef.qualityVideoPlayer.OpenMedia(qualityVideoURL)
    end
  end)
  self._itemAnimAwaiter:OnCompleted(function()
    selfRef._logoAnimAwaiter:Recycle()
    selfRef._itemAnimAwaiter:Recycle()
    if not cancelToken.canceled then
      if index < #result.itemList then
        index = index + 1
        if selfRef._lastDisplayItem then
          selfRef._lastDisplayItem.ui.uiNode:SetActive(false)
        end
        selfRef:_DisplayItem(result, index, cancelToken, onEndOfDisplay)
      else
        onEndOfDisplay()
      end
    end
  end)
end

function SummonResultView:_OnClickClose()
  ShortCutKeyManager.Instance:UnRegister("ESC", System.fn(self, self._OnClickClose))
  if self._currState then
    self._currState.Exit(true)
  else
    self:Close()
  end
end

function SummonResultView:Close()
  if self._onClose then
    self._onClose()
  end
  SummonDataUtils.SetSummonGainShowList({})
  Super.Close(self)
end

function SummonResultView:_RecycleAwaiters()
  if self._singleOpeningVideoAwaiter then
    self._singleOpeningVideoAwaiter:Recycle()
    self._singleOpeningVideoAwaiter = nil
  end
  if self._logoAnimAwaiter then
    self._logoAnimAwaiter:Recycle()
    self._logoAnimAwaiter = nil
  end
  if self._itemAnimAwaiter then
    self._itemAnimAwaiter:Recycle()
    self._itemAnimAwaiter = nil
  end
  if self._videoPrepareDoneAwaiter then
    self._videoPrepareDoneAwaiter:Recycle()
    self._videoPrepareDoneAwaiter = nil
  end
end

function SummonResultView:SetShareBtnStates(bShow)
  if self._shareCom then
    self._shareCom:SetVisible(bShow and self._poolId ~= nil)
  end
end

function SummonResultView:CheckShareBtn(quality)
  local bShow = false
  local list = DT.GetOriginalConstant("ShareBtnStates")
  for _, v in ipairs(list) do
    if v == quality then
      bShow = true
      break
    end
  end
  self:SetShareBtnStates(bShow)
end

function SummonResultView:SetVisibleAboutShare(bShow)
  local itemCfg = DT.Item[self._curDisPlayItemId]
  local uiElement = self._uiElementDict[itemCfg.Quality]
  uiElement.item:SetExtraItemListStates(bShow)
  self._shareCom:SetVisible(bShow)
  self.ui.Btn_Skip:SetActive(bShow and not self._isSingleSummon)
  self.ui.UI_Common_Btn_Back3:SetActive(bShow and self._isSingleSummon)
end

function SummonResultView:ShowSharePanel()
  self:SetVisibleAboutShare(false)
  
  local function afterCall()
    self:SetVisibleAboutShare(true)
  end
  
  SdkMgr.Instance:GetShare():OpenShareSummonPanel(self._curDisPlayItemId, nil, afterCall, self._poolId)
end

function SummonResultView:_CreateShareBtnCom()
  if SteamSdk.Instance:IsSteam() or ApplicationUtils.IsWindowsOrEditor() then
    self.ui.Btn_Share:SetActive(false)
    return
  end
  self._shareCom = self:AddViewComponent(self.ui.Btn_Share, UICompShareBtnCom, System.fn(self, self.ShowSharePanel), "Image_Bg")
  if not self._poolId then
    self.ui.Btn_Share:SetActive(false)
  end
end

function SummonResultView:SetCurShowItemId(itemId)
  self._curDisPlayItemId = itemId
end

return SummonResultView
