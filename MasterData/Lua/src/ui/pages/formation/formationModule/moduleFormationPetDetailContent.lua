local this = class("moduleFormationPetDetailContent", G_UIModuleBase)

function this.bind()
  return {
    go_battleSkillDetail = false,
    battleSkill = {
      moduleName = "pages/pet/new/modulePetSkillTips"
    },
    txt_petSkillTipTitle = "",
    go_petSkillDetail = false,
    list_petSkillShowTags = {
      moduleName = "pages/petDuel/cellPetDuel_tagTipItem"
    }
  }
end

function this.methods()
  return {}
end

function this:Init(data)
end

function this:setHost(host)
  self.host = host
end

function this:open()
  if self.bindComponents.battleSkillDetail then
    self.battleSkillDetailRect = self.bindComponents.battleSkillDetail:GetComponent("RectTransform")
  end
  if self.bind.txt_petSkillTipTitle then
    self.bind.txt_petSkillTipTitle = L_WordsTpl:getValue("ui_kibo_info_text_3")
  end
  if self.modules and self.modules.battleSkill then
    self.modules.battleSkill:SetParentScript(self.host or self)
    self.modules.battleSkill:unregisterShortCut()
  end
end

function this:close()
  self.battleSkillDetailRect = nil
end

function this:isShowBattleSkillDetail()
  return self.isBind and self.bind.go_battleSkillDetail == true
end

function this:showBattleSkillDetail(show, expandLeft)
  if not self.isBind then
    return
  end
  self.bind.go_battleSkillDetail = show
  if show and self.modules.battleSkill ~= nil then
    self.modules.battleSkill:refreshLayout()
    self.modules.battleSkill:resetToggleAnimState()
    self.modules.battleSkill:resetScrollPos()
  end
  if L_PetStore:isShowPetSkillDetail() then
    self:showSkillDetailSp(true)
  end
  if self.bindComponents.anim_battleskill then
    self.bindComponents.anim_battleskill:Stop()
    if expandLeft and show then
      self.bindComponents.anim_battleskill:Play("anim_formation_pet_detail_battle_left")
    else
      self.bindComponents.anim_battleskill:Play("anim_formation_pet_detail_battle_right")
    end
  end
end

function this:hideBattleSkillDetail()
  if not self.isBind then
    return
  end
  self.bind.go_battleSkillDetail = false
end

function this:buildBattleSkillTipContent(tipsData, pet, isDue)
  if not self.isBind or self.modules == nil or self.modules.battleSkill == nil then
    return
  end
  self.modules.battleSkill:buildModuleList(tipsData, pet, true, isDue)
end

function this:checkIsToggleAnim()
  return self.modules ~= nil and self.modules.battleSkill ~= nil and self.modules.battleSkill:checkIsToggleAnim()
end

function this:showSkillDetailSp(isOn)
  if not self.isBind or self.modules == nil or self.modules.battleSkill == nil then
    return
  end
  self.modules.battleSkill:showDetail(isOn)
end

function this:onSwitchPetSkillDetail()
  if not self.isBind or self.modules == nil or self.modules.battleSkill == nil then
    return
  end
  self.modules.battleSkill:SwitchSkillTip()
end

function this:setBattleSkillShortCut(active)
  if not self.isBind or self.modules == nil or self.modules.battleSkill == nil then
    return
  end
  if active then
    self.modules.battleSkill:registerShortCut()
  else
    self.modules.battleSkill:unregisterShortCut()
  end
end

function this:hidePetSkillTagInfo()
  self.showPetSkillTagDetail = false
  if self.isBind and self.bind.go_petSkillDetail then
    self.bind.go_petSkillDetail = self.showPetSkillTagDetail
  end
end

function this:switchPetSkillTagInfo()
  if not self.isBind then
    return false
  end
  self.showPetSkillTagDetail = not self.showPetSkillTagDetail and true
  self.bind.go_petSkillDetail = self.showPetSkillTagDetail
  if self.showPetSkillTagDetail then
    self:resetTagTipScrollPos()
  end
  return self.showPetSkillTagDetail
end

function this:refreshPetSkillShowTags(data)
  if not self.isBind or self.bind.list_petSkillShowTags == nil then
    return
  end
  self.bind.list_petSkillShowTags:clear()
  self.bind.list_petSkillShowTags:insert_array(data)
end

function this:resetTagTipScrollPos()
  if self.modules == nil then
    return
  end
  for _, cell in pairs(self.modules.list_petSkillShowTags or {}) do
    if cell and L_CommonUtil.isValid(cell.gameObject) then
      local scroll = cell.gameObject:GetComponentInParent(typeof(Unity.UI.ScrollRect))
      if scroll then
        scroll:StopMovement()
        scroll.verticalNormalizedPosition = 1
        break
      end
    end
  end
end

function this:getHoverRectTransforms()
  if not self.isBind or not self.bind.go_battleSkillDetail then
    return {}
  end
  local rects = {}
  if self.bindComponents.skillHoverContent then
    table.insert(rects, self.bindComponents.skillHoverContent)
  end
  if self.battleSkillDetailRect then
    table.insert(rects, self.battleSkillDetailRect)
  end
  return rects
end

return this
