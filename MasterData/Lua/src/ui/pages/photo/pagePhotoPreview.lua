local this = class("pagePhotoPreview", G_UIPageBase)
local _dropTpl = L_GameTpl:getDropTpl()
local EShareType = {
  Photo = 0,
  Activity = 1,
  Gacha = 2
}
local firstSharedActSign = "HasSharedAct_"
local ShareTypeToProtoType = {
  [EShareType.Photo] = 1,
  [EShareType.Activity] = 3,
  [EShareType.Gacha] = 4
}
local SHARE_JPG_QUALITY = 90
local SAVE_SHARE_CHANNEL = 0
local tipsTime = 3

function this.bind()
  return {
    active_imgPhotoGraph = true,
    active_imgVideo = false,
    activeImgPreview = false,
    activeMoviePreview = false,
    activeShowInfo = false,
    activeShowLogo = false,
    activeLogo = true,
    activeInfo = false,
    txt_playerName = "",
    txt_playerLevel = "",
    activeEdit = false,
    img_playerHead = "",
    active_ActShareGroup = false,
    img_ActShareQR = "",
    active_txt_actShareTip = false,
    active_firstShare = false,
    txt_firstShare = "",
    img_firstShareReward = "",
    txt_firstShareRewardAmount = ""
  }
end

function this.methods()
  return {
    onClick_close = function(self)
      self:onClickClose()
    end,
    onClick_save = function(self)
      if self.rt then
        self:saveTexture()
      elseif not string.isEmpty(self.moviePath) then
        self:saveMovie()
      end
      if self.ShareType == EShareType.Activity then
        C_PlayerPrefsUtility.SetInt(self.ActHasSharedKey, 1)
      end
      if C_AppConfigManager.IsPcPlatformForUI then
        local enumKey = self.rt and CS.MJUnionSDK.MJSDKManager.ShareEnum.Image or CS.MJUnionSDK.MJSDKManager.ShareEnum.Video
        self:_doShare(SAVE_SHARE_CHANNEL, enumKey)
        self:_requestShareFirstReward()
      end
    end,
    onClick_edit = function(self)
      L_UI:open("pagePhotoEdit", {
        tex = self.tex,
        onEditComplete = handler(self, self.onEditComplete)
      })
    end,
    onValueChange_togInfo = function(self, isOn)
      self.m_savePath = ""
      self:showPlayerInfo(isOn)
    end,
    onValueChange_togLogo = function(self, isOn)
      self.m_savePath = ""
      self:showLogo(isOn)
    end
  }
end

function this:onClickClose()
  if self.ShareType == EShareType.Activity then
    local hasShared = C_PlayerPrefsUtility.GetInt(self.ActHasSharedKey)
    if hasShared ~= nil and hasShared == 1 then
      self:RequestActShareReward()
    end
  end
  L_UI:close(self.pageName)
end

function this:onTopBarRefresh()
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(handler(self, self.onClickClose))
end

