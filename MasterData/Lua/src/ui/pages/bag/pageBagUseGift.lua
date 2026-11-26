local this = class("pageBagUseGift", G_UIPageBase)
local _commonItemTpl = L_GameTpl:getCommonItemTpl()
local soulEssenceCardEffect = require("ui.manager.bag.soulEssenceCardEffect")

local function keyOf(itemType, itemId)
  return tostring(itemType) .. "_" .. tostring(itemId)
end

function this:ctor(...)
  this.super.ctor(self, ...)
end

function this.bind()
  return {
    img_icon = nil,
    img_qualityCircle = nil,
    txt_num = nil,
    txt_sort_num = nil,
    go_sort_num = false,
    txt_title = nil,
    txt_desc = nil,
    go_limit = false,
    img_limit = "",
    txt_limit = "",
    go_btn = false,
    list_gift = {
      moduleName = "pages/bag/cellbagprop"
    },
    module_selectNum = L_Const.ModuleInfo.SelectNum
  }
end

function this.methods()
  return {
    onClick_bg = function(self)
      self:escHandle()
    end,
    onClick_close = function(self)
      self:escHandle()
    end,
    onClick_use = function(self)
      local tpl = _commonItemTpl:getTplById(self._itemId)
      local type = _commonItemTpl:getType(tpl)
      local dontShowReward = type == 356
      if self.bagUseType == L_BagConst.bagUseType.selectGift or self.bagUseType == L_BagConst.bagUseType.customizedGiftPack then
        if next(self._selectedMap) == nil then
          return
        end
        local itemIdList = CS.System.Collections.Generic.List(CS.System.Int32)()
        local itemNumList = CS.System.Collections.Generic.List(CS.System.Int32)()
        local args = CS.System.Collections.Generic.List(typeof(CS.System.UInt64):MakeArrayType())()
        for _, gift in ipairs(self._giftList) do
          local sel = self._selectedMap[keyOf(gift.itemType, gift.itemId)]
          if sel then
            itemIdList:Add(self._itemId)
            itemNumList:Add(sel.num)
            args:Add({
              sel.itemType,
              sel.itemId
            })
          end
        end
        C_BagMgr:ReqBatchUseItem(itemIdList, itemNumList, args, false, function(rewardsArg)
          if rewardsArg == nil then
            return
          end
          local rewards = require("ui.manager.reward.rewardData").new()
          rewards.rewardShowType = L_Const.rewardShowType.full
          local data = C_DataUtil.ParseRewardConfig(rewardsArg.rewards, true, nil, true)
          rewards:constructList(data)
          if self._itemId == 1810001 or self._itemId == 1810002 or self._itemId == 1810003 then
            self:escHandle()
            soulEssenceCardEffect.show(rewards)
          else
            self:escHandle()
            rewards.replaceIfSame = true
            L_RewardManager:ShowReward(rewards)
          end
        end)
      else
        if (self._itemId == 1810001 or self._itemId == 1810002 or self._itemId == 1810003) and C_SoulEssenceMgr:getSoulEssenceListCount() + self._selectNum > L_GameConstTpl:getData("BAG_LIMIT_SOULESSENCE", L_Const.GameTplType.int) then
          L_GameUtil.showCommonTip({
            txtContent = L_WordsTpl:getValue("notice_tips_soulessencebag_full"),
            confirmCallback = function()
              if C_UIMgr.IsPageShowed("pageBag") then
                local pageBag = C_UIMgr.GetPage("pageBag")
                if pageBag ~= nil then
                  pageBag:SwitchToBagType(L_BagConst.bagTag.soulEssence)
                end
              else
                L_UI:open("pageBag", {
                  bagType = L_BagConst.bagTag.soulEssence
                })
              end
              self:escHandle()
            end
          })
          return
        end
        C_BagMgr:ReqUseItem(self._itemId, self._selectNum, nil, function(rspData)
          local rewards = require("ui.manager.reward.rewardData").new()
          rewards.rewardShowType = L_Const.rewardShowType.full
          local data = C_DataUtil.ParseRewardConfig(rspData.rewards, true, nil, true)
          rewards:constructList(data)
          if self._itemId == 1810001 or self._itemId == 1810002 or self._itemId == 1810003 then
            self:escHandle()
            soulEssenceCardEffect.show(rewards)
          else
            self:escHandle()
            rewards.replaceIfSame = true
            L_RewardManager:ShowReward(rewards)
          end
        end, dontShowReward)
      end
    end
  }
end

function this:created(...)
  this.super.created(self, ...)
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  self._itemId = options.itemId
  self._targetItemId = options.targetItemId
  self._targetItemNum = options.itemNum or 0
  self:initPage()
end

function this:close()
  this.super.close(self)
  self:clearLimitRefreshTimer()
end

