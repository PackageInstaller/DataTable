local module = class("cellPetNewGene", G_UIModuleBase)

function module:ctor(...)
  module.super.ctor(self, ...)
  self.playPreviewFxOnOpen = false
  self.data = {
    id = nil,
    guid = nil,
    rarity = {
      [1] = "UI/Atlas/PetBoxNew/tex_pet_bg_tips_yinzibg1_s.png",
      [2] = "UI/Atlas/PetBoxNew/tex_pet_bg_tips_yinzibg1_s.png",
      [3] = "UI/Atlas/PetBoxNew/tex_pet_bg_tips_yinzibg2_s.png",
      [4] = "UI/Atlas/PetBoxNew/tex_pet_bg_tips_yinzibg3_s.png",
      [5] = "",
      [6] = ""
    },
    rarityColor = {
      [1] = "#898E93",
      [2] = "#898E93",
      [3] = "#6CAADD",
      [4] = "#A394C4",
      [5] = "#D99738",
      [6] = "#A493B9"
    },
    rarityOutlineColor = {
      [1] = "#4B555F",
      [2] = "#4B555F",
      [3] = "#232F42",
      [4] = "#453E5A"
    }
  }
end

function module.bind()
  return {
    selected = false,
    show_lockBg = false,
    color_lockBg = C_Color(1, 1, 1, 0.7),
    active_goldNode = false,
    active_specialNode = false,
    active_specialLevel = false,
    active_levelList = false,
    levelList = {
      moduleName = "pages/Pet/cellDotStarItem"
    },
    active_line = true,
    active_debuffLine = false,
    color_line = C_Color(1, 1, 1, 0.3),
    show_rarity = false,
    active_newTag = false,
    active_mutationTag = false,
    active_isTalent = false,
    dnaTypeColor = C_Color.white,
    dnaTypeBgColor = C_Color.white,
    img_Delete = false,
    active_InnateLock = false,
    active_previewFx = false,
    anim_root = ""
  }
end

function module.methods()
  return {
    onClick_Choose = function(self)
      self:emit("onClick_Choose", self.bind)
    end
  }
end

function module:created(bindData, emitMethods, parent)
  self.playPreviewFxOnOpen = bindData and bindData.playPreviewFx == true
  module.super.created(self, bindData, emitMethods, parent)
end

function module:open()
  if not self.playPreviewFxOnOpen then
    return
  end
  self.playPreviewFxOnOpen = false
  self:playPreviewFx()
end

function module:refresh()
  self:refreshInfo()
end

function module:refreshData(data)
  self.bind.geneId = data.geneId
  self.bind.lock = data.lock
  self.bind.show_lockBg = data.lock == true
  self.bind.gene_skill = data.gene_skill
  self.bind.pos = data.pos
  self.bind.gene_name = data.gene_name
  self.bind.rarity = data.rarity
  self.bind.geneLv = data.geneLv
  self.bind.rectPos = nil
  self.bind.petId = data.petId
  self.bind.img_Delete = data.isRemoved == true or data.img_Delete == true
  self:refreshInfo()
end

function module:refreshDataWithSkillId(skillId, isRemoved)
  local skillIdInfo = skillId
  local skillLevelTpl = L_GameTpl:getSkillLevelTpl()
  local skillTpl = L_GameTpl:getSkillTpl()
  local petDna = L_GameTpl:getDnaTpl()
  local petDnaType = L_GameTpl:getPetDnaTypeTpl()
  local tpl = skillLevelTpl:getTplByIdAndLevel(skillId, 1)
  local nameTpl = skillTpl:getTplById(tonumber(skillLevelTpl:getSkillGroupId(tpl)))
  local dnaTpl = petDna:getTplById(tonumber(skillLevelTpl:getSkillGroupId(tpl)))
  local dnaRarity = petDna:getRarity(dnaTpl)
  local skillName = skillTpl:getName(nameTpl)
  local dnaType = petDna:getDnaType(dnaTpl)
  local dnaTypeTpl = petDnaType:getTplById(dnaType)
  local dnaTypeIcon = petDnaType:getIcon(dnaTypeTpl)
  local data = {
    geneId = skillId,
    skillName = skillName,
    rarity = dnaRarity,
    dnaTypeIcon = dnaTypeIcon
  }
  self.bind.geneId = data.geneId
  self.bind.skillName = data.skillName
  self.bind.rarity = data.rarity
  self.bind.dnaTypeIcon = data.dnaTypeIcon
  self.bind.img_Delete = isRemoved == true
  self:refreshInfo()
end

function module:setSelected(isSelected)
  self.bind.selected = isSelected
end

function module:playPreviewFx()
  self.bind.active_previewFx = true
  self.bind.anim_root = "anim_petfeed_attshow"
  L_AudioUtil.playSound("Play_SFX_System_UI_QibotGrowth_FactorFruit_Tag_Appear")
end

function module:close()
  self.playPreviewFxOnOpen = false
  self.bind.active_previewFx = false
