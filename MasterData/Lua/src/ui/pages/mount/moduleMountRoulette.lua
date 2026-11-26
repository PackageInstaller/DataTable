local this = class("moduleMountRoulette", G_UIModuleBase)
local _screenPosToUI = Unity.RectTransformUtility.ScreenPointToLocalPointInRectangle
local maxCount = 8
local STICK_THRESHOLD = 0.5
local COOL_DOWN_FRAMES = 5

function this:ctor(...)
  this.super.ctor(self, ...)
end

function this.bind()
  return {
    list_mount = {
      moduleName = "pages/mount/cellMountRoulette"
    },
    go_select = false,
    rot_select = L_Vector3.zero,
    rot_point = L_Vector3.zero,
    go_kiboEdit_img = true,
    go_vehicleEdit_img = false,
    txt_center_tip = ""
  }
end

function this.methods()
  return {
    list_mount = {
      onClick_select = function(self, bind)
        local guid = L_MountStore:getMountMap(self.CurrentMountType)[bind.index]
        if math.isEmpty(guid) then
          self:emit("onClick_empty", bind.index)
          return
        end
        if guid == L_MountStore:getEquipMountId() then
          if AzurWorld.playerMgr.myPlayerData:GetPlayerIsRidingMount() then
            self:emit("onClick_inMounting")
          else
            self:emit("onClick_equipped", bind.index)
          end
        else
          self:emit("onClick_notEquipped", bind.index)
        end
      end,
      onPointEnter_content = function(self)
        if not self.isInSelectSpace then
          C_AudioManager.Play("Play_SFX_System_UI_MountRoulette_Tab_Slide")
        end
        self.isInSelectSpace = true
      end,
      onPointExit_content = function(self)
        self.isInSelectSpace = false
      end
    }
  }
end

function this:open()
  local current = CS.UnityEngine.InputSystem.Mouse.current
  if current and not C_InputManager.IsEnableGamePad then
    local height = Unity.Screen.height / 2
    local width = Unity.Screen.width / 2
    current:WarpCursorPosition(C_Vector2(width, height))
  end
  self._selectIndex = 0
  self._resumeCountdown = 0
  self._lastSelectIndex = 0
  self._isSelecting = false
  self._ESyncMountRouletteServerDataHandler = handler(self, self.onEvent_refreshMount)
  AzurWorld.mountMgr:RegisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self._ESyncMountRouletteServerDataHandler)
  self._ESyncEquipMountIdHandler = handler(self, self.onEvent_refreshEquipMount)
  AzurWorld.mountMgr:RegisterEvent(C_EMountEvent.ESyncEquipMountId, self._ESyncEquipMountIdHandler)
end

function this:close()
  self:closeDoTween()
  AzurWorld.mountMgr:UnregisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self._ESyncMountRouletteServerDataHandler)
  AzurWorld.mountMgr:UnregisterEvent(C_EMountEvent.ESyncEquipMountId, self._ESyncEquipMountIdHandler)
end

function this:setData_roulette(mountType)
  self.CurrentMountType = mountType
  self:initMountList(true)
  self:setCenterImg()
  self:setCenterTip()
end

function this:setData_rouletteEdit(selectIndex, mountType)
  self._isEditMode = true
  self.CurrentMountType = mountType
  self:setSelectIndex(selectIndex)
  self:initMountList(true)
  self:setCenterTip()
end

function this:setCenterImg()
  if self.CurrentMountType == L_MountConst.EMountType.Kibo then
    self.bind.go_kiboEdit_img = true
    self.bind.go_vehicleEdit_img = false
  elseif self.CurrentMountType == L_MountConst.EMountType.Vehicle then
    self.bind.go_kiboEdit_img = false
    self.bind.go_vehicleEdit_img = true
  end
end

function this:setCenterTip()
  if not self._isEditMode then
    self.bind.txt_center_tip = L_WordsTpl:getValue("MountEdit_DefaultTip")
  elseif self.CurrentMountType == L_MountConst.EMountType.Kibo then
    self.bind.txt_center_tip = L_WordsTpl:getValue("MountEdit_Kibo_Tip1")
  elseif self.CurrentMountType == L_MountConst.EMountType.Vehicle then
    self.bind.txt_center_tip = L_WordsTpl:getValue("MountEdit_Vehicle_Tip1")
  end
end

function this:setSelectIndex(selectIndex)
  self:playChangeSelectAni(self._selectIndex, selectIndex)
  self._selectIndex = selectIndex
