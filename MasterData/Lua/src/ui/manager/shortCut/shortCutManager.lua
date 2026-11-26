local this = class("shortCutManager", G_EventManagerBase)
local PATH_SHORTKEY = "UI/Pages/ShortCut/partShortKey.prefab"

function this:ctor()
  this.super.ctor(self)
  self.pageShortCutDic = {}
  self.cutTime = 0
  self._shortCutFlagGos = {}
end

function this:initialize()
end

local persistentShortCut = {interactive = true}

local function snapshotKeys(dict)
  local keys = {}
  for key in pairs(dict) do
    table.insert(keys, key)
  end
  return keys
end

function this:dispose()
  local pageNames = snapshotKeys(self.pageShortCutDic)
  for _, pageName in ipairs(pageNames) do
    if not persistentShortCut[pageName] then
      self:removeShortCut(pageName)
    end
  end
  local flagOwners = snapshotKeys(self._shortCutFlagGos)
  for _, owner in ipairs(flagOwners) do
    self:clearShortKeyFlag(owner)
  end
  C_ShortCutManager.Dispose()
end

function this:registerPageMainShortCut(curModule)
  if curModule == nil then
    curModule = L_WorldManager:getCurModule()
  end
  if string.isEmpty(curModule) then
    return
  end
  local mainCityPage
  if not C_ProxyDefine.UIRootDic[curModule] then
    mainCityPage = C_ProxyDefine.UIRootDic[L_Const.worldModule.main].PageName
    errorf("(清联系liubin添加玩法枚举) 新增module L_Const.worldData  = " .. tostring(curModule))
  else
    mainCityPage = C_ProxyDefine.UIRootDic[curModule].PageName
  end
  local shortCutData = L_ShortCutConst.mainCityKeyMap[curModule]
  if not shortCutData then
    shortCutData = L_ShortCutConst.mainCityKeyMap[L_Const.worldModule.main]
    errorf("(清联系liubin添加玩法枚举) 新增module L_ShortCutConst.mainCityKeyMap  = " .. tostring(curModule))
  end
  self:registerShortCutMapList(mainCityPage, shortCutData.shortCutList)
  self:registerShortCut(mainCityPage, C_InputManager_KeyType.EMainBack, function()
    if type(shortCutData.menuFunc) == "function" then
      shortCutData.menuFunc()
    end
  end)
end

function this:registerShortCutMapList(pageName, shortCutList)
  for i, v in pairs(shortCutList) do
    self:registerShortCut(pageName, v, L_ShortCutConst.shortCutMap[v], L_ShortCutConst.shortCutMapNeedFlag[v])
  end
end

function this:registerShortCut(pageName, type, func, needFlag)
  if not self.pageShortCutDic[pageName] then
    self.pageShortCutDic[pageName] = {}
  end
  if not self.pageShortCutDic[pageName].shortCutHandle then
    self.pageShortCutDic[pageName].shortCutHandle = {}
  end
  
  local function callback(self, isPress)
    printf("ShortCut", type, isPress)
    if not self:getIsShortCutAllow() then
      return
    end
    if needFlag then
      func(isPress)
    elseif isPress or not C_InputManager.IfRequireKeyIsPressed(type) then
      func()
    end
  end
  
  local handle = self.pageShortCutDic[pageName].shortCutHandle[type]
  if handle then
    C_InputManager.RemoveKeyListener(type, handle)
  end
  handle = handler(self, callback)
  C_InputManager.AddKeyListener(type, handle)
  self.pageShortCutDic[pageName].shortCutHandle[type] = handle
end

local function detachShortcutHandle(inputType, handle)
  pcall(function()
    C_InputManager.RemoveKeyListener(inputType, handle)
  end)
end

function this:unregisterShortCut(pageName, inputType)
  if pageName == nil or inputType == nil then
    return
  end
  local dict = self.pageShortCutDic[pageName]
  if dict == nil then
    return
  end
  local handleList = type(dict) == "table" and dict.shortCutHandle or nil
  if type(handleList) ~= "table" then
    self.pageShortCutDic[pageName] = nil
    return
  end
  local handle = handleList[inputType]
  if handle then
    handleList[inputType] = nil
    detachShortcutHandle(inputType, handle)
  end
  if next(handleList) == nil then
    self.pageShortCutDic[pageName] = nil
  end
end

function this:removeShortCut(pageName)
  if pageName == nil then
    return
  end
  local pageData = self.pageShortCutDic[pageName]
  if pageData then
    local handleList = type(pageData) == "table" and pageData.shortCutHandle or nil
    self.pageShortCutDic[pageName] = nil
    if type(handleList) == "table" then
      for inputType, handle in pairs(handleList) do
        handleList[inputType] = nil
        detachShortcutHandle(inputType, handle)
      end
    end
  end
end

function this:generateShortKey(parent)
  local go = C_ShortCutManager.Spawn(parent)
  if not L_CommonUtil.isValid(go) then
    return nil
  end
  local part = require("ui.pages.shortCut.partShortKey").new()
  part:created(go)
  return part
end

function this:generateAndCheckShortKey(parent, offset, scale)
  if not L_DeviceTpl:getIsPc() and not L_DeviceTpl:getIsMobile() then
    return
  end
  local part = self:generateShortKey(parent)
  part:refreshTransform(parent, L_Const.AnchorType.Middle, offset, scale)
  return part
end

