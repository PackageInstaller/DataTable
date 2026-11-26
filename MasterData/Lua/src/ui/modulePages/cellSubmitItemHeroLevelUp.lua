local this = class("cellSubmitItemHeroLevelUp", G_UIModuleBase)
local longPressTime = 0.4
local longPressTime2 = 2.4
local longPressInterval = L_GameConstTpl:getValue("ITEM_NUM_CHANGE_SPEED_01", true, 0.05)
local longPressInterval2 = L_GameConstTpl:getValue("ITEM_NUM_CHANGE_SPEED_02", true, 0.025)

function this.bind()
  return {
    activeEmpty = false,
    activeNumBg = false,
    txtNum = "",
    activeIcon = false,
    cellIcon = L_Const.ModuleInfo.CellIconBag,
    activeSelectNum = false,
    activeSelectNumBg = false,
    activeTxtSelectNum = false,
    txtSelectNum = "",
    activeMask = false,
    activeNeedIcon = false,
    sprNeedIcon = "",
    activeTypeIcon = false,
    sprTypeIcon = "",
    activeAdd = false,
    activeEmptyImg = false,
    activeImgBg = true,
    btn = true,
    content = true,
    activeBottom = true,
    activeOwner = false
  }
end

function this:open()
  if self.bind.isCell then
    self:refreshView()
  end
end

function this.methods()
  return {
    onClick = function(self)
      self:onSelfClick()
    end,
    onLongClick = function(self)
      if self.bind.showInfoTipsEntrance ~= nil and self.bind.showInfoTipsEntrance == L_Const.showInfoTipsEntranceType.longClick and self.bind.itemType and self.bind.itemId then
        local notShowAccess = self:GetSourceLuaPageOptions("failure_jump")
        L_ItemTplManager:showInfoTip(self.bind.itemType, self.bind.itemId, nil, nil, notShowAccess)
      end
    end,
    onLongPress = function(self)
      if self.bind.longPressCallback then
        self.bind.longPressCallback(self)
      end
    end,
    onClickRemove = function(self)
      self:onRemoveClick()
    end,
    onDown = function(self)
      self:beginLongPress(true)
    end,
    onUp = function(self)
      self:endLongPress()
    end,
    onDownRemove = function(self)
      self:beginLongPress(false)
    end,
    onUpRemove = function(self)
      self:endLongPress()
    end,
    OnSelect = function(self)
      self:onSelfSelect()
    end,
    OnDeSelect = function(self)
      self:onSelfDeSelect()
    end
  }
end

function this:beginLongPress(isAdd)
  if self.bind.pressWorking then
    self.isAdd = isAdd
    if not self.timer then
      self.timer = Timer.repeated(0, self.update, self)
    end
    self.curPressTime = 0
    self.curPressCount = 0
  end
end

function this:endLongPress()
  if self.bind.pressWorking and self.timer then
    Timer.remove(self.timer)
    self.timer = nil
  end
end

function this:update()
  local deltaTime = C_Time.deltaTime
  self.curPressTime = self.curPressTime + deltaTime
  local pressCount = self:getPressCount()
  for _ = 1, pressCount - self.curPressCount do
    if self.isAdd then
      self:onSelfClick()
    elseif self:getSelectNum() > 0 then
      self:onRemoveClick()
    end
  end
  self.curPressCount = pressCount
end

function this:getPressCount()
  local pressCount = 0
  local x = self.curPressTime - longPressTime
  if self.curPressTime > longPressTime2 then
    local x1 = longPressTime2 - longPressTime
    local y1 = x1 / longPressInterval
    local y2 = (x - x1) / longPressInterval2 + y1
    pressCount = math.floor(y2)
  elseif self.curPressTime > longPressTime then
    local y1 = x / longPressInterval
    pressCount = math.floor(y1)
  end
  return pressCount
end

function this:onSelfClick()
  if self.bind.clickCallback then
    self.bind.clickCallback(self)
  end
  if self.bind.showInfoTipsEntrance ~= nil and self.bind.showInfoTipsEntrance == L_Const.showInfoTipsEntranceType.click and self.bind.itemType and self.bind.itemId then
    local notShowAccess = self:GetSourceLuaPageOptions("failure_jump")
    L_ItemTplManager:showInfoTip(self.bind.itemType, self.bind.itemId, nil, nil, notShowAccess)
  end
end

function this:onRemoveClick()
  if self.bind.clickRemoveCallback then
    self.bind.clickRemoveCallback(self)
  end
end