function this:clearLimitRefreshTimer()
  if self.refreshTimer then
    self.refreshTimer:stop()
    self.refreshTimer = nil
  end
end

function this:onTopBarRefresh()
  C_IntegrateMgr.TopBarModule:setTopBarCloseFunc(function()
    self:escHandle()
  end)
  C_IntegrateMgr.TopBarModule:setTopBarMainBtnFunc(function()
    self:escHandle()
  end)
end

function this:escHandle()
  L_UI:close(self.pageName)
end

function this:initPage()
  local tpl = _commonItemTpl:getTplById(self._itemId)
  self.bind.img_icon = _commonItemTpl:getIcon(tpl)
  self.bind.img_qualityCircle = string.format("UI/Atlas/Bag/tex_bag_rarity_tips_w_%s.png", _commonItemTpl:getRarity(tpl))
  self._maxCanUseNum = C_BagMgr:GetMaxCanUseNum(self._itemId)
  self._bagNum = C_BagMgr:getItemNumByItemId(self._itemId)
  self.bind.txt_num = tostring(self._bagNum)
  self.bind.txt_title = _commonItemTpl:getName(tpl)
  self.bagUseType = _commonItemTpl:getUseType(tpl)
  self.bind.go_btn = true
  if self.bagUseType == L_BagConst.bagUseType.selectGift or self.bagUseType == L_BagConst.bagUseType.customizedGiftPack then
    self.bind.txt_desc = L_WordsTpl:getValue("notice_bag_useChooseBox")
    self.bind.go_sort_num = true
    self.modules.module_selectNum:setSel(false, 0)
  elseif self.bagUseType == L_BagConst.bagUseType.randomGift or self.bagUseType == L_BagConst.bagUseType.randomGiftPack then
    self.bind.txt_desc = L_WordsTpl:getValue("notice_bag_useRandomBox")
    self:initOthersModuleNum()
  elseif self.bagUseType == L_BagConst.bagUseType.fixGift or self.bagUseType == L_BagConst.bagUseType.fixedGiftPack then
    self.bind.txt_desc = L_WordsTpl:getValue("notice_bag_useCommonBox")
    self:initOthersModuleNum()
  end
  self._selectedMap = {}
  self._focusKey = nil
  local rewards = L_DataUtil.parseRewardConfig(_commonItemTpl:getGiftBagReward(tpl))
  local tmp = {}
  for i, v in ipairs(rewards) do
    table.insert(tmp, {
      bagUseType = self.bagUseType,
      itemType = v.itemType,
      itemId = v.itemId,
      itemNum = v.itemNum,
      guid = v.guid,
      callback = function(cell)
        self:onGiftClick(cell)
      end,
      cancelCallback = function(cell)
        self:onGiftCancel(cell)
      end,
      selProvider = function(itemType, itemId)
        local key = keyOf(itemType, itemId)
        local sel = self._selectedMap[key]
        return sel ~= nil, sel and sel.num or nil, self._focusKey == key
      end
    })
  end
  table.sort(tmp, function(a, b)
    local confA = L_ItemTplManager:getItemConfig(a.itemType, a.itemId)
    local confB = L_ItemTplManager:getItemConfig(b.itemType, b.itemId)
    local rarityA = confA and confA.quality or 0
    local rarityB = confB and confB.quality or 0
    if rarityA ~= rarityB then
      return rarityA > rarityB
    end
    return a.itemId > b.itemId
  end)
  self._giftList = tmp
  self.bind.list_gift:clear()
  self.bind.list_gift:insert_array(tmp)
  if self._targetItemId ~= nil then
    for _, gift in ipairs(self._giftList) do
      if gift.itemId == self._targetItemId then
        self:selectByData(gift)
        local selected = self._selectedMap[keyOf(gift.itemType, gift.itemId)]
        if selected ~= nil and self._targetItemNum > 0 and gift.itemNum > 0 then
          local needCount = math.ceil(self._targetItemNum / gift.itemNum)
          selected.num = math.min(needCount, self:remainingQuota(keyOf(gift.itemType, gift.itemId)))
          self:initModuleNum()
        end
        break
      end
    end
  end
  self:clearLimitRefreshTimer()
  if C_BagMgr:isLimitItem(self._itemId) then
    self.bind.go_limit = true
    self.bind.img_limit = "Assets/Arts/UI/Page/Common/icon/tex_common_icon_countdown_03.png"
    local bOwn = C_BagMgr:getItemNumByItemId(self._itemId) > 0
    if bOwn then
      local bagItem = C_BagMgr:getItem(self._itemId)
      local deadTime = bagItem and bagItem.deadTime or 0
      if 0 < deadTime then
        local function refreshLimitTxt()
          if deadTime <= L_TimeUtil.getServerTime() then
            self.bind.txt_limit = L_WordsTpl:getValue("item_expired")
            
            self:clearLimitRefreshTimer()
          else
            self.bind.txt_limit = L_TimeUtil.getLeftTimeString2(deadTime)
          end
        end
        
        refreshLimitTxt()
        if deadTime > L_TimeUtil.getServerTime() then
          self.refreshTimer = Timer.repeated(1, refreshLimitTxt)
        end
      else
        self.bind.txt_limit = ""
      end
    else
      self.bind.txt_limit = L_WordsTpl:getValue("limit_time_use")
    end
  else
    self.bind.go_limit = false
  end
  self:refreshAll()
