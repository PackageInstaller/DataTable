local this = class("story_shell", G_BaseConfig)
local core = G_Tables.TDStoryTable.GetInstance()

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
  storyName = 1,
  storyType = 2,
  isSkip = 3,
  isSpeed = 4,
  synopsis = 5,
  coverdTime = 6,
  inBlack = 7,
  endCover = 8,
  outBlack = 9,
  unlockTime = 10,
  isAuto = 11,
  hideNPC = 12,
  shouNPC = 13,
  isRepeat = 14,
  hideStoryUI = 15,
  hideHud = 16,
  prepareType = 17,
  mapId = 18,
  isViewLog = 19
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getStoryname(offset)
  return core:GetVString(offset, this.indexMap.storyName).value
end

function this:_getStorytype(offset)
  return core:GetInt(offset, this.indexMap.storyType)
end

function this:_getIsskip(offset)
  return core:GetInt(offset, this.indexMap.isSkip)
end

function this:_getIsspeed(offset)
  return core:GetInt(offset, this.indexMap.isSpeed)
end

function this:_getSynopsis(offset)
  local langStr = G_TableMgrIns:GetLangStr("story", core:GetVString(offset, this.indexMap.synopsis))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "synopsis")
end

function this:_getCoverdtime(offset)
  return core:GetInt(offset, this.indexMap.coverdTime)
end

function this:_getInblack(offset)
  return core:GetInt(offset, this.indexMap.inBlack)
end

function this:_getEndcover(offset)
  return core:GetInt(offset, this.indexMap.endCover)
end

function this:_getOutblack(offset)
  return core:GetInt(offset, this.indexMap.outBlack)
end

function this:_getUnlocktime(offset)
  return core:GetInt(offset, this.indexMap.unlockTime)
end

function this:_getIsauto(offset)
  return core:GetInt(offset, this.indexMap.isAuto)
end

function this:_getHidenpc(offset)
  return core:GetInt(offset, this.indexMap.hideNPC)
end

function this:_getShounpc(offset)
  return core:GetVString(offset, this.indexMap.shouNPC).value
end

function this:_getIsrepeat(offset)
  return core:GetInt(offset, this.indexMap.isRepeat)
end

function this:_getHidestoryui(offset)
  return core:GetInt(offset, this.indexMap.hideStoryUI)
end

function this:_getHidehud(offset)
  return core:GetInt(offset, this.indexMap.hideHud)
end

function this:_getPreparetype(offset)
  return core:GetInt(offset, this.indexMap.prepareType)
end

function this:_getMapid(offset)
  return core:GetInt(offset, this.indexMap.mapId)
end

function this:_getIsviewlog(offset)
  return core:GetInt(offset, this.indexMap.isViewLog)
end

this.keyToMethodsMap = {
  id = this._getId,
  storyName = this._getStoryname,
  storyType = this._getStorytype,
  isSkip = this._getIsskip,
  isSpeed = this._getIsspeed,
  synopsis = this._getSynopsis,
  coverdTime = this._getCoverdtime,
  inBlack = this._getInblack,
  endCover = this._getEndcover,
  outBlack = this._getOutblack,
  unlockTime = this._getUnlocktime,
  isAuto = this._getIsauto,
  hideNPC = this._getHidenpc,
  shouNPC = this._getShounpc,
  isRepeat = this._getIsrepeat,
  hideStoryUI = this._getHidestoryui,
  hideHud = this._getHidehud,
  prepareType = this._getPreparetype,
  mapId = this._getMapid,
  isViewLog = this._getIsviewlog
}
return this