end

function this:initMountList(isInit)
  if isInit then
    local tmp = {}
    for index = 1, maxCount do
      table.insert(tmp, {
        index = index,
        mountType = self.CurrentMountType
      })
    end
    self.bind.list_mount:clear()
    self.bind.list_mount:insert_array(tmp)
  else
    for i, v in pairs(self.modules.list_mount) do
      v:initCell(false, self.CurrentMountType)
    end
  end
end

local function calculateDegree(uiPos)
  if uiPos.x == 0 then
    return 0 <= uiPos.y and 270 or 90
  else
    local rawDeg = math.atan(uiPos.y / uiPos.x) * (180 / math.pi)
    return uiPos.x >= 0 and (0 > uiPos.y and -rawDeg or 360 - rawDeg) or 180 - rawDeg
  end
end

local function adjustDegree(deg)
  deg = deg + 90 + 360 / maxCount / 2
  return 360 <= deg and deg - 360 or deg
end

local function isNearOrigin(pos, radius)
  return radius > math.abs(pos.x) and radius > math.abs(pos.y)
end

local function applyEditSelectionVisual(self)
  self.bind.go_select = not math.isEmpty(self._selectIndex)
  if self.bind.go_select then
    local angle = (self._selectIndex - 1) * -45
    self.bind.rot_select = L_Vector3.new(0, 0, angle)
    self.bind.rot_point = L_Vector3.new(0, 0, angle)
  end
end

function this:update()
  local mousePosition = CS.UnityEngine.Input.mousePosition
  if C_InputManager.IsEnableGamePad then
    if self._resumeCountdown > 0 then
      self._resumeCountdown = self._resumeCountdown - 1
      return
    end
    local stickPos = C_InputManager.GetRStickValue()
    local stickMag = stickPos.magnitude or math.sqrt(stickPos.x * stickPos.x + stickPos.y * stickPos.y)
    if stickMag < STICK_THRESHOLD then
      self._isSelecting = false
      self._resumeCountdown = COOL_DOWN_FRAMES
      self._lastSelectIndex = self._selectIndex
      if self._autoCenteringForPad ~= false then
        self._selectIndex = 0
        self.bind.go_select = false
      end
      return
    end
    self._isSelecting = true
    local rectRoulette = self.bindComponents.rect_petRoulette
    local rouletteScreenPos = C_CameraManager.uiCamera:WorldToScreenPoint(rectRoulette.position)
    local screenW = C_Screen.width
    local screenH = C_Screen.height
    local radiusX = math.min(rouletteScreenPos.x, screenW - rouletteScreenPos.x, screenW / 2)
    local radiusY = math.min(rouletteScreenPos.y, screenH - rouletteScreenPos.y, screenH / 2)
    mousePosition = C_Vector2(rouletteScreenPos.x + stickPos.x * math.max(radiusX, 1), rouletteScreenPos.y + stickPos.y * math.max(radiusY, 1))
  end
  local _, uiPos = _screenPosToUI(self.bindComponents.rect_petRoulette, C_Vector2(mousePosition.x, mousePosition.y), C_CameraManager.uiCamera)
  local deg = calculateDegree(uiPos)
  deg = adjustDegree(deg)
  if not isNearOrigin(uiPos, 2) then
    local curSelect = math.ceil(deg / (360 / maxCount))
    if self._selectIndex ~= curSelect then
      self.bindComponents.ani_petRouletteSelect:Stop()
      self.bindComponents.ani_petRouletteSelect:Play("anim_mountwheel_select")
      C_AudioManager.Play("Play_SFX_System_UI_MountRoulette_Tab_Slide")
    end
    self._selectIndex = curSelect
  end
  self.bind.go_select = not math.isEmpty(self._selectIndex)
  if self.bind.go_select then
    self.bind.rot_select = L_Vector3.new(0, 0, (self._selectIndex - 1) * -45)
  end
  self.bind.rot_point = L_Vector3.new(0, 0, -(deg - 360 / maxCount / 2))
end

