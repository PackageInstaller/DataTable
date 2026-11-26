local module = class("cellBoxLevel", G_UIModuleBase)
local SKILLBORDERICON = {
  [0] = "#828282",
  [1] = "#fb7675",
  [2] = "#fd9c47",
  [3] = "#e5b933",
  [4] = "#5dca95",
  [5] = "#47cdc9",
  [6] = "#16d0ff",
  [7] = "#708bff",
  [8] = "#e2ca2a",
  [9] = "#9a76f5"
}

function module:ctor(...)
  module.super.ctor(self, ...)
end

function module.bind()
  return {
    borderImgColor = C_Color(0.5, 0.5, 0.5, 1),
    skillBgColor = C_Color(0.5, 0.5, 0.5, 1),
    skillLv = "",
    itemIcon = ""
  }
end

function module.methods()
  return {}
end

function module:open()
  self:refreshInfo()
end

function module:refresh()
  self:refreshInfo()
end

function module:refreshInfo()
  if self.bind.starLv and self.bind.starLv ~= 0 and self.bind.itemIcon ~= "Skill/tex_icon_skill_playgirl01" then
    self.bind.itemIcon = "Skill/tex_icon_skill_playgirl01"
  end
  if self.bind.skillElement ~= nil and self.bind.skillElement[1] then
    self.bind.borderImgColor = C_LuaUtility.ParseHtmlStringColor(SKILLBORDERICON[self.bind.skillElement[1]])
    self.bind.skillBgColor = C_LuaUtility.ParseHtmlStringColor(SKILLBORDERICON[self.bind.skillElement[1]])
  else
    self.bind.borderImgColor = C_LuaUtility.ParseHtmlStringColor(SKILLBORDERICON[0])
    self.bind.skillBgColor = C_LuaUtility.ParseHtmlStringColor(SKILLBORDERICON[0])
  end
end

function module:getPosition()
  return self.bindComponents.skillItemTrans.position
end

function module:close()
end

return module
