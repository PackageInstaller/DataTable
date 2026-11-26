local this = class("modulePhotoEdit_stamp", require("ui.pages.photoEdit.group.modulePhotoEdit_base"))
local _max = 5
local photographPicTpl = L_GameTpl:getPhotographPicTpl()

function this.bind()
  return {
    list = {
      moduleName = "pages/photoEdit/cellPhotoEditStamp"
    },
    modulePhotoStampHandle = {
      moduleName = "pages/photoEdit/modulePhotoStampHandle"
    },
    txt_use = "",
    txt_total = "",
    rayCast = false
  }
end

function this.methods()
  return {
    list = {
      onSelect = function(self, id)
        self:createStamp(id)
      end
    },
    onClickStampBg = function(self)
      self:unSelectStamp()
    end,
    modulePhotoStampHandle = {
      onClickDel = function(self, uiRect)
        self:deleteStamp(uiRect)
      end
    }
  }
end

function this:initParam(params)
  self.super.initParam(self, params)
  self:initList()
  self.modulePhotoStampHandle = self.modules.modulePhotoStampHandle
  self.modulePhotoStampHandle.imgRoot = self.imgRoot
  self.stampHandleObj = self.modulePhotoStampHandle.gameObject
  self.modulePhotoStampHandle:setActive(false)
  self:syncPhotoMask()
  self.stampDict = {}
  self.stampList = {}
  self.curSelectStamp = nil
  self:moveStampRoot()
end

function this:open()
  self.stampCount = 0
  self.bind.txt_total = "/" .. tostring(_max)
  self:refreshTxt()
end

function this:show()
  self:syncPhotoMask()
  self.bindComponents.stampRoot.gameObject:SetActive(true)
  self.bind.rayCast = true
  self:registerGamepadInput()
  self._moveSoundPlayed = true
end

function this:hide()
  self:unregisterGamepadInput()
  self.modulePhotoStampHandle:setActive(false)
  self.curSelectStamp = nil
  self.bind.rayCast = false
end

function this:initList()
  local list = {}
  for i, v in pairs(photographPicTpl.data) do
    local can = L_ConditionManager:singleIsComplete(photographPicTpl:getSystemUnlock(v))
    if can then
      local temp = {
        id = i,
        img = photographPicTpl:getIcon(v)
      }
      table.insert(list, temp)
    end
  end
  self.bind.list:clear()
  self.bind.list:insert_array(list)
end

function this:moveStampRoot()
  self.bindComponents.stampRoot:SetParent(self.photoMask.transform)
  self.bindComponents.stampRoot.anchoredPosition = C_Vector2.zero
  self.bindComponents.stampRoot.offsetMin = C_Vector2.zero
  self.bindComponents.stampRoot.offsetMax = C_Vector2.zero
  self.bindComponents.stampRoot:SetSiblingIndex(1)
  self.modulePhotoStampHandle.gameObject.transform:SetParent(self.imgRoot)
end

function this:createStamp(id)
  if self.stampCount >= _max then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("situation_pic_limit"))
    return
  end
  local obj = CS.Lens.Framework.AzurAssets.Instantiate(self.bindComponents.imgPrefab.gameObject, false).Result
  obj:SetActive(true)
  obj.transform:SetParent(self.bindComponents.stampRoot)
  obj.transform.localPosition = C_Vector3.zero
  obj.transform.localScale = C_Vector3.one
  local img = obj:GetComponent(typeof(C_LImage))
  local tpl = photographPicTpl:getTplById(id)
  local icon = photographPicTpl:getIcon(tpl)
  img:LoadSprite(icon)
  local module = require("ui.pages.photoEdit.cellPhotoEditStampImg").new()
  module:init(obj, function(rect)
    self:onClickStamp(rect)
  end)
  self.stampDict[obj] = module
  table.insert(self.stampList, module)
  self.stampCount = self.stampCount + 1
  self:onClickStamp(obj:GetComponent(typeof(C_RectTransform)))
  self:refreshTxt()
end

function this:onClickStamp(stampRect)
  self.modulePhotoStampHandle:setActive(true)
  self.modulePhotoStampHandle:bindStamp(stampRect, nil, true)
  self.curSelectStamp = stampRect
end

function this:unSelectStamp()
  self.modulePhotoStampHandle:setActive(false)
  self.curSelectStamp = nil
end

function this:deleteStamp(uiRect)
  self:unSelectStamp()
  local module = self.stampDict[uiRect.gameObject]
  if module then
    self.stampDict[uiRect.gameObject] = nil
    for i, m in ipairs(self.stampList) do
      if m == module then
        table.remove(self.stampList, i)
        break
      end
    end
    module:destroy()
    self.stampCount = self.stampCount - 1
  end
  self:refreshTxt()
