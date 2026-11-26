local _battleInfoTpl = L_GameTpl:getBattleInfoTpl()
local this = class("cellSoulEssenceProp", G_UIModuleBase)

function this.bind()
  return {
    txt_name = "",
    txt_value = "",
    img_icon = "",
    active_bg = false,
    active_add = false,
    active_dec = false,
    addPlusActive = false,
    addNumActive = false,
    addNum = ""
  }
end

function this.methods()
  return {}
end

function this:open()
  local id = self.bind.id
  local tpl_battleInfo = _battleInfoTpl:getTplById(id)
  self.bind.txt_value = self.bind.valueShowText or _battleInfoTpl:getShowPropertyTxt_soulEssence(id, self.bind.value)
  self.bind.txt_name = _battleInfoTpl:getName(tpl_battleInfo)
  self.bind.img_icon = _battleInfoTpl:getIcon(tpl_battleInfo)
  self.bind.active_bg = self.bind.bg or false
  self.bind.active_add = self.bind.add or false
  self.bind.active_dec = self.bind.dec or false
end

return this
