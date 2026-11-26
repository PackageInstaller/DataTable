local guideClick = L_BevTree["guide.guideClick"]
local this = L_BevTree:registClass("guide.jumpClick", guideClick)

function this:param()
  self.pageName = ""
  self.targetPath = ""
  self.guideClickPathId = 0
  self.effectPath = ""
  self.dimension = ""
  self.effectScale = ""
  self.offset = ""
  self.delayPlayTime = 0
  self.isListItem = 0
  self.autoCloseTime = 0
end

function this:parse()
  self.pageName = self:getParam("pageName")
  self.targetPath = self:getParam("targetPath")
  self.guideClickPathId = self:getParam("guideClickPathId", true) or 0
  self.effectPath = self:getParam("effectPath")
  self.effectScale = self:getParam("effectScale")
  self.offset = self:getParam("offset")
  self.isShowEffectArrow = false
  self.effectArrowDirection = 0
  self.isOnlyShowEffectArrow = false
  self.isListItem = self:getParam("isListItem", true)
  self.dimension = self:getParam("dimension")
  self.isUseListItem = (self:getParam("isListItem", true) or 0) ~= 0
  self.isUseEventTransfer = 0
  self.delayPlayTime = self:getParam("delayPlayTime", true) or 0
  self.isHideMask = 1
  self.arrowDirection = 4
  self.arrowPos = ""
  self.tipPos = ""
  self.tipsKey = 0
  self.showKeys = ""
  self.showTime = 0
  self.skipCurTreeAfterShowTime = false
  self.longPressKeys = ""
  self.longPressTime = 0
  self.delayTime = 0
  self.inputActions = ""
  self.isClickBlock = false
  self.isDestroy = false
  self.validPages = ""
  self.skipNotSave = 0
  self.tipOffset = ""
  self.headDirection = 0
  self.storyTextId = ""
  self.headIcon = ""
  self.forceCloseRecoverInputOne = false
  self.autoCloseTime = self:getParam("autoCloseTime", true) or 0
end

function this:sendGuideEvent(eventName, data)
end

function this:blockAllAction()
end

function this:isTargetPageOpen(pageName)
  return L_UI:checkPageOpen(pageName)
end

function this:checkAllPagesVisible(validPages)
  return true
end

function this:shouldWaitAnimation(page)
  return false
end

function this:dealDetectKeys()
  self.isDetectLongPress = false
  self.isDetectKeys = false
  self.pressKeys = {}
  self.tempPressKeys = {}
  self.gamepadkey = ""
  self.hasGamepadBind = true
  self.isInitKeyboard = true
  self.longPressKeysName = ""
  self.validPages = string.split(self.validPages, "|")
  table.insert(self.validPages, self.pageName)
  self.showTipData = nil
end

function this:dealDetectInputAction()
end

function this:skipCurTree()
end

function this:dealHighInputAction()
end

function this:dealDisableHighInputAction()
end

function this:dealShowGuideClickTips(effectGameObject, dimension)
end

function this:onEnter()
  guideClick.onEnter(self)
  if self.autoCloseTime > 0 then
    self._autoCloseStartTime = C_Time.time
  end
end

function this:execute()
  if self.autoCloseTime > 0 and self._autoCloseStartTime and C_Time.time - self._autoCloseStartTime >= self.autoCloseTime then
    self.result = L_BevTree.taskResult.Success
    return self.result
  end
  return guideClick.execute(self)
end

return this