end

function module:refreshInfo()
  local isPreviewNewGene = self.bind.isPreviewNewGene == true
  if self.bind.rectPos then
    self.bindComponents.geneTrans.localPosition = self.bind.rectPos
  end
  local displayName = L_PetStore:getGeneDisplayName(self.bind.skillName, self.bind.genePos, nil, self.bind.geneId)
  self.bind.geneNameText = displayName
  self:setImage("dnaTypeImg", self.bind.dnaTypeIcon)
  if not math.isEmpty(self.bind.geneId) then
    local isSpecialGene = self.bind.rarity >= #self.data.rarity
    local isTopGene = self.bind.rarity >= #self.data.rarity - 1
    self.bind.show_rarity = isTopGene
    if self.bind.show_rarity then
      if isSpecialGene then
        self.bind.color_lockBg = C_Color(0.3, 0.369, 0.53, 0.5)
      else
        self.bind.color_lockBg = C_Color(0.9843137, 0.8666667, 0.5843138, 0.7)
      end
      self.bind.active_goldNode = not isSpecialGene
      self.bind.active_specialNode = isSpecialGene
    else
      self.bind.color_lockBg = C_Color(1, 1, 1, 0.7)
    end
    if isSpecialGene then
      self.bind.color_line = C_Color(0.7058824, 0.8901961, 0.972549, 0.3)
    else
      self.bind.color_line = C_Color(1, 1, 1, 0.3)
    end
    local bgPath = self.data.rarity[self.bind.rarity]
    if self.bgRarity ~= bgPath then
      self.bgRarity = bgPath
      self:setImage("bg", bgPath)
    end
    if self.bindComponents.txt_name then
      if self.bind.show_rarity then
        local outlineHex = "#483a25"
        local _, outlineColor = C_ColorUtility.TryParseHtmlString(outlineHex)
        outlineColor.a = 0.4
        self.bindComponents.txt_name.style.outlineColor = outlineColor
      elseif self.bind.rarity == 5 then
        self.bindComponents.txt_name.style.outlineColor = C_Color(0, 0, 0, 0)
      else
        local outlineHex = self.data.rarityOutlineColor[self.bind.rarity]
        if outlineHex then
          local _, outlineColor = C_ColorUtility.TryParseHtmlString(outlineHex)
          outlineColor.a = 0.4
          self.bindComponents.txt_name.style.outlineColor = outlineColor
        end
      end
    end
    self.bind.active_levelList = not isSpecialGene
    self.bind.active_specialLevel = isSpecialGene
    if not isSpecialGene then
      self.star = self.bind.rarity - 2
      self.bind.active_line = true
      self.bind.active_debuffLine = false
      local starCount = 0 < self.star and self.star or 1
      if #self.bind.levelList ~= starCount or self._levelStar ~= self.star then
        self._levelStar = self.star
        local data = {}
        if 0 < self.star then
          for i = 1, self.star do
            table.insert(data, {start_color = 1})
          end
        else
          table.insert(data, {start_color = 0.5})
        end
        self.bind.levelList:clear()
        self.bind.levelList:insert_array(data)
      end
    end
    local isMutationTag = false
    local isNewTag = false
    local petItem = L_PetStore:getPetItem(self.bind.petId)
    if petItem then
      if not self.bind.hideMutationTag and petItem:hasMutationGene() and petItem:getMutationInfo().pos == self.bind.genePos then
        isMutationTag = true
      end
      if not self.bind.hideNewTag then
        isNewTag = isPreviewNewGene
        if not isNewTag and L_PetStore:checkIsNewGene(self.bind.petId, self.bind.genePos) then
          isNewTag = true
        end
      end
    end
    if isSpecialGene then
      self.bind.geneNameText = string.format("<color=#4c5e87>%s</color>", displayName)
      self.bind.active_line = true
      self.bind.active_debuffLine = false
      self.bind.dnaTypeColor = C_Color(1, 1, 1, 1)
      self.bind.dnaTypeBgColor = C_Color(0.234375, 0.3671875, 0.4179687, 0.3)
    elseif isTopGene then
      self.bind.geneNameText = string.format("<color=#FFD65B>%s</color>", displayName)
      self.bind.dnaTypeColor = C_Color(1, 0.8359375, 0.3554687, 1)
      self.bind.dnaTypeBgColor = C_Color(0, 0, 0, 0.3)
    elseif isMutationTag then
      self.bind.geneNameText = L_GameUtil.fillColor(displayName, self.data.rarityColor[self.bind.rarity])
    end
    if not isSpecialGene and not isTopGene then
      self.bind.dnaTypeColor = C_Color(1, 1, 1, 1)
      self.bind.dnaTypeBgColor = C_Color(0, 0, 0, 0.1)
    end
    self.bind.active_mutationTag = isMutationTag
    self.bind.active_newTag = isNewTag
  end
  local isInnateGene = L_PetStore:isInnateGene(self.bind.genePos, self.bind.geneId)
  self.bind.active_isTalent = isInnateGene and not self.bind.isKiboArena
  local isShiningGeneLocked = self:isShiningGeneLocked(isPreviewNewGene)
  self.bind.active_InnateLock = isInnateGene or isShiningGeneLocked
  if self.bind.active_InnateLock and self.bindComponents.txt_lockGene then
    local lockGeneKey = isInnateGene and "ui_talentgene_cannot_be_removed" or "ui_flashgene_cannot_be_removed"
    self.bindComponents.txt_lockGene.text = L_WordsTpl:getValue(lockGeneKey)
  end
  local darkenHelper = self.bindComponents.uiDarkenSafeHelper
  if darkenHelper then
    if self.bind.active_InnateLock then
      darkenHelper:SetGray()
    else
      darkenHelper:ResetColors()
    end
  end
  if not self.bindComponents.info_layout then
    return
  end
  local layoutKey = table.concat({
    displayName or "",
    tostring(self.bind.show_rarity),
    tostring(self.bind.active_specialNode),
    tostring(self.bind.active_levelList),
    tostring(self.bind.active_mutationTag),
    tostring(self.bind.active_newTag),
    tostring(self.bind.active_isTalent)
  }, "|")
  if self._layoutKey == layoutKey then
    return
  end
  self._layoutKey = layoutKey
  L_GameUtil.forceRebuildLayout(self.bindComponents.info_layout)
