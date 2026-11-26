local module = class("cellPetFruitTitle", G_UIModuleBase)
local fruitType = {
  exp = "exp",
  attribute = "attribute",
  gene = "gene"
}

function module.bind()
  return {
    fruitType = "",
    txt_expTitle = "",
    txt_autoBtn = "",
    txt_attributeTitle = "",
    txt_geneTitle = "",
    active_defaultBg = true,
    active_glowBg = false,
    color_txt = C_Color(1, 1, 1, 1),
    module_sortFilter = L_Const.ModuleInfo.SortFilterModule
  }
end

function module.methods()
  return {
    onClick_maxLevel = function(self)
      self.parent:onClickMaxLevel()
    end,
    onClick_geneRecommend = function(self)
      self.parent:onClickGeneRecommend()
    end,
    onClick_geneHelp = function(self)
      self.parent:onClickGeneHelp()
    end
  }
end

function module:open()
  if self.bind.fruitType == fruitType.exp then
    self.parent:setExpFruitTitleModule(self)
  elseif self.bind.fruitType == fruitType.gene then
    self.parent:bindGeneSortFilterModule(self.modules.module_sortFilter)
    self.parent:setGeneFruitTitleModule(self)
  end
end

function module:refresh()
  if self.bind.fruitType == fruitType.exp then
    self.bind.txt_expTitle = L_Lang:get(L_WordsTpl:getValue("ui_pet_exp_fruit_list_title"))
    self.bind.txt_autoBtn = self.parent:getAutoBtnText()
  elseif self.bind.fruitType == fruitType.attribute then
    self.bind.txt_attributeTitle = L_Lang:get(L_WordsTpl:getValue("ui_pet_potential_fruit_list_title"))
  elseif self.bind.fruitType == fruitType.gene then
    self.bind.txt_geneTitle = L_Lang:get(L_WordsTpl:getValue("ui_pet_dna_fruit_list_title"))
    self.parent:refreshFilterActiveState()
    self:refreshRecommendBtnStatus()
  end
end

function module:refreshRecommendBtnStatus()
  local ctrl = self.bindComponents.statusCtrl_geneRecommend
  if ctrl == nil then
    return
  end
  local hasSelected = self.parent ~= nil and self.parent:hasRecommendGeneFruitFilter()
  ctrl:ChangeStatus(hasSelected and 1 or 0)
end

return module