end

function this:refreshTxt()
  self.bind.txt_use = tostring(self.stampCount)
end

function this:onSave()
  self.modulePhotoStampHandle:setActive(false)
end

function this:refresh()
end

function this:close()
  self.super.close(self)
  self.stampDict = nil
  self.stampList = nil
end

function this:registerGamepadInput()
  C_InputManager.SetGamepadUIInputMap("PagePhotoEdit", true)
  self._onZoomHandle = self._onZoomHandle or L_CommonUtil.handle(self.onGamepadZoom, self)
  self._onMoveHandle = self._onMoveHandle or L_CommonUtil.handle(self.onGamepadMove, self)
  self._onL2Handle = self._onL2Handle or L_CommonUtil.handle(self.onGamepadL2, self)
  self._onR2Handle = self._onR2Handle or L_CommonUtil.handle(self.onGamepadR2, self)
  C_InputManager.AddAxisListener(L_Const.axisType.ePagePhotoEditZoom, self._onZoomHandle)
  C_InputManager.AddAxisListener(L_Const.axisType.ePagePhotoEditMove, self._onMoveHandle)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.EGamepadUI_L2, self._onL2Handle)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.EGamepadUI_R2, self._onR2Handle)
end

function this:unregisterGamepadInput()
  C_InputManager.SetGamepadUIInputMap("PagePhotoEdit", false)
  if self._onZoomHandle then
    C_InputManager.RemoveAxisListener(L_Const.axisType.ePagePhotoEditZoom, self._onZoomHandle)
  end
  if self._onMoveHandle then
    C_InputManager.RemoveAxisListener(L_Const.axisType.ePagePhotoEditMove, self._onMoveHandle)
  end
  if self._onL2Handle then
    C_InputManager.RemoveKeyListener(C_InputManager_KeyType.EGamepadUI_L2, self._onL2Handle)
  end
  if self._onR2Handle then
    C_InputManager.RemoveKeyListener(C_InputManager_KeyType.EGamepadUI_R2, self._onR2Handle)
  end
end

function this:onGamepadZoom(v2)
  if not self:isParentInDetailArea() then
    return
  end
  if not self.modulePhotoStampHandle.bindRect then
    return
  end
  self._gamepadZoomDir = v2
end

function this:onGamepadMove(v2)
  if not self:isParentInDetailArea() then
    return
  end
  if not self.modulePhotoStampHandle.bindRect then
    return
  end
  self._gamepadMoveDir = v2
end

function this:onGamepadMoveUpdate(offset)
  self.modulePhotoStampHandle:onGamepadMove(offset)
end

function this:onGamepadScaleUpdate(delta)
  self.modulePhotoStampHandle:onGamepadScale(delta)
end

function this:update()
  self.super.update(self)
  if not self._gamepadMoveDir then
    if not self._moveReleaseTime then
      self._moveReleaseTime = C_Time.time
    elseif not self._moveSoundPlayed and C_Time.time - self._moveReleaseTime >= 0.1 then
      if C_InputManager.IsEnableGamePad then
        L_AudioUtil.playSound("Play_SFX_System_UI_General_Click")
      end
      self._moveSoundPlayed = true
    end
  else
    self._moveReleaseTime = nil
    self._moveSoundPlayed = nil
  end
end

function this:onGamepadL2()
  if not self:isParentInDetailArea() then
    return
  end
  if #self.stampList == 0 then
    return
  end
  local curIndex = self:getCurrentStampIndex()
  local prevIndex = (curIndex - 1 + #self.stampList) % #self.stampList
  local prevStamp = self.stampList[prevIndex + 1]
  if prevStamp and prevStamp.rect then
    self:onClickStamp(prevStamp.rect)
  end
end

function this:onGamepadR2()
  if not self:isParentInDetailArea() then
    return
  end
  if #self.stampList == 0 then
    return
  end
  local curIndex = self:getCurrentStampIndex()
  local nextIndex = (curIndex + 1) % #self.stampList
  local nextStamp = self.stampList[nextIndex + 1]
  if nextStamp and nextStamp.rect then
    self:onClickStamp(nextStamp.rect)
  end
end

function this:getCurrentStampIndex()
  if not self.curSelectStamp then
    return 0
  end
  for i, m in ipairs(self.stampList) do
    if m.rect == self.curSelectStamp then
      return i - 1
    end
  end
  return 0
end

return this
