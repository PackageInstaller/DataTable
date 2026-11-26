local this = class("modulePetBoxRating", G_UIModuleBase)
local petGradeTpl = L_GameTpl:getPetGradeTpl()
local petTpl = L_GameTpl:getPetTpl()
local commonItemTpl = L_GameTpl:getCommonItemTpl()
local GETPETBG = {
  [1] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_ef.png",
  [2] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_ef.png",
  [3] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_cd.png",
  [4] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_cd.png",
  [5] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_ab.png",
  [6] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_ab.png",
  [7] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_s.png",
  [8] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_ss.png",
  [9] = "UI/Atlas/PetGet/tex_kibogain_icon_pf_sss.png"
}

function this.bind()
  return {
    gradeBar = true,
    gradeBg = "",
    txt_grade_top = "",
    txt_grade_normal = "",
    icon_grade_rank = "",
    toggle_isTop = false,
    txt_scan_lavel = ""
  }
end

local GRADE_VALUE_TWEEN_DURATION = 0.8

function this:_setGradeText(grade)
  self.bind.txt_grade_top = tostring(math.floor(grade or 0))
  self.bind.txt_grade_normal = tostring(math.floor(grade or 0))
end

function this:killGradeTween()
  if L_CommonUtil.isValid(self._doTween) then
    self._doTween:Kill()
    self._doTween = nil
  end
  self._gradeTweening = false
end

function this:prepareGradeTween(fromGrade, petGuid)
  self:killGradeTween()
  self._holdGradeText = true
  self._tweenFromGrade = fromGrade or 0
  self._tweenPetGuid = petGuid
  self:_setGradeText(self._tweenFromGrade)
end

function this:cancelGradeTweenHold()
  if self._gradeTweening then
    return
  end
  self._holdGradeText = false
  self._tweenPetGuid = nil
  if self.grade ~= nil then
    self:_setGradeText(self.grade)
  end
end

function this:finishGradeTween()
  self:killGradeTween()
  self._holdGradeText = false
  self._tweenPetGuid = nil
  if self.grade ~= nil then
    self:_setGradeText(self.grade)
  end
end

function this:playGradeValueTween(fromGrade, toGrade)
  self._holdGradeText = false
  fromGrade = fromGrade or 0
  toGrade = toGrade or fromGrade
  if fromGrade == toGrade then
    self.grade = toGrade
    self:_setGradeText(toGrade)
    return
  end
  self:killGradeTween()
  self._gradeTweening = true
  self.grade = toGrade
  self:_setGradeText(fromGrade)
  
  local function getter()
    return fromGrade
  end
  
  local function setter(r)
    self:_setGradeText(r)
  end
  
  self._doTween = DOTween.To(getter, setter, toGrade, GRADE_VALUE_TWEEN_DURATION)
  self._doTween:SetEase(Tweening.Ease.OutCubic)
  self._doTween:OnComplete(function()
    self._doTween = nil
    self._gradeTweening = false
    self:_setGradeText(self.grade)
  end)
end

function this:_setImageBind(key, path)
  if self.bind[key] == path then
    return
  end
  self.bind[key] = path
end

function this:setGuid(guid, isGetPet)
  if (self._holdGradeText or self._gradeTweening) and self._tweenPetGuid and guid ~= self._tweenPetGuid then
    self:finishGradeTween()
  end
  local grade, gradeRank = L_PetStore:getPetGradeNew(guid)
  self.grade = grade
  local gradeTpl = petGradeTpl:getTplById(gradeRank)
  self:_setImageBind("gradeBg", isGetPet and GETPETBG[gradeRank] or petGradeTpl:getGradeBackground(gradeTpl))
  self:_setImageBind("icon_grade_rank", petGradeTpl:getGradeScore(gradeTpl))
  if not self._holdGradeText and not self._gradeTweening then
    self:_setGradeText(grade)
  end
  local petItem = L_PetStore:getPetItem(guid)
  local petCfg = petItem and petTpl:getTplById(petItem.id)
  local petRank = petCfg and petTpl:getPetStage(petCfg) or 1
  local petRare = petCfg and petCfg.petrare or 0
  self.bind.toggle_isTop = gradeRank == petGradeTpl:getGroupCount(petRank, petRare)
  self.bindComponents.Img_icon_rating:SetNativeSize()
