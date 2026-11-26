local this = class("commonExclusiveItemTpl")

function this:init(config)
  self.data = {}
  self.groupData = {}
  for _, v in pairs(config) do
    self.data[v.itemId] = v
    local groupId = v.groupid
    if not self.groupData[groupId] then
      self.groupData[groupId] = {}
    end
    self.groupData[groupId][v.itemId] = v.priority
  end
end

function this:getTplById(itemId)
  return self.data[itemId]
end

function this:getGroupItems(groupId)
  return self.groupData[groupId]
end

function this:getGroupHighPriorityItem(itemId)
  local tpl = self.data[itemId]
  if not tpl then
    return {}
  end
  local group = self.groupData[tpl.groupid]
  if not group then
    return {}
  end
  local itemList = {}
  for otherItemId, otherPriority in pairs(group) do
    if otherItemId ~= itemId and otherPriority > tpl.priority then
      table.insert(itemList, otherItemId)
    end
  end
  return itemList
end

function this:getGroupItemsById(itemId)
  local tpl = self.data[itemId]
  if not tpl then
    return nil
  end
  return self.groupData[tpl.groupid]
end

function this:hasLowerPriorityItem(itemId)
  local tpl = self.data[itemId]
  if not tpl then
    return false
  end
  local group = self.groupData[tpl.groupid]
  if not group then
    return false
  end
  for otherItemId, otherPriority in pairs(group) do
    if otherItemId ~= itemId and otherPriority < tpl.priority then
      return true
    end
  end
  return false
end

return this