function this:resetData(option)
  self.bind.itemType = option.itemType
  self.bind.itemId = option.itemId
  self.bind.itemNum = option.itemNum
  self.bind.activeMask = option.activeMask
  self.bind.quality = option.quality
  self.bind.curCount = option.curCount
  self.bind.clickCallback = option.clickCallback
  self.bind.longPressCallback = option.longPressCallback
  self.bind.clickRemoveCallback = option.clickRemoveHandle
  self.bind.itemShowType = option.itemShowType
  self.bind.itemSubType = option.itemSubType
  self.bind.guid = option.guid
  self.bind.bagType = option.bagType
  self.bind.decomposes = option.decomposes
  self.bind.cellItemNum = option.cellItemNum
  self.bind.cellItemMaxNum = option.cellItemMaxNum
  self.bind.needCount = option.needCount
  self.bind.showInfoTipsEntrance = option.showInfoTipsEntranceType
  self.bind.lock = option.lock
  self.bind.stackIndex = option.stackIndex
  self.bind.pressWorking = option.pressWorking
  self.bind.selectCallback = option.selectCallback
  self.bind.deSelectCallback = option.deSelectCallback
  self.bind.disableCellIconContent = option.disableCellIconContent or false
end

function this:refresh()
  self.bind.content = true
  if self.bind.itemShowType ~= L_Const.submitItemShowType.select then
    return
  end
  self.bind.activeNumBg = true
  self.bind.activeNeedIcon = true
  self.modules.cellIcon:setGeneralContent(self.bind.itemType, self.bind.itemId)
  if self.bind.itemNum then
    self.bind.txtNum = tostring(self.bind.itemNum)
  end
  self.bind.activeOwner = false
  self.bind.activeIcon = true
  self.bind.btn = true
  self.modules.cellIcon:setContentIsDisable(self.bind.disableCellIconContent)
end

function this:setSelectedCount(curSelectedNum, maxNum)
  self.bind.txtNum = string.format("%s/%s", curSelectedNum, maxNum)
  self.bind.cellItemNum = curSelectedNum
  self.bind.cellItemMaxNum = maxNum
  self.bind.txtSelectNum = ""
  self.bind.activeSelectNumBg = curSelectedNum ~= 0
  self.bind.activeSelectNum = curSelectedNum ~= 0
end

function this:setSelect(select, num, needCount)
  self.select = select
  if select then
    if num then
      if self.bind.itemNum then
        num = math.min(self.bind.itemNum, num)
      end
      self.selectNum = num
      if needCount ~= nil and 0 < needCount then
        self.bind.activeTxtSelectNum = false
        self.bind.activeSelectNumBg = false
        self.bind.txtNum = string.format("%s/%s", self.selectNum, self.bind.itemNum)
      else
        self.bind.activeTxtSelectNum = true
        self.bind.txtSelectNum = tostring(num)
        self.bind.activeSelectNumBg = true
      end
    else
      self.bind.activeSelectNumBg = false
    end
    self.bind.activeSelectNum = true
    return num
  else
    if self.bind.itemNum then
      self.bind.txtNum = tostring(self.bind.itemNum)
    end
    self.selectNum = nil
    self.bind.activeSelectNum = false
    return 0
  end
end

function this:getSelectNum()
  if not self.select or not self.selectNum then
    return 0
  end
  return self.selectNum
end

function this:setCount(selectCount, needCount)
  if self.bind.itemShowType == L_Const.submitItemShowType.select then
    self:setSelect(selectCount and 0 < selectCount or false, selectCount, needCount)
  end
end

function this:getCount()
  if self.bind.itemShowType == L_Const.submitItemShowType.select then
    return self.selectNum
  end
end

function this:getCurCount()
  return self.bind.curCount
end

function this:getSelectId()
  return self.bind.guid
end

function this:getRaycastGo()
  if self.isBind then
    return self.bindComponents.go_btn.gameObject
  end
end

function this:getActive()
  return self.bind.activeSelectNum
end

function this:getItemId()
  return self.bind.itemId
end

function this:refreshView()
  self.bind.itemShowType = L_Const.submitItemShowType.select
  self.bind.curCount = self.bind.itemId
  if self.bind.cellGuid ~= nil and self.bind.cellGuid ~= 0 then
    self.bind.guid = self.bind.cellGuid
  end
  self:refresh()
  local itemNum = self.bind.cellItemNum and self.bind.cellItemNum or 0
  local itemMaxNum = self.bind.cellItemMaxNum and self.bind.cellItemMaxNum or 0
  self:setSelectedCount(itemNum, itemMaxNum)
end

function this:close()
  if self.timer then
    Timer.remove(self.timer)
    self.timer = nil
  end
end

function this:onSelfSelect()
  if self.bind.selectCallback then
    self.bind.selectCallback(self)
  end
end

function this:onSelfDeSelect()
  if self.bind.deSelectCallback then
    self.bind.deSelectCallback(self)
  end
end

return this
