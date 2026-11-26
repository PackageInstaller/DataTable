local this = class("heroManager", G_EventManagerBase)
local _heroMgr = AzurWorld.heroMgr
this.event = {
  showHeroSelection = "showHeroSelection",
  curModuleChanged = "curModuleChanged"
}

local function csHeroPreviewDataToLua(csData)
  if csData == nil then
    return {}
  end
  local hero = {}
  hero.guid = csData.guid
  hero.configId = csData.configId
  hero.lv = csData.lv
  hero.heroRank = csData.heroRank
  hero.heroGrade = csData.heroGrade
  hero.systemSkillLevel = {}
  if csData.systemSkillLevel ~= nil then
    for i = 0, csData.systemSkillLevel.Count - 1 do
      table.insert(hero.systemSkillLevel, csData.systemSkillLevel[i])
    end
  end
  hero.runeIds = {}
  if csData.runeIds ~= nil then
    for i = 0, csData.runeIds.Count - 1 do
      table.insert(hero.runeIds, csData.runeIds[i])
    end
  end
  return hero
end

local function luaHeroItemInfoToCs(heroItemInfo)
  if heroItemInfo == nil then
    return nil
  end
  local csData = CS.Azur.Gameplay.PlayerModule.HeroPreviewData()
  csData.guid = heroItemInfo.guid or 0
  csData.configId = heroItemInfo.configId or 0
  csData.lv = heroItemInfo.lv or 1
  csData.heroRank = heroItemInfo.heroRank or 1
  csData.heroGrade = heroItemInfo.heroGrade or 0
  csData.systemSkillLevel = CS.System.Collections.Generic.List(CS.System.Int32)()
  if heroItemInfo.systemSkillLevel then
    local src = heroItemInfo.systemSkillLevel
    if src.Count then
      for i = 0, src.Count - 1 do
        csData.systemSkillLevel:Add(src[i])
      end
    else
      for _, v in ipairs(src) do
        csData.systemSkillLevel:Add(v)
      end
    end
  end
  csData.runeIds = CS.System.Collections.Generic.List(CS.System.Int32)()
  if heroItemInfo.runeIds then
    local src = heroItemInfo.runeIds
    if src.Count then
      for i = 0, src.Count - 1 do
        csData.runeIds:Add(src[i])
      end
    else
      for _, v in ipairs(src) do
        csData.runeIds:Add(v)
      end
    end
  end
  return csData
end

local function csDictIntFloatToLua(csDict)
  if csDict == nil then
    return {}
  end
  local t = {}
  local e = csDict:GetEnumerator()
  while e:MoveNext() do
    t[e.Current.Key] = e.Current.Value
  end
  return t
end

local function csDictIntIntToLua(csDict)
  if csDict == nil then
    return {}
  end
  local t = {}
  local e = csDict:GetEnumerator()
  while e:MoveNext() do
    t[e.Current.Key] = e.Current.Value
  end
  return t
end

local function luaTableToCsListInt(luaTbl)
  if luaTbl == nil then
    return nil
  end
  local csList = CS.System.Collections.Generic.List(CS.System.Int32)()
  if luaTbl.Count then
    for i = 0, luaTbl.Count - 1 do
      csList:Add(luaTbl[i])
    end
  elseif type(luaTbl) == "table" then
    for _, v in ipairs(luaTbl) do
      csList:Add(v)
    end
  end
  return csList
end

local function luaAttrListToCsList(datas)
  if datas == nil then
    return nil
  end
  local csList = CS.System.Collections.Generic.List(CS.Azur.Gameplay.PlayerModule.AttrSortData)()
  if datas.Count then
    for i = 0, datas.Count - 1 do
      local v = datas[i]
      local csData = CS.Azur.Gameplay.PlayerModule.AttrSortData()
      csData.id = v.id
      csData.value = v.value or 0
      csList:Add(csData)
    end
  else
    for _, v in ipairs(datas) do
      local csData = CS.Azur.Gameplay.PlayerModule.AttrSortData()
      csData.id = v.id
      csData.value = v.value or 0
      csList:Add(csData)
    end
  end
  return csList