end

function module:isShiningGeneLocked(isPreviewNewGene)
  return not isPreviewNewGene and self.bind.lockShiningGene == true
end

function module:showTipBubbleWithCurrentInfo(bubbleDir)
  local skillId = self.bind.geneId
  if skillId == nil or skillId == -1 then
    return
  end
  local openTip = L_UI:getPage("pageTipBubble")
  if openTip ~= nil and (openTip.data or {}).tipBubbleSkillId == skillId then
    L_UI:close("pageTipBubble")
    return
  end
  local skillLevelTpl = L_GameTpl:getSkillLevelTpl()
  local skillTpl = L_GameTpl:getSkillTpl()
  local petDna = L_GameTpl:getDnaTpl()
  local petDnaType = L_GameTpl:getPetDnaTypeTpl()
  local tpl = skillLevelTpl:getTplByIdAndLevel(skillId, 1)
  local nameTpl = skillTpl:getTplById(tonumber(skillLevelTpl:getSkillGroupId(tpl)))
  local dnaTpl = petDna:getTplById(tonumber(skillLevelTpl:getSkillGroupId(tpl)))
  local dnaRarity = petDna:getRarity(dnaTpl)
  local skillName = skillTpl:getName(nameTpl)
  local skillDescribe = skillLevelTpl:getSkillDescribe(tpl)
  local dnaType = petDna:getDnaType(dnaTpl)
  local dnaTypeTpl = petDnaType:getTplById(dnaType)
  local dnaTypeIcon = petDnaType:getIcon(dnaTypeTpl)
  local data = {
    geneId = skillId,
    describe = skillDescribe,
    skillName = skillName,
    dnaTypeIcon = dnaTypeIcon,
    rarity = dnaRarity,
    show_lockBg = false,
    skillLevelTpl = tpl
  }
  local modulePetGeneSkillsTips_Path = "UI/Pages/Nest/modulePetGeneSkillsNestCoopTips.prefab"
  local modulePetGeneSkillsTips = "ui.pages.pet.new.modulePetGeneSkillsNestCoopTips"
  local dataList = {}
  table.insert(dataList, data)
  if bubbleDir == nil then
    bubbleDir = 0
  end
  local inData
  if bubbleDir == 0 then
    inData = {
      modulePetGeneSkillsTips_Path,
      modulePetGeneSkillsTips,
      dataList,
      self.bindComponents.root_rect,
      bubbleDir,
      true,
      1,
      C_Vector2(9, 14),
      C_Vector2(120, 0),
      C_Vector3(0, 0, 0)
    }
  else
    inData = {
      modulePetGeneSkillsTips_Path,
      modulePetGeneSkillsTips,
      dataList,
      self.bindComponents.root_rect,
      bubbleDir,
      true,
      1,
      C_Vector2(9, 14),
      C_Vector2(250, 0),
      C_Vector3(0, 0, 0)
    }
  end
  inData.tipBubbleSkillId = skillId
  inData[14] = true
  inData[15] = 10
  inData[16] = true
  L_UI:open("pageTipBubble", {data = inData})
end

local imageNodeName = {
  bg = "img_bg",
  dnaTypeImg = "img_skilltype"
}

function module:setImage(label, path)
  local comp = self.bindComponents[imageNodeName[label]]
  local go = comp and comp.gameObject
  if path == nil or path == "" then
    if go and go.activeSelf then
      go:SetActive(false)
    end
    return
  end
  if go and not go.activeSelf then
    go:SetActive(true)
  end
  if self.bind[label] == path then
    return
  end
  self.bind[label] = path
end

return module