function this:preOpen(options)
  if options.openCallback then
    options.openCallback()
  end
  self.bindComponents.blur.enabled = true
  self.saveFlags = {}
  self.rt = options.rt
  self.moviePath = options.moviePath
  self.isFullScreen = options.isFullScreen
  self.lastScreenWidth = C_Screen.width
  self.lastScreenHeight = C_Screen.height
  self.ShareType = options.ShareType
  self.ShareActId = options.ShareActId
  self.ShareGachaId = options.ShareGachaId
  if self.ShareType == nil then
    self.ShareType = EShareType.Photo
  end
  local shares
  local isPhoto = false
  self.m_savePath = ""
  self.m_saveHideQRCode = nil
  self.m_saving = false
  if self.rt then
    isPhoto = true
    local temp = self.rt:ToTexture2D()
    local ratio = temp.width / temp.height
    if 2.3333333333333335 < ratio then
      self.tex = C_CameraCaptureUtil.CropTextureToRatio(temp, 21, 9)
      temp:ReleaseTexture()
    else
      self.tex = temp
    end
    C_CameraCaptureUtil.SetAlphaOne(self.tex)
    self.bind.activeEdit = not options.isPhotoTask
    self:showImg()
    self.bind.activeShowInfo = not options.isPhotoTask
    self.bind.activeShowLogo = not options.isPhotoTask
    self:fitPhotoSize()
    C_UIMgr.changeAudioState(self.pageName, "")
    L_PhotoManager:sendEvent(L_PhotoManager.event.photoCaptureFinish)
    if C_AppConfigManager.Platform == C_EAppPlatform.Harmony then
      C_MJSDKManager.GetShareList(CS.MJUnionSDK.MJSDKManager.ShareEnum.Image, function(result)
        self:_onShareListReady(result, isPhoto)
      end)
      return
    end
    shares = C_MJSDKManager.GetShareList(CS.MJUnionSDK.MJSDKManager.ShareEnum.Image)
  elseif not string.isEmpty(self.moviePath) then
    self.bind.activeEdit = false
    self.bind.activeShowInfo = false
    self.bind.activeShowLogo = false
    self:showMovie()
    C_UIMgr.changeAudioState(self.pageName, "PlayBack")
    if C_AppConfigManager.Platform == C_EAppPlatform.Harmony then
      C_MJSDKManager.GetShareList(CS.MJUnionSDK.MJSDKManager.ShareEnum.Video, function(result)
        self:_onShareListReady(result, isPhoto)
      end)
      return
    end
    shares = C_MJSDKManager.GetShareList(CS.MJUnionSDK.MJSDKManager.ShareEnum.Video)
  end
  self:_onShareListReady(shares, isPhoto)
end

function this:InitActShareContent(isPhoto)
  self.ActHasSharedKey = ""
  if self.ShareType == EShareType.Activity then
    local playerUid = L_PlayerStore:getPlayerId()
    self.ActHasSharedKey = string.concat(tostring(playerUid), "_", firstSharedActSign, tostring(self.ShareActId))
    self.bind.active_ActShareGroup = true
    local tpl = L_GameTpl:getGameEventsTpl()
    local config = tpl:getTplById(self.ShareActId)
    if config then
      self.bind.img_ActShareQR = config.eventShareQR
    end
    self.showActShareTip = true
    self:refreshActShareTip()
    if C_AppConfigManager.IsMobilePlatformForUI and self:isFirstShareRewardAvailable(isPhoto) then
      self.bind.active_txt_actShareTip = false
    end
  else
    self.showActShareTip = false
    self.bind.active_ActShareGroup = false
    self.bind.active_txt_actShareTip = false
  end
end

function this:refreshActShareTip()
  if self.ShareType ~= EShareType.Activity then
    self.bind.active_txt_actShareTip = false
    return
  end
  local gameEventData = L_GameEventStore:getGameEventData(self.ShareActId)
  self.bind.active_txt_actShareTip = gameEventData ~= nil and not gameEventData:CheckHasGetShareReward()
end

function this:isFirstShareRewardAvailable(isPhoto)
  if CS.Lens.Gameplay.UI.GameEventStore.GetStore():GetFirstShareRewardType() ~= 0 then
    return false
  end
  if not isPhoto and C_AppConfigManager.IsMobilePlatformForUI then
    return false
  end
  return true
end

function this:_onShareListReady(shares, isPhoto)
  if self.isFullScreen then
  end
  local tpl = L_GameTpl:getAppLinkTpl()
  local matches = {}
  if CS.UnityEngine.Application.isEditor then
    matches = tpl:getAllTpl(isPhoto)
  else
    matches = {}
    if shares then
      for i = 1, shares.Count do
        local config = tpl:tryGetTplById(shares[i - 1], isPhoto)
        if config then
          table.insert(matches, config)
        end
      end
    end
  end
  if isPhoto then
    table.sort(matches, function(a, b)
      return a.appSort < b.appSort
    end)
  else
    table.sort(matches, function(a, b)
      return a.appSortMoive < b.appSortMoive
    end)
  end
  self:initShareButtons(matches, isPhoto)
  self:InitActShareContent(isPhoto)
  self:initFirstShareRewardView(isPhoto)
end

function this:show()
  if self.isFullScreen then
  end
end

function this:update()
  local screenWidth = C_Screen.width
  local screenHeight = C_Screen.height
  if self.lastScreenWidth == screenWidth and self.lastScreenHeight == screenHeight then
    return
  end
  self.lastScreenWidth = screenWidth
  self.lastScreenHeight = screenHeight
  FrameScheduler.add(function()
    if self.isBind and self.tex then
      self:fitPhotoSize()
    end
  end, 1)
