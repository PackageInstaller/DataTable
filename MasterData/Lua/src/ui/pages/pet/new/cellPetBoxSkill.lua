local module = class("cellPetBoxSkill", G_UIModuleBase)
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
    bgImg_color = C_Color(1, 1, 1, 0.84),
    borderImgColor = C_Color(0.5, 0.5, 0.5, 1),
    skillBgColor = C_Color(0.5, 0.5, 0.5, 1),
    skillLv = "",
    skillName = "",
    itemIcon = "",
    goMainSkillDecorate = false,
    active_mainSkillBg = false,
    boxLevelList = {
      moduleName = "pages/pet/new/cellBoxLevel"
    }
  }
end

function module.methods()
  return {
    onClick_Choose = function(self)
      self:emit("onClick_Choose", self.bind.index, self.bind)
    end,
    onClick_Down = function(self)
      self:emit("onClick_Down", self.bind.index, self.bind)
    end,
    onClick_Up = function(self)
      self:emit("onClick_Up", self.bind.index, self.bind)
    end
  }
end

function module:open()
  self:refreshInfo()
end

function module:setSkillList(list)
  local petSpecialSkill = L_GameConstTpl:getData("PET_SIGNATURESKILLLIST", L_Const.GameTplType.int)
  local specialSkill
  local boxLevelSkills = {}
  for _, v in ipairs(list or {}) do
    if v.index == petSpecialSkill then
      specialSkill = v
    else
      table.insert(boxLevelSkills, {
        skillLv = v.skillLv,
        itemIcon = v.itemIcon,
        skillElement = v.skillElement
      })
    end
  end
  if specialSkill then
    self.bind.index = specialSkill.index
    self:setNodeText("txt_skillLv", "skillLv", specialSkill.skillLv)
    self:setNodeText("txt_skillName", "skillName", specialSkill.skillName)
    self:setNodeImage("img_skill", "itemIcon", specialSkill.itemIcon)
    self.bind.skillElement = specialSkill.skillElement
    self.bind.starLv = specialSkill.starLv
    self.bind.skillSlot = specialSkill.skillSlot
    self.bind.skillId = specialSkill.skillId
    self.bind.describe = specialSkill.describe
    self.bind.skillLevelTpl = specialSkill.skillLevelTpl
  else
    self.bind.index = nil
    self:setNodeText("txt_skillLv", "skillLv", nil)
    self:setNodeText("txt_skillName", "skillName", nil)
    self:setNodeImage("img_skill", "itemIcon", nil)
    self.bind.skillElement = nil
    self.bind.starLv = nil
  end
  self:refreshInfo()
  self.bind.boxLevelList:freshAll(boxLevelSkills)
end

function module:hideSkillName()
  self:setNodeText("txt_skillName", "skillName", nil)
end

function module:setNodeShown(nodeName, shown)
  local comp = self.bindComponents[nodeName]
  local go = comp and comp.gameObject
  if go and go.activeSelf ~= shown then
    go:SetActive(shown)
  end
end

function module:setNodeText(nodeName, label, text)
  local shown = text ~= nil and text ~= ""
  self:setNodeShown(nodeName, shown)
  if shown and self.bind[label] ~= text then
    self.bind[label] = text
  end
end

function module:setNodeImage(nodeName, label, path)
  local shown = path ~= nil and path ~= ""
  self:setNodeShown(nodeName, shown)
  if shown and self.bind[label] ~= path then
    self.bind[label] = path
  end
end

function module:SetMainSkillBg()
  local petSpecialSkill = L_GameConstTpl:getData("PET_SIGNATURESKILLLIST", L_Const.GameTplType.int)
  if self.bind.index == petSpecialSkill then
    self.bind.goMainSkillDecorate = true
    self.bind.active_mainSkillBg = true
  else
    self.bind.goMainSkillDecorate = false
    self.bind.active_mainSkillBg = false
  end
end

function module:refresh()
end

function module:refreshInfo()
  self:SetMainSkillBg()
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
  local petSpecialSkill = L_GameConstTpl:getData("PET_SIGNATURESKILLLIST", L_Const.GameTplType.int)
  if self.bind.index == petSpecialSkill then
    local color
    if self.bind.skillElement ~= nil and self.bind.skillElement[1] then
      color = C_LuaUtility.ParseHtmlStringColor(SKILLBORDERICON[self.bind.skillElement[1]])
    else
      color = C_LuaUtility.ParseHtmlStringColor(SKILLBORDERICON[0])
    end
    color.a = 0.7
    self.bind.bgImg_color = color
  end
end

function module:getPosition()
  return self.bindComponents.skillItemTrans.position
end

function module:close()
end

return module