end

local function csAttrListToLua(csList)
  if csList == nil then
    return {}
  end
  local t = {}
  for i = 0, csList.Count - 1 do
    local val = csList[i]
    table.insert(t, {
      id = val.id,
      value = val.value
    })
  end
  return t
end

local function csSkillMapDictToLua(csDict)
  if csDict == nil then
    return {}
  end
  local t = {}
  local e = csDict:GetEnumerator()
  while e:MoveNext() do
    local key = e.Current.Key
    local val = e.Current.Value
    t[key] = {
      skillId = val.skillId,
      skillLevel = val.skillLevel
    }
  end
  return t
end

local function csSkillMapListToLua(csList)
  if csList == nil then
    return {}
  end
  local t = {}
  for i = 0, csList.Count - 1 do
    local val = csList[i]
    table.insert(t, {
      skillId = val.skillId,
      skillLevel = val.skillLevel
    })
  end
  return t
end

function this:ctor()
  this.super.ctor(self)
  self.previewHeroList = {}
  self.previewHeroListMaxLevel = {}
  self.previewSoulEssenceList = {}
  self.previewSoulEssenceListMaxLevel = {}
  self.selModuleName = L_Const.heroModuleType.Property
  self.lastInstanceObj = nil
end

function this:heroHintInfo(num)
  _heroMgr:HeroHintInfo(num)
end

function this:addComma(value)
  return _heroMgr:AddComma(value)
end

function this:getHeroName(heroId, heroConfigId)
  if math.isEmpty(heroId) then
    return
  end
  if heroConfigId == nil or heroConfigId == 0 then
    return _heroMgr:GetHeroNameWithDefault(heroId)
  end
  return _heroMgr:GetHeroNameWithDefault(heroId, heroConfigId)
end

function this:sliderChange(value)
  return _heroMgr:SliderChange(value)
end

function this:getTimelineControl()
  if self.timelineControl == nil then
    self.timelineControl = require("ui.manager.hero.timeline.timelineControl").new()
  end
  return self.timelineControl
end

function this:getNestTimelineControl()
  return require("ui.manager.hero.timeline.timelineControl").new()
end

function this:getTimelineHeroPrefab()
  if self.timelineControl == nil then
    return
  end
  return self.timelineControl:getCurHeroPrefab()
end

function this:disposeTimelineControl()
  if self.timelineControl then
    self.timelineControl:dispose()
  end
  self.timelineControl = nil
end

function this:lvChange(lv)
  return _heroMgr:FormatLevel(lv)
end

function this:autoLvUp(expBookTable, upExp)
  local csResult = _heroMgr:AutoLvUp(expBookTable, upExp)
  return csDictIntIntToLua(csResult)
end

function this:initHeroDataAll(hero, isMaxLevel)
  self:initHeroDataLevel(hero, isMaxLevel)
  self:initHeroDataSkill(hero, isMaxLevel)
  self:initHeroDataStar(hero, isMaxLevel)
end

function this:initHeroDataStar(hero, isMaxLevel)
  local csPreview = _heroMgr:GetPreviewHeroData(hero.guid, isMaxLevel)
  hero.heroGrade = csPreview.heroGrade
end

function this:initHeroDataLevel(hero, isMaxLevel)
  local csPreview = _heroMgr:GetPreviewHeroData(hero.guid, isMaxLevel)
  hero.heroRank = csPreview.heroRank
  hero.lv = csPreview.lv
  hero.runeIds = {}
  if csPreview.runeIds ~= nil then
    for i = 0, csPreview.runeIds.Count - 1 do
      table.insert(hero.runeIds, csPreview.runeIds[i])
    end
  end
end

