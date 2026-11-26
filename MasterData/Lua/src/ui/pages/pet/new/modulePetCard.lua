local this = class("modulePetCard", G_UIModuleBase)
local _petTpl = L_GameTpl:getPetTpl()
local _elementTypeTpl = L_GameTpl:getElementTypeTpl()
local _petCatchItemTpl = L_GameTpl:getPetCatchItemTpl()
local _commonItemTpl = L_GameTpl:getCommonItemTpl()
local DEFAULT_CARD_FRAME = "UI/Texture/PetBoxCard/tex_pet_card_element_0.png"
local DEFAULT_CARD_BACK = "UI/Texture/PetBoxCard/tex_icon_petcard_quality_1.png"
local PET_CARD_SHOW_ANIM = "anim_pet_card_show"
local PET_CARD_SWITCH_ANIM = "anim_pet_card_switch"
local PET_CARD_HIDE_ANIM = "anim_pet_card_hide"
local PET_CARD_SWITCH_DELAY = 0.15

local function resolveAddModuleHost(start)
  local cur = start
  while cur do
    if cur.csharpPage then
      return cur.csharpPage
    end
    if type(cur) == "userdata" then
      return cur
    end
    cur = cur.parent
  end
  return nil
end

function this.bind()
  return {
    frame = "",
    back = "",
    glow = "",
    bgEffect = "",
    petCard = "",
    frontEffect = "",
    elementIcon = "",
    elementFrame = "",
    subElementFrame = "",
    subElementIcon = "",
    bgIcon = "",
    bgExtends = "",
    show_frontEffect = true,
    show_bgEffect = true,
    show_petCard = true,
    show_bg = true,
    show_tips = false,
    show_element = true,
    show_subElement = false,
    show_cardRoot = true,
    show_shiningFrame = false,
    go_petNormal = true
  }
end

function this:toBind(uiBinding)
  self.super.toBind(self, uiBinding)
  local effectsTransform = self.bindComponents and self.bindComponents.cellconPetCardEffects
  local csharpPage = resolveAddModuleHost(self.parent)
  if not L_CommonUtil.isValid(effectsTransform) or csharpPage == nil then
    return
  end
  local addModuleGeneric = xlua.get_generic_method(csharpPage:GetType(), "AddModule", 1)
  local addModule = addModuleGeneric(CS.Azur.Gameplay.UI.CellconPetCardEffects, CS.UnityEngine.GameObject)
  self.cellconPetCardEffects = addModule(csharpPage, csharpPage, effectsTransform.gameObject)
end

function this:open()
  if self.parent and self.parent.playPetCardShowAnim then
    self:_sampleHideAnim()
  end
end

function this:close()
  self:_cancelPendingRender()
end

function this:getIsStarColorPet(pet)
  return pet and pet.isStarColorPet and pet:isStarColorPet() or false
end

function this:_createDataFromPet(pet)
  return {
    guid = pet.guid,
    petId = pet.id,
    specialId = pet.isSpecialPet and pet:isSpecialPet() or 0,
    isFlash = pet.hasFlashGene and pet:hasFlashGene() or false,
    isStarColor = self:getIsStarColorPet(pet),
    catchItemId = pet.catch_item
  }
end

function this:setGuid(guid, transitionOptions)
  local pet = L_PetStore:getPetItem(guid)
  if not pet then
    self:clear()
    return false
  end
  return self:setData(self:_createDataFromPet(pet), transitionOptions)
end

function this:setPetId(petId, specialId, isFlash, transitionOptions)
  return self:setData({
    petId = petId,
    specialId = specialId,
    isFlash = isFlash,
    isStarColor = false
  }, transitionOptions)
end

function this:setData(data, transitionOptions)
  local renderVersion = self:_cancelPendingRender()
  local options = transitionOptions or {}
  local petId = data and data.petId
  local tpl = petId and _petTpl:getTplById(petId)
  if not tpl then
    self.cardData = nil
    self:_resetContentVisibility()
    self.bind.show_cardRoot = false
    return false
  end
  local cardData = {
    guid = data.guid,
    petId = petId,
    specialId = data.specialId or 0,
    isFlash = data.isFlash == true,
    isStarColor = data.isStarColor == true,
    catchItemId = data.catchItemId
  }
  self.cardData = cardData
  self.bind.show_cardRoot = true
  self:_setCardEffects(cardData.isFlash, cardData.isStarColor)
  self.bind.show_shiningFrame = cardData.isFlash or cardData.isStarColor
  local petCardPath = _petTpl:getKiboBoxCardIcon(tpl, 5, cardData.specialId)
  if string.isEmpty(petCardPath) then
    self:_showMissingCard()
    return true
  end
  self:initCommonBack(cardData)
  if self:_playSwitchAnim(options) then
    self:_playTransitionAudio(cardData, options)
    local refreshDelay = options.refreshDelay or PET_CARD_SWITCH_DELAY
    L_TimerManager:newOrResetTimer(self, "delayInitInfo", function()
      if self._renderVersion ~= renderVersion then
        return
      end
      self:initCommonInfo(tpl, cardData)
      self.isPlayAnim = false
    end, refreshDelay)
  else
    self:initCommonInfo(tpl, cardData)
    if self.parent and self.parent.isPetBoxOpening then
      self:_sampleHideAnim()
    end
  end
  return true
