local this = class("heroStore", G_BaseStore)
local _charKiboTpl = L_GameTpl:getCharKiboTpl()
local _heroTpl = L_GameTpl:getHeroTpl()
local _heroClothingTpl = L_GameTpl:getHeroClothingTpl()
this.event = {
  heroSync = "heroSync",
  heroDataSync = "heroDataSync",
  setCurHeroGuid = "setCurHeroGuid",
  refreshAttr = "refreshAttr",
  refreshCharKibo = "refreshCharKibo",
  favorLvChange = "favorLvChange"
}
this:importPartialClass(require(L_R.store .. "hero.heroState"))

function this:ctor()
  this.super.ctor(self)
end

local registeredHeroRedDots = {}

function this:clear()
  this.super.clear(self)
  self.dataState = nil
  table.clear(registeredHeroRedDots)
end

function this:rsp_syncHeroInfoes(data)
  self:call(self.event.refreshAttr, data.hero_guid)
end

return this
