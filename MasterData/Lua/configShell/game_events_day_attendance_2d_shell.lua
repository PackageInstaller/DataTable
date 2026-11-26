local this = class("game_events_day_attendance_2d_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsDayAttendance2dTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {
  id = 0,
  eventId = 1,
  date = 2,
  reward = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getEventid(offset)
  return core:GetInt(offset, this.indexMap.eventId)
end

function this:_getDate(offset)
  return core:GetInt(offset, this.indexMap.date)
end

function this:_getReward(offset)
  local str = core:GetVString(offset, this.indexMap.reward).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  eventId = this._getEventid,
  date = this._getDate,
  reward = this._getReward
}
return this
