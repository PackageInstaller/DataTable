local module = class("cellQuickBoxItem", G_UIModuleBase)

function module:ctor(...)
  module.super.ctor(self, ...)
  self.isSelected = false
  self.isInFilter = false
  self.petCount = 0
  self.totalSlots = 0
end

function module.bind()
  return {
    activeFullTips = true,
    txtNum = "",
    txtPetIndex = "",
    activeFullTipsSelect = true,
    txtNumSelect = "",
    txtBoxNameSelect = ""
  }
end

function module.methods()
  return {
    onPointEnter_hitArea = function(self)
      if self.bind.pointEnterCallback then
        self.bind.pointEnterCallback(self)
      end
      local parent = self.parent
      if parent and parent.selectBoxItem then
        parent:selectBoxItem(self)
      else
        self:setSelected(true)
      end
    end,
    onPointExit_hitArea = function(self)
      if self.bind.pointExitCallback then
        self.bind.pointExitCallback(self)
      end
      self:setSelected(false)
    end,
    onClick = function(self)
    end,
    onSelected_gamepad = function(self)
      if C_InputManager.IsEnableGamePad then
        self.methods.onPointEnter_hitArea(self)
        if self.onSelectedHandle then
          self.onSelectedHandle(self.bind.boxIndex)
        end
      end
    end,
    onDeselected_gamepad = function(self)
      if C_InputManager.IsEnableGamePad then
        self.methods.onPointExit_hitArea(self)
      end
    end
  }
end

function module:setSelected(isSelect)
  isSelect = isSelect == true
  if self.isSelected == isSelect then
    return
  end
  self.isSelected = isSelect
  self:refreshSelectState(isSelect)
end

function module:refreshSelectState(isSelect)
  self.bindComponents.selectAnimator:SetBool("Select", isSelect == true)
  if isSelect then
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Glance")
  end
end

function module:resetSelectState()
  self.isSelected = false
  self.bindComponents.selectAnimator:SetBool("Select", false)
end

function module:setFilterMode(isInFilter)
  self.isInFilter = isInFilter
  self:refreshPetCountText()
end

function module:setFullTips(isFull)
  local full = isFull or false
  self.bind.activeFullTips = full
  self.bind.activeFullTipsSelect = full
end

function module:getPagePetBoxDisplayName(index)
  if L_PetStore:hasPetBoxCustomName(index) then
    return L_PetStore:getPetBoxName(index)
  end
  return L_WordsTpl:getValue("notice_pagePetBox_07")
end

function module:refreshBoxName()
  local boxIndex = self.bind.boxIndex
  if boxIndex then
    self.bind.txtBoxNameSelect = self:getPagePetBoxDisplayName(boxIndex) or ""
  else
    self.bind.txtBoxNameSelect = ""
  end
end

function module:refreshPetCountText()
  if self.totalSlots > 0 then
    self.bind.txtNum = string.format("%d<size=20px>/%d</size>", self.petCount, self.totalSlots)
    self.bind.txtNumSelect = string.format("%d/%d", self.petCount, self.totalSlots)
  else
    self.bind.txtNum = ""
    self.bind.txtNumSelect = ""
  end
end

function module:indexChange(index)
  if index < 10 then
    return string.format("0%d", index)
  end
  return tostring(index)
end

function module:open()
  self:resetSelectState()
  local numStr = self:indexChange(self.bind.boxIndex)
  self.bind.txtPetIndex = numStr
  self:setFullTips(self.bind.isFull or false)
  self:refreshBoxName()
  self.petCount = self.bind.petCount or 0
  self.totalSlots = self.bind.totalSlots or 0
  self.isInFilter = self.bind.isInFilter or false
  self.onSelectedHandle = self.bind.onSelected
  self:refreshPetCountText()
end

function module:refresh(data)
  if data then
    self:setFullTips(data.isFull or false)
    if data.petCount ~= nil then
      self.petCount = data.petCount
    end
    if data.totalSlots ~= nil then
      self.totalSlots = data.totalSlots
    end
    if data.isInFilter ~= nil then
      self.isInFilter = data.isInFilter
    end
    self:refreshPetCountText()
    self:refreshBoxName()
  end
end

function module:close()
end

return module
