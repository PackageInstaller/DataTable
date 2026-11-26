local this = class("moduleInfoTipFoodData", G_UIModuleBase)
local _foodTpl = L_GameTpl:getFoodTpl()
local _commonItemTpl = L_GameTpl:getCommonItemTpl()

function this.bind()
  return {
    go_foodDesc = false,
    go_foodDesc_pet = false,
    txt_foodDesc_pet = nil,
    go_foodDesc_heroHungry = false,
    txt_foodDesc_heroHungry = nil,
    go_foodDesc_hero = false,
    txt_foodDesc_hero = nil
  }
end

function this.methods()
  return {}
end

function this:resetView()
  self.bind.go_foodDesc = false
  self.bind.go_foodDesc_pet = false
  self.bind.txt_foodDesc_pet = ""
  self.bind.go_foodDesc_heroHungry = false
  self.bind.txt_foodDesc_heroHungry = ""
  self.bind.go_foodDesc_hero = false
  self.bind.txt_foodDesc_hero = ""
end

function this:setData(itemId)
  self:resetView()
  local tpl_food = _foodTpl:getTplById(itemId)
  local satiety = _foodTpl:getSatietyScore(tpl_food)
  local isPetFood = not math.isEmpty(satiety)
  self.bind.go_foodDesc = true
  self.bind.go_foodDesc_pet = isPetFood
  self.bind.txt_foodDesc_pet = string.concat(L_WordsTpl:getValue("ui_pet_food_desc"), satiety)
  satiety = _foodTpl:getCharge(tpl_food)
  self.bind.go_foodDesc_heroHungry = not math.isEmpty(satiety)
  self.bind.txt_foodDesc_heroHungry = string.concat(L_WordsTpl:getValue("ui_hero_food_desc"), satiety)
  local tpl_commonItem = _commonItemTpl:getTplById(itemId)
  if _commonItemTpl:getDesc(tpl_commonItem) and _commonItemTpl:getDesc(tpl_commonItem) ~= "" then
    self.bind.go_foodDesc_hero = true
    self.bind.txt_foodDesc_hero = _commonItemTpl:getDesc(tpl_commonItem)
  else
    self.bind.go_foodDesc_hero = false
  end
end

function this:close()
  self:resetView()
end

return this
