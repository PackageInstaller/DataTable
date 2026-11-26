local this = class("modulePetSkillTips", G_UIModuleBase)
local petTpl = L_GameTpl:getPetTpl()
local SHORTCUT_AUDIO_EVENT = "Play_SFX_System_UI_General_Click"
local SWITCH_SKILL_DETAIL_ACTION = "GamepadUI/GamepadUI_West"
local offsetBottomMobile = 7

function this.bind()
  return {
    list_capacity = {
      moduleName = "pages/pet/new/cellPetNewTipSkill"
    },
    active_switchSkillDetailShortCut = true,
    active_gamepadTip = true,
    txt_switchSkillDetailShortCut = "",
    tog_detail = nil,
    go_showTab = false,
    tabList = {
      moduleName = "pages/pet/new/cellPetSkillTipsTab"
    },
    tabGroupSelectIndex = nil,
    go_moduleTagInfos = false,
    module_petSkillTagInfo = {
      moduleName = "pages/pet/new/modulePetSkillTagInfo"
    }
  }
end

function this.methods()
  return {
    onValueChanged_detail = function(self, isOn)
      if self.isToggleAnim then
        self.bind.tog_detail = not isOn
        return
      end
      L_PetStore:setShowPetSkillDetail(isOn)
      self:showDetail(isOn)
      self:playToggleAnim()
      self:playDetailToggleAnim(isOn)
      self:setToggleAnim(true)
    end,
    onSelectTab = function(self, id)
      self:onClickCellTab(id)
      self:playToggleAnim()
    end
  }
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  self.curIsBattleSkill = false
  if L_DeviceTpl:getIsPc() then
    offsetBottomMobile = 0
  end
end

function this:open()
  local showShortCut = L_DeviceTpl:getIsPc()
  self.bind.active_switchSkillDetailShortCut = showShortCut and not C_InputManager.IsEnableGamePad
  self.bind.active_gamepadTip = C_InputManager.IsEnableGamePad
  if showShortCut then
    local shortCutKeyStr = "E"
    self.bind.txt_switchSkillDetailShortCut = shortCutKeyStr
  end
  self:createSwitchSkillDetailGamepadIcon()
  self:registerShortCut()
  local action = C_InputManager_KeyType.SwitchSkillTip and C_InputManager.GetAction(tostring(C_InputManager_KeyType.SwitchSkillTip))
  local shortCutStr = "Q"
  local tabListData = {
    {
      txt_name = L_WordsTpl:getValue("ui_kibo_info_text_1"),
      tabGroupId = 0,
      txt_shortCut = shortCutStr
    },
    {
      txt_name = L_WordsTpl:getValue("ui_kibo_info_text_2"),
      tabGroupId = 1,
      txt_shortCut = shortCutStr
    }
  }
  self.bind.tabList:clear()
  self.bind.tabList:insert_array(tabListData)
  self:registerGamepadEvents()
end

function this:createSwitchSkillDetailGamepadIcon()
  local node = self.bindComponents.go_switchSkillDetailGamepadShortCut
  if not node or not L_CommonUtil.isValid(node) then
    return
  end
  self._switchSkillDetailShortKey = L_ShortCutManager:addShortKeyFlag(self, SWITCH_SKILL_DETAIL_ACTION, L_Const.AnchorType.Middle, node.transform, L_Vector3.new(0, 0, 0), 1)
  if self._switchSkillDetailShortKey then
    L_ShortCutManager:setShortKeyActive(self, SWITCH_SKILL_DETAIL_ACTION, C_InputManager.IsEnableGamePad)
  end
end

function this:close()
  self:unregisterGamepadEvents()
  self:unregisterShortCut()
  L_ShortCutManager:clearShortKeyFlag(self)
  self._switchSkillDetailShortKey = nil
  self.isEnable = false
  this.super.close(self)
end

function this:checkIsToggleAnim()
  return self.isToggleAnim
end

function this:setToggleAnim(isToggleAnim)
  self.isToggleAnim = isToggleAnim
  Timer.once(0.5, function()
    self.isToggleAnim = not isToggleAnim
    self:resetToggleAnimState()
  end, self, self.gameObject)
