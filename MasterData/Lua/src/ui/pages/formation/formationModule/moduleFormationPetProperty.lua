local this = class("moduleFormationPetProperty", G_UIModuleBase)
this.InteractionMode = {Click = 1, Hover = 2}
this.interactionMode = this.InteractionMode.Click
local petBreakSkill = L_GameConstTpl:getData("PET_BREAKSKILLLIST", L_Const.GameTplType.int)
local petLearningEnumTpl = L_GameTpl:getPetLearingEnumTpl()
local battleInfoTpl = L_GameTpl:getBattleInfoTpl()
local petGradeTpl = L_GameTpl:getPetGradeTpl()
local petTalentTpl = L_GameTpl:getPetTalentTpl()
local _rectangleContainsScreenPoint = Unity.RectTransformUtility.RectangleContainsScreenPoint
local petTpl = L_GameTpl:getPetTpl()
local moduleGeneTipPath = "UI/Pages/PetBox/modulePetBoxGeneTip.prefab"
local moduleGeneTipLuaPath = "ui.pages.pet.new.modulePetBoxGeneTip"
local PropertyModulePosY = L_DeviceTpl:getIsPc() and 295 or 295
local PropertyModulePosY_New = L_DeviceTpl:getIsPc() and 570.5 or 438.5
local PropertyModuleArrowPosY = -9.8

function this.bind()
  return {
    go_content = false,
    modulePetBoxRating = {
      moduleName = "pages/pet/new/modulePetBoxRating"
    },
    modulePetNewSimpleTags = {
      moduleName = "pages/pet/new/modulePetNewSimpleTags"
    },
    cellPetSkill = {
      moduleName = "pages/pet/new/cellPetBoxSkill"
    },
    txt_petFavorLv = "",
    list_attribute = {
      moduleName = "pages/pet/cellAttrItem"
    },
    list_cellSkillItem = {
      moduleName = "pages/pet/new/cellPetNewSkill"
    },
    list_cellPetGene = {
      moduleName = "pages/pet/new/cellPetNewGene"
    },
    arrowActive = true,
    go_currentTab = false,
    icon_arrowLeft = false,
    txt_petName = "",
    go_crown = false,
    img_crown = "",
    go_battleSkillDetailBtn = false,
    go_tagInfoDetailBtn = false,
    go_detailContent = false,
    localPosition_propertyModule = nil,
    localPosition_propertyModuleArrow = nil,
    localEulerAngles_propertyModuleArrow = nil,
    go_onCloseBg = false,
    go_moduleTagInfos = false,
    module_petSkillTagInfo = {
      moduleName = "pages/pet/new/modulePetSkillTagInfo"
    },
    modulePetBoxAttrInfo = {
      moduleName = "pages/pet/new/modulePetBoxAttrInfo"
    },
    module_formationPetDetail = {
      type = "toggleModule",
      moduleFormationPetDetail = {
        assetName = "UI/pages/Formation/moduleFormationPetDetailContent",
        moduleName = "pages/formation/formationModule/moduleFormationPetDetailContent"
      }
    },
    module_formationPetDetailName = ""
  }
end

function this.methods()
  return {
    onClickClose = function(self)
      if self.closeOnBlank then
        self:showModuleInfo(false)
        return
      end
      if self:isHoverDetailOpen() then
        self:HideBattleSkillDetail()
        return
      end
      self:showModuleInfo(false)
    end,
    onPointEnter_content = function(self)
    end,
    onPointExit_content = function(self)
    end,
    onClick_battleSkillDetail = function(self)
      if self:isShowModuleInfoDetail() and C_InputManager.IsEnableGamePad then
        return
      end
      self:ShowBattleSkillDetail()
    end,
    onClick_battleSkillDetail_small = function(self)
      self:ShowBattleSkillDetail()
    end,
    cellPetSkill = {
      onClick_Choose = function(self, data)
        if C_InputManager.IsEnableGamePad then
          self.pageTipBuddleOpen = L_UI:checkPageOpen("pageTipBubble")
          self:showSkillTip()
        end
      end,
      onClick_Down = function(self, data)
        self.pageTipBuddleOpen = L_UI:checkPageOpen("pageTipBubble")
      end,
      onClick_Up = function(self, data)
        self:showSkillTip()
      end
    },
    list_cellPetGene = {
      onClick_Choose = function(self, data)
        self:showGeneSkillTip()
      end
    },
    onClickOpenTip = function(self)
      self:showGeneSkillTip()
    end
  }
