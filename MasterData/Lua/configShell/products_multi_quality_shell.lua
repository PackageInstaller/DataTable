local this = class("products_multi_quality_shell", G_BaseConfig)
local core = G_Tables.TDProductsMultiQualityTable.GetInstance()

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
  calculateNeedMaterial = 2,
  uncalculateNeedMaterial = 3,
  productId = 4
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("products_multi_quality", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getCalculateneedmaterial(offset)
  local str = core:GetVString(offset, this.indexMap.calculateNeedMaterial).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getUncalculateneedmaterial(offset)
  local str = core:GetVString(offset, this.indexMap.uncalculateNeedMaterial).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getProductid(offset)
  local str = core:GetVString(offset, this.indexMap.productId).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  calculateNeedMaterial = this._getCalculateneedmaterial,
  uncalculateNeedMaterial = this._getUncalculateneedmaterial,
  productId = this._getProductid
}
return this