end

function this:playDetailToggleAnim(isOn)
  if not self.bindComponents then
    return
  end
  local rightAnim = self.bindComponents.RightSelectAnim
  local leftAnim = self.bindComponents.LeftSelectAnim
  if not rightAnim or not leftAnim then
    return
  end
  if isOn then
    leftAnim:Stop()
    rightAnim:Rewind("anim_commonBtn_PressedON")
    rightAnim:Play("anim_commonBtn_PressedON")
  else
    rightAnim:Stop()
    leftAnim:Rewind("anim_commonBtn_PressedOFF")
    leftAnim:Play("anim_commonBtn_PressedOFF")
  end
end

function this:resetToggleAnimState()
  self.isToggleAnim = false
  if not self.bindComponents then
    return
  end
  local rightAnim = self.bindComponents.RightSelectAnim
  local leftAnim = self.bindComponents.LeftSelectAnim
  if not rightAnim or not leftAnim then
    return
  end
  rightAnim:Stop()
  leftAnim:Stop()
  if self.bind.tog_detail then
    rightAnim:Play("anim_commonBtn_PressedON")
    local state = rightAnim.get_Item and rightAnim:get_Item("anim_commonBtn_PressedON")
    if state then
      state.normalizedTime = 1
    end
    rightAnim:Sample()
    rightAnim:Stop()
  else
    leftAnim:Play("anim_commonBtn_PressedOFF")
    local state = leftAnim.get_Item and leftAnim:get_Item("anim_commonBtn_PressedOFF")
    if state then
      state.normalizedTime = 1
    end
    leftAnim:Sample()
    leftAnim:Stop()
  end
end

function this:SwitchSkillTip()
  if self.isToggleAnim then
    return
  end
  if not self.bind then
    return
  end
  L_AudioUtil.playSound(SHORTCUT_AUDIO_EVENT)
  local isOn = not self.bind.tog_detail
  L_PetStore:setShowPetSkillDetail(isOn)
  self:showDetail(isOn)
  self:playDetailToggleAnim(isOn)
  self:setToggleAnim(true)
  if self.parentScript and self.parentScript.onHoverAreaChanged then
    self.parentScript:onHoverAreaChanged()
  end
  self:playToggleAnim()
end

function this:switchSkillTab()
  if self.skillInfoOnly then
    return
  end
  L_AudioUtil.playSound(SHORTCUT_AUDIO_EVENT)
  self:switchSkillType(not self.curIsBattleSkill)
  self:updateCurSelectTab()
  self:playToggleAnim()
end

function this:registerShortCut()
  L_ShortCutManager:registerShortCut("pagePetBox", C_InputManager_KeyType.SwitchSkillTip, function()
    self:switchSkillTab()
  end)
  L_ShortCutManager:registerShortCut("pagePetBox", C_InputManager_KeyType.SwitchSkillDetail, function()
    if not self.isKiboArena then
      self:SwitchSkillTip()
    end
  end)
  local pageName = self:getModulePageName()
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.EGamepadUI_L1, function()
    if not self.gameObject.activeInHierarchy then
      return
    end
    if not self.curIsBattleSkill then
      return
    end
    self:switchSkillTab()
  end)
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.EGamepadUI_R1, function()
    if not self.gameObject.activeInHierarchy then
      return
    end
    if self.curIsBattleSkill then
      return
    end
    self:switchSkillTab()
  end)
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.EGamepadUI_Square, function()
    if C_UIPageAreaStateMachine.instance.CurrentState.pageName == "pageHero" then
      return
    end
    if not self.gameObject.activeInHierarchy then
      return
    end
    if not self.isKiboArena then
      self:SwitchSkillTip()
    end
  end)
end

function this:unregisterShortCut()
  L_ShortCutManager:unregisterShortCut("pagePetBox", C_InputManager_KeyType.SwitchSkillTip)
  L_ShortCutManager:unregisterShortCut("pagePetBox", C_InputManager_KeyType.SwitchSkillDetail)
  local pageName = self:getModulePageName()
  L_ShortCutManager:unregisterShortCut(pageName, C_InputManager_KeyType.EGamepadUI_L1)
  L_ShortCutManager:unregisterShortCut(pageName, C_InputManager_KeyType.EGamepadUI_R1)
  L_ShortCutManager:unregisterShortCut(pageName, C_InputManager_KeyType.EGamepadUI_Square)
