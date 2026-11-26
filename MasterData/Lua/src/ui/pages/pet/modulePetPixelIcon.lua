local this = class("modulePetPixelIcon", G_UIModuleBase)
local MaxFrame = 8
local IconPath = "UI/Icon/PetPixelIcon/tex_icon_pet_%s_%d.png"
local IconPathNew = "UI/Icon/PetPixelIcon/tex_icon_pet_%s_{0}.png"
local GifPath = "UI/Texture/PetPixelIcon/tex_icon_pet_%s_%d.png"
local GifPathNew = "UI/Texture/PetPixelIcon/tex_icon_pet_%s_{0}.png"
local BasePath = "UI/Texture/PetPixelBase/tex_bg_pixelbase_%s.png"
local _petGradeTpl = L_GameTpl:getPetGradeTpl()
local _petTalentTpl = L_GameTpl:getPetTalentTpl()
local _petTpl = L_GameTpl:getPetTpl()
local _gameConstTpl = L_GameTpl:getGameConstTpl()

function this.bind()
  return {
    active_baseShadow = false,
    img_base = nil,
    base_outline_starUnselect = false,
    base_outline = false,
    color_base = C_Color(1, 1, 1, 1),
    img_base_outline = nil,
    selectRoot = false,
    imgTransActive = true,
    modulesPetFlashEft = {
      type = "toggleModule",
      modulePetFlashEft = {
        moduleName = "pages/pet/modulePetFlashEft",
        assetName = "UI/Pages/Pet/modulePetFlashEft"
      },
      modulePetFlashColorEft = {
        moduleName = "pages/pet/modulePetFlashEft",
        assetName = "UI/Pages/Pet/modulePetFlashColorEft"
      },
      modulePetColorEft = {
        moduleName = "pages/pet/modulePetFlashEft",
        assetName = "UI/Pages/Pet/modulePetColorEft"
      }
    },
    togglePetFlashEft = "",
    active_img_glow_petUseItemEffect = false,
    modulePetFrame = {
      type = "toggleModule",
      modulePetFrame = {
        moduleName = "pages/pet/modulePetPixelPropertyFrame",
        assetName = "UI/Pages/Pet/modulePetPixelPropertyFrame"
      }
    },
    togglePetFrame = "",
    active_annoy = false
  }
end

function this.methods()
  return {
    modulePetFrame = {
      modulePetFrame = {
        finishedPlaying = function(self)
          self.isPlayingEffect = false
        end
      }
    }
  }
end

function this:open()
  self.isGray = false
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet, self)
  self.imgGlowMaterial = C_UnityObject.Instantiate(self.bindComponents.img_glow_petUseItemEffect.material)
  self.frameCountHasPlayed2AlphaOfImgGlow = {
    [1] = 0.25,
    [2] = 0.5,
    [3] = 1
  }
  self.frontFrameImageGo = self.bindComponents.frameImage_front_petUseItemEffect.gameObject
  self._frontFrameImage = nil
  self.backFrameImageGo = self.bindComponents.frameImage_back_petUseItemEffect.gameObject
  self._backFrameImage = nil
  self._initFrameIcon = nil
  self._matBaseNormal = self.bindComponents.img_base_outline.material
  self._matIconNormal = self.bindComponents.img_icon_outline.material
  self._selectRootMatState = nil
end

function this:getOrCreateFrontFrameImage()
  if self._frontFrameImage and not L_CommonUtil.isNull(self._frontFrameImage) then
    return self._frontFrameImage
  end
  local go = self.frontFrameImageGo
  if not go then
    return nil
  end
  local comp = go:AddComponent(typeof(CS.Lens.Framework.UI.LFrameAnimImage))
  comp.frameCountPerRow = 1
  comp.frameCountPerCol = 1
  comp.frameCount = 1
  comp.frameAnimFps = 10
  comp.frameAnimParamsComplete = false
  comp.frameSelectCount = 0
  comp.bleedingRatio = 0.01
  comp.raycastTarget = true
  comp.color = CS.UnityEngine.Color(1, 1, 1, 0)
  self._frontFrameImage = comp
  return comp
end

