local this = class("uiPetEntity", require(L_EcsConst.aliveType.preview))

function this:initialize(data)
  this.super.initialize(self, data)
  local playableAnimator = L_CommonUtil.getModComponent(typeof(C_PlayableAnimator), self.gameObject)
  playableAnimator.cullingMode = C_AnimatorCullingMode.AlwaysAnimate
  playableAnimator.updateMode = C_PlayableAnimator.UpdateMode.LateUpdate
  playableAnimator.rootMotionController.selfApplyRootMotion = false
  self.playableAnimator = playableAnimator
  self.biologyData = L_CommonUtil.getModComponent(typeof(C_BiologyAvatar), self.gameObject)
end

function this:onDestroy()
  if self.csEntity and self.csEntity.entity.data then
    C_EntityManager.RemoveEntityWithEntityId(self.csEntity.entity.data.entityId)
    self.csEntity = nil
  end
  this.super.onDestroy(self)
end

function this:setActive(active)
  if self.csEntity then
    self.csEntity.entity:SetUIPetActive(active)
  end
end

function this:initPreview(entranceType)
  self.entranceType = entranceType or C_EEntityEntranceType.None
  if self.biologyData then
    self:getDefaultPetLod()
    self.biologyData:SetTheoryShadowLodLv(0)
    self.biologyData:UsePreviewLodLevelByInt(self.lodLevel)
  end
  self:setIk()
end

function this:setIk()
  local ik = self.gameObject:GetComponentInChildren(typeof(C_FullBodyBipedIK))
  if ik then
    ik.enabled = false
  end
end

return this