end

function this:showImg()
  self.bindComponents.imgPreview.texture = self.tex
  self.bind.activeImgPreview = true
  self.bind.active_imgPhotoGraph = true
  self.bind.active_imgVideo = false
  local mat = C_UnityObject.Instantiate(self.bindComponents.imgPreview.material)
  mat:EnableKeyword("FIX_TO_GAMMA")
  self.bindComponents.imgPreview.material = mat
  self.mat = mat
end

function this:initShareButtons(matches, isPhoto)
  local len = #matches
  local btn_share = self.bindComponents.btn_share
  local gamepadLoc = self.bindComponents.gamepadLoc
  if len < 1 then
    btn_share.gameObject:SetActive(false)
    gamepadLoc.gameObject:SetActive(false)
  else
    local p = btn_share.transform.parent
    local type_img = typeof(C_LImage)
    local shareBtns = {}
    local enumKey = isPhoto and CS.MJUnionSDK.MJSDKManager.ShareEnum.Image or CS.MJUnionSDK.MJSDKManager.ShareEnum.Video
    for i = 1, len do
      local config = matches[i]
      local btn = i == len and btn_share or C_GameObject.Instantiate(btn_share, p)
      local img = btn:GetComponentInChildren(type_img)
      img:LoadSprite(config.appIcon)
      btn.name = "share_button_" .. tostring(config.appId)
      btn.onClick:AddListener(function()
        local hideQRCode = not config.QRCodeEnabled
        local needPrepare = not self.m_savePath or self.m_savePath == "" or isPhoto and self.m_saveHideQRCode ~= hideQRCode
        if needPrepare then
          if isPhoto then
            self:prepareShareFile(function()
              self:_doShare(config.appId, enumKey)
            end, hideQRCode)
          else
            self:saveMovie(function()
              self:_doShare(config.appId, enumKey)
            end)
          end
          return
        end
        self:_doShare(config.appId, enumKey)
      end)
      if i == len then
        btn.transform:SetAsLastSibling()
      end
      shareBtns[i] = btn
    end
    self.m_shareBtns = shareBtns
  end
end

function this:_doShare(channelId, enumKey)
  local isPlayerInfo = self.bind.activeInfo and 1 or 2
  if self.ShareType == EShareType.Photo then
    CS.Lens.Gameplay.Managers.ShareManager.Share(channelId, enumKey, "", "", self.m_savePath, isPlayerInfo)
  elseif self.ShareType == EShareType.Activity then
    CS.Lens.Gameplay.Managers.ShareManager.ShareActivity(self.ShareActId, channelId, enumKey, "", "", self.m_savePath, isPlayerInfo)
    C_PlayerPrefsUtility.SetInt(self.ActHasSharedKey, 1)
  elseif self.ShareType == EShareType.Gacha then
    CS.Lens.Gameplay.Managers.ShareManager.ShareGacha(self.ShareGachaId, channelId, enumKey, "", "", self.m_savePath, isPlayerInfo)
  end
  if channelId == SAVE_SHARE_CHANNEL then
    return
  end
  self._pendingShareResume = true
  self:_listenAppResume()
end

function this:saveTexture(completeCallback, hideQRCode)
  if self.m_saving then
    return
  end
  self.m_saving = true
  local dir = CS.System.IO.Path.Combine(CS.UnityEngine.Application.persistentDataPath, "PHOTO_TEMP")
  local timeStr = CS.System.DateTime.Now:ToString("yyMMddHHmmss")
  local path = string.format("%s/photo_%s.png", dir, timeStr)
  local texture
  
  local function callback(succ, galleryPath)
    self.m_saving = false
    if not self.isBind then
      return
    end
    printf(string.format("image share result :%s , galleryPath:%s", succ, galleryPath))
    if succ then
      if C_AppConfigManager.IsMobilePlatformForUI then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_photo_address_mobile"))
      elseif L_PhotoManager.useHighResolution then
        L_FlyMsgManager:showNormalMsgByKey("notice_pagePhotoPreview_hero_01", {
          [0] = galleryPath or ""
        }, tipsTime)
      else
        L_FlyMsgManager:showNormalMsgByKey("notice_photo_address", {
          [0] = galleryPath or ""
        }, tipsTime)
      end
      if completeCallback then
        completeCallback(texture, dir, timeStr)
      end
    else
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("residual_code_pagephotopreview_02"))
      printf("拍照保存失败" .. (galleryPath or ""))
    end
  end
  
  printf(string.format("image share path : %s", path))
  if self.bind.activeInfo or self.bind.activeLogo or not hideQRCode then
    texture = self:saveWithRt(hideQRCode)
  else
    texture = self.tex
  end
  C_PhotoManager.SaveTexture2DToGallery(texture, path, callback)