end

function this:Init(data)
  self.bind.go_content = data.isShow
  self.arrowActive = data.arrowActive
  self:initInfo(data.guid)
  self.hover = false
  self.enableDetailBtn = false
  self.isShow = data.isShow
  self._battleSkillShortCutActive = true
end

function this:refreshGamepadBottomCutsGroup()
  local uiIABinding = self.bindComponents.UIInputActionBinding
  if not L_CommonUtil.isValid(uiIABinding) then
    printf("[BottomCutsDebug] moduleFormationPetProperty binding invalid")
    return
  end
  local suffix = self:getModulePageName() == "pageHero" and "_Offset" or ""
  local areaNames = {"Default", "Tip"}
  for _, areaName in ipairs(areaNames) do
    uiIABinding:SetBottomCutsGroupInitName(areaName .. suffix, areaName, true)
  end
  printf("[BottomCutsDebug]", "moduleFormationPetProperty pageName=", tostring(self:getModulePageName()), "suffix=", suffix)
end

function this:initInfo(guid, isdue, isFormation)
  L_ProfilerUtil.BeginSample("moduleFormationPetProperty.initInfo")
  local pet = L_PetStore:getPetItem(guid)
  self.pet = pet
  self.isNewPanel = isdue or isFormation
  self.bind.arrowActive = self.arrowActive ~= false
  self.bind.icon_arrowLeft = false
  self.isdue = isdue
  self:refreshTagInfos(pet, isdue)
  local property
  if not math.isEmpty(pet.hero_id) then
    property = L_PetStore:getPetProperty(pet)
  else
    property = L_PetStore:getPetOriginalProperty(pet)
  end
  if self.bindComponents.rootAnim and not isdue then
    self.bindComponents.rootAnim:Play("anim_formation_pet_detail_show")
  end
  self.bind.txt_petName = pet:getPetName()
  self:refreshCrownIcon(pet)
  self.modules.modulePetBoxRating:setGuid(guid)
  self.modules.modulePetNewSimpleTags:setGuidStyle(guid, true)
  if self.isKiboDuelFormation or isFormation then
    self.modules.modulePetBoxAttrInfo:setGuid(guid, isdue)
  end
  local list = L_PetStore:getPetSkills(pet, false, false, true)
  local skillInfoList
  if isdue then
    skillInfoList = L_PetStore:getPetKiboDuelSkills(pet)
  else
    skillInfoList = list
  end
  for i, v in pairs(skillInfoList) do
    v.skillLv = string.gsub(v.skillLv, "Lv.", "")
  end
  L_ProfilerUtil.BeginSample("initInfo.list_cellSkillItem")
  self:refreshFixedSkillList(skillInfoList)
  L_ProfilerUtil.EndSample()
  if self.modules.cellPetSkill then
    self.modules.cellPetSkill:setSkillList(skillInfoList)
    self.modules.cellPetSkill:hideSkillName()
  end
  self.tipsData = {}
  for i, v in ipairs(skillInfoList) do
    table.insert(self.tipsData, {kiboInfo = v})
  end
  L_ProfilerUtil.BeginSample("initInfo.list_cellPetGene")
  local genelist = L_PetStore:getPetSkills(pet, true, true, false, isdue)
  table.sort(genelist, function(a, b)
    return a.genePos < b.genePos
  end)
  for k, gene in ipairs(genelist) do
    gene.index = k
    gene.lock = gene.show_lockBg == true
    gene.hideNewTag = true
    gene.hideMutationTag = true
  end
  self:refreshFixedGeneList(genelist)
  L_ProfilerUtil.EndSample()
  self.bind.txt_petFavorLv = tostring(pet:petFavorLv())
  if self.enableDetailBtn then
    self:setDetailPanelPos()
    self:buildBattleSkillTipContent(isdue)
  end
  if self.modules.module_petSkillTagInfo then
    self.modules.module_petSkillTagInfo:setClickCallback(handler(self, self.onSwitchPetSkillTagInfo))
    self.modules.module_petSkillTagInfo:setTagInfoShortCutActive(false)
  end
  L_ProfilerUtil.EndSample()
