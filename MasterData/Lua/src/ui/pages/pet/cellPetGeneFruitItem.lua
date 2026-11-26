local module = class("cellPetGeneFruitItem", G_UIModuleBase)
local _commonItemTpl = L_GameTpl:getCommonItemTpl()
local _petFeedItemTpl = L_GameTpl:getPetFeedItemTpl()

function module:ctor(...)
  module.super.ctor(self, ...)
end

function module.bind()
  return {
    text_attrFruitName = "",
    text_attrFruitNum = "",
    text_attrFruitDesc = "",
    img_fruitBg = "",
    img_fruitIcon = "",
    list_star = {},
    modulePetAttrFruitSelectNum = {
      moduleName = "pages/pet/modulePetAttrFruitSelectNum"
    },
    active_img_select = false,
    active_img_mask = false,
    txt_maskState = "",
    go_none = false,
    go_content = true
  }
end

function module.methods()
  return {
    onclick_btnImgSelect = function(self)
      self:onBtnClick()
    end,
    onSelected_btnImgSelect = function(self)
      if self.parent then
        self.parent:onItemFocused(self)
      end
    end,
    onDeselected_btnImgSelect = function(self)
      if self.parent then
        self.parent:onItemDefocused(self)
      end
    end
  }
end

function module:onBtnClick()
  if not self.itemId then
    L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
    return
  end
  if self.itemNum <= 0 then
    L_ItemTplManager:showInfoTip(L_Const.resType.commonItem, self.itemId)
    L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
    return
  end
  if not self.bind.active_img_select then
    if not self:checkIfCanAddSelectNum() then
      L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
      return
    end
    L_AudioUtil.playSound("Play_SFX_System_UI_QibotGrowth_Fruit_Select")
    self:setSelectNum(1)
    self:onSelectChangeNumChange()
    self.bind.active_img_select = true
    return
  end
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
  self:setSelectNum(0)
  self:onSelectChangeNumChange()
  self.bind.active_img_select = false
end

function module:setData(data)
  self.data = data
  self:refresh()
end

function module:refresh()
  local data = self.data or self.bind
  if not data.itemId then
    self.itemId = nil
    self.itemNum = 0
    self.state = nil
    self.selectNumChangeCallback = nil
    self.bind.go_none = true
    self.bind.go_content = false
    return
  end
  self.bind.go_none = false
  self.bind.go_content = true
  self.itemId = data.itemId
  self.itemNum = data.itemNum
  self.itemType = data.itemType
  self.cannotFeed = data.cannotFeed == true
  self.state = data.state
  self.selectNumChangeCallback = data.onSelectChangeNumChangeCbk
  self:refreshUI()
end

function module:refreshUI()
  local modulePetAttrFruitSelectNum = self.modules.modulePetAttrFruitSelectNum
  modulePetAttrFruitSelectNum:initModule({
    controlItem = self,
    onSelectChangeNumChangeCbk = handler(self, self.onSelectChangeNumChange)
  })
  local cell = self
  
  function modulePetAttrFruitSelectNum.setSelectNumAndDoSelectNumChangeCallback(selectNumModule, num)
    cell:setSelectNum(num)
    selectNumModule:setSelectNum(cell:getSelectNum())
    cell:onSelectChangeNumChange()
  end
  
  self:refreshSelectState()
  self:refreshMaskState()
end

function module:changMask(isShow, content)
  self.bind.active_img_mask = isShow
  if isShow then
    self.bind.txt_maskState = content
  else
    self:refreshFruitData()
    if self.itemNum > 0 then
      self.bind.txt_maskState = string.format("x%d", self.itemNum)
    else
      self.bind.txt_maskState = ""
    end
  end
end

function module:refreshFruitData()
  local commonItemTpl = _commonItemTpl:getTplById(self.itemId)
  self.bind.text_attrFruitName = _commonItemTpl:getName(commonItemTpl)
  self.bind.text_attrFruitNum = ""
  self.bind.text_attrFruitDesc = _commonItemTpl:getDesc(commonItemTpl)
  self.bind.img_fruitIcon = _commonItemTpl:getIcon(commonItemTpl)
  local rarity = _commonItemTpl:getRarity(commonItemTpl)
  self.bind.img_fruitBg = string.format("UI/Atlas/BSCommon/tex_homecommontip_bg_quality_%d.png", rarity)
  local starNum = L_ItemTplManager:getItemShowStarNum(self.itemType, self.itemId)
  local startList = {}
  for i = 1, starNum do
    table.insert(startList, {})
  end
  self.bind.list_star:clear()
  self.bind.list_star:insert_array(startList)
end

function module:refreshMaskState()
  if self.itemNum <= 0 then
    self:refreshFruitData()
    self:changMask(true, L_WordsTpl:getValue("ui_cellPetExpFruitItem"))
  elseif self.cannotFeed then
    self:refreshFruitData()
    self:changMask(true, L_WordsTpl:getValue("ui_kibo_fruit_can_not_feed"))
  else
    self:changMask(false)
  end
end

function module:getItemId()
  return self.itemId
end

function module:getItemNum()
  return self.itemNum
end

function module:getCannotFeed()
  return self.cannotFeed
end

function module:getSelectNum()
  if self.state then
    return self.state.selectNum or 0
  end
  return 0
end

function module:setSelectNum(num)
  if self.itemNum <= 0 then
    num = 0
  else
    num = 0 < num and 1 or 0
  end
  if self.state then
    self.state.selectNum = num
  end
  local modulePetAttrFruitSelectNum = self.modules and self.modules.modulePetAttrFruitSelectNum
  if modulePetAttrFruitSelectNum then
    modulePetAttrFruitSelectNum:setSelectNum(num)
  end
end

function module:resetSelectNum()
  if self.itemId then
    self:setSelectNum(0)
    self:setSelectState(false)
  end
end

function module:setSelectState(isSelect)
  if self.itemId then
    self.bind.active_img_select = isSelect
  end
end

function module:refreshSelectState()
  self:setSelectNum(self:getSelectNum())
  self:setSelectState(self:getSelectNum() > 0)
end

function module:checkIfCanAddSelectNum()
  local canAdd = not self.cannotFeed and self:getSelectNum() < self:getMaxNumCurCanSelect()
  if canAdd and self.parent and self.parent.checkIfCanSelectGeneFruitItem then
    canAdd = self.parent:checkIfCanSelectGeneFruitItem()
  end
  if not canAdd then
    if self.cannotFeed then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kibo_fruit_can_not_feed"))
    elseif self:getSelectNum() >= self:getMaxNumCurCanSelect() then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_fruit_no_more_item"))
    end
  end
  return canAdd
end

function module:getMaxNumCurCanSelect()
  return math.min(self:getItemNum(), 1)
end

function module:onSelectChangeNumChange()
  if self:getSelectNum() <= 0 then
    self.bind.active_img_select = false
  end
  if self.selectNumChangeCallback then
    self.selectNumChangeCallback(self)
  end
end

function module:close()
end

return module
