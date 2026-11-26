local this = class("commonTimeLimitItemTpl")

function this:init(config)
  self.data = {}
  for _, v in pairs(config) do
    self.data[v.itemId] = v
  end
end

function this:getTplById(itemId)
  return self.data[itemId]
end

function this:getDeadtime(itemId, itemType)
  local tpl = self:getTplById(itemId)
  if not tpl then
    return 0
  end
  if tpl.type ~= itemType then
    return 0
  end
  if tpl.existType == 1 then
    return C_CommonTimerMgr.GetEndTime(tpl.existParam)
  elseif tpl.existType == 2 then
    return L_TimeUtil.getServerTime() + tpl.existParam2
  elseif tpl.existType == 3 then
    local nextMonday = L_TimeUtil.getNextDateTime(1, L_TimeUtil:getDailyRefreshTime(), 0, 0)
    return L_TimeUtil.dateTimeToStamp(nextMonday) + math.max(tpl.existParam3 - 1, 0) * L_TimeUtil.DAY_WHOLE * 7
  end
  return 0
end

function this:isUnownedTimeLimitPassed(itemId, itemType)
  local deadTime = self:getDeadtime(itemId, itemType)
  if deadTime <= 0 then
    return false
  end
  return deadTime < L_TimeUtil.getServerTime()
end

return this
