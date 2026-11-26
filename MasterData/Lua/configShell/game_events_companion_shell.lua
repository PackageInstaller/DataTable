local this = class("game_events_companion_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCompanionTable.GetInstance()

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
  bg_img = 1,
  title_img = 2,
  task_id = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getBg_img(offset)
  local str = core:GetVString(offset, this.indexMap.bg_img).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getTitle_img(offset)
  local str = core:GetVString(offset, this.indexMap.title_img).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getTask_id(offset)
  return core:GetInt(offset, this.indexMap.task_id)
end

this.keyToMethodsMap = {
  id = this._getId,
  bg_img = this._getBg_img,
  title_img = this._getTitle_img,
  task_id = this._getTask_id
}
return this