function this:initHeroDataSkill(hero, isMaxLevel)
  hero.systemSkillLevel = {}
  local csPreview = _heroMgr:GetPreviewHeroData(hero.guid, isMaxLevel)
  if csPreview.systemSkillLevel ~= nil then
    for i = 0, csPreview.systemSkillLevel.Count - 1 do
      table.insert(hero.systemSkillLevel, csPreview.systemSkillLevel[i])
    end
  end
end

function this:getPreviewHeroData(heroId, isMaxLevel, showCurrentProperty)
  local list
  if isMaxLevel then
    list = self.previewHeroListMaxLevel
  else
    list = self.previewHeroList
  end
  local hero = list[heroId]
  if hero and not showCurrentProperty then
    return hero
  end
  local csData = _heroMgr:GetPreviewHeroData(heroId, isMaxLevel, showCurrentProperty)
  hero = csHeroPreviewDataToLua(csData)
  list[heroId] = hero
  return hero
end

local heroSkillMap = {}
heroSkillMap.skillId = 1
heroSkillMap.skillLevel = 2

function this:creatHeroSkillMap(skillId, level)
  return {skillId = skillId, skillLevel = level}
end

function this:getHeroAllSystemSkills(heroItemInfo)
  local csHeroItem = luaHeroItemInfoToCs(heroItemInfo)
  local csResult = _heroMgr:GetHeroAllSystemSkills(csHeroItem)
  return csSkillMapDictToLua(csResult)
end

function this:getHeroSystemSkillList(heroItemInfo)
  local csHeroItem = luaHeroItemInfoToCs(heroItemInfo)
  local csResult = _heroMgr:GetHeroSystemSkillList(csHeroItem)
  return csSkillMapListToLua(csResult)
end

function this:getHeroConfigProperty(heroData, lv, rank)
  local csHeroData = luaHeroItemInfoToCs(heroData)
  local csResult = _heroMgr:GetHeroConfigProperty(csHeroData, lv, rank)
  return csDictIntFloatToLua(csResult)
end

function this:getHeroStarGiftByHeroIdAndRank(configId, rank, runeIds)
  local csRuneIds = luaTableToCsListInt(runeIds)
  local csResult = _heroMgr:GetHeroStarGiftByHeroIdAndRank(configId, rank, csRuneIds)
  return csDictIntFloatToLua(csResult), {}
end

function this:addRuneAttributes(runeIds, attributeAll)
  if not runeIds then
    return
  end
  local csRuneIds = luaTableToCsListInt(runeIds)
  local csAttributeAll = CS.System.Collections.Generic.Dictionary(CS.System.Int32, CS.System.Single)()
  if attributeAll then
    for k, v in pairs(attributeAll) do
      csAttributeAll[k] = v
    end
  end
  _heroMgr:AddRuneAttributes(csRuneIds, csAttributeAll)
  for k, v in pairs(csDictIntFloatToLua(csAttributeAll)) do
    attributeAll[k] = v
  end
end

function this:sortAttrId(datas)
  local idMap = {}
  for i, v in ipairs(datas) do
    idMap[v.id] = v
  end
  local csList = luaAttrListToCsList(datas)
  _heroMgr:SortAttrById(csList)
  local sorted = csAttrListToLua(csList)
  for i, v in ipairs(sorted) do
    datas[i] = idMap[v.id]
  end
end

function this:reqWearPet(heroGuid, petGuid, callback)
  _heroMgr:ReqWearPetWithCheck(heroGuid, petGuid, callback)
end

function this:showHeroSelection(selectionType, heroGuid, jumpData)
  self:sendEvent(self.event.showHeroSelection, {
    selectionType = selectionType,
    heroGuid = heroGuid,
    jumpData = jumpData
  })
end

function this:curModuleChanged(moduleName, status)
  self:sendEvent(self.event.curModuleChanged, {moduleName = moduleName, status = status})
end

return this
