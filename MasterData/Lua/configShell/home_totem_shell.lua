local this = class("home_totem_shell", G_BaseConfig)
local core = G_Tables.TDHomeTotemTable.GetInstance()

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
  build_id = 1,
  lv = 2,
  material = 3,
  totem_icon = 4,
  desc_buff = 5,
  buff_Id = 6,
  buff_val = 7,
  desc_battle_info = 8,
  battle_info = 9,
  objId = 10,
  translate = 11,
  decorate_color = 12,
  desc_battle_info_01 = 13,
  translate_01 = 14
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getBuild_id(offset)
  return core:GetInt(offset, this.indexMap.build_id)
end

function this:_getLv(offset)
  return core:GetInt(offset, this.indexMap.lv)
end

function this:_getMaterial(offset)
  local str = core:GetVString(offset, this.indexMap.material).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getTotem_icon(offset)
  local str = core:GetVString(offset, this.indexMap.totem_icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getDesc_buff(offset)
  local str = core:GetVString(offset, this.indexMap.desc_buff).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getBuff_id(offset)
  local str = core:GetVString(offset, this.indexMap.buff_Id).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getBuff_val(offset)
  local str = core:GetVString(offset, this.indexMap.buff_val).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getDesc_battle_info(offset)
  local str = core:GetVString(offset, this.indexMap.desc_battle_info).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getBattle_info(offset)
  local str = core:GetVString(offset, this.indexMap.battle_info).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getObjid(offset)
  return core:GetInt(offset, this.indexMap.objId)
end

function this:_getTranslate(offset)
  return core:GetVString(offset, this.indexMap.translate).value
end

function this:_getDecorate_color(offset)
  return core:GetVString(offset, this.indexMap.decorate_color).value
end

function this:_getDesc_battle_info_01(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("home_totem", core:GetVString(offset, this.indexMap.desc_battle_info_01))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "home_totem")
end

function this:_getTranslate_01(offset)
  local langStr = G_TableMgrIns:GetLangStr("home_totem", core:GetVString(offset, this.indexMap.translate_01))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "translate_01")
end

this.keyToMethodsMap = {
  id = this._getId,
  build_id = this._getBuild_id,
  lv = this._getLv,
  material = this._getMaterial,
  totem_icon = this._getTotem_icon,
  desc_buff = this._getDesc_buff,
  buff_Id = this._getBuff_id,
  buff_val = this._getBuff_val,
  desc_battle_info = this._getDesc_battle_info,
  battle_info = this._getBattle_info,
  objId = this._getObjid,
  translate = this._getTranslate,
  decorate_color = this._getDecorate_color,
  desc_battle_info_01 = this._getDesc_battle_info_01,
  translate_01 = this._getTranslate_01
}
return this
