local this = class("dungeon_teamsettlement_template_shell", G_BaseConfig)
local core = G_Tables.TDDungeonTeamsettlementTemplateTable.GetInstance()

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
  sceneID = 1,
  pos1 = 2,
  pos2 = 3,
  pos3 = 4,
  rot1 = 5,
  rot2 = 6,
  rot3 = 7
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getSceneid(offset)
  return core:GetInt(offset, this.indexMap.sceneID)
end

function this:_getPos1(offset)
  local str = core:GetVString(offset, this.indexMap.pos1).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPos2(offset)
  local str = core:GetVString(offset, this.indexMap.pos2).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPos3(offset)
  local str = core:GetVString(offset, this.indexMap.pos3).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRot1(offset)
  local str = core:GetVString(offset, this.indexMap.rot1).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRot2(offset)
  local str = core:GetVString(offset, this.indexMap.rot2).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRot3(offset)
  local str = core:GetVString(offset, this.indexMap.rot3).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  sceneID = this._getSceneid,
  pos1 = this._getPos1,
  pos2 = this._getPos2,
  pos3 = this._getPos3,
  rot1 = this._getRot1,
  rot2 = this._getRot2,
  rot3 = this._getRot3
}
return this