end

function this:refreshFixedSkillList(items)
  self.bind.list_cellSkillItem:freshAll(items)
end

function this:refreshFixedAttrList(items)
  self.bind.list_attribute:freshAll(items)
end

function this:refreshFixedGeneList(items)
  self.bind.list_cellPetGene:clear()
  self.bind.list_cellPetGene:insert_array(items)
end

function this:refreshCrownIcon(pet)
  if not pet or not pet.comprehension then
    self.bind.go_crown = false
    return
  end
  local totalIV = L_PetStore:getPetSixDimPotentialQualification(pet)
  local talentGradeTpl = L_PetStore:getPetTalentGradeTplByTotalIV(totalIV)
  if talentGradeTpl then
    local pixelIcon = petTalentTpl:getPixelIcon(talentGradeTpl)
    if not string.isEmpty(pixelIcon) then
      self.bind.img_crown = pixelIcon
      self.bind.go_crown = true
      return
    end
  end
  self.bind.go_crown = false
end

function this:registerShortCut()
end

function this:unregisterShortCut()
end

function this:ensureDetailModuleLoaded()
  local mds = self.modules and self.modules.module_formationPetDetail
  local detail = mds and mds.moduleFormationPetDetail
  if detail == nil then
    return nil
  end
  if self._detailModule ~= detail then
    self._detailModule = detail
    self._detailModuleBound = false
    detail:setHost(self)
  end
  if not detail.isBind and self.bind.module_formationPetDetailName == "" then
    self.bind.module_formationPetDetailName = "moduleFormationPetDetail"
  end
  if detail.isBind and not self._detailModuleBound then
    self._detailModuleBound = true
    self:onDetailModuleBound()
  end
  return detail
end

function this:onDetailModuleBound()
  local detail = self._detailModule
  if detail == nil then
    return
  end
  if self._pendingTagData then
    detail:refreshPetSkillShowTags(self._pendingTagData)
    self._pendingTagData = nil
  end
  if self._battleSkillShortCutActive then
    detail:setBattleSkillShortCut(true)
  end
end

function this:setBattleSkillShortCut(active)
  self._battleSkillShortCutActive = active
  local detail = self._detailModule
  if detail and detail.isBind then
    detail:setBattleSkillShortCut(active)
  end
end

function this:hideModuleInfo()
  local detail = self._detailModule
  if detail and detail.isBind then
    detail.modules.battleSkill:resetToggleAnimState()
  end
  self.bind.go_content = false
  self:setBattleSkillShortCut(false)
  self:HideBattleSkillDetail()
  self:closeGeneSkillTip()
  self:HidePetSkillTagInfo()
  if self._hideInfoCallback then
    self._hideInfoCallback()
  end
end

function this:showModuleInfo(isShow, guid, isdue, gesture, isFormation)
  local detail = self._detailModule
  if isShow and detail and detail:checkIsToggleAnim() then
    return
  end
  self:refreshGamepadBottomCutsGroup()
  local wasShow = self.isShow
  self.isShow = isShow
  self.bind.go_content = isShow
  if isShow then
    self:closeGeneSkillTip()
    self:initInfo(guid, isdue, isFormation)
    self:refreshDetailCloseBg()
    self:setBattleSkillShortCut(true)
  else
    self:setBattleSkillShortCut(false)
  end
  if not wasShow and self.isShow and self._showInfoCallback then
    self._showInfoCallback()
  end
end

function this:showModuleInfoDirect(isShow)
  self.bind.go_content = isShow
  self.isShow = isShow
  self:setBattleSkillShortCut(isShow)
end

function this:isShowModuleInfo()
  return self.bind.go_content and self.isShow
end

function this:isShowModuleInfoDetail()
  local detail = self._detailModule
  return detail ~= nil and detail:isShowBattleSkillDetail()
end

function this:getArrowContentRect()
  return self.bindComponents.rect_bg
end

function this:getOriginalTipPosition()
  local position = self.bindComponents.localPosition_detailContent.localPosition
  self.originalPositionDetailContentX = math.abs(position.x)
end

function this:openDetailBtn()
  self.enableDetailBtn = true
  local enabled = self.detailTipEnabled ~= false
  self.bind.go_detailContent = enabled
  self.bind.go_tagInfoDetailBtn = enabled