function this:getOrCreateBackFrameImage()
  if self._backFrameImage and not L_CommonUtil.isNull(self._backFrameImage) then
    return self._backFrameImage
  end
  local go = self.backFrameImageGo
  if not go then
    return nil
  end
  local comp = go:AddComponent(typeof(CS.Lens.Framework.UI.LFrameAnimImage))
  comp.frameCountPerRow = 1
  comp.frameCountPerCol = 1
  comp.frameCount = 1
  comp.frameAnimFps = 10
  comp.frameAnimParamsComplete = false
  comp.frameSelectCount = 0
  comp.bleedingRatio = 0.01
  comp.raycastTarget = true
  comp.color = CS.UnityEngine.Color(1, 1, 1, 0)
  self._backFrameImage = comp
  return comp
end

function this:refresh()
  if self.bind.isLongTap ~= true then
    self:setIconAlpha(1)
  end
end

function this:hide()
  if self.isPlayingEffect then
    self:closePetFeedItemEffect()
    if self.bind.togglePetFrame ~= nil then
      self.modules.modulePetFrame.modulePetFrame:closePetFeedItemEffect()
    end
  end
end

function this:close()
  self.isGray = false
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet)
  self:clearTimer()
  self:stopTimer("playGif")
  self:setStarColorActive(false)
  if self.imgGlowMaterial then
    C_UnityObject.Destroy(self.imgGlowMaterial)
    self.imgGlowMaterial = nil
  end
end

function this:setPetInfo(info)
  self.petShowInfo = info
  self:refreshView()
end

function this:setGuid(guid, autoPlay, petData, displayInfo)
  if tostring(self.bind.guid or "") ~= tostring(guid or "") then
    self._isPixelGifPlaying = false
  end
  self.bind.guid = guid
  self.bind.autoPlay = autoPlay
  self._refreshPetData = petData
  self._refreshPetDisplayInfo = displayInfo
  self:refreshView()
  self._refreshPetData = nil
  self._refreshPetDisplayInfo = nil
end

function this:setConfigId(configId, autoPlay, isSpecial, isStarColor, isFlash)
  self.bind.configId = configId
  self.bind.autoPlay = autoPlay
  self:refreshPreviewPet(isSpecial, isStarColor, isFlash)
end

function this:outLineShow(isShow)
  self:setSelectRootActive(isShow)
  if isShow then
    local iconPath = self._iconPathFrame1 or string.format(IconPath, self._defaultPixelId, 1)
    local gifPath = self._gifPathFrame1 or string.format(GifPath, self._defaultPixelId, 1)
    if self._lastOutlineIconPath ~= iconPath or self._lastOutlineGifPath ~= gifPath then
      self.bindComponents.img_icon:LoadSprite(iconPath)
      self.bindComponents.img_icon_outline:LoadSprite(gifPath, false)
      self._lastOutlineIconPath = iconPath
      self._lastOutlineGifPath = gifPath
    end
  else
    self._lastOutlineIconPath = nil
    self._lastOutlineGifPath = nil
  end
end

function this:playPixelGif()
  self._isPixelGifPlaying = true
  self.bindComponents.img_base_outline:LoadSprite(self.basePath, false)
  if not self.isInitFrameIcon then
    local expectedFrameIcon = self._initFrameIcon
    local iconPath = self._iconPathNew or string.format(IconPathNew, self._defaultPixelId)
    local gifPath = self._gifPathNew or string.format(GifPathNew, self._defaultPixelId)
    self.bindComponents.img_icon:SetSprites(iconPath, MaxFrame, function()
      if not (self.isBind and self.bindComponents and self._isPixelGifPlaying) or self._initFrameIcon ~= expectedFrameIcon then
        return
      end
      self.bindComponents.img_icon_outline:SetSprites(gifPath, MaxFrame, function()
        if not (self.isBind and self.bindComponents and self._isPixelGifPlaying) or self._initFrameIcon ~= expectedFrameIcon then
          return
        end
        self:_DoPlayGift()
      end)
    end)
    self.isInitFrameIcon = true
  else
    self:_DoPlayGift()
  end
end

function this:stopPixelGif()
  self._isPixelGifPlaying = false
  self:stopTimer("playGif")
  self.bindComponents.img_icon:ResetFrame()
  self.bindComponents.img_icon_outline:ResetFrame()
  self:setSelectRootActive(false)
