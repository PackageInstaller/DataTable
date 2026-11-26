local this = class("esc_lefttop_buttons_shell", G_BaseConfig)
local core = G_Tables.TDEscLefttopButtonsTable.GetInstance()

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
  icon = 1,
  bottomOrder = 2,
  comment = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getBottomorder(offset)
  return core:GetInt(offset, this.indexMap.bottomOrder)
end

function this:_getComment(offset)
  local langStr = G_TableMgrIns:GetLangStr("esc_lefttop_buttons", core:GetVString(offset, this.indexMap.comment))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "comment")
end

this.keyToMethodsMap = {
  id = this._getId,
  icon = this._getIcon,
  bottomOrder = this._getBottomorder,
  comment = this._getComment
}
return this