end

function this:setDetailTipEnabled(enabled)
  self.detailTipEnabled = enabled
  self.bind.go_detailContent = self.enableDetailBtn and enabled
  self.bind.go_tagInfoDetailBtn = self.enableDetailBtn and enabled
  if enabled then
    return
  end
  self:HideBattleSkillDetail()
  self:closeGeneSkillTip()
  if not L_UI:checkPageOpen("pageTipBubble") then
    return
  end
  local tipBubble = L_UI:getPage("pageTipBubble")
  local targetRect = tipBubble and tipBubble.data and tipBubble.data[4]
  local skillItemRect = self.modules.cellPetSkill and self.modules.cellPetSkill.bindComponents and self.modules.cellPetSkill.bindComponents.skillItemTrans
  if targetRect == self.bindComponents.rect_bg or targetRect == skillItemRect then
    L_UI:close("pageTipBubble")
  end
end

function this:setInteractionMode(mode)
  self.interactionMode = mode
  self:refreshDetailCloseBgHierarchy()
  self:refreshDetailCloseBg()
end

function this:setClickBlankCloseEnabled(enabled)
  self.closeOnBlank = enabled
  self:refreshDetailCloseBg()
end

function this:open()
  self:refreshGamepadBottomCutsGroup()
  self.detailContentTransform = self.bindComponents.localPosition_detailContent
  self.closeBgTransform = self.bindComponents.rect_bg.parent:Find("closeBg")
  self.closeBgOriginalParent = self.closeBgTransform.parent
  self.closeBgOriginalSiblingIndex = self.closeBgTransform:GetSiblingIndex()
  self.closeBgLayoutElement = self.closeBgTransform.gameObject:AddComponent(typeof(Unity.UI.LayoutElement))
  self.closeBgLayoutElement.ignoreLayout = true
  self:getOriginalTipPosition()
  self:registerShortCut()
  self.pageTipBuddleOpen = false
end

function this:preBind()
  self._detailModule = nil
  self._detailModuleBound = false
  if self.bind.module_formationPetDetailName ~= "" then
    self.bind.module_formationPetDetailName = ""
  end
end

function this:showSkillTip()
  if self.isKiboDuelFormation then
    self:ShowBattleSkillDetail()
    return
  end
  if self.detailTipEnabled == false then
    return
  end
  if table.isEmpty(self.tipsData) then
    return
  end
  if not self.pageTipBuddleOpen then
    local tipAnchor
    if self.modules.cellPetSkill and self.modules.cellPetSkill.bindComponents and self.modules.cellPetSkill.bindComponents.skillItemTrans then
      tipAnchor = self.modules.cellPetSkill.bindComponents.skillItemTrans
    end
    if tipAnchor == nil then
      return
    end
    local temp = {
      skillData = self.tipsData,
      pet = self.pet
    }
    L_UI:open("pageTipBubble", {
      data = {
        "UI/Pages/PetBox/modulePetSkillTips.prefab",
        "ui.pages.pet.new.modulePetSkillTips",
        temp,
        tipAnchor,
        0,
        true,
        1,
        C_Vector2(32, 10),
        C_Vector2(300, 2),
        nil,
        nil,
        nil,
        nil,
        true
      }
    })
  else
    L_UI:close("pageTipBubble")
  end
end

function this:showGeneSkillTip()
  if self.detailTipEnabled == false then
    return
  end
  if L_UI:checkPageOpen("pageTipBubble") then
    L_UI:close("pageTipBubble")
    return
  end
  self:refreshGeneSkillTip()
end

function this:refreshGeneSkillTip()
  if self.detailTipEnabled == false or table.isEmpty(self.pet) then
    return
  end
  self:HideBattleSkillDetail()
  self:HidePetSkillTagInfo()
  local tipAnchor = self.bindComponents.rect_bg
  if tipAnchor == nil then
    return
  end
  local bubbleDir = self:getGeneTipBubbleDir()
  L_UI:open("pageTipBubble", {
    data = {
      moduleGeneTipPath,
      moduleGeneTipLuaPath,
      self.pet,
      tipAnchor,
      bubbleDir,
      true,
      1,
      C_Vector2(10, 10),
      C_Vector2.zero,
      nil,
      false,
      true,
      {bubbleDir},
      true,
      nil,
      true,
      "formationBoard",
      ignoreScrollClose = true
    },
    showCloseBg = false
  })