end

function this:setScanLevel(scanId)
  local tpl = commonItemTpl:getTplById(scanId)
  self.bind.txt_scan_lavel = string.format(commonItemTpl:getName(tpl))
end

function this:setGrade(grade, petRank, petRare)
  self.bind.gradeBar = true
  self.grade = grade
  local gradeRank = L_PetStore:calGradeRank(grade, petRank, petRare)
  local gradeTpl = petGradeTpl:getTplById(gradeRank)
  self:_setImageBind("gradeBg", petGradeTpl:getGradeBackground(gradeTpl))
  self:_setImageBind("icon_grade_rank", petGradeTpl:getGradeScore(gradeTpl))
  self.bind.txt_grade_top = tostring(grade)
  self.bind.txt_grade_normal = tostring(grade)
  self.bind.toggle_isTop = gradeRank == petGradeTpl:getGroupCount(petRank, petRare)
  self.bindComponents.Img_icon_rating:SetNativeSize()
end

function this:setLockGrade(rank)
  self.bind.gradeBar = true
  local gradeTpl = petGradeTpl:getTplById(rank)
  self:_setImageBind("gradeBg", petGradeTpl:getGradeBackground(gradeTpl))
  self:_setImageBind("icon_grade_rank", petGradeTpl:getGradeScore(gradeTpl))
  self.bind.txt_grade_top = "???"
  self.bind.txt_grade_normal = "???"
  self.bind.toggle_isTop = false
  self.bindComponents.Img_icon_rating:SetNativeSize()
end

function this:setLockGradeAndRank()
  self.bind.gradeBar = false
end

local function playFxGo(fx)
  if fx == nil or fx.gameObject == nil then
    return
  end
  fx.gameObject:SetActive(false)
  fx.gameObject:SetActive(true)
end

function this:playLevelUpFx(isMaxLv)
  if not self.bindComponents or not self.bindComponents.fx_levelup then
    return
  end
  playFxGo(self.bindComponents.fx_levelup)
end

function this:playAnim()
  L_TimerManager:newOrResetTimer(self, "Qibo_Score", function()
    L_AudioUtil.playSound("Play_SFX_System_HUD_General_Reward_Qibo_Score")
  end, 0.2)
  self.bind.txt_grade_top = "0"
  self.bind.txt_grade_normal = "0"
  self.timerGradeValue = Timer.once(0.1, function()
    local function getter()
      return 0
    end
    
    local function setter(r)
      self.bind.txt_grade_top = L_HeroManager:addComma(math.floor(r))
      self.bind.txt_grade_normal = L_HeroManager:addComma(math.floor(r))
    end
    
    self._doTween = DOTween.To(getter, setter, self.grade, 0.83)
    self._doTween:SetEase(Tweening.Ease.OutCubic)
  end, self, self.gameObject)
end

function this:show()
  if not self.bindComponents then
    return
  end
  if self.bindComponents.fx_levelup then
    self.bindComponents.fx_levelup.gameObject:SetActive(false)
  end
end

function this:close()
  self:killGradeTween()
  self._holdGradeText = false
  self._tweenPetGuid = nil
  if self.timerGradeValue then
    Timer.remove(self.timerGradeValue)
    self.timerGradeValue = nil
  end
  L_TimerManager:clearTimer(self)
end

function this:playRationUpAnim()
  if self.bindComponents.levelUpAnimation then
    self.bindComponents.levelUpAnimation:Play("anim_modulePetStarSoul_ratingup")
  end
end

return this