end

function this:initModuleNum()
  if self._focusKey == nil then
    return
  end
  local item = self._selectedMap[self._focusKey]
  
  local function func(num)
    local it = self._selectedMap[self._focusKey]
    if it then
      it.num = num
    end
    self:refreshSortNum()
    self:refreshFocusedCellNum()
  end
  
  local function maxFn()
    return math.min(self._bagNum - self:sumOtherSelected(self._focusKey), self._maxCanUseNum)
  end
  
  self.modules.module_selectNum:setSel(true)
  self.modules.module_selectNum:initModule(func, maxFn, 1, item.num)
end

function this:initOthersModuleNum()
  local function func(num)
    self._selectNum = num
  end
  
  local maxNum = math.min(self._bagNum, self._maxCanUseNum)
  self.modules.module_selectNum:setSel(true)
  self.modules.module_selectNum:initModule(func, maxNum, 1, 1)
end

function this:selectByData(gift)
  local key = keyOf(gift.itemType, gift.itemId)
  if not self._selectedMap[key] and not self:addSelect(gift.itemType, gift.itemId, gift.guid) then
    return
  end
  self:setFocusItem(key)
end

function this:sumSelectedNum()
  local sum = 0
  for _, sel in pairs(self._selectedMap) do
    sum = sum + (sel.num or 0)
  end
  return sum
end

function this:sumOtherSelected(exceptKey)
  local sum = 0
  for k, sel in pairs(self._selectedMap) do
    if k ~= exceptKey then
      sum = sum + (sel.num or 0)
    end
  end
  return sum
end

function this:remainingQuota(forKey)
  return math.min(self._bagNum - self:sumOtherSelected(forKey), self._maxCanUseNum)
end

function this:refreshSortNum()
  self.bind.txt_sort_num = tostring(self:sumSelectedNum()) .. "/" .. tostring(self._bagNum)
end

function this:refreshUseBtn()
  if self.bagUseType == L_BagConst.bagUseType.selectGift or self.bagUseType == L_BagConst.bagUseType.customizedGiftPack then
    self.bind.go_btn = next(self._selectedMap) ~= nil
  end
end

function this:refreshAll()
  self:refreshAllCells()
  self:refreshSortNum()
  self:refreshUseBtn()
end

function this:refreshAllCells()
  for _, cell in pairs(self.modules.list_gift) do
    local k = keyOf(cell.bind.itemType, cell.bind.itemId)
    local sel = self._selectedMap[k]
    cell:setState(sel ~= nil, self._focusKey == k)
    cell:setSelectNum(sel and sel.num or nil)
  end
end

function this:refreshFocusedCellNum()
  if not self._focusKey then
    return
  end
  for _, cell in pairs(self.modules.list_gift) do
    if keyOf(cell.bind.itemType, cell.bind.itemId) == self._focusKey then
      local sel = self._selectedMap[self._focusKey]
      cell:setSelectNum(sel and sel.num or nil)
      break
    end
  end
end

function this:setFocusItem(key)
  self._focusKey = key
  if not key then
    self.modules.module_selectNum:setSel(false, 0)
    return
  end
  self:initModuleNum()
end

function this:addSelect(itemType, itemId, guid)
  if self:remainingQuota(nil) <= 0 then
    return false
  end
  self._selectedMap[keyOf(itemType, itemId)] = {
    itemType = itemType,
    itemId = itemId,
    guid = guid,
    num = 1
  }
  return true
end

function this:removeSelect(key)
  if not self._selectedMap[key] then
    return
  end
  self._selectedMap[key] = nil
  if self._focusKey == key then
    self:setFocusItem(nil)
  end
end

function this:onGiftClick(cell)
  local itemType, itemId = cell.bind.itemType, cell.bind.itemId
  local key = keyOf(itemType, itemId)
  if not self._selectedMap[key] and not self:addSelect(itemType, itemId, cell.bind.guid) then
    return
  end
  self:setFocusItem(key)
  self:refreshAll()
end

function this:onGiftCancel(cell)
  local key = keyOf(cell.bind.itemType, cell.bind.itemId)
  if not self._selectedMap[key] then
    return
  end
  self:removeSelect(key)
  self:initModuleNum()
  self:refreshAll()
end

function this:setBottomCuts(name)
  self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(name, "Default", true)
end

return this