end

function this:getIsInitFrameIcon()
  return self.isInitFrameIcon
end

function this:setIconAlpha(alpha)
  self.bindComponents.img_icon.color = C_Color(1, 1, 1, alpha)
end

function this:setIconBlack(isBlack)
  if isBlack then
    self:setSelectRootActive(true)
    self.bind.imgTransActive = false
    self.bindComponents.img_icon_outline.color = C_Color(0.2549, 0.2588, 0.2352, 1)
    self.bind.color_base = C_Color(0.2549, 0.2588, 0.2352, 0.6)
  else
    self:setSelectRootActive(false)
    self.bind.imgTransActive = true
    self.bindComponents.img_icon_outline.color = C_Color(1, 1, 1, 1)
    self.bind.color_base = C_Color(1, 1, 1, 1)
  end
end

function this:setGray(isGray)
  self.bindComponents.img_icon:SetGray(isGray)
  self.isGray = isGray
end

function this:setIconBlack2(isBlack, hasOutline)
  if isBlack then
    self:setSelectRootActive(true)
    self.bind.imgTransActive = false
    self.bindComponents.img_icon_outline.color = C_Color(0.058823529411764705, 0.10196078431372549, 0.14901960784313725, 1)
    self.bind.color_base = C_Color(0.058823529411764705, 0.10196078431372549, 0.14901960784313725, 1)
  else
    self:setSelectRootActive(false)
    self.bind.imgTransActive = true
    self.bindComponents.img_icon_outline.color = C_Color(1, 1, 1, 1)
    self.bind.color_base = C_Color(1, 1, 1, 1)
  end
end

function this:SetAnnoyActive(active)
  self.bind.active_annoy = active
end

function this:setImgTranScale(scale)
  if self.bindComponents.imgTrans then
    L_Vector3.setSize(self.bindComponents.imgTrans, scale)
  end
end

function this:setStarColorActive(isStarColorPet)
  self._isStarColorPet = isStarColorPet == true
  self:setSelectRootActive(self._isSelectRootShow)
end

function this:_applySelectRootMaterial()
  local sel = self._isSelectRootShow == true
  local star = false
  local state = 1
  if star then
    state = sel and 2 or 3
  end
  if self._selectRootMatState == state then
    return
  end
  local baseMat, iconMat, showOutline
  if state == 1 then
    self.bind.base_outline_starUnselect = false
    self.bind.base_outline = true
    baseMat = self._matBaseNormal
    iconMat = self._matIconNormal
  elseif state == 2 then
    self.bind.base_outline_starUnselect = false
    self.bind.base_outline = true
    local baseCarrier = self.bindComponents.mat_base_starColor
    local iconCarrier = self.bindComponents.mat_icon_starColor
    if baseCarrier and iconCarrier then
      baseMat = baseCarrier.material
      iconMat = iconCarrier.material
      showOutline = false
    end
  elseif state == 3 then
    self.bind.base_outline_starUnselect = true
    self.bind.base_outline = false
    local carrier = self.bindComponents.mat_colorMask
    if carrier then
      iconMat = carrier.material
    end
  end
  self.bindComponents.img_base_outline.material = baseMat
  self.bindComponents.img_icon_outline.material = iconMat
  self._selectRootMatState = state
end

function this:setSelectRootActive(isShow)
  self._isSelectRootShow = isShow == true
  local visible = self._isSelectRootShow
  if self.bind.selectRoot ~= visible then
    self.bind.selectRoot = visible
  end
  self:_applySelectRootMaterial()
end

function this:hideSelf()
  self:stopShowPixelIcon()
  self.bindComponents.img_icon:ClearFrameSprites()
  self._initFrameIcon = ""
end

