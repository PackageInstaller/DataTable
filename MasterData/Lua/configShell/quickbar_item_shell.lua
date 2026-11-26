local this = class("quickbar_item_shell", G_BaseConfig)
local core = G_Tables.TDQuickbarItemTable.GetInstance()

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
  isQuickBarNeedConfirm = 1,
  QuickBarTipsText = 2
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getIsquickbarneedconfirm(offset)
  return core:GetInt(offset, this.indexMap.isQuickBarNeedConfirm)
end

function this:_getQuickbartipstext(offset)
  local langStr = G_TableMgrIns:GetLangStr("quickbar_item", core:GetVString(offset, this.indexMap.QuickBarTipsText))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "QuickBarTipsText")
end

this.keyToMethodsMap = {
  id = this._getId,
  isQuickBarNeedConfirm = this._getIsquickbarneedconfirm,
  QuickBarTipsText = this._getQuickbartipstext
}
return this
