local this = class("modulePetStarColorGroup", G_UIModuleBase)
local _petTpl = L_GameTpl:getPetTpl()
local colorIdList = {}
local curActive = false

function this.bind()
  return {
    activeBtn = false,
    activeList = false,
    list_color = {
      moduleName = "pages/petCatalogue/cellPetStarColorItem"
    },
    normal_state = true,
    select_state = false
  }
end

function this.methods()
  return {
    onClickBtn = function(self)
      local targetActive = not self.bind.activeList
      if targetActive then
        if 0 < #colorIdList then
          self:setOptionActive(true)
        else
          L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_iconography_pet_tips_text_01"))
        end
      else
        self:setOptionActive(false)
      end
    end
  }
end

function this:setPetColorList(petId, curId)
  self:setCurColor(curId)
  self.bind.petId = petId
  table.clear(colorIdList)
  self.bind.list_color:clear()
  local petTpl = _petTpl:getTplById(petId)
  local hasStarColor = petTpl and not table.isEmpty(petTpl.petColorParam)
  local petStarColorList = L_CatalogStore:getStarColorsByPetId(petId)
  if petStarColorList and 0 < #petStarColorList then
    table.insert(colorIdList, {colorId = 0})
    for i = 1, #petStarColorList do
      local targetId = petStarColorList[i]
      table.insert(colorIdList, {colorId = targetId})
    end
  end
  local modCount = #colorIdList % self.bindValue.colCount
  if 0 < modCount then
    local extraAddCount = self.bindValue.colCount - modCount
    for i = 1, extraAddCount do
      table.insert(colorIdList, {colorId = -1})
    end
  end
  self.bind.list_color:insert_array(colorIdList)
  self:setOptionActive(false)
  self.bind.activeBtn = hasStarColor
  self:SetActive(hasStarColor)
end

function this:onPetColorItemClick(colorId)
  self:setCurColor(colorId)
  self:setOptionActive(false)
  self.parent:setStarColorId(colorId)
end

function this:isOptionActive()
  return curActive
end

function this:setOptionActive(active)
  if curActive == active then
    return
  end
  local page = self.parent and self.parent.parent
  if not active and page and page.gamepadStarColorButton then
    page:gamepadStarColorButton(false)
  end
  if active then
    self.parent:setMaskActiveByColor(true)
  end
  curActive = active
  self.bind.activeList = active
  self.bindComponents.animator:SetBool("Unselect", active)
  if active then
    if page and page.gamepadStarColorButton then
      page:gamepadStarColorButton(true)
    end
  else
    self.parent:setMaskActiveByColor(false)
  end
end

function this:setCurColor(colorId)
  self.curId = colorId
  local showColor = 0 < colorId
  self.bind.select_state = showColor
  self.bind.normal_state = not showColor
end

return this