end

function this:getGeneTipBubbleDir()
  if self.forceDetailExpandRight or self.bindComponents.moduleFormation.localPosition.x < 0 then
    return 2
  end
  return 0
end

function this:closeGeneSkillTip()
  if not L_UI:checkPageOpen("pageTipBubble") then
    return
  end
  local tipBubble = L_UI:getPage("pageTipBubble")
  local targetRect = tipBubble and tipBubble.data and tipBubble.data[4]
  if targetRect == nil or targetRect == self.bindComponents.rect_bg then
    L_UI:close("pageTipBubble")
  end
end

function this:close()
  self:restoreDetailCloseBgHierarchy()
  self:setBattleSkillShortCut(false)
  L_TimerManager:clearTimer(self)
end

function this:ShowBattleSkillDetail()
  if self.detailTipEnabled == false then
    return
  end
  local detail = self:ensureDetailModuleLoaded()
  if detail == nil then
    return
  end
  detail:buildBattleSkillTipContent(self.tipsData, self.pet, self.isdue)
  if detail:checkIsToggleAnim() then
    return
  end
  self:setDetailPanelPos()
  self:HidePetSkillTagInfo()
  local show = not detail:isShowBattleSkillDetail()
  if show and L_UI:checkPageOpen("pageTipBubble") then
    L_UI:close("pageTipBubble")
  end
  detail:showBattleSkillDetail(show, self.left)
  self:refreshDetailCloseBg()
  if self._showBattleSkillDetailCallback then
    self._showBattleSkillDetailCallback()
  end
end

function this:HideBattleSkillDetail()
  local wasShow = self:isShowModuleInfoDetail()
  local detail = self._detailModule
  if detail then
    detail:hideBattleSkillDetail()
  end
  self:refreshDetailCloseBg()
  if wasShow and self._hideBattleSkillDetailCallback then
    self._hideBattleSkillDetailCallback()
  end
end

function this:isHoverDetailOpen()
  return self.interactionMode == self.InteractionMode.Hover and self:isShowModuleInfoDetail()
end

function this:refreshDetailCloseBg()
  self.bind.go_onCloseBg = self.closeOnBlank and self.bind.go_content or self:isHoverDetailOpen()
end

function this:refreshDetailCloseBgHierarchy()
  if self.interactionMode ~= self.InteractionMode.Hover then
    self:restoreDetailCloseBgHierarchy()
    return
  end
  self.closeBgTransform:SetParent(self.bindComponents.rect_bg, false)
  self.closeBgTransform:SetSiblingIndex(self.detailContentTransform:GetSiblingIndex())
end

function this:restoreDetailCloseBgHierarchy()
  if self.closeBgTransform.parent == self.closeBgOriginalParent then
    return
  end
  self.closeBgTransform:SetParent(self.closeBgOriginalParent, false)
  self.closeBgTransform:SetSiblingIndex(self.closeBgOriginalSiblingIndex)
end

function this:HidePetSkillTagInfo()
  local detail = self._detailModule
  if detail then
    detail:hidePetSkillTagInfo()
  end
end

function this:buildBattleSkillTipContent(isDue)
  local detail = self._detailModule
  if detail == nil or not detail.isBind then
    return
  end
  detail:buildBattleSkillTipContent(self.tipsData, self.pet, isDue)
end

function this:showSkillDetailSp(isOn)
  local detail = self._detailModule
  if detail then
    detail:showSkillDetailSp(isOn)
  end
end

function this:getHoverRectTransforms()
  local rects = {
    self.bindComponents.rect_bg
  }
  local detail = self._detailModule
  if detail then
    for _, rect in ipairs(detail:getHoverRectTransforms()) do
      table.insert(rects, rect)
    end
  end
  return rects
end

function this:checkMobileHover(screenPos)
  local uiCamera = C_CameraManager.uiCamera
  for _, rect in ipairs(self:getHoverRectTransforms()) do
    if rect and rect.gameObject.activeInHierarchy and _rectangleContainsScreenPoint(rect, screenPos, uiCamera) then
      return true
    end
  end
  return false
end

