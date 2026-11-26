local module = class("cellPetFruitRow", G_UIModuleBase)

function module.bind()
  return {
    fruitType = "",
    module_left = {},
    module_right = {}
  }
end

function module:preBind(bindData)
  self.leftItemData = bindData.module_left
  self.rightItemData = bindData.module_right
end

function module:refresh()
  self.petGuid = self.parent.petGuid
  self.modules.module_left:setData(self.leftItemData)
  self.modules.module_right:setData(self.rightItemData)
end

function module:refreshFruitItems(refreshMask)
  for _, item in pairs(self.modules or {}) do
    if item and item.isBind and item:getItemId() then
      item:refreshSelectState()
      if refreshMask then
        item:refreshMaskState()
      end
    end
  end
end

function module:onItemFocused(item)
  self.parent:onItemFocused(item)
end

function module:onItemDefocused(item)
  self.parent:onItemDefocused(item)
end

function module:hasAnyExpFruitSelected()
  return self.parent:hasAnyExpFruitSelected()
end

function module:checkCanAddExpItem(isShowInfo)
  return self.parent:checkCanAddExpItem(isShowInfo)
end

function module:getSelectedExpInfo()
  return self.parent:getSelectedExpInfo()
end

function module:checkIfCanAddSelectNumOfTargetFruitItem(itemId)
  return self.parent:checkIfCanAddSelectNumOfTargetFruitItem(itemId)
end

function module:getAddResultComprehensionExpList()
  return self.parent:getAddResultComprehensionExpList()
end

function module:checkIfCanSelectGeneFruitItem()
  return self.parent:checkIfCanSelectGeneFruitItem()
end

function module:close()
  for _, item in pairs(self.modules or {}) do
    self.parent:onItemDefocused(item)
  end
end

return module
