local module = class("cellAttrItemPetTalent", G_UIModuleBase)
local petInfoTpl = L_GameTpl:getPetTpl()
local petLearningEnumTpl = L_GameTpl:getPetLearingEnumTpl()
local petLearningAblityTpl = L_GameTpl:getPetLearningAblityTpl()
local battleInfoTpl = L_GameTpl:getBattleInfoTpl()
local LEVEL_UP_ANIM_NAME = "anim_petbox_celltalentattrItem_up"
local QUALITY_GLOW_RED_PATH = "UI/Page/PetBox/tex_kibofruit_filter_six_bg_03_glow_red"
local QUALITY_GLOW_YELLOW_PATH = "UI/Page/PetBox/tex_kibofruit_filter_six_bg_03_glow_yellow"

local function getLearningTalentRow(enumId, currentLevel)
  if math.isEmpty(enumId) then
    return ""
  end
  local enumTpl = petLearningEnumTpl:getTplByEnumId(enumId)
  if enumTpl == nil then
    return ""
  end
  local abilityEnumKey = petLearningEnumTpl:getId(enumTpl)
  local rowList = petLearningAblityTpl:getTplByEnumId(abilityEnumKey)
  if rowList == nil then
    return ""
  end
  local lv = currentLevel or 0
  for _, v in pairs(rowList) do
    local rowType = v.type or v.Type
    if rowType == lv then
      local icon = petLearningAblityTpl:getIcon(v) or ""
      return icon
    end
  end
  return ""
end

function module:ctor(...)
  module.super.ctor(self, ...)
  self._currentLevel = 0
  self._valuePlain = ""
  self._abilityLimit = false
end

function module.bind()
  return {
    attrIcon = "",
    colorIcon = nil,
    name = "",
    value = "",
    imgRecommend = false,
    levelIcon = "",
    attr_addValue = "",
    go_addValue = false,
    go_qualityImg = false,
    img_quality = "",
    go_glow = false,
    color_glow = C_Color(1, 1, 1, 1),
    img_glow = ""
  }
end

function module.methods()
  return {}
end

function module:open()
  self:refreshInfo()
end

function module:refresh()
  self:refreshInfo()
end

function module:setData(data, abilityLimit, petConfigId)
  self._petConfigId = petConfigId
  self._attrEnumId = data and data.attrEnumId
  self._currentLevel = data and data.currentLevel or 0
  local previewFinalValue = data and data.previewFinalValue
  if previewFinalValue ~= nil then
    self._valuePlain = battleInfoTpl:getShowTxtComma(self._attrEnumId, previewFinalValue)
  else
    self._valuePlain = tostring(data and data.value or "")
  end
  local oldTargetLevel = self._previewTargetLevel
  self._previewDelta = data and data.previewDelta
  self._previewTargetLevel = data and data.previewTargetLevel
  self._playPreviewLevelUpFx = data == nil or data.playPreviewLevelUpFx ~= false
  self._levelIncreased = (self._previewTargetLevel or 0) > (oldTargetLevel or 0)
  self:setAttrIcon(data and data.attrIcon or "")
  local color = data and data.colorIcon or ""
  if string.isEmpty(color) then
    color = "#ffffff"
  end
  self._colorIconHtml = color
  self.bind.name = data and data.name or ""
  self.bind.value = self._valuePlain
  self._abilityLimit = abilityLimit
  self:refreshInfo()
end

