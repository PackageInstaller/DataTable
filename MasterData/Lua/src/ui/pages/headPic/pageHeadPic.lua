local this = class("pageHeadPic", G_UIPageBase)
local _playerDressTpl = L_GameTpl:getPlayercardDressTpl()

function this.bind()
  return {
    module_commonTipLarge = L_Const.ModuleInfo.ModuleCommonTip,
    txt_itemName = "",
    txt_desc = "",
    tabList = {
      moduleName = "pages/headPic/cellHeadPicTab"
    },
    itemList = {
      moduleName = "pages/headPic/cellHeadPicItem"
    },
    curTabId = 0,
    cellHeadPic = {
      moduleName = "pages/headPic/cellHeadPic"
    },
    active_Limit = false
  }
end

function this.methods()
  return {
    module_commonTipLarge = {
      onClick_close = function(self)
        L_UI:close(self.pageName)
      end,
      onClick_cancel = function(self)
        L_UI:close(self.pageName)
      end,
      onClick_confirm = function(self)
        self:onClickWear()
      end
    },
    itemList = {
      onClick = function(self, bind)
        self:onClickItem(bind)
      end
    },
    onClickTab = function(self, id)
      self.bind.curTabId = id
      self:onClickTab(id)
    end
  }
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  local moduleTip = self.modules.module_commonTipLarge
  moduleTip:initModule({
    txtTitle = L_WordsTpl:getValue("ui_playercard_lipai_change")
  })
  self:_initModuleLimitTime()
  self.remScrollIndex = {}
  self.lastSelectIds = {}
  self.defaultFrame, self.defaultFrameId = L_PlayerDisplayStore:getDefaultFrame()
  self.defaultHeadId = L_PlayerDisplayStore:getDefaultHead()
  self.pendingHeadId = L_PlayerDisplayStore:getCurHead() or self.defaultHeadId or 0
  self.pendingFrameId = L_PlayerDisplayStore:getCurHeadFrame() or self.defaultFrameId or 0
  self:initTab()
  L_PlayerDisplayStore:listenCallFunc(L_PlayerDisplayStore.event.dressItemSync, self.onEvent_dressItemSync, self)
  self:markHeadPicReddotDirty()
end

function this:initTab()
  local ts = {
    L_Const.playerDressType.head,
    L_Const.playerDressType.headFrame
  }
  local list = {}
  for i, v in pairs(ts) do
    local data = {}
    data.tabId = v
    table.insert(list, data)
  end
  self.bind.tabList:clear()
  self.bind.tabList:insert_array(list)
  self.bind.curTabId = L_Const.playerDressType.head
  self.lastTabId = L_Const.playerDressType.head
end

function this:onClickTab(type)
  if self._isSwitching then
    return
  end
  if self.lastTabId and self.lastTabId ~= 0 then
    self:recordTabScroll(self.lastTabId)
    self.lastSelectIds[self.lastTabId] = self.selectID
  end
  self.lastTabId = type
  self:initItems(type)
  self.bindComponents.ani_list:Play("anim_headpic_mainlist_in")
  if not self.initShow then
    self.initShow = true
    return
  end
  self.bindComponents.ani_info:Rewind()
  self.bindComponents.ani_info:Play("anim_headpic_info_avatar_change")
end

function this:recordTabScroll(tabId)
  if not tabId or tabId == 0 then
    return
  end
  local gridView = self.bindComponents.itemList
  if not gridView or 0 >= gridView.totalCount then
    return
  end
  gridView:StopMovement()
  self.remScrollIndex[tabId] = gridView:GetSnapIndex()
end

function this:restoreTabScroll(tabId)
  local gridView = self.bindComponents.itemList
  if not gridView then
    return
  end
  local index = -1
  if self._pendingFocusId then
    index = self:getItemIndexById(self._pendingFocusId)
  end
  if index < 0 then
    index = self.remScrollIndex[tabId] or 0
  end
  gridView:FocusItemIndex(index, true, true)
end

function this:getItemIndexById(id)
  for i = 1, #self.bind.itemList do
    if self.bind.itemList:getValue(i, "id") == id then
      return i - 1
    end
  end
  return -1
end