function this:updateEdit()
  local mousePosition = CS.UnityEngine.Input.mousePosition
  local useGamePad = C_InputManager.IsEnableGamePad
  if useGamePad then
    if self._resumeCountdown > 0 then
      self._resumeCountdown = self._resumeCountdown - 1
      applyEditSelectionVisual(self)
      return
    end
    local stickPos = C_InputManager.GetRStickValue()
    local stickMag = stickPos.magnitude or math.sqrt(stickPos.x * stickPos.x + stickPos.y * stickPos.y)
    if stickMag < STICK_THRESHOLD then
      self._isSelecting = false
      self._resumeCountdown = COOL_DOWN_FRAMES
      self._lastSelectIndex = self._selectIndex
      applyEditSelectionVisual(self)
      return
    end
    self._isSelecting = true
    local rectRoulette = self.bindComponents.rect_petRoulette
    local rouletteScreenPos = C_CameraManager.uiCamera:WorldToScreenPoint(rectRoulette.position)
    local screenW = C_Screen.width
    local screenH = C_Screen.height
    local radiusX = math.min(rouletteScreenPos.x, screenW - rouletteScreenPos.x, screenW / 2)
    local radiusY = math.min(rouletteScreenPos.y, screenH - rouletteScreenPos.y, screenH / 2)
    mousePosition = C_Vector2(rouletteScreenPos.x + stickPos.x * math.max(radiusX, 1), rouletteScreenPos.y + stickPos.y * math.max(radiusY, 1))
  end
  local _, uiPos = _screenPosToUI(self.bindComponents.rect_petRoulette, C_Vector2(mousePosition.x, mousePosition.y), C_CameraManager.uiCamera)
  local deg = calculateDegree(uiPos)
  deg = adjustDegree(deg)
  local canUpdateFromPointer = not isNearOrigin(uiPos, 2)
  if not useGamePad and canUpdateFromPointer then
    canUpdateFromPointer = self.isInSelectSpace
  end
  if canUpdateFromPointer then
    local curSelect = math.ceil(deg / (360 / maxCount))
    if self._selectIndex ~= curSelect then
      self.bindComponents.ani_petRouletteSelect:Stop()
      self.bindComponents.ani_petRouletteSelect:Play("anim_mountwheel_select")
      C_AudioManager.Play("Play_SFX_System_UI_MountRoulette_Tab_Slide")
    end
    self._selectIndex = curSelect
    self.bind.go_select = not math.isEmpty(self._selectIndex)
    if self.bind.go_select then
      self.bind.rot_select = L_Vector3.new(0, 0, (self._selectIndex - 1) * -45)
    end
    self.bind.rot_point = L_Vector3.new(0, 0, -(deg - 360 / maxCount / 2))
  else
    applyEditSelectionVisual(self)
  end
end

function this:playChangeSelectAni(old, new)
  if not self._isEditMode then
    return
  end
  self.bind.go_select = not math.isEmpty(new)
  if math.isEmpty(new) or old == new then
    return
  end
  local startAngle = (old - 1) * -45
  local endAngle = (new - 1) * -45
  if math.isEmpty(old) and not math.isEmpty(new) then
    self.bind.rot_select = L_Vector3.new(0, 0, endAngle)
    self.bind.rot_point = L_Vector3.new(0, 0, endAngle)
    return
  end
  local difference = endAngle - startAngle
  difference = (difference + 180) % 360 - 180
  
  local function getter()
    return startAngle
  end
  
  local function setter(r)
    self.bind.rot_select = L_Vector3.new(0, 0, r)
    self.bind.rot_point = L_Vector3.new(0, 0, r)
  end
  
  self._doTween = DOTween.To(getter, setter, startAngle + difference, 0.4)
  self._doTween:SetEase(Tweening.Ease.OutCubic)
end

function this:closeDoTween()
  if L_CommonUtil.isValid(self._doTween) then
    self._doTween:Kill()
    self._doTween = nil
  end
end

function this:onEvent_refreshMount()
  self:initMountList()
  local mountMap = L_MountStore:getMountMap(self.CurrentMountType)
  if not self._isEditMode or not math.isEmpty(mountMap[self._selectIndex]) then
  end
end

function this:onEvent_refreshEquipMount()
  self:initMountList()
end

function this:RefreshMount(mountType)
  self.CurrentMountType = mountType
  self:initMountList()
  local mountMap = L_MountStore:getMountMap(mountType)
  if not self._isEditMode or not math.isEmpty(mountMap[self._selectIndex]) then
  end
  if not self._isEditMode then
    self:setCenterImg()
  end
  self:setCenterTip()
end

function this:getSelectIndex()
  return self._selectIndex
end

function this:determineRouletteTarget(targetIdx)
  for i, v in pairs(self.modules.list_mount) do
    if i == targetIdx then
      v.methods.onClick_select(v)
      break
    end
  end
end

return this
