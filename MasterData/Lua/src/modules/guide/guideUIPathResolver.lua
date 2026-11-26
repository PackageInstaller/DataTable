local this = {}
this.__index = this

function this.new()
  return setmetatable({}, this)
end

function this:reset()
  self.path = nil
  self.parts = nil
  self.indices = nil
  self.observedLists = {}
end

local function parseIndex(part)
  if not string.match(part, "^[0-9]+$") then
    return nil
  end
  local index = tonumber(part)
  if index ~= nil and index <= 2147483647 then
    return index
  end
end

function this:prepare(path)
  if self.path == path and self.parts ~= nil then
    return
  end
  self.path = path
  self.parts = string.split(path or "", "/")
  self.indices = {}
  self.observedLists = {}
  self.hasNumericPart = false
  for i, part in ipairs(self.parts) do
    self.indices[i] = parseIndex(part)
    self.hasNumericPart = self.hasNumericPart or self.indices[i] ~= nil
  end
end

local function getListForContent(content)
  local list = content:GetComponent(typeof(C_LList))
  if list ~= nil then
    return list, "list"
  end
  list = content:GetComponentInParent(typeof(C_LScrollRect), true)
  if list ~= nil and list.content == content then
    return list, "scrollRect"
  end
  list = content:GetComponentInParent(typeof(C_LScrollView), true)
  if list ~= nil and list.content == content then
    return list, "scrollView"
  end
end

local function getListItem(list, listType, index)
  if listType == "scrollRect" then
    if list.HasPendingCellUpdates then
      return nil, true
    end
    if index >= list.totalCount then
      return nil, false
    end
    local cell = list:GetItemByIndex(index)
    return cell ~= nil and cell.transform or nil, false
  elseif listType == "list" then
    if list:IsFrameLoading() or not list.isLoaded then
      return nil, true
    end
    local offset = list.hasIgnoreNode and 1 or 0
    if index >= list.totalCount or index + offset >= list.transform.childCount then
      return nil, false
    end
    return list:GetItemByIndex(index), false
  end
  return list:GetItemById(index), false
end

function this:find(root, path, observeLists)
  self:prepare(path)
  if root == nil then
    return nil, false, nil, "rootMissing", path
  end
  if not self.hasNumericPart then
    local node = root:Find(path)
    local failedPath = path
    if node == nil then
      local parent = root
      for pathIndex, part in ipairs(self.parts) do
        parent = parent:Find(part)
        if parent == nil then
          failedPath = table.concat(self.parts, "/", 1, pathIndex)
          break
        end
      end
    end
    return node, false, nil, node == nil and "pathNodeMissing" or nil, failedPath
  end
  local node = root
  local itemIndex
  for pathIndex, part in ipairs(self.parts) do
    local index = self.indices[pathIndex]
    local list, listType
    if index ~= nil then
      list, listType = getListForContent(node)
    end
    if list ~= nil then
      local scale = node.lossyScale
      if not node.gameObject.activeInHierarchy or scale.x == 0 or scale.y == 0 then
        return nil, false, node, "listContentHidden", table.concat(self.parts, "/", 1, pathIndex - 1), index
      end
      local waitingForList
      node, waitingForList = getListItem(list, listType, index)
      if node == nil then
        return nil, waitingForList or not observeLists or self.observedLists[pathIndex] ~= list, nil, waitingForList and "listLoading" or "listItemMissing", table.concat(self.parts, "/", 1, pathIndex), index
      end
      itemIndex = index
      if observeLists then
        self.observedLists[pathIndex] = list
      end
    else
      node = node:Find(part)
      if node == nil then
        return nil, false, nil, "pathNodeMissing", table.concat(self.parts, "/", 1, pathIndex), itemIndex
      end
    end
  end
  return node, false, nil, nil, path, itemIndex
end

return this