function this:initItems(type)
  L_TimerManager:clearTimer(self)
  local list = {}
  local minTimeInterval = 0
  local serverTime = L_TimeUtil.getServerTime()
  for i, v in pairs(_playerDressTpl.data) do
    if v.type == type then
      local id = _playerDressTpl:getId(v)
      local isHave = L_PlayerDisplayStore:hasItem(id)
      local isShow = isHave or _playerDressTpl:getShow(v) == 1
      local isValid = L_PlayerDisplayStore:isItemValidShowLimited(id)
      local isLimitedTime = L_PlayerDisplayStore:isLimitedTime(id)
      if isShow and isValid and not L_PlayerDisplayStore:isExclusiveItem(id) then
        local timeInterval = math.max(L_PlayerDisplayStore:getDeadTime(id) - serverTime, 0)
        local data = {}
        data.tpl = v
        data.id = id
        data.itemType = v.type
        data.isLimitedTime = isHave and isLimitedTime or false
        table.insert(list, data)
        if 0 < timeInterval then
          if minTimeInterval == 0 then
            minTimeInterval = timeInterval
          else
            minTimeInterval = math.min(minTimeInterval, timeInterval)
          end
        end
      end
    end
  end
  if minTimeInterval and 0 < minTimeInterval then
    self:setTimer(minTimeInterval)
  end
  table.sort(list, function(a, b)
    local weara = L_PlayerDisplayStore:isCurDress(a.id)
    local wearb = L_PlayerDisplayStore:isCurDress(b.id)
    if weara ~= wearb then
      return weara
    end
    local geta = L_PlayerDisplayStore:getItem(a.id) ~= nil
    local getb = L_PlayerDisplayStore:getItem(b.id) ~= nil
    if geta ~= getb then
      return geta
    end
    return a.id < b.id
  end)
  self.bind.itemList:clear()
  self.bind.itemList:insert_array(list)
  local cur = self:getSelectedIdByTab(type)
  if not self:isItemInList(list, cur) then
    local defaultId = type == L_Const.playerDressType.head and self.defaultHeadId or self.defaultFrameId
    cur = self:isItemInList(list, defaultId) and defaultId or list[1] and list[1].id or 0
  end
  self:restoreTabScroll(type)
  self:onClickItem(cur)
  self:GamepadSelect(cur)
end

function this:isItemInList(list, id)
  if not id or id == 0 then
    return false
  end
  for _, item in ipairs(list) do
    if item.id == id then
      return true
    end
  end
  return false
end

function this:getSelectedIdByTab(type)
  if type == L_Const.playerDressType.head then
    return self.pendingHeadId or self.defaultHeadId or 0
  elseif type == L_Const.playerDressType.headFrame then
    return self.pendingFrameId or self.defaultFrameId or 0
  end
  return 0
end

function this:refreshPreview()
  local cellHeadPic = self.modules.cellHeadPic
  local headId = self.pendingHeadId or self.defaultHeadId or 0
  local frameId = self.pendingFrameId or self.defaultFrameId or 0
  cellHeadPic:setPreviewByDressIds(headId, frameId, L_PlayerStore:getPlayerBaseInfo(), false)
end

function this:refreshDesc(id)
  self.curSelectItemId = id
  local tpl = _playerDressTpl:getTplById(id)
  if not tpl then
    error("不存在PlayercardDress" .. id)
    return
  end
  self.bind.txt_itemName = _playerDressTpl:getName(tpl)
  self.bind.txt_desc = _playerDressTpl:getDesc(tpl)
  self:refreshPreview()
  self.bindComponents.ani_info:Rewind()
  if self.bind.curTabId == L_Const.playerDressType.head then
    self.bindComponents.ani_info:Play("anim_headpic_info_avatar_in")
  elseif self.bind.curTabId == L_Const.playerDressType.headFrame then
    self.bindComponents.ani_info:Play("anim_headpic_info_avatar_frame_in")
  end
  self:refreshLimitTime(L_PlayerDisplayStore:getDeadTime(id))
end

function this:onClickItem(id)
  local selId = id
  local tpl = _playerDressTpl:getTplById(id)
  if tpl then
    local type = _playerDressTpl:getType(tpl)
    if type == L_Const.playerDressType.head then
      self.pendingHeadId = id
    elseif type == L_Const.playerDressType.headFrame then
      self.pendingFrameId = id
    end
  end
  self.selectID = id
  self:refreshDesc(selId)
  for i, v in pairs(self.modules.itemList) do
    v:refreshSelect(selId)
  end
end

function this:GamepadSelect(id)
  for i, v in pairs(self.modules.itemList) do
    v:refreshGamepadSelect(id)
  end
end

function this:switchToTab(type)
  self._isSwitching = true
  if self.bind.curTabId ~= type then
    if self.lastTabId and self.lastTabId ~= 0 then
      self:recordTabScroll(self.lastTabId)
      self.lastSelectIds[self.lastTabId] = self.selectID
    end
    self.lastTabId = type
    self.bind.curTabId = type
    self._pendingFocusId = self:getSelectedIdByTab(type)
    self:initItems(type)
    self._pendingFocusId = nil
    self.bindComponents.ani_list:Play("anim_headpic_mainlist_in")
    self.bindComponents.ani_info:Rewind()
    self.bindComponents.ani_info:Play("anim_headpic_info_avatar_change")
  else
    local targetIndex = self:getItemIndexById(self:getSelectedIdByTab(type))
    if 0 <= targetIndex then
      self.bindComponents.itemList:ScrollToShowCell(targetIndex, 3000, 1)
    end
  end
  self._isSwitching = false
