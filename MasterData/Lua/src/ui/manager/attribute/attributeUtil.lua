local AttModule = CS.Lens.Gameplay.Managers.AttributeManager.AttModule
local DictIntFloat = CS.System.Collections.Generic.Dictionary(CS.System.Int32, CS.System.Single)
local ListAttModule = CS.System.Collections.Generic.List(AttModule)
local this = {}

local function csEnumToNumber(value)
  if value == nil or type(value) == "number" then
    return value
  end
  return value:GetHashCode()
end

function this.dictToTable(d)
  if d == nil then
    return {}
  end
  local t = {}
  local e = d:GetEnumerator()
  while e:MoveNext() do
    t[e.Current.Key] = e.Current.Value
  end
  return t
end

function this.tableToDict(t)
  if t == nil then
    return nil
  end
  local d = DictIntFloat()
  for k, v in pairs(t) do
    if type(k) == "number" and type(v) == "number" then
      d[k] = v
    end
  end
  return d
end

function this.toAttModuleList(list)
  if list == nil then
    return nil
  end
  local csList = ListAttModule()
  for _, v in ipairs(list) do
    csList:Add(v)
  end
  return csList
end

function this.mergeAttDic(dicA, dicB)
  if dicB then
    for k, v in pairs(dicB) do
      if dicA[k] then
        dicA[k] = dicA[k] + v
      else
        dicA[k] = v
      end
    end
  end
  return dicA
end

function this.csPropertiesToLua(csList)
  local res = {}
  for i = 0, csList.Count - 1 do
    local group = csList[i]
    local properties = {}
    for j = 0, group.properties.Count - 1 do
      local prop = group.properties[j]
      table.insert(properties, {
        id = prop.id,
        guid = prop.guid ~= 0 and prop.guid or nil,
        order = prop.order,
        roleType = csEnumToNumber(prop.roleType),
        attDic = this.dictToTable(prop.attDic)
      })
    end
    table.insert(res, {
      groupId = group.groupId,
      properties = properties,
      groupType = csEnumToNumber(group.groupType)
    })
  end
  table.sort(res, function(a, b)
    return a.groupId < b.groupId
  end)
  for _, v in ipairs(res) do
    table.sort(v.properties, function(a, b)
      return a.order < b.order
    end)
  end
  return res
end

return this