end

function this:releaseCaptureTex()
  if self.captureTex then
    self.captureTex:ReleaseTexture()
    self.captureTex = nil
  end
end

function this:prepareShareFile(completeCallback, hideQRCode)
  self:saveTexture(function(texture, dir, timeStr)
    local jpgPath = string.format("%s/photo_%s.jpg", dir, timeStr)
    if not C_PhotoManager.SaveTexture2DToLocalJpg(texture, jpgPath, SHARE_JPG_QUALITY) then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("residual_code_pagephotopreview_02"))
      printf("分享jpg生成失败: " .. jpgPath)
      return
    end
    printf(string.format("image share jpg path : %s", jpgPath))
    self.m_savePath = jpgPath
    self.m_saveHideQRCode = hideQRCode
    if completeCallback then
      completeCallback()
    end
  end, hideQRCode)
end

function this:showMovie()
  self.bind.activeMoviePreview = true
  self.bind.active_imgPhotoGraph = false
  self.bind.active_imgVideo = true
  self.bindComponents.moviePlayer:PlayMovieByPath(self.moviePath, true)
  if C_AppConfigManager.Platform == C_EAppPlatform.IOS then
    local mat = C_UnityObject.Instantiate(self.bindComponents.VideoDisplay.material)
    mat:EnableKeyword("FIX_TO_GAMMA")
    self.bindComponents.VideoDisplay.material = mat
    self.mat = mat
  end
end

function this:saveMovie(callback)
  printf(string.format("movie share path : %s", self.moviePath))
  local path = "movie" .. CS.System.DateTime.Now:ToString("yyMMddHHmmss")
  C_PhotoManager.SaveVideoToGallery(self.moviePath, path, function(succ, galleryPath)
    printf(string.format("movie share result :%s , galleryPath:%s", succ, galleryPath))
    if succ then
      if C_AppConfigManager.IsMobilePlatformForUI then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_video_mobile_address"))
      else
        L_FlyMsgManager:showNormalMsgByKey("notice_video_pc_address", {
          [0] = galleryPath or ""
        }, tipsTime)
      end
      self.m_savePath = self.moviePath
      if callback then
        callback()
      end
    else
      L_FlyMsgManager:showNormalMsgByKey("residual_code_pagephotopreview_02")
    end
  end)
end

function this:_listenAppResume()
  if self._appResumeHandler then
    return
  end
  self._appResumeHandler = handler(self, self._onAppResumed)
  C_WorldEvent.instance:Listen(C_EWorldEvent.OnApplicationResumed, self._appResumeHandler)
end

function this:_onAppResumed()
  if not self._pendingShareResume then
    return
  end
  self._pendingShareResume = false
  self:_cancelAppResume()
  self:_requestShareFirstReward()
end

function this:_cancelAppResume()
  if self._appResumeHandler then
    C_WorldEvent.instance:Cancel(C_EWorldEvent.OnApplicationResumed, self._appResumeHandler)
    self._appResumeHandler = nil
  end
  self._pendingShareResume = false
end

function this:close()
  self:_cancelAppResume()
  if self.rt then
    L_PhotoManager:releaseCaptureRT(self.rt)
    self.rt = nil
  end
  if self.tex then
    self.tex:ReleaseTexture()
    self.tex = nil
  end
  if self.texCache then
    C_PhotoManager.ReleaseTexture(self.texCache)
    self.texCache = nil
  end
  if self.mat then
    C_UnityObject.Destroy(self.mat)
    self.mat = nil
  end
  if self.captureTex then
    self.captureTex:ReleaseTexture()
    self.captureTex = nil
  end
  if self.m_shareBtns then
    for i = 1, #self.m_shareBtns do
      self.m_shareBtns[i].onClick:RemoveAllListeners()
    end
    self.m_shareBtns = nil
  end
