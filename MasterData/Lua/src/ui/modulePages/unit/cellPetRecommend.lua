local this = class("cellPetRecommend", G_UIModuleBase)
local petTpl = L_GameTpl:getPetTpl()

function this.bind()
  return {
    petIcon = "",
    petLockIcon = "",
    name = "",
    possessActive = false,
    unlockActive = true,
    lockActive = false,
    selecrActive = false,
    unPossessActive = true
  }
end

function this.methods()
  return {
    onClick_selectPet = function(self)
      self:selectPet()
    end,
    onClick_gamepadSubmit = function(self)
      if C_InputManager.IsEnableGamePad then
        self:onGamepadSubmit()
      end
    end,
    onClick_trackPet = function(self)
      self:trackPet()
    end
  }
end

function this:refresh()
  if not self.bindComponents.darkHelper then
    return
  end
  if self.bind.possessActive then
    self.bindComponents.darkHelper:SetGray()
  else
    self.bindComponents.darkHelper:ResetColors()
  end
end

function this:selectPet()
  if self.bind.unlockActive then
    self:trackPet()
    return
  end
  local tpl = petTpl:getTplById(self.bind.petConfigId)
  local txtTip = petTpl:getGetExploreNotice(tpl) or L_WordsTpl:getValue("notice_formation_petsell_unlock")
  L_FlyMsgManager:showNormalMsg(txtTip)
end

function this:trackPet()
  if self.bind.heroConfigId then
    local eventData = {
      hero_id = self.bind.heroConfigId,
      pet_id = self.bind.petConfigId,
      rec_result = 2
    }
    L_GameUtil.logEvent(L_Const.logEventName.pet_formation_rec, eventData)
  end
  C_MapManager:trackBoki(self.bind.petConfigId)
end

function this:onGamepadSubmit()
  self:selectPet()
end

return this