end

function this:_setCardEffectsGuid(guid)
  if self.cellconPetCardEffects then
    self.cellconPetCardEffects:SetGuid(guid or 0)
  end
end

function this:_setCardEffects(isFlash, isStarColor)
  if self.cellconPetCardEffects then
    self.cellconPetCardEffects:SetEffects(isFlash == true, isStarColor == true)
  end
end

function this:_cancelPendingRender()
  self._renderVersion = (self._renderVersion or 0) + 1
  L_TimerManager:clearTimer(self)
  if self.isPlayAnim then
    self:stopAnimToLastFrame()
  end
  self.isPlayAnim = false
  return self._renderVersion
end

function this:_resetContentVisibility()
  self:_setCardEffectsGuid(0)
  self.bind.show_tips = false
  self.bind.show_element = false
  self.bind.show_subElement = false
  self.bind.show_bg = false
  self.bind.show_petCard = false
  self.bind.show_frontEffect = false
  self.bind.show_bgEffect = false
  self.bind.show_shiningFrame = false
end

function this:_showMissingCard()
  self:_resetContentVisibility()
  self.bind.show_cardRoot = true
  self.bind.show_tips = true
  self:_setImageBind("frame", DEFAULT_CARD_FRAME)
  self:_setImageBind("back", DEFAULT_CARD_BACK)
  self:_setImageBind("glow", DEFAULT_CARD_BACK)
end

function this:_playTransitionAudio(cardData, transitionOptions)
  if transitionOptions.playSwitchSound then
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Select")
  end
  if transitionOptions.playVoice then
    L_PetStore:playPetVoiceSound(cardData.petId, L_PetConst.PetSystemVoiceType.PropertyDetail)
  end
end

function this:_sampleHideAnim()
  local anim = self.bindComponents and self.bindComponents.anim
  if not anim then
    return
  end
  local animState = anim.get_Item and anim:get_Item(PET_CARD_HIDE_ANIM)
  if not animState then
    return
  end
  animState.enabled = true
  animState.weight = 1
  animState.normalizedTime = 0
  animState.time = 0
  anim:Sample()
  animState.enabled = false
end

function this:playShowAnim()
  local anim = self.bindComponents and self.bindComponents.anim
  if anim then
    anim:Play(PET_CARD_SHOW_ANIM)
    local animState = anim.get_Item and anim:get_Item(PET_CARD_SHOW_ANIM)
    if animState then
      animState.normalizedTime = 0
      animState.time = 0
    end
    anim:Sample()
  end
end

function this:stopAnimToLastFrame()
  local anim = self.bindComponents and self.bindComponents.anim
  if not anim then
    return false
  end
  if anim.isPlaying then
    local animEnum = anim:GetEnumerator()
    if animEnum then
      while animEnum:MoveNext() do
        local state = animEnum.Current
        state.normalizedTime = 1
      end
    end
    anim:Sample()
  end
  anim:Stop()
  return true
end

function this:_playSwitchAnim(transitionOptions)
  if not transitionOptions or transitionOptions.playSwitchAnim ~= true then
    return false
  end
  local anim = self.bindComponents and self.bindComponents.anim
  if not anim then
    return false
  end
  self:stopAnimToLastFrame()
  anim:Play(PET_CARD_SWITCH_ANIM)
  self.isPlayAnim = true
  return true
end

function this:setPetIdWithAnim(petId, specialId, isFlash)
  return self:setPetId(petId, specialId, isFlash, {playSwitchAnim = true, playSwitchSound = true})
end

function this:setGuidWithAnim(guid)
  return self:setGuid(guid, {
    playSwitchAnim = true,
    playSwitchSound = true,
    playVoice = true
  })
end