end

function this:fitPhotoSize()
  local width = self.tex.width
  local height = self.tex.height
  local containerSize = self.bindComponents.imgContainer.rect.size
  local ratio = width / height
  local targetWidth, targetHeight
  if ratio < containerSize.x / containerSize.y then
    targetHeight = containerSize.y
    targetWidth = targetHeight * ratio
  else
    targetWidth = containerSize.x
    targetHeight = targetWidth / ratio
  end
  local size = C_Vector2(targetWidth, targetHeight)
  self.bindComponents.imgRect.sizeDelta = size
  if targetWidth < targetHeight then
    local logoScale = targetWidth / targetHeight
    logoScale = math.max(0.5, logoScale)
    self.bindComponents.logoRect.localScale = C_Vector3(logoScale, logoScale, 1)
    self.bindComponents.playerInfoRect.localScale = C_Vector3(logoScale, logoScale, 1)
  else
    self.bindComponents.logoRect.localScale = C_Vector3(1, 1, 1)
    self.bindComponents.playerInfoRect.localScale = C_Vector3(1, 1, 1)
  end
end

function this:showLogo(isOn)
  self.bind.activeLogo = isOn
end

function this:showPlayerInfo(isOn)
  self.bind.activeInfo = isOn
  if isOn then
    self:initPlayerInfo()
  end
end

function this:initPlayerInfo()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  L_PlayerDisplayStore:loadHeadPic(baseInfo, function(iconStr, tex)
    if not self.isBind then
      if tex ~= nil then
        C_PhotoManager.ReleaseTexture(tex)
      end
      return
    end
    if iconStr then
      self.bind.img_playerHead = iconStr
    elseif tex and not self:setHeadSprite(tex) then
      C_PhotoManager.ReleaseTexture(tex)
    end
  end)
  self.bind.txt_playerName = L_PlayerStore:getPlayerName()
  local playerUid = L_PlayerStore:getPlayerId()
  self.bind.txt_playerLevel = "UID:" .. tostring(L_PlayerManager:EncodePlayerUid(playerUid))
end

function this:setHeadSprite(tex)
  if self.texCache then
    C_PhotoManager.ReleaseTexture(self.texCache)
    self.texCache = nil
  end
  if self.bindComponents.img_texIconHeroS ~= nil and tex ~= nil then
    self.bind.img_playerHead = ""
    local rect = C_Rect(0, 0, tex.width, tex.height)
    local pivot = C_Vector2.one * 0.5
    self.bindComponents.img_texIconHeroS.sprite = Unity.Sprite.Create(tex, rect, pivot)
    self.texCache = tex
    return true
  end
  return false
end

function this:initCaptureCanvas()
  local canvas = L_ResPool:syncGameObject("Program/UIScene/pre_UICaptureCanvas.prefab", C_LuaUtility.GetRootNode())
  self.captureCanvas = canvas
  L_Vector3.setPos(canvas.transform, C_UIMgr.SceneLoadDefaultPosition)
  local cam = canvas.transform:Find("UICaptureCamera"):GetComponent(typeof(CS.UnityEngine.Camera))
  self.cam = cam
end

function this:copyRoot()
  local targetSize = C_Vector2(self.tex.width, self.tex.height)
  local curSize = self.bindComponents.imgRect.sizeDelta
  local scale = C_Vector3(targetSize.x / curSize.x, targetSize.y / curSize.y, 1)
  local newRoot = CS.Lens.Framework.AzurAssets.Instantiate(self.bindComponents.imgPreview.gameObject, false, self.captureCanvas.transform).Result
  newRoot.transform.localPosition = C_Vector3.zero
  newRoot.transform.localScale = scale
end

function this:openFirshShareReward(itemType, itemId, itemNum)
  self.bind.active_firstShare = false
  if self.ShareType == EShareType.Activity then
    self:refreshActShareTip()
  end
  L_UI:open("pageReward", {
    itemList = {
      {
        itemType = itemType,
        itemId = itemId,
        itemNum = itemNum
      }
    }
  }, nil, true)
end

