local this = class("color_formula_shell", G_BaseConfig)
local core = G_Tables.TDColorFormulaTable.GetInstance()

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
  Id = 0,
  sex = 1,
  part = 2,
  icon = 3,
  color1 = 4,
  color2 = 5,
  color3 = 6,
  color4 = 7,
  color5 = 8,
  wardrobeId = 9,
  materialCfg = 10,
  commonRecommend = 11,
  initial = 12
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.Id)
end

function this:_getSex(offset)
  return core:GetInt(offset, this.indexMap.sex)
end

function this:_getPart(offset)
  return core:GetInt(offset, this.indexMap.part)
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getColor1(offset)
  return core:GetVString(offset, this.indexMap.color1).value
end

function this:_getColor2(offset)
  return core:GetVString(offset, this.indexMap.color2).value
end

function this:_getColor3(offset)
  return core:GetVString(offset, this.indexMap.color3).value
end

function this:_getColor4(offset)
  return core:GetVString(offset, this.indexMap.color4).value
end

function this:_getColor5(offset)
  return core:GetVString(offset, this.indexMap.color5).value
end

function this:_getWardrobeid(offset)
  return core:GetInt(offset, this.indexMap.wardrobeId)
end

function this:_getMaterialcfg(offset)
  return core:GetVString(offset, this.indexMap.materialCfg).value
end

function this:_getCommonrecommend(offset)
  return core:GetInt(offset, this.indexMap.commonRecommend)
end

function this:_getInitial(offset)
  return core:GetInt(offset, this.indexMap.initial)
end

this.keyToMethodsMap = {
  Id = this._getId,
  sex = this._getSex,
  part = this._getPart,
  icon = this._getIcon,
  color1 = this._getColor1,
  color2 = this._getColor2,
  color3 = this._getColor3,
  color4 = this._getColor4,
  color5 = this._getColor5,
  wardrobeId = this._getWardrobeid,
  materialCfg = this._getMaterialcfg,
  commonRecommend = this._getCommonrecommend,
  initial = this._getInitial
}
return this