function this:addShortKeyFlag(obj, key, anchorType, parent, offset, scale, previousKey)
  if not L_DeviceTpl:getIsPc() and not L_DeviceTpl:getIsMobile() then
    return
  end
  if obj == nil or key == nil then
    printf("ShortCut", "[addShortKeyFlag] obj or key is nil. obj: ", tostring(obj))
    return
  end
  if parent == nil then
    return
  end
  local parentCheckSuccess, parentIsValid = pcall(L_CommonUtil.isValid, parent)
  if not parentCheckSuccess or not parentIsValid then
    return
  end
  local ownerBucket = self._shortCutFlagGos[obj]
  if ownerBucket ~= nil and type(ownerBucket) ~= "table" then
    ownerBucket = nil
    self._shortCutFlagGos[obj] = nil
  end
  local part = ownerBucket and ownerBucket[key] or nil
  if part == nil and ownerBucket ~= nil and previousKey ~= nil and previousKey ~= key then
    part = ownerBucket[previousKey]
    ownerBucket[previousKey] = nil
  end
  if type(part) ~= "table" or part._shortcutLifecycleDestroyed then
    part = self:generateShortKey(parent)
  end
  part:refreshTransform(parent, anchorType, offset, scale)
  part:refreshKey(key)
  self._shortCutFlagGos[obj] = self._shortCutFlagGos[obj] or {}
  self._shortCutFlagGos[obj][key] = part
  return part
end

function this:tryAddShortKeyFlag(paramTable)
  local obj = paramTable.obj
  local key = paramTable.key
  local anchorType = L_Const.AnchorType[paramTable.anchorType]
  local parent = paramTable.parent
  local offset = L_Vector3.new(paramTable.x, paramTable.y, paramTable.z)
  local scale = paramTable.scale
  self:addShortKeyFlag(obj, key, anchorType, parent, offset, scale)
end

function this:removeShortKeyFlag(obj, key)
  if obj == nil or key == nil then
    return
  end
  local ownerBucket = self._shortCutFlagGos[obj]
  if ownerBucket == nil then
    return
  end
  if type(ownerBucket) ~= "table" then
    self._shortCutFlagGos[obj] = nil
    return
  end
  local part = ownerBucket[key]
  if part ~= nil then
    ownerBucket[key] = nil
    self:destroyShortKey(part)
  end
  if next(ownerBucket) == nil then
    self._shortCutFlagGos[obj] = nil
  end
end

function this:getShortKey(obj, key)
  local part = self._shortCutFlagGos[obj] and self._shortCutFlagGos[obj][key] or nil
  return part and part.gameObject or nil
end

function this:refreshShortKeyTransform(obj, key, anchorType, parent, offset, scale)
  local part = self._shortCutFlagGos[obj] and self._shortCutFlagGos[obj][key] or nil
  if not part then
    return
  end
  part:refreshTransform(parent, anchorType, offset, scale)
end

function this:setShortKeyActive(obj, key, isActive)
  local part = self._shortCutFlagGos[obj] and self._shortCutFlagGos[obj][key] or nil
  if not part then
    return
  end
  part._explicitActive = isActive
  part.gameObject:SetActive(isActive)
end

function this:setAllShortKeyActive(isActive)
  for obj, keyDict in pairs(self._shortCutFlagGos) do
    for key, part in pairs(keyDict) do
      part._globalHidden = not isActive
      if isActive then
        if part._explicitActive ~= nil then
          part.bind.go_activeSelf = part._explicitActive and C_InputManager.IsEnableGamePad
        else
          part.bind.go_activeSelf = C_InputManager.IsEnableGamePad
        end
      else
        part.bind.go_activeSelf = false
      end
    end
  end
end

function this:destroyShortKey(partShortKey)
  if type(partShortKey) ~= "table" then
    return
  end
  if partShortKey._shortcutLifecycleDestroyed then
    return
  end
  partShortKey._shortcutLifecycleDestroyed = true
  local go = partShortKey.gameObject
  local destroyMethod = partShortKey.destroy
  if type(destroyMethod) == "function" then
    pcall(destroyMethod, partShortKey)
  end
  if go ~= nil then
    local validSuccess, isValid = pcall(L_CommonUtil.isValid, go)
    if validSuccess and isValid then
      pcall(function()
        C_ShortCutManager.Recycle(go)
      end)
    end
  end
end

function this:clearShortKeyFlag(obj)
  if obj == nil then
    return
  end
  local ownerBucket = self._shortCutFlagGos[obj]
  if ownerBucket == nil then
    return
  end
  if type(ownerBucket) ~= "table" then
    self._shortCutFlagGos[obj] = nil
    return
  end
  self._shortCutFlagGos[obj] = nil
  for _, part in pairs(ownerBucket) do
    self:destroyShortKey(part)
  end
end

function this:getIsShortCutEscAllow()
  if L_LoadingManager:isLoading() or self:isWaitingNetOption() then
    return false
  end
  return true
end

function this:getIsShortCutAllow()
  if L_LoadingManager:isLoading() or self:isWaitingNetOption() then
    return false
  end
  return true
end

function this:showShortCut(id, idAdd)
  local args = CS.Lens.Gameplay.UI.ModuleShortcutGuideEventArgs()
  args.isLuaEvent = true
  args.luaTable = {
    tdId = id,
    isAdd = idAdd,
    isGray = false
  }
  C_ExternalManager.DispatchEvent(C_EExternalEventType.ShortcutGuidePcChange, args)
end

function this:isWaitingNetOption()
  local st = L_UI:getPageStatus("pageNetworkWaiting")
  if st and st ~= "closed" then
    return true
  end
  local st = L_UI:getPageStatus("pageNetCommonTip")
  if st and st ~= "closed" then
    return true
  end
  return false
end

return this
