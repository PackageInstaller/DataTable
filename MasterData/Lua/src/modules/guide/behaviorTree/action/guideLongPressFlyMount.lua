local guideTimedLongPress = L_BevTree["guide.guideTimedLongPress"]
local this = L_BevTree:registClass("guide.guideLongPressFlyMount", guideTimedLongPress)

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
end

function this:checkCustomSuccess()
  if AzurWorld == nil or AzurWorld.mountMgr == nil then
    return false
  end
  local mountId = AzurWorld.mountMgr:GetRideMountId()
  return mountId ~= nil and mountId ~= 0
end

function this:dealDetectInputAction()
end

return this