function this:initCommonBack(cardData)
  cardData = cardData or self.cardData or {}
  self.bind.show_tips = false
  self.bind.show_element = true
  self.bind.show_bg = true
  self.bind.show_petCard = true
  self.bind.show_subElement = false
  self.bind.show_frontEffect = false
  self.bind.show_bgEffect = false
  local cardBack = DEFAULT_CARD_BACK
  local catchItemId = cardData.catchItemId
  if catchItemId and not math.isEmpty(catchItemId) then
    local commonItemTpl = _commonItemTpl:getTplById(catchItemId)
    local subId = commonItemTpl and _commonItemTpl:getSubId(commonItemTpl)
    local catchItemTpl = subId and _petCatchItemTpl:getTplById(subId)
    local catchItemCardBack = catchItemTpl and _petCatchItemTpl:getCardBgImg(catchItemTpl)
    if catchItemCardBack and not string.isEmpty(catchItemCardBack) then
      cardBack = catchItemCardBack
    end
  end
  self:_setImageBind("back", cardBack)
  self:_setImageBind("glow", cardBack)
end

function this:_setImageBind(key, path)
  if self.bind[key] == path then
    return
  end
  self.bind[key] = path
end

function this:_loadSprite(component, path, syncType)
  if component and path and not string.isEmpty(path) then
    self._loadedSpritePaths = self._loadedSpritePaths or {}
    if self._loadedSpritePaths[component] ~= path then
      self._loadedSpritePaths[component] = path
      component:LoadSprite(path, false, syncType)
    end
  end
end

function this:initCommonInfo(tpl, cardData)
  cardData = cardData or self.cardData or {}
  local petElement = _petTpl:getElement(tpl)
  local elementTpl = petElement and petElement[1] and _elementTypeTpl:getTplById(petElement[1])
  if elementTpl then
    self.bind.show_element = true
    self:_setImageBind("frame", _elementTypeTpl:getKiBoCardElementBg(elementTpl, 3))
    self:_setImageBind("elementFrame", _elementTypeTpl:getKiBoCardElementBg(elementTpl, 4))
    self:_setImageBind("elementIcon", _elementTypeTpl:getKiboBoxCardEleIcon(elementTpl))
    if 1 < #petElement then
      local subElementTpl = _elementTypeTpl:getTplById(petElement[2])
      self.bind.show_subElement = subElementTpl ~= nil
      if subElementTpl then
        self:_setImageBind("subElementFrame", _elementTypeTpl:getKiBoCardElementBg(subElementTpl, 4))
        self:_setImageBind("subElementIcon", _elementTypeTpl:getKiboBoxCardEleIcon(subElementTpl))
      end
    else
      self.bind.show_subElement = false
    end
  else
    self.bind.show_element = false
    self.bind.show_subElement = false
  end
  local syncType = CS.Azur.Gameplay.UI.ELImageLoadType.ForceSync
  local specialId = cardData.specialId or 0
  local cardPath = _petTpl:getKiboBoxCardIcon(tpl, 5, specialId)
  local bgPath = _petTpl:getKiboBoxCardIcon(tpl, 3, specialId)
  local bgExtendsPath = _petTpl:getKiboBoxCardIcon(tpl, 4, specialId)
  local bgEffectPath = _petTpl:getKiboBoxCardIcon(tpl, 1)
  local frontEffectPath = _petTpl:getKiboBoxCardIcon(tpl, 2)
  local bindComponents = self.bindComponents
  self:_loadSprite(bindComponents and bindComponents.petCard, cardPath, syncType)
  self:_loadSprite(bindComponents and bindComponents.bgIcon, bgPath, syncType)
  self:_loadSprite(bindComponents and bindComponents.bgExtends, bgExtendsPath, syncType)
  local showBgEffect = bgEffectPath and not string.isEmpty(bgEffectPath) and C_LuaUtility.ExistsAsset(bgEffectPath)
  self.bind.show_bgEffect = showBgEffect
  if showBgEffect then
    self:_loadSprite(bindComponents and bindComponents.bgEffect, bgEffectPath, syncType)
  end
  local showFrontEffect = frontEffectPath and not string.isEmpty(frontEffectPath) and C_LuaUtility.ExistsAsset(frontEffectPath)
  self.bind.show_frontEffect = showFrontEffect
  if showFrontEffect then
    self:_loadSprite(bindComponents and bindComponents.frontEffect, frontEffectPath, syncType)
  end
end

function this:clear()
  self:_cancelPendingRender()
  self.cardData = nil
  self:_resetContentVisibility()
  self.bind.show_cardRoot = false
end

function this:setCardVisible(isVisible)
  self.bind.show_cardRoot = isVisible == true
end

function this:setPetMaskScale(scaleX, scaleY, scaleZ)
  self.bindComponents.petMaskTrans.localScale = C_Vector3(scaleX, scaleY, scaleZ)
end

return this
