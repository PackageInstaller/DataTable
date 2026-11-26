local this = class("cellSoulEssenceProperty", G_UIModuleBase)

function this.bind()
  return {
    txt_name = "",
    txt_value = "",
    active_bg = false,
    active_add = false,
    active_dec = false
  }
end

function this.methods()
  return {}
end

return this