function this:refreshView()
  if not self.isBind then
    return
  end
  local resumeGif = self._isPixelGifPlaying == true
  if not self.isPlayingEffect then
    self:clearTimer()
  end
  self:setSelectRootActive(false)
  local isFlash
  if self.petShowInfo then
    local special = tonumber(self.petShowInfo.special)
    isFlash = special == L_Const.PetSpecialType.PST_FLASH or special == L_Const.PetSpecialType.PST_FLASH_COLOR or special == L_Const.PetSpecialType.PST_FLASH_COLORFUL
  elseif L_PetStore:judgePetHasSpecialGene(self.bind.guid) then
    isFlash = true
  else
    isFlash = false
  end
  if math.isEmpty(self.bind.guid) then
    self:cancelPetShow()
    return
  end
  local displayInfo = self._refreshPetDisplayInfo
  local tpl, isSpecial, gradeTpl
  local isStarColorPet = false
  if self.petShowInfo then
    tpl = _petTpl:getTplById(self.petShowInfo.id)
    isSpecial = self.petShowInfo.color
    local showPetCfg = _petTpl:getTplById(self.petShowInfo.id)
    local showPetRank = showPetCfg and _petTpl:getPetStage(showPetCfg) or 1
    local showPetRare = showPetCfg and showPetCfg.petrare or 0
    gradeTpl = _petGradeTpl:getTplById(L_PetStore:calGradeRank(self.petShowInfo.grade, showPetRank, showPetRare))
    local starColorId = self.petShowInfo.starColorId or self.petShowInfo.colorMatId or self.petShowInfo.colorful
    isStarColorPet = not math.isEmpty(starColorId)
  else
    local pet = self._refreshPetData or L_PetStore:getPetItem(self.bind.guid)
    if not pet then
      C_MJLog.LogError("pet guid: " .. tostring(self.bind.guid) .. " no data")
      self:setStarColorActive(false)
      return
    end
    tpl = _petTpl:getTplById(pet.id)
    isSpecial = pet:isSpecialPet()
    isStarColorPet = pet:isStarColorPet()
    if self.parent and self.parent.SetTagActive then
      local isShow = self.parent:isInHouse() or self.parent:isInFormation()
      self.parent:SetTagActive(L_PetConst.TagEnum.Annoy, pet:getPetAbilityLimited() and isShow)
    else
      self.bind.active_annoy = pet:getPetAbilityLimited()
    end
  end
  local icon = _petTpl:getPetPixelIcon(tpl, isSpecial)
  self:ReloadGif(icon)
  local basePath
  if displayInfo and not string.isEmpty(displayInfo.talentPixelBase) then
    basePath = displayInfo.talentPixelBase
  elseif not self.petShowInfo and not math.isEmpty(self.bind.guid) then
    local petData = self._refreshPetData or L_PetStore:getPetItem(self.bind.guid)
    if petData and petData.comprehension then
      local totalIV = L_PetStore:getPetSixDimPotentialQualification(petData)
      local talentGradeTpl = L_PetStore:getPetTalentGradeTplByTotalIV(totalIV)
      if talentGradeTpl then
        basePath = _petTalentTpl:getPetPixelBase(talentGradeTpl)
      end
    end
  end
  if string.isEmpty(basePath) then
    if not gradeTpl and displayInfo and displayInfo.gradeTpl then
      gradeTpl = displayInfo.gradeTpl
    end
    if not gradeTpl then
      local _, gradeRank = L_PetStore:getPetGradeNew(self.bind.guid)
      gradeTpl = _petGradeTpl:getTplById(gradeRank)
    end
    basePath = _petGradeTpl:getPetPixelBase(gradeTpl)
  end
  if self.bind.img_base ~= basePath then
    self.bind.img_base = basePath
  end
  if self._lastBasePath ~= basePath then
    self._lastBasePath = basePath
    local baseOutline = string.match(basePath, "%a*%d")
    self.basePath = string.format(BasePath, baseOutline)
    self.bindComponents.img_base_outline:LoadSprite(self.basePath, false)
  end
  local offSetPos = _petTpl:getPetPixelPosition(tpl, isSpecial)
  if offSetPos then
    local offsetX = offSetPos[1]
    local offsetY = offSetPos[2]
    if self._lastOffsetX ~= offsetX or self._lastOffsetY ~= offsetY then
      self._lastOffsetX = offsetX
      self._lastOffsetY = offsetY
      local anchoredPosition = L_Vector3.new(offsetX, offsetY)
      self.bindComponents.rect_img_icon.anchoredPosition = anchoredPosition
      self.bindComponents.rect_icon_outline.anchoredPosition = anchoredPosition
    end
  end
  if isFlash and isStarColorPet then
    self.bind.togglePetFlashEft = "modulePetFlashColorEft"
    self.modules.modulesPetFlashEft.modulePetFlashColorEft:setModulePetHasFlashEft(true)
  elseif isFlash then
    self.bind.togglePetFlashEft = "modulePetFlashEft"
    self.modules.modulesPetFlashEft.modulePetFlashEft:setModulePetHasFlashEft(true)
  elseif isStarColorPet then
    self.bind.togglePetFlashEft = "modulePetColorEft"
    self.modules.modulesPetFlashEft.modulePetColorEft:setModulePetHasFlashEft(true)
  else
    self.bind.togglePetFlashEft = ""
  end
  if self.bind.autoPlay or resumeGif then
    self:playPixelGif()
  end
