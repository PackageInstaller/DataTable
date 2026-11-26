local this = class("accessory_recommend_shell", G_BaseConfig)
local core = G_Tables.TDAccessoryRecommendTable.GetInstance()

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
  heroId = 1,
  caseId = 2,
  caseName = 3,
  lv = 4,
  recommend1 = 5,
  recommend2 = 6,
  recommend3 = 7,
  recommend4 = 8,
  recommend5 = 9
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getHeroid(offset)
  return core:GetInt(offset, this.indexMap.heroId)
end

function this:_getCaseid(offset)
  return core:GetInt(offset, this.indexMap.caseId)
end

function this:_getCasename(offset)
  local langStr = G_TableMgrIns:GetLangStr("accessory_recommend", core:GetVString(offset, this.indexMap.caseName))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "caseName")
end

function this:_getLv(offset)
  return core:GetInt(offset, this.indexMap.lv)
end

function this:_getRecommend1(offset)
  return core:GetInt(offset, this.indexMap.recommend1)
end

function this:_getRecommend2(offset)
  return core:GetInt(offset, this.indexMap.recommend2)
end

function this:_getRecommend3(offset)
  return core:GetInt(offset, this.indexMap.recommend3)
end

function this:_getRecommend4(offset)
  return core:GetInt(offset, this.indexMap.recommend4)
end

function this:_getRecommend5(offset)
  return core:GetInt(offset, this.indexMap.recommend5)
end

this.keyToMethodsMap = {
  id = this._getId,
  heroId = this._getHeroid,
  caseId = this._getCaseid,
  caseName = this._getCasename,
  lv = this._getLv,
  recommend1 = this._getRecommend1,
  recommend2 = this._getRecommend2,
  recommend3 = this._getRecommend3,
  recommend4 = this._getRecommend4,
  recommend5 = this._getRecommend5
}
return this
