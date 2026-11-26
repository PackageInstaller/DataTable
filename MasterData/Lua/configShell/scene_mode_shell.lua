local this = class("scene_mode_shell", G_BaseConfig)
local core = G_Tables.TDSceneModeTable.GetInstance()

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
  dungeonTypeId = 1,
  sceneTypeId = 2,
  isMultiPlay = 3,
  isTimeStop = 4,
  skipEnterBattleStory = 5
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getDungeontypeid(offset)
  return core:GetInt(offset, this.indexMap.dungeonTypeId)
end

function this:_getScenetypeid(offset)
  return core:GetInt(offset, this.indexMap.sceneTypeId)
end

function this:_getIsmultiplay(offset)
  return core:GetInt(offset, this.indexMap.isMultiPlay)
end

function this:_getIstimestop(offset)
  return core:GetInt(offset, this.indexMap.isTimeStop)
end

function this:_getSkipenterbattlestory(offset)
  return core:GetInt(offset, this.indexMap.skipEnterBattleStory)
end

this.keyToMethodsMap = {
  id = this._getId,
  dungeonTypeId = this._getDungeontypeid,
  sceneTypeId = this._getScenetypeid,
  isMultiPlay = this._getIsmultiplay,
  isTimeStop = this._getIstimestop,
  skipEnterBattleStory = this._getSkipenterbattlestory
}
return this