end

function this:refreshPreviewPet(isSpecial, isStarColor, isFlash)
  if not self.isBind then
    return
  end
  self:clearTimer()
  self.bind.img_base = ""
  self.bind.img_base_outline = ""
  self:setSelectRootActive(false)
  if math.isEmpty(self.bind.configId) then
    self:cancelPetShow()
    return
  end
  local tpl = _petTpl:getTplById(self.bind.configId)
  local petData = not math.isEmpty(self.bind.guid) and L_PetStore:getPetItem(self.bind.guid) or nil
  local isStarColorPet = isStarColor and not math.isEmpty(isStarColor) or petData and petData:isStarColorPet() or false
  self:setStarColorActive(isStarColorPet)
  local icon = _petTpl:getPetPixelIcon(tpl, isSpecial)
  self:ReloadGif(icon)
  local gradeTpl = _petGradeTpl:getTplById(1)
  local basePath = _petGradeTpl:getPetPixelBase(gradeTpl)
  if not math.isEmpty(self.bind.guid) and petData and petData.comprehension then
    local totalIV = L_PetStore:getPetSixDimPotentialQualification(petData)
    local talentGradeTpl = L_PetStore:getPetTalentGradeTplByTotalIV(totalIV)
    if talentGradeTpl and not string.isEmpty(_petTalentTpl:getPetPixelBase(talentGradeTpl)) then
      basePath = _petTalentTpl:getPetPixelBase(talentGradeTpl)
    end
  end
  self.bind.img_base = basePath
  local baseOutline = string.match(basePath, "%a*%d")
  self.basePath = string.format(BasePath, baseOutline)
  self.bindComponents.img_base_outline:LoadSprite(self.basePath, false)
  local offSetPos = _petTpl:getPetPixelPosition(tpl, 0)
  self.bindComponents.rect_img_icon.anchoredPosition = L_Vector3.new(offSetPos[1], offSetPos[2])
  self.bindComponents.rect_icon_outline.anchoredPosition = L_Vector3.new(offSetPos[1], offSetPos[2])
  if isFlash and isStarColorPet then
    self.bind.togglePetFlashEft = "modulePetFlashColorEft"
    self.modules.modulesPetFlashEft.modulePetFlashColorEft:setModulePetHasFlashEft(true)
  elseif isFlash then
    self.bind.togglePetFlashEft = "modulePetFlashEft"
    self.modules.modulesPetFlashEft.modulePetFlashEft:setModulePetHasFlashEft(true)
  elseif isStarColorPet then
    self.bind.togglePetFlashEft = "modulePetColorEft"
    self.modules.modulesPetFlashEft.modulePetColorEft:setModulePetHasFlashEft(true)
  else
    self.bind.togglePetFlashEft = ""
  end
  if self.bind.autoPlay then
    self:playPixelGif()
  end
end

function this:clearTimer()
  self._isPixelGifPlaying = false
  L_TimerManager:clearTimer(self)
end

function this:_DoPlayGift()
  self:newOrResetTimer("playGif", function()
    if not self.isBind or not self.bindComponents then
      return
    end
    if self._curFrame == nil then
      self._curFrame = 1
    end
    self._curFrame = self._curFrame % MaxFrame + 1
    self.bindComponents.img_icon:SetFrame(self._curFrame)
    self.bindComponents.img_icon_outline:SetFrame(self._curFrame)
    if self.isPlayingEffect then
      self.bindComponents.img_glow_petUseItemEffect:SetFrame(self._curFrame)
    end
  end, 0.1, -1)