end

function this:calcScrollPosForItem(targetId)
  local totalCount = #self.bind.itemList
  if totalCount <= 0 then
    return 1
  end
  local targetIndex = 0
  for i = 1, totalCount do
    if self.bind.itemList:getValue(i, "id") == targetId then
      targetIndex = i
      break
    end
  end
  if targetIndex <= 0 then
    return 1
  end
  local cols = 5
  local targetRow = math.ceil(targetIndex / cols)
  local totalRows = math.ceil(totalCount / cols)
  if totalRows <= 2 then
    return 1
  end
  local pos = 1 - (targetRow - 1) / (totalRows - 1)
  return math.max(0, math.min(1, pos))
end

function this:onClickWear()
  local headId = self.pendingHeadId or self.defaultHeadId or 0
  local frameId = self.pendingFrameId or self.defaultFrameId or 0
  if not L_PlayerDisplayStore:hasItem(headId) then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_playercard_save_profile_photo_failed"))
    self:switchToTab(L_Const.playerDressType.head)
    return
  end
  if not L_PlayerDisplayStore:hasItem(frameId) then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_playercard_save_profile_photo_failed"))
    self:switchToTab(L_Const.playerDressType.headFrame)
    return
  end
  if not L_PlayerDisplayStore:isItemValidShowLimited(frameId) then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_playercard_save_profile_photo_forbidden"))
    return
  end
  
  local function onApplySuccess()
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_playercard_save_profile_photo_success"))
    L_UI:close(self.pageName)
  end
  
  local function saveFrame()
    local curFrameId = L_PlayerDisplayStore:getCurHeadFrame() or self.defaultFrameId or 0
    if curFrameId == frameId then
      onApplySuccess()
      return
    end
    L_PlayerDisplayStore:req_setProfileFrame(frameId, function()
      onApplySuccess()
    end)
  end
  
  local curHeadId = L_PlayerDisplayStore:getCurHead() or self.defaultHeadId or 0
  if curHeadId == headId then
    saveFrame()
    return
  end
  L_PlayerDisplayStore:req_setProfile(headId, function()
    saveFrame()
  end)
end

function this:_initModuleLimitTime()
  if self._moduleLimitTime then
    return
  end
  local addModuleGeneric = xlua.get_generic_method(self.csharpPage:GetType(), "AddModule", 1)
  local addModule = addModuleGeneric(CS.Lens.Gameplay.UI.moduleLimitTime, CS.UnityEngine.GameObject)
  self._moduleLimitTime = addModule(self.csharpPage, self.csharpPage, self.bindComponents.moduleLimitTime.gameObject)
end

function this:refreshLimitTime(deadTime)
  if not (self._moduleLimitTime and deadTime) or deadTime == 0 then
    self.bind.active_Limit = false
    return
  end
  self.bind.active_Limit = true
  self._moduleLimitTime:RefreshViewFromLua(true, deadTime, 0)
end

function this:setTimer(timeInterval)
  if not timeInterval or timeInterval <= 0 then
    return
  end
  L_TimerManager:newOrResetTimer(self, "refreshPic", function()
    self:clearRecalledPending()
    self:markHeadPicReddotDirty()
    self:initItems(self.lastTabId)
  end, timeInterval)
end

function this:markHeadPicReddotDirty()
  L_ReddotManager._dirtyList[L_ReddotManager.DotDef.PlayerHead_head] = true
  L_ReddotManager._dirtyList[L_ReddotManager.DotDef.PlayerHead_frame] = true
  L_ReddotManager._dirtyList[L_ReddotManager.DotDef.PlayerHeadItem] = true
end

function this:clearRecalledPending()
  local function isRecalled(dressId)
    return dressId ~= nil and L_PlayerDisplayStore:hasItem(dressId) and not L_PlayerDisplayStore:isItemValidShowLimited(dressId)
  end
  
  if isRecalled(self.pendingHeadId) then
    self.pendingHeadId = nil
  end
  if isRecalled(self.pendingFrameId) then
    self.pendingFrameId = nil
  end
end

function this:onEvent_dressItemSync(id)
  if not L_CommonUtil.isValid(self.gameObject) then
    return
  end
  L_TimerManager:newOrResetTimer(self, "dressSyncRefresh", function()
    if not L_CommonUtil.isValid(self.gameObject) then
      return
    end
    self:clearRecalledPending()
    self:markHeadPicReddotDirty()
    self:initItems(self.lastTabId)
  end, 0.05)
end

function this:close(options)
  L_PlayerDisplayStore:unListenCallFunc(L_PlayerDisplayStore.event.dressItemSync, self.onEvent_dressItemSync)
  L_TimerManager:clearTimer(self)
end

return this
