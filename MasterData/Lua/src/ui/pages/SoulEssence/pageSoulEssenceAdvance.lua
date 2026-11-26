local this = class("pageSoulEssenceAdvance", G_UIPageBase)
local _battleInfoTpl = L_GameTpl:getBattleInfoTpl()
local soulessenceRankTpl = L_GameTpl:getSoulessenceRankTpl()

function this.bind()
  return {
    txt_name = "",
    curLv = "",
    advanceLv = "",
    lvRequire = "",
    txt_cost = "0",
    txt_skill = "",
    star = false,
    leftW = C_Vector2(0, 0),
    rightW = C_Vector2(0, 0),
    scrollList_property = {
      moduleName = "pages/SoulEssence/cellSoulEssenceProp"
    },
    module_currency = {
      moduleName = "modulePages/moduleCurrency"
    },
    advancePropItem = {
      moduleName = "modulePages/cellIcon"
    },
    moduleCommonTop = {
      moduleName = "modulePages/moduleCommonTop"
    },
    SoulEssenceCardItem = {
      moduleName = "pages/SoulEssence/cellSoulEssenceCardItem"
    },
    advanceStar = {
      moduleName = "pages/HeroPanel/hero/heroStarItem"
    }
  }
end

function this.methods()
  return {
    onClick_rank = function(self)
      if not self.boolGold then
        L_HeroManager:heroHintInfo(1)
        return
      end
      if not self.boolProp then
        L_HeroManager:heroHintInfo(3)
        return
      end
      C_SoulEssenceMgr:req_rankUpSoulEssence(self.soulEssenceGuid, function()
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_soulEssence_breaksuccess"))
        L_UI:close(self.pageName)
      end)
    end
  }
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  local data = {
    name = L_WordsTpl:getValue("residual_code_pagesoulessenceadvance_01"),
    mainBtnBool = false,
    closeCurPage = function()
      L_UI:close(self.pageName)
    end
  }
  self.modules.moduleCommonTop:initModule(data)
  self.soulEssenceGuid = options.weaponGuid
  local tpl_sys = L_GameTpl:getSystemUnlockTpl():getTplById(L_SystemConst.enum.soulEssenceAdvance)
  self.modules.module_currency:refreshRes(tpl_sys)
  self:initCostInfo()
  self:initSoulEssenceInfo()
end

function this:close(options)
  this.super.close(self, options)
end

function this:initCostInfo()
  local serverData = C_SoulEssenceMgr:getsoulessenceItem(self.soulEssenceGuid, self.isPreview)
  local rankData = soulessenceRankTpl:getChildren(serverData.soulEssenceId)
  self.curRank = serverData.rank
  self.boolProp = true
  self.boolGold = true
  local itemList = rankData[self.curRank].rankUpItem
  local data = {}
  for i = 1, #itemList do
    local itemId = itemList[i][1]
    local num = itemList[i][2]
    local currNum = C_BagMgr:getItemNumByItemId(itemId)
    if currNum < itemList[i][2] then
      self.boolProp = false
      currNum = L_GameUtil.fillColor(currNum, L_Const.colorHtml.red001)
    end
    table.insert(data, {
      itemNumTxt = tostring(currNum) .. "/" .. num,
      itemType = L_Const.resType.commonItem,
      itemId = itemId
    })
  end
  self.bind.advancePropItem:clear()
  self.bind.advancePropItem:insert_array(data)
  if L_PlayerStore:getCurrencyNum(L_Const.currencyType.gold) >= rankData[self.curRank].rankUpCoin then
    self.bind.txt_cost = tostring(rankData[self.curRank].rankUpCoin)
  else
    self.bind.txt_cost = L_GameUtil.fillColor(rankData[self.curRank].rankUpCoin, L_Const.colorHtml.red01)
    self.boolGold = false
  end
end

function this:initSoulEssenceInfo()
  local serverData = C_SoulEssenceMgr:getsoulessenceItem(self.soulEssenceGuid, self.isPreview)
  local rankData = soulessenceRankTpl:getChildren(serverData.soulEssenceId)
  local item = L_ItemManager:parsesoulessenceItem(serverData.soulEssenceId)
  self.curLv = serverData.level
  self.modules.SoulEssenceCardItem:setId(serverData.soulEssenceId)
  self.bind.txt_name = item.name
  self.bind.curLv = string.format("Lv.%s/%s", serverData.level, rankData[self.curRank].rankLevelLimit)
  self.bind.advanceLv = string.format("Lv.%s/%s", serverData.level, rankData[self.curRank + 1].rankLevelLimit)
  self.bind.lvRequire = "Lv." .. serverData.level
  local curPropertyList = C_SoulEssenceMgr:getConfigAttList(serverData.soulEssenceId, serverData.level, self.curRank)
  local upPropertyList = rankData[self.curRank + 1].rankUpAttribute
  local proList = {}
  for k, v in pairs(curPropertyList) do
    local valueTxt = _battleInfoTpl:getShowPropertyTxt_soulEssence(k, v)
    if upPropertyList[k] and 0 < upPropertyList[k] then
      local upShowValue = _battleInfoTpl:getShowPropertyTxt_soulEssence(k, upPropertyList[k])
      valueTxt = valueTxt .. L_GameUtil.fillColor(" +" .. upShowValue, L_Const.colorHtml.blue001)
    end
    table.insert(proList, {id = k, valueShowText = valueTxt})
  end
  C_SoulEssenceMgr:sortAttrId(proList)
  for i, data in ipairs(proList) do
    data.bg = i % 2 == 1
  end
  self.bind.scrollList_property:clear()
  self.bind.scrollList_property:insert_array(proList)
  self.bind.txt_skill = C_SoulEssenceMgr:getSkillDescByGuid(self.soulEssenceGuid)
  local showStars = serverData.star
  local weight = 20 * showStars
  self.bind.leftW = C_Vector2(270 - weight, 4)
  self.bind.rightW = C_Vector2(270 - weight, 4)
  self.bind.star = true
  self.bind.advanceStar:clear()
  for i = 1, showStars do
    self.bind.advanceStar:insert(i, {})
  end
end

return this
