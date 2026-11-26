local this = class("game_events_day_attendance_group_2d_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsDayAttendanceGroup2dTable.GetInstance()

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
  name = 1,
  backgroundui = 2,
  backgroundTittle = 3,
  prefabPath = 4
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_day_attendance_group_2d", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getBackgroundui(offset)
  local str = core:GetVString(offset, this.indexMap.backgroundui).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getBackgroundtittle(offset)
  local str = core:GetVString(offset, this.indexMap.backgroundTittle).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getPrefabpath(offset)
  local str = core:GetVString(offset, this.indexMap.prefabPath).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  backgroundui = this._getBackgroundui,
  backgroundTittle = this._getBackgroundtittle,
  prefabPath = this._getPrefabpath
}
return this
