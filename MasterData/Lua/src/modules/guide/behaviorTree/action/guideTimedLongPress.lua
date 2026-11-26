local guideLongPress = L_BevTree["guide.guideLongPress"]
local this = L_BevTree:registClass("guide.guideTimedLongPress", guideLongPress)

function this:param()
  self.pageName = ""
  self.targetPath = ""
  self.guideClickPathId = 0
  self.effectPath = ""
  self.dimension = ""
  self.effectScale = ""
  self.offset = ""
  self.isShowEffectArrow = 0
  self.effectArrowDirection = 0
  self.isOnlyShowEffectArrow = 0
  self.delayPlayTime = 0
  self.headIcon = ""
  self.headDirection = 0
  self.tipsKey = ""
  self.storyTextId = ""
  self.arrowDirection = 0
  self.arrowPos = ""
  self.tipPos = ""
  self.tipOffset = ""
  self.isListItem = 0
  self.skipNotSave = 0
  self.validPages = ""
  self.longPressTime = 0.5
end

function this:parse()
  guideLongPress.parse(self)
  self.longPressTime = self:getParam("longPressTime", true) or 0.5
  if self.longPressTime < 0 then
    self.longPressTime = 0
  end
end

function this:initGuideFxManager(guideFxManager)
  self.guideFxManager = guideFxManager
  return guideFxManager:InitTimedLongPressGuide(self.parentTrans.gameObject)
end

function this:bindGuideFxFinished(guideFxManager)
end

function this:dealDetectInputAction()
  if self.guideFxManager == nil or self.waitSuccess then
    return
  end
  if self.guideFxManager:IsPressingForGuide() and self.guideFxManager:GetPressDurationForGuide() >= self.longPressTime then
    self:dealCustomSuccess()
  end
end

function this:releaseGuideInput()
  local guideFxManager = self.guideFxManager
  self.guideFxManager = nil
  if L_CommonUtil.isValid(guideFxManager) then
    guideFxManager:ReleasePressForGuide()
  end
end

function this:dealDestroy()
  self:releaseGuideInput()
  guideLongPress.dealDestroy(self)
end

return this
