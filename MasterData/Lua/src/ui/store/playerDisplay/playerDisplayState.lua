local this = {}

function this:init()
  this.super.init(self)
  self.data = {
    allItem = {},
    setHasInitSync = false
  }
end

function this:getItem(id, isCreate)
  local item = self.data.allItem[id]
  if item == nil and isCreate then
    item = require("ui.store.playerDisplay.playerDressItem").new()
    self.data.allItem[id] = item
  end
  return item
end

function this:getItemListByType(dressType)
  local list = {}
  for i, v in pairs(self.data.allItem) do
    if v.tpl and v.tpl.type == dressType then
      table.insert(list, v)
    end
  end
  return list
end

function this:fillEmptyCustom()
  for i, v in pairs(self._playerCardDressTpl.data) do
    if v.type == L_Const.playerDressType.hero and v.customize == 1 and not self:hasItem(v.id) then
      local item = self:getItem(v.id, true)
      item.id = v.id
      item.url = ""
      item.tpl = v
      item.deadTime = 0
    end
  end
end

function this:getCurStandeeInfo()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  return baseInfo.stand_plates
end

function this:getCurbackground()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  return baseInfo.stand_plates.backboard
end

function this:getCurbase()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  return baseInfo.stand_plates.baseboard
end

function this:getcurHero()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  return baseInfo.stand_plates.role
end

function this:getcurPet()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  return baseInfo.stand_plates.pet_accessory
end

function this:getCurHead()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  if baseInfo.stand_plates.profile == nil or baseInfo.stand_plates.profile == 0 then
    return self:getDefaultHead()
  end
  return baseInfo.stand_plates.profile
end

function this:getCurHeadFrame()
  local baseInfo = L_PlayerStore:getPlayerBaseInfo()
  if baseInfo.stand_plates.profile_frame == nil or baseInfo.stand_plates.profile_frame == 0 then
    local _, id = self:getDefaultFrame()
    return id
  end
  return baseInfo.stand_plates.profile_frame
end

function this:clear()
  self.data.allItem = {}
  self.data.setHasInitSync = false
  self.redDotRootNode = nil
end

function this:isLimitedTime(id)
  local item = self:getItem(id)
  if not item then
    return false
  end
  return item.deadTime ~= 0
end

function this:getDeadTime(id)
  local item = self:getItem(id)
  if not item then
    return 0
  end
  return item.deadTime
end

function this:isExclusiveItem(itemId)
  local exclusiveTpl = L_GameTpl:getCommonExclusiveItemTpl()
  if self.data.allItem[itemId] then
    local itemList = exclusiveTpl:getGroupHighPriorityItem(itemId)
    for _, higherItemId in ipairs(itemList) do
      local item = self.data.allItem[higherItemId]
      if item and (not item.deadTime or item.deadTime == 0 or L_TimeUtil.getServerTime() <= item.deadTime) then
        return true
      end
    end
    return false
  end
  local groupItems = exclusiveTpl:getGroupItemsById(itemId)
  if groupItems then
    for otherItemId, _ in pairs(groupItems) do
      if otherItemId ~= itemId then
        local item = self.data.allItem[otherItemId]
        if item and (not item.deadTime or item.deadTime == 0 or L_TimeUtil.getServerTime() <= item.deadTime) then
          return true
        end
      end
    end
  end
  return exclusiveTpl:hasLowerPriorityItem(itemId)
end

return this
