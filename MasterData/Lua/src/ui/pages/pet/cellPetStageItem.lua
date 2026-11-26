local this = class("cellPetStageItem", G_UIModuleBase)

function this.bind()
  return {
    itemIcon = "",
    unlockActive = false,
    selectActive = false,
    lockActive = false,
    vXActive = false,
    unlockFxActive = false,
    selectFxActive = false
  }
end

function this:playSelectAnim()
  self.bind.lockActive = false
  self.bind.unlockActive = false
  self.bind.selectActive = true
  if self.bindComponents.selectAnimation then
    self.bindComponents.selectAnimation:Play("anim_modulePetStarSoul_nodeunlock")
  end
end

function this:playUnlockAnim()
  self.bind.lockActive = false
  self.bind.unlockActive = true
  self.bind.selectActive = true
  if self.bindComponents.unlockAnimation then
    self.bindComponents.unlockAnimation:Play("anim_modulePetStarSoul_nodeunlock")
  end
  local selectAnim = self.bindComponents.selectAnimation
  local closeClip = selectAnim and selectAnim:GetClip("anim_modulePetStarSoul_selectclose")
  if closeClip then
    selectAnim:Play("anim_modulePetStarSoul_selectclose")
    self:newOrResetTimer("cellSelectClose", function()
      self.bind.selectActive = false
    end, closeClip.length)
  else
    self.bind.selectActive = false
  end
end

return this