end

function this:buildModuleList(listData, pet, skillInfoOnly, isDue)
  self.skillInfoOnly = skillInfoOnly or false
  self.skillInfoOnlyAndDue = skillInfoOnly and isDue or false
  self.isKiboArena = isDue
  self.curListData = listData
  self:InternalSetDatas(pet)
end

function this:Init(data)
  self.skillInfoOnly = data.skillInfoOnly or false
  self.skillInfoOnlyAndDue = self.skillInfoOnly and data.isDue or false
  self.curListData = data.skillData
  self:InternalSetDatas(data.pet)
end

function this:InternalSetDatas(petInfo)
  self.curKiboDuelListData = self:getKiboDuelSkillListData(petInfo)
  if self.skillInfoOnly then
    self.curIsBattleSkill = self.skillInfoOnlyAndDue or false
  end
  self:refreshTagInfos(petInfo)
  self:setSkillInfos()
  self:updateCurSelectTab()
  self.bind.tog_detail = L_PetStore:isShowPetSkillDetail()
  if self.bind.tog_detail == true then
    self:showDetail(true)
  end
  self:resetToggleAnimState()
end

function this:switchSkillType(_curIsBattleSkill)
  self.curIsBattleSkill = _curIsBattleSkill
  if not self.curListData then
    return
  end
  self:updateTagInfoShowState()
  self:setSkillInfos(true)
end

function this:fixListData()
  if self.curIsBattleSkill then
    return self.curKiboDuelListData or {}
  end
  return self.curListData or {}
end

function this:refreshModule(listData)
  self.curListData = listData
  self.curKiboDuelListData = self:getKiboDuelSkillListData(self.pet)
  self:setSkillInfos()
end

function this:getKiboDuelSkillListData(petInfo)
  if not petInfo then
    return {}
  end
  local list = L_PetStore:getPetKiboDuelSkills(petInfo)
  local data = {}
  for _, v in ipairs(list) do
    table.insert(data, {kiboInfo = v})
  end
  return data
end

function this:setSkillInfos(resetContentPos)
  local temp = self:fixListData()
  self.bind.list_capacity:clear()
  self.bind.list_capacity:insert_array(temp)
  local isShowDetail = L_PetStore:isShowPetSkillDetail()
  self:showDetail(isShowDetail, resetContentPos)
end

function this:refreshLayout()
  if not self.bindComponents then
    return
  end
  self:UpdateContainerVerticalLayout(self.bindComponents.rect)
end

function this:resetScrollPos()
  if not self.bindComponents then
    return
  end
  if self.bindComponents.scrollView then
    self.bindComponents.scrollView:StopMovement()
  end
  if self.bindComponents.rect then
    self.bindComponents.rect:SetAnchoredPosition(self.bindComponents.rect.anchoredPosition.x, 0)
  end
end

function this:UpdateContainerVerticalLayout(rect, resetContentPos)
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rect)
  local height = rect:GetComponent("VerticalLayoutGroup").preferredHeight
  rect:SetSizeWithCurrentAnchors(1, height)
  local curHeight = height
  local maxHeight, scrollPartHeight
  local isShowingTagInfos = self.bind.go_moduleTagInfos
  if not isShowingTagInfos then
    maxHeight = 710
    scrollPartHeight = math.min(curHeight, maxHeight)
  else
    local tagInfoDefaultHeight = self.modules.module_petSkillTagInfo:getDefaultShowHeight()
    local tagInfoCurHeight = self.modules.module_petSkillTagInfo:getCurShowHeight(true)
    maxHeight = math.min(660, curHeight) + tagInfoDefaultHeight - tagInfoCurHeight
    scrollPartHeight = math.min(curHeight, maxHeight)
  end
  self.bindComponents.layoutElement_scrollList.preferredHeight = scrollPartHeight
  if resetContentPos then
    self.bindComponents.rect:SetAnchoredPosition(self.bindComponents.rect.anchoredPosition.x, 0)
  end
  if self.bindComponents.scrollView then
    local enableScroll = curHeight > maxHeight
    self.bindComponents.scrollView.enabled = enableScroll
    if not enableScroll then
      self.bindComponents.rect:SetAnchoredPosition(self.bindComponents.rect.anchoredPosition.x, 0)
    end
  end