end

function this:ReloadGif(frameIcon)
  local isFrameIconReady = frameIcon == self._initFrameIcon and L_CommonUtil.isValid(self.bindComponents.img_icon.sprite)
  if isFrameIconReady then
    return
  end
  local needClearFrameSprites = self.isInitFrameIcon == true or not isFrameIconReady
  self._initFrameIcon = frameIcon
  self._lastOutlineIconPath = nil
  self._lastOutlineGifPath = nil
  self._curFrame = 1
  self.isInitFrameIconEffect = false
  self.isInitFrameIcon = false
  self._defaultPixelId = string.match(frameIcon, "(%d+_s%d+)_%d+%.png$") or string.match(frameIcon, "(%d+)_%d+%.png$")
  self._iconPathNew = string.format(IconPathNew, self._defaultPixelId)
  self._gifPathNew = string.format(GifPathNew, self._defaultPixelId)
  self._iconPathFrame1 = string.format(IconPath, self._defaultPixelId, 1)
  self._gifPathFrame1 = string.format(GifPath, self._defaultPixelId, 1)
  local iconPath = string.format(GifPath, self._defaultPixelId, self._curFrame)
  if needClearFrameSprites then
    self.bindComponents.img_icon:ClearFrameSprites()
    self.bindComponents.img_icon_outline:ClearFrameSprites()
  end
  local expectedFrameIcon = frameIcon
  
  local function loadFrameIcons()
    if not self.isBind or self._initFrameIcon ~= expectedFrameIcon then
      return
    end
    self.bindComponents.img_icon:LoadSprite(expectedFrameIcon)
    self.bindComponents.img_icon_outline:LoadSprite(iconPath, false)
  end
  
  loadFrameIcons()
  if IS_EDITOR then
    FrameScheduler.add(loadFrameIcons, 1)
  end
  self.bind.active_baseShadow = not string.isEmpty(self._initFrameIcon)
end

function this:cancelPetShow()
  self:stopPixelGif()
  self.bind.active_baseShadow = false
  self:setStarColorActive(false)
end

function this:stopShowPixelIcon()
  self._isPixelGifPlaying = false
  self:stopTimer("playGif")
  self.bindComponents.img_icon:SetFrame(1)
  self.bindComponents.img_icon_outline:SetFrame(1)
end

function this:onEvent_refreshPet(entity)
  if not self.isBind then
    return
  end
  if entity.guid == self.bind.guid then
    self:refreshView()
  end
end

function this:playPetFeedItemEffect(params)
  if self.isPlayingEffect == true then
    return
  end
  params = params or {}
  local pixelEffectPathList, frameTextureConfigInfos = self:getPetEatItemEffectConfigInfo(params)
  if pixelEffectPathList and frameTextureConfigInfos then
    local frontPixelEffectPath = pixelEffectPathList.frontPixelEffectPath
    local backPixelEffectPath = pixelEffectPathList.backPixelEffectPath
    local frontFrameTextureConfigInfo = frameTextureConfigInfos.frontFrameTextureConfigInfo
    local backFrameTextureConfigInfo = frameTextureConfigInfos.backFrameTextureConfigInfo
    local backComp = self:getOrCreateBackFrameImage()
    backComp:LoadTexture(backPixelEffectPath)
    backComp.frameCountPerRow = backFrameTextureConfigInfo.colNum
    backComp.frameCountPerCol = backFrameTextureConfigInfo.rowNum
    backComp.frameCount = backFrameTextureConfigInfo.iconNum
    backComp.frameAnimFps = 10
    local frontComp = self:getOrCreateFrontFrameImage()
    frontComp:LoadTexture(frontPixelEffectPath)
    frontComp.frameCountPerRow = frontFrameTextureConfigInfo.colNum
    frontComp.frameCountPerCol = frontFrameTextureConfigInfo.rowNum
    frontComp.frameCount = frontFrameTextureConfigInfo.iconNum
    frontComp.frameAnimFps = 10
    self.bindComponents.img_glow_petUseItemEffect.material = self.imgGlowMaterial
    backComp.frameAnimParamsComplete = true
    frontComp.frameAnimParamsComplete = true
    backComp.gameObject:SetActive(true)
    frontComp.gameObject:SetActive(true)
    self.bind.active_img_glow_petUseItemEffect = true
    if not self.isInitFrameIconEffect then
      self.isInitFrameIconEffect = true
      self.bindComponents.img_glow_petUseItemEffect:SetSprites(string.format(IconPathNew, self._defaultPixelId), MaxFrame, function()
        self.isPlayingEffect = true
        self:_DoPlayGift()
      end)
    end
    L_TimerManager:newOrResetTimer(self, "playPetFeedItemEffect", function()
      self:updatePetFeedItemEffect()
    end, 0.05, -1)
    self.isPlayingEffect = true
    self:updatePetFeedItemEffect()
  end
