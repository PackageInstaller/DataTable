local this = class("task_dungeon_text_shell", G_BaseConfig)
local core = G_Tables.TDTaskDungeonTextTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {dungeonId = 0, uiText = 1}

function this:_getDungeonid(offset)
  return core:GetInt(offset, this.indexMap.dungeonId)
end

function this:_getUitext(offset)
  local langStr = G_TableMgrIns:GetLangStr("task_dungeon_text", core:GetVString(offset, this.indexMap.uiText))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "uiText")
end

this.keyToMethodsMap = {
  dungeonId = this._getDungeonid,
  uiText = this._getUitext
}
return this
