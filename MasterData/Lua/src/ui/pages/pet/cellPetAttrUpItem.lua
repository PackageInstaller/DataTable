local this = class("cellPetAttrUpItem", G_UIModuleBase)

function this.bind()
  return {
    attrIcon = "",
    name = "",
    value = "",
    nextVal = "",
    color_bg = C_Color(1, 1, 1, 0.7),
    active_arrow = false
  }
end

function this:playAnimOut()
  if self.bindComponents.animation then
    self.bindComponents.animation:Play("anim_modulePetStarSoul_attout")
  end
end

function this:playAnimIn()
  if self.bindComponents.animation then
    self.bindComponents.animation:Play("anim_modulePetStarSoul_attin")
  end
end

return this