function this:setKiboFormationState()
  self.isKiboDuelFormation = true
  self.bind.go_onCloseBg = false
  self.modules.module_petSkillTagInfo:setKiboFormationState()
end

function this:onSwitchPetSkillTagInfo()
  local detail = self:ensureDetailModuleLoaded()
  if detail and detail:checkIsToggleAnim() then
    return
  end
  self:HideBattleSkillDetail()
  self:closeGeneSkillTip()
  local show = false
  if detail and detail.isBind then
    show = detail:switchPetSkillTagInfo()
  end
  if self._switchPetSkillTagInfoCallback then
    self._switchPetSkillTagInfoCallback()
  end
end

function this:onSwitchPetSkillDetail()
  local detail = self._detailModule
  if detail then
    detail:onSwitchPetSkillDetail()
  end
end

function this:onHoverAreaChanged()
  if self._hoverAreaChangedCallback then
    self._hoverAreaChangedCallback()
  end
end

function this:setLocalPosAndArrowInRect(targetPosX, targetPosY, parentRect, go)
  local moduleRect = self.bindComponents.rect_moduleFormationPetProperty
  local bgRect = self.bindComponents.rect_bg
  local arrowContentRect = self:getArrowContentRect()
  if moduleRect == nil or parentRect == nil or go == nil or arrowContentRect == nil or bgRect == nil then
    return
  end
  C_Canvas.ForceUpdateCanvases()
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(bgRect)
  local panelHalfWidth = bgRect.rect.width * 0.5
  local bgHeight = bgRect.rect.height
  local bgOffset = bgRect.anchoredPosition.y
  local parentHalfWidth = parentRect.rect.width * 0.5
  local parentHalfHeight = parentRect.rect.height * 0.5
  local minX = -parentHalfWidth + panelHalfWidth
  local maxX = parentHalfWidth - panelHalfWidth
  local finalX = math.clamp(targetPosX, minX, maxX)
  local bgVisualBottom = bgOffset
  local bgVisualTop = bgOffset + bgHeight
  local gap = PropertyModulePosY + bgOffset
  local goHalfHeight = 0
  local goRect = go:GetComponent("RectTransform")
  if goRect then
    goHalfHeight = goRect.rect.height * 0.5
  end
  local upY = targetPosY + gap - bgVisualBottom + goHalfHeight
  local downY = targetPosY - gap - bgVisualTop - goHalfHeight
  local canUp = parentHalfHeight >= upY + bgVisualTop and upY + bgVisualBottom >= -parentHalfHeight
  local canDown = parentHalfHeight >= downY + bgVisualTop and downY + bgVisualBottom >= -parentHalfHeight
  local finalY, arrowPosY, arrowDir
  if canUp then
    finalY = upY
    arrowPosY = PropertyModuleArrowPosY
    arrowDir = -90
  elseif canDown then
    finalY = downY
    arrowPosY = bgHeight - PropertyModuleArrowPosY
    arrowDir = 90
  else
    finalY = math.clamp(upY, -parentHalfHeight - bgVisualBottom, parentHalfHeight - bgVisualTop)
    if targetPosY <= finalY then
      arrowPosY = PropertyModuleArrowPosY
      arrowDir = -90
    else
      arrowPosY = bgHeight - PropertyModuleArrowPosY
      arrowDir = 90
    end
  end
  self.bind.localPosition_propertyModule = L_Vector3.new(finalX, finalY, 0)
  local targetPosArrowX = arrowContentRect.transform:InverseTransformPoint(go.transform.position).x
  local arrowMargin = 10
  local minArrowX = -panelHalfWidth + arrowMargin
  local maxArrowX = panelHalfWidth - arrowMargin
  targetPosArrowX = math.clamp(targetPosArrowX, minArrowX, maxArrowX)
  self.bind.localPosition_propertyModuleArrow = L_Vector3.new(targetPosArrowX, arrowPosY, 0)
  self.bind.localEulerAngles_propertyModuleArrow = L_Vector3.new(0, 0, arrowDir)
end

