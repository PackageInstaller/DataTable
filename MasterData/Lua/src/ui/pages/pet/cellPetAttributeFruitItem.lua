local module = class("cellPetAttributeFruitItem", G_UIModuleBase)
module.importPartialClass(module, require("ui.pages.pet.itemLongPressHandler"))
local _commonItemTpl = L_GameTpl:getCommonItemTpl()
local _petTalentUpgradeTpl = L_GameTpl:getPetTalentUpgradeTpl()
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
    active_longPressProgress = false,
    active_longPressProgressMobile = false,
    active_longPressProgressPc = false,
    img_longPressProgressMobile = 0,
    img_longPressProgressPc = 0,
    go_none = false,
    go_content = true
  }
end

function module.methods()
  return {
    onDown_btnImgSelect = function(self)
      self:onBtnDown()
    end,
    onUp_btnImgSelect = function(self)
      self:onBtnUp()
    end,
    onClick_btnImgSelect = function(self)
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
  if self._safeLongPressRepeated then
    self._safeLongPressRepeated = false
    return
  end
  if not self.itemId then
    L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
    return
  end
  if self.itemNum <= 0 then
    L_ItemTplManager:showInfoTip(L_Const.resType.commonItem, self.itemId)
    L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
    return
  end
  if 0 >= self:getSelectNum() then
    if not self:checkIfCanAddSelectNum(true) then
      L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
      return
    end
    L_AudioUtil.playSound("Play_SFX_System_UI_QibotGrowth_Fruit_Select")
    self:setSelectNum(1)
    self.onSelectChangeNumChangeCbk()
    return
  end
  if 0 < self:getSelectNum() then
    L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
    self.modules.modulePetAttrFruitSelectNum:onBtnAdd()
    return
  end
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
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
  self.state = data.state
  self.selectNumChangeCallback = data.onSelectChangeNumChangeCbk
  self.onSelectChangeNumChangeCbk = handler(self, self.onSelectChangeNumChange)
  self:refreshUI()
end

function module:refreshUI()
  local modulePetAttrFruitSelectNum = self.modules.modulePetAttrFruitSelectNum
  modulePetAttrFruitSelectNum:initModule({
    controlItem = self,
    onSelectChangeNumChangeCbk = self.onSelectChangeNumChangeCbk
  })
  
  function modulePetAttrFruitSelectNum.setSelectNumAndDoSelectNumChangeCallback(selectNumModule, num)
    if num == 0 and selectNumModule:getSelectNum() > 1 then
      num = selectNumModule:getSelectNum() - 1
    end
    selectNumModule:setSelectNum(num)
    selectNumModule:onSelectChangeNumChange()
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
  elseif 0 >= self:getSelectNum() and not self:checkIfCanAddSelectNum(false) then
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

function module:getSelectNum()
  if self.state then
    return self.state.selectNum or 0
  end
  return 0
end

function module:setSelectNum(num)
  if self.state then
    self.state.selectNum = num
  end
  local modulePetAttrFruitSelectNum = self.modules and self.modules.modulePetAttrFruitSelectNum
  if modulePetAttrFruitSelectNum then
    modulePetAttrFruitSelectNum:setSelectNum(num)
  end
end

function module:setSelectState(bSelect)
  self.bind.active_img_select = bSelect
end

function module:resetSelectNum()
  if self.itemId then
    self:setSelectNum(0)
    self:setSelectState(false)
  end
end

function module:refreshSelectState()
  self:setSelectNum(self:getSelectNum())
  self:setSelectState(self:getSelectNum() > 0)
end

function module:checkIfCanAddSelectNum(isShowInfo)
  local canAdd = self.parent:checkIfCanAddSelectNumOfTargetFruitItem(self.itemId)
  if not canAdd and isShowInfo ~= false then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_potential_fruit_limit"))
  end
  return canAdd
end

function module:getMaxNumCurCanSelect()
  local addResultComprehensionExpList = self.parent:getAddResultComprehensionExpList()
  local allComprehensionMaxNeedExpList = _petTalentUpgradeTpl:getAllComprehensionMaxNeedExpList()
  local maxNumCurCanAdd = 0
  local itemId = self.itemId
  local petFeedItemTpl = _petFeedItemTpl:getTplById(itemId)
  local effectParamList = _petFeedItemTpl:getEffectParamList(petFeedItemTpl)
  for _, effectParam in pairs(effectParamList) do
    local attrEnumNum = effectParam[1]
    local addResultComprehensionExp = addResultComprehensionExpList[attrEnumNum]
    local maxNeedExpOfOneComprehension = allComprehensionMaxNeedExpList[attrEnumNum]
    local restNeedExpOfOneComprehension = maxNeedExpOfOneComprehension - addResultComprehensionExp
    local expAddNum = effectParam[2]
    local needAddNum = math.ceil(restNeedExpOfOneComprehension / expAddNum)
    maxNumCurCanAdd = maxNumCurCanAdd > needAddNum and maxNumCurCanAdd or needAddNum
  end
  local curSelectNum = self:getSelectNum()
  local maxNumCurCanSelect = curSelectNum + maxNumCurCanAdd <= self:getItemNum() and curSelectNum + maxNumCurCanAdd or self:getItemNum()
  return maxNumCurCanSelect
end

function module:onSelectChangeNumChange()
  local selectNumModule = self.modules and self.modules.modulePetAttrFruitSelectNum
  if self.state and selectNumModule then
    self.state.selectNum = selectNumModule:getSelectNum()
  end
  self.bind.active_img_select = self:getSelectNum() > 0
  self.selectNumChangeCallback(self)
end

function module:onBtnDown()
  if self:useSafeLongPress() then
    return
  end
  if not self.itemId then
    return
  end
  self:beginLongPress(true, true)
end

function module:onBtnUp()
  if self:useSafeLongPress() then
    return
  end
  self:endLongPress()
end

function module:show()
  self:configSafeLongPress("+")
end

function module:hide()
  self:configSafeLongPress("-")
  self:endLongPress()
  self._safeLongPressRepeated = false
end

function module:close()
  self:hide()
end

return module