function module:refreshInfo()
  local raw = self._valuePlain or ""
  local levelForIcon = self._currentLevel
  if self._previewTargetLevel and self._previewTargetLevel > self._currentLevel then
    levelForIcon = self._previewTargetLevel
    if self._levelIncreased and self._playPreviewLevelUpFx then
      self:playLevelUpFx()
    end
  end
  local colorHtml = self._colorIconHtml or "#ffffff"
  if levelForIcon == 7 or levelForIcon == 8 or levelForIcon == 9 then
    colorHtml = "#ffffff"
  end
  local _, attrColor = C_ColorUtility.TryParseHtmlString(colorHtml)
  self.bind.colorIcon = attrColor
  local levelIcon = getLearningTalentRow(self._attrEnumId, levelForIcon)
  if self.bind.levelIcon ~= levelIcon then
    self.bind.levelIcon = levelIcon
  end
  if self._abilityLimit then
    self.bind.value = string.format("<color=#dd6868>%s</color>", raw)
  elseif levelForIcon == 9 then
    self.bind.value = string.format("<color=#C15497>%s</color>", raw)
  elseif levelForIcon == 8 or levelForIcon == 7 then
    self.bind.value = string.format("<color=#BF8A3A>%s</color>", raw)
  else
    self.bind.value = raw
  end
  if self._previewDelta and self._previewDelta > 0 then
    local addText = battleInfoTpl:getShowTxtComma(self._attrEnumId, self._previewDelta)
    self.bind.attr_addValue = "+" .. addText
    self.bind.go_addValue = true
  else
    self.bind.go_addValue = false
  end
  if levelForIcon == 9 then
    self.bind.go_qualityImg = true
    self:setQualityImage(QUALITY_GLOW_RED_PATH)
    self.bind.go_glow = true
    self:setGlowImage(string.gsub(self.bind.attrIcon or "", "%.png$", "_glow.png"))
    local _, glowColor = C_ColorUtility.TryParseHtmlString("#FF77C3")
    self.bind.color_glow = glowColor
  elseif levelForIcon == 8 or levelForIcon == 7 then
    self.bind.go_qualityImg = true
    self:setQualityImage(QUALITY_GLOW_YELLOW_PATH)
    self.bind.go_glow = true
    self:setGlowImage(string.gsub(self.bind.attrIcon or "", "%.png$", "_glow.png"))
    local _, glowColor = C_ColorUtility.TryParseHtmlString("#FFA200")
    self.bind.color_glow = glowColor
  else
    self.bind.go_qualityImg = false
    self.bind.go_glow = false
  end
  self:_refreshRecommendVisible()
end

function module:setAttrIcon(path)
  path = path or ""
  if self._attrIconPath == path then
    return
  end
  self._attrIconPath = path
  self.bind.attrIcon = path
end

function module:setGlowImage(path)
  if self._glowImagePath == path then
    return
  end
  self._glowImagePath = path
  self.bind.img_glow = path
end

function module:setQualityImage(path)
  if self._qualityImagePath == path then
    return
  end
  self._qualityImagePath = path
  self.bind.img_quality = path
end

local function playFxGo(fx)
  if fx == nil or fx.gameObject == nil then
    return
  end
  fx.gameObject:SetActive(false)
  fx.gameObject:SetActive(true)
end

function module:playLevelUpFx()
  if not self.bindComponents then
    return
  end
  playFxGo(self.bindComponents.fx_levelup)
end

function module:playLevelUpAnim()
  if not self.bindComponents then
    return
  end
  local animation = self.bindComponents.animation
  if animation == nil then
    return
  end
  if animation:IsPlaying(LEVEL_UP_ANIM_NAME) then
    animation:Stop()
  end
  animation:Play(LEVEL_UP_ANIM_NAME)
end

function module:_refreshRecommendVisible()
  self.bind.imgRecommend = false
  if math.isEmpty(self._petConfigId) then
    return
  end
  local enumId = self._attrEnumId
  local petTpl = petInfoTpl:getTplById(self._petConfigId)
  local attrRecommend = petTpl and petTpl.attrRecommend or {}
  local recommendMain = attrRecommend[1]
  local recommendSub = attrRecommend[2]
  local isMainRecommend = recommendMain ~= nil and enumId == recommendMain
  local isSubRecommend = recommendSub ~= nil and enumId == recommendSub
  self.bind.imgRecommend = isMainRecommend or isSubRecommend
end

function module:close()
end

function module:show()
  module.super.show(self)
  if not self.bindComponents or not self.bindComponents.fx_levelup then
    return
  end
  self.bindComponents.fx_levelup.gameObject:SetActive(false)
end

return module