function this:setLocalPosAndArrow(targetPosX, halfScreenWidth, go)
  local bgRect = self:getArrowContentRect()
  local halfWidth = bgRect.rect.width * 0.5
  local panelCenterX = math.clamp(targetPosX, -halfScreenWidth + halfWidth, halfScreenWidth - halfWidth)
  local modulePosX = panelCenterX - bgRect.anchoredPosition.x
  local propertyModulePosY = self:getPropertyModulePosY()
  self.bind.localPosition_propertyModule = L_Vector3.new(modulePosX, propertyModulePosY, 0)
  local targetPosArrowX = bgRect.transform:InverseTransformPoint(go.transform.position).x
  self.bind.localPosition_propertyModuleArrow = L_Vector3.new(targetPosArrowX, PropertyModuleArrowPosY, 0)
end

function this:setLocalPosWithoutArrow(posX, boardHeightDelta)
  local y = self:getPropertyModulePosY()
  if boardHeightDelta ~= nil then
    y = y + boardHeightDelta
  end
  self.bind.localPosition_propertyModule = L_Vector3.new(posX, y, 0)
  self.bind.arrowActive = false
end

function this:getBoardHeight()
  local rect = self.bindComponents.rect_bg
  if not rect then
    return 0
  end
  C_Canvas.ForceUpdateCanvases()
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rect)
  return rect.rect.height
end

function this:getPropertyModulePosY()
  return self.isNewPanel and PropertyModulePosY_New or PropertyModulePosY
end

function this:setDetailPanelPos()
  local moduleFormationPosX = self.bindComponents.moduleFormation.localPosition.x
  local detailContent = self.bindComponents.localPosition_detailContent
  local originalPositionX = self.originalPositionDetailContentX
  if originalPositionX == nil then
    self:getOriginalTipPosition()
    originalPositionX = self.originalPositionDetailContentX
  end
  local currentPosition = detailContent.localPosition
  if self.forceDetailExpandRight or moduleFormationPosX < 0 then
    detailContent.localPosition = L_Vector3.new(originalPositionX, currentPosition.y, currentPosition.z)
    self.left = true
  else
    detailContent.localPosition = L_Vector3.new(-originalPositionX, currentPosition.y, currentPosition.z)
    self.left = false
  end
end

function this:playToggleAnim()
  if self.bindComponents and self.bindComponents.toggleAnimation and not self.isKiboDuelFormation then
    self.bindComponents.toggleAnimation:PlayMapChangeAnimation()
  end
end

function this:playToggleAnimation()
  self:playToggleAnim()
end

function this:refreshTagInfos(pet, isdue)
  if isdue then
    local petId = pet.id
    local tpl = petTpl:getTplById(petId)
    local tags = petTpl:getKiboDuelTag(tpl)
    local data = {}
    for _, id in ipairs(tags) do
      table.insert(data, {tagId = id})
    end
    self.bind.go_moduleTagInfos = true
    self.modules.module_petSkillTagInfo:setSwitchShowCallback(nil)
    self.modules.module_petSkillTagInfo:refreshTagList(pet)
    local detail = self._detailModule
    if detail ~= nil then
      detail:refreshPetSkillShowTags(data)
    else
      self._pendingTagData = data
    end
  else
    self.bind.go_moduleTagInfos = false
  end
end

function this:setCallbacks(callbacks)
  if not callbacks then
    return
  end
  if callbacks.showInfoCallback then
    self._showInfoCallback = callbacks.showInfoCallback
  end
  if callbacks.hideInfoCallback then
    self._hideInfoCallback = callbacks.hideInfoCallback
  end
  if callbacks.showBattleSkillDetailCallback then
    self._showBattleSkillDetailCallback = callbacks.showBattleSkillDetailCallback
  end
  if callbacks.hideBattleSkillDetailCallback then
    self._hideBattleSkillDetailCallback = callbacks.hideBattleSkillDetailCallback
  end
  if callbacks.switchPetSkillTagInfoCallback then
    self._switchPetSkillTagInfoCallback = callbacks.switchPetSkillTagInfoCallback
  end
  if callbacks.hoverAreaChangedCallback then
    self._hoverAreaChangedCallback = callbacks.hoverAreaChangedCallback
  end
end

function this:clearCallbacks()
  self._showInfoCallback = nil
  self._hideInfoCallback = nil
  self._showBattleSkillDetailCallback = nil
  self._hideBattleSkillDetailCallback = nil
  self._switchPetSkillTagInfoCallback = nil
  self._hoverAreaChangedCallback = nil
end

return this