end

function this:showDetail(isOn, resetContentPos)
  self.bind.tog_detail = isOn
  for i, v in pairs(self.modules.list_capacity) do
    v:showDetail(isOn)
  end
  self:UpdateContainerVerticalLayout(self.bindComponents.rect, resetContentPos)
  self:refreshSizeDeltaWithTipBubble()
end

function this:refreshSizeDeltaWithTipBubble()
  if self.parent and self.parent.SetImageContentSizeAndPivot then
    self.parent:SetImageContentSizeAndPivot(self.bindComponents.rect_module, C_Vector2(0.5, 0))
  end
end

function this:updateCurSelectTab()
  if self.skillInfoOnly then
    self.bind.go_showTab = false
    return
  else
    self.bind.go_showTab = true
  end
  local index = self.curIsBattleSkill and 1 or 0
  self.bind.tabGroupSelectIndex = index
  self:refreshTabState()
end

function this:onClickCellTab(tabId)
  local isBattleSkill = tabId == 1
  self:switchSkillType(isBattleSkill)
  self:refreshTabState()
end

function this:refreshTabState()
  for _, tabItem in pairs(self.modules.tabList) do
    local show = not self.curIsBattleSkill and tabItem.bind.tabGroupId == 0 or self.curIsBattleSkill and tabItem.bind.tabGroupId == 1
    tabItem:refreshState(show)
  end
  if C_InputManager.IsEnableGamePad then
    for _, tabItem in pairs(self.modules.tabList) do
      tabItem.bind.go_shortCut = false
    end
  end
  if L_DeviceTpl:getIsMobile() then
    self.bind.active_switchSkillDetailShortCut = false
    self.bind.active_gamepadTip = C_InputManager.IsEnableGamePad
  end
  if self._switchSkillDetailShortKey then
    L_ShortCutManager:setShortKeyActive(self, SWITCH_SKILL_DETAIL_ACTION, C_InputManager.IsEnableGamePad)
  end
end

function this:SetParentScript(parentScript)
  self.parentScript = parentScript
end

function this:playToggleAnim()
end

function this:refreshTagInfos(pet)
  self.pet = pet
  self:updateTagInfoShowState()
  if self.skillInfoOnly then
    return
  end
  if self.bindComponents.isDotShowTag == nil then
    return
  end
  local petId = pet.id
  local tpl = petTpl:getTplById(petId)
  local tags = petTpl:getKiboDuelTag(tpl)
  local data = {}
  for _, id in ipairs(tags) do
    table.insert(data, {tagId = id})
  end
  if not self.tagInfoSwtichShowHandle then
    self.tagInfoSwtichShowHandle = handler(self, self.tagSwitchShowCallback)
  end
  self.modules.module_petSkillTagInfo:setSwitchShowCallback(self.tagInfoSwtichShowHandle)
  self.modules.module_petSkillTagInfo:refreshTagList(self.pet)
  self:refreshSizeDeltaWithTipBubble()
end

function this:updateTagInfoShowState()
  local notShowTagInfo = self.skillInfoOnly or not self.curIsBattleSkill
  self.bind.go_moduleTagInfos = not notShowTagInfo
end

function this:tagSwitchShowCallback(isShow)
  self:UpdateContainerVerticalLayout(self.bindComponents.rect, true)
  self:refreshSizeDeltaWithTipBubble()
end

function this:onControlSchemeChange()
  self:refreshTabState()
end

function this:registerGamepadEvents()
  self.controlSchemeChangeHandle = self.controlSchemeChangeHandle or handler(self, self.onControlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.controlSchemeChangeHandle)
end

function this:unregisterGamepadEvents()
  C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.controlSchemeChangeHandle)
  self.controlSchemeChangeHandle = nil
end

return this
