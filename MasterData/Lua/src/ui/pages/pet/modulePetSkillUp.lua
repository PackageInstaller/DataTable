local this = class("modulePetSkillUp", G_UIModuleBase)
local _petTpl = L_GameTpl:getPetTpl()
local _petStarSoulTpl = L_GameTpl:getPetStarSoulTpl()
local modulePetSkillTips_Path = "UI/Pages/Pet/modulePetSkillUpgradeTips.prefab"
local modulePetSkillTips = "ui.pages.pet.modulePetSkillUpgradeTips"

function this.bind()
  return {
    skillList = {
      moduleName = "pages/Pet/cellPetSkillUpItem"
    }
  }
end

function this.methods()
  return {
    skillList = {
      onClick = function(self, index)
        if self.isPreLevel then
          return
        end
        self.clickedIndex = index
        self:refreshSelect()
        self:showTip()
      end
    }
  }
end

function this:open()
  self.skillData = {}
  self.clickedIndex = nil
  self.tipIndex = nil
end

function this:close()
  L_TimerManager:clearTimer(self)
  self.tipIndex = nil
end

function this:setShowPetGuid(petGuid)
  self.petGuid = petGuid
end

function this:refreshUI(isPreLevel, isMaxLv)
  if not self.petGuid then
    return
  end
  local pet = L_PetStore:getPetItem(self.petGuid)
  if not pet then
    return
  end
  local skillInfo = L_PetStore:getPetSkills(pet, false, false, true)
  if not skillInfo then
    return
  end
  self.pet = pet
  self.isPreLevel = isPreLevel
  for i, v in ipairs(skillInfo) do
    local realLv = tonumber(v.skillLv:match("%d+"))
    local curLv = ""
    local nextLv = ""
    if isPreLevel == true then
      curLv = tostring(realLv - 1)
      nextLv = tostring(realLv)
    else
      curLv = tostring(realLv)
      nextLv = tostring(realLv + 1)
    end
    v.skillLv = curLv
    v.skillNextLv = nextLv
    v.listIndex = i
    v.isMaxLv = isMaxLv
  end
  self.bind.skillList:clear()
  self.bind.skillList:insert_array(skillInfo)
  self.skillData = skillInfo
end

function this:setSkillInfo(pet)
  local petTpl = _petTpl:getTplById(pet.petId)
  local templateId = _petTpl:getStarsoulId(petTpl)
  local maxStage = _petStarSoulTpl:getMaxStage(templateId)
  self.curStage = pet.stage
  self.maxStage = maxStage
end

function this:playStarUpEffect()
  self.bindComponents.animation:Play("anim_modulePetAttrUp_starup")
end

function this:playSkillOutAnim()
  for i = 1, #self.bind.skillList do
    local cell = self.bind.skillList:getItemCls(i)
    if cell and cell.gameObject and cell.gameObject.activeSelf then
      cell:playAnimOut()
    end
  end
end

function this:playSkillInAnim()
  local count = #self.bind.skillList
  if count == 0 then
    return
  end
  local index = 0
  
  local function playNext()
    index = index + 1
    local cell = self.bind.skillList:getItemCls(index)
    if cell and cell.gameObject and cell.gameObject.activeSelf then
      cell:playAnimIn()
    end
  end
  
  playNext()
  if 1 < count then
    L_TimerManager:newOrResetTimer(self, "skillIn", playNext, 0.033, count - 1)
  end
end

function this:refreshSelect()
  for i = 1, #self.bind.skillList do
    local cell = self.bind.skillList:getItemCls(i)
    if cell then
      cell:setSelect(i == self.clickedIndex)
    end
  end
end

function this:showTip()
  if not self.pet then
    return
  end
  if self.isPreLevel then
    return
  end
  if table.isEmpty(self.skillData) then
    return
  end
  if L_UI:checkPageOpen("pageTipBubble") and self.tipIndex == self.clickedIndex then
    L_UI:close("pageTipBubble")
    return
  end
  self.tipIndex = self.clickedIndex
  local petTpl = _petTpl:getTplById(self.pet.petId)
  local templateId = _petTpl:getStarsoulId(petTpl)
  local temp = {
    pet = self.pet,
    skillData = self.skillData,
    clickedIndex = self.clickedIndex,
    isMaxStage = _petStarSoulTpl:isMaxStage(templateId, self.pet.stage, self.pet.node)
  }
  L_UI:open("pageTipBubble", {
    data = {
      modulePetSkillTips_Path,
      modulePetSkillTips,
      temp,
      self.bindComponents.skillList,
      0,
      true,
      1,
      C_Vector2(32, 10),
      C_Vector2(300, 2),
      nil,
      nil,
      nil,
      nil,
      true,
      nil,
      true
    },
    closeCallback = function()
      self.clickedIndex = nil
      self.tipIndex = nil
      self:refreshSelect()
    end
  })
end

return this
