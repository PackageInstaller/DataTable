local this = class("wardrobe_recommend_colors_shell", G_BaseConfig)
local core = G_Tables.TDWardrobeRecommendColorsTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {Id = 0, color = 1}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.Id)
end

function this:_getColor(offset)
  return core:GetVString(offset, this.indexMap.color).value
end

this.keyToMethodsMap = {
  Id = this._getId,
  color = this._getColor
}
return this