function this:initFirstShareRewardView(isPhoto)
  if not self:isFirstShareRewardAvailable(isPhoto) then
    return
  end
  self.bind.active_firstShare = true
  if C_AppConfigManager.IsMobilePlatformForUI then
    self.bind.txt_firstShare = L_WordsTpl:getValue("ui_share_bubble_reward_mobile")
  else
    self.bind.txt_firstShare = L_WordsTpl:getValue("ui_share_bubble_reward_other")
  end
  local dropConf = self:getFirstRewardItemConfig()
  if dropConf[1] ~= nil then
    local conf = L_ItemTplManager:getItemConfig(_dropTpl:getType(dropConf[1]), _dropTpl:getItemId(dropConf[1]))
    if conf ~= nil then
      self.bind.img_firstShareReward = conf.icon
    end
    self.bind.txt_firstShareRewardAmount = string.format("×%s", _dropTpl:getNum(dropConf[1]))
  end
end

function this:getFirstRewardItemConfig()
  local shareRewardId = 1
  local configTable = CS.Azur.Gameplay.Table.TDShareRewardTable.GetData(shareRewardId)
  return _dropTpl:getTpl(configTable.shareDrop)
end

function this:saveWithRt(hideQRCode)
  if self.ShareType == EShareType.Activity and hideQRCode then
    self.bind.active_ActShareGroup = false
  end
  self:initCaptureCanvas()
  self:copyRoot()
  local camRt = L_PhotoManager:newCaptureRT(self.tex.width, self.tex.height)
  Unity.Rendering.Azur._2D.Utilities.ScreenCaptureHelper.RegistCaptureCamera(self.cam)
  self.cam.targetTexture = camRt
  self.cam:Render()
  if self.captureTex then
    self.captureTex:ReleaseTexture()
  end
  self.captureTex = C_CameraCaptureUtil.GetTextureFromRT(self.cam.targetTexture)
  self.cam.targetTexture = nil
  Unity.Rendering.Azur._2D.Utilities.ScreenCaptureHelper.UnregistCaptureCamera(self.cam)
  C_CameraCaptureUtil.SetAlphaOne(self.captureTex)
  if self.captureCanvas then
    C_BoundGameObject.Destroy(self.captureCanvas)
  end
  L_PhotoManager:releaseCaptureRT(camRt)
  if self.ShareType == EShareType.Activity then
    self.bind.active_ActShareGroup = true
  end
  return self.captureTex
end

function this:addSaveFlag()
  local f = self:getSaveFlag()
  if f then
    self.saveFlags[f] = true
  end
end

function this:getSaveFlag()
  local f
  local isPlayerInfo = self.bind.activeInfo
  local isLogo = self.bind.activeLogo
  if isPlayerInfo and isLogo then
    f = 3
  elseif not isPlayerInfo and not isLogo then
    f = 0
  elseif isPlayerInfo then
    f = 1
  elseif isLogo then
    f = 2
  end
  if f then
    return f
  end
end

function this:onEditComplete(tex)
  if self.tex then
    self.tex:ReleaseTexture()
    self.tex = nil
  end
  self.tex = tex
  self.bindComponents.imgPreview.texture = self.tex
  self:fitPhotoSize()
  self.m_savePath = ""
  self.saveFlags = {}
end

function this:RequestActShareReward()
  local gameEventData = L_GameEventStore:getGameEventData(self.ShareActId)
  L_GameEventStore:req_CSProtoActivityRewardAppShare(self.ShareActId, function(data)
  end)
end

function this:_requestShareFirstReward()
  local protoShareType = ShareTypeToProtoType[self.ShareType]
  if not protoShareType then
    return
  end
  CS.Lens.Gameplay.UI.GameEventStore.GetStore():Req_ShareFirstReward(protoShareType, function(errCode, rspData)
    if not self.isBind then
      return
    end
    self:_onShareFirstRewardResponse(errCode, rspData)
  end)
end

function this:_onShareFirstRewardResponse(errCode, rspData)
  if errCode ~= L_Const.errorCode.ErrCodeSucc or rspData == nil or rspData.rewards == nil or rspData.rewards.Count == 0 then
    return
  end
  local reward = rspData.rewards[0]
  self:openFirshShareReward(reward.itemtype, reward.itemid, reward.itemnum)
end

return this