end

function this:updatePetFeedItemEffect()
  self.frameCountHasPlayed2AlphaOfImgGlow = self.frameCountHasPlayed2AlphaOfImgGlow or {
    [1] = 0.25,
    [2] = 0.5,
    [3] = 1
  }
  local frontComp = self:getOrCreateFrontFrameImage()
  local curFrameIndex = frontComp and frontComp.curFrameIndex or 0
  local alphaOfImgGlow = self.frameCountHasPlayed2AlphaOfImgGlow[curFrameIndex] or 0
  self.imgGlowMaterial:SetFloat("_Alpha", alphaOfImgGlow)
  if frontComp and curFrameIndex >= frontComp.frameCount - 1 then
    self:closePetFeedItemEffect()
  end
end

function this:closePetFeedItemEffect()
  L_TimerManager:stopTimer(self, "playPetFeedItemEffect")
  local backComp = self._backFrameImage
  if backComp and not L_CommonUtil.isNull(backComp) then
    backComp.frameAnimParamsComplete = false
    backComp.gameObject:SetActive(false)
  end
  local frontComp = self._frontFrameImage
  if frontComp and not L_CommonUtil.isNull(frontComp) then
    frontComp.frameAnimParamsComplete = false
    frontComp.gameObject:SetActive(false)
  end
  self.bind.active_img_glow_petUseItemEffect = false
  self.isPlayingEffect = false
end

function this:getPetEatItemEffectConfigInfo(params)
  params = params or {}
  local isPetLevelUp = params.isPetLevelUp
  local attrIdList = params.attrIdList or {}
  if isPetLevelUp then
    if not self._petExpEffectCache then
      local petFruitPixelEffectPathInfo = {}
      petFruitPixelEffectPathInfo.frontPixelEffectPath = _gameConstTpl:getData("PET_EXP_EFFECT_RESOURCEFR", L_Const.GameTplType.string)
      petFruitPixelEffectPathInfo.backPixelEffectPath = _gameConstTpl:getData("PET_EXP_EFFECT_RESOURCEBK", L_Const.GameTplType.string)
      local frameTextureConfigInfos = {}
      local rawFrameTextureConfigInfos = _gameConstTpl:getData("PET_EXP_EFFECT_FRAME", L_Const.GameTplType.list_list_int)
      for i, rawFrameTextureConfigInfo in pairs(rawFrameTextureConfigInfos) do
        local frameTextureConfigInfo = {}
        frameTextureConfigInfo.rowNum = rawFrameTextureConfigInfo[1]
        frameTextureConfigInfo.colNum = rawFrameTextureConfigInfo[2]
        frameTextureConfigInfo.iconNum = rawFrameTextureConfigInfo[3]
        if i == 1 then
          frameTextureConfigInfos.frontFrameTextureConfigInfo = frameTextureConfigInfo
        else
          frameTextureConfigInfos.backFrameTextureConfigInfo = frameTextureConfigInfo
        end
      end
      self._petExpEffectCache = {petFruitPixelEffectPathInfo = petFruitPixelEffectPathInfo, frameTextureConfigInfos = frameTextureConfigInfos}
    end
    return self._petExpEffectCache.petFruitPixelEffectPathInfo, self._petExpEffectCache.frameTextureConfigInfos
  else
    self.bind.togglePetFrame = "modulePetFrame"
    self.modules.modulePetFrame:updatePropertyFrame(attrIdList)
    self.isPlayingEffect = true
    L_AudioUtil.playSound("Play_SFX_System_UI_Qibo_Stat_LevelUp")
  end
end

return this
