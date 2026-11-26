local this = class("lookAtIKUIComponent", L_EcsConst.component)

function this:ctor(...)
  this.super.ctor(self, ...)
end

function this:onBindGameObject(go)
  self:unbindAvatarListener()
  self.eyeAvatar = go:GetComponentInChildren(typeof(C_BiologyAvatar), true)
  self:initHead()
  if L_CommonUtil.isValid(self.eyeAvatar) then
    self.onEyePartsUpdated = handler(self, self.refreshEyes)
    self.eyeAvatar:AddAllPartUpdateListener(self.onEyePartsUpdated)
  end
end

function this:onDestroy()
  self:unbindAvatarListener()
  this.super.onDestroy(self)
  self:removeForwardIKPoint()
  self:disableIK()
  if self.lookAtControl ~= nil and not self.lookAtControl:IsNull() then
    self.lookAtControl = nil
  end
  if self.lookAtIK ~= nil and not self.lookAtIK:IsNull() then
    self.lookAtIK = nil
  end
end

function this:unbindAvatarListener()
  if L_CommonUtil.isValid(self.eyeAvatar) and self.onEyePartsUpdated then
    self.eyeAvatar:RemoveAllPartUpdateListener(self.onEyePartsUpdated)
  end
  self.eyeAvatar = nil
  self.onEyePartsUpdated = nil
end

function this:refreshEyes()
  if not L_CommonUtil.isValid(self.lookAtIK) then
    return
  end
  local go = self:getGameObject()
  
  local function findEye(name)
    if L_CommonUtil.isValid(self.eyeAvatar) then
      return self.eyeAvatar:GetBone(CS.UnityEngine.Animator.StringToHash(name))
    end
    return L_GameUtil.findTranByName(go, name)
  end
  
  local eyeTransforms = {}
  local leftEye = findEye("LeftHeadEyeA01")
  local rightEye = findEye("RightHeadEyeA01")
  if L_CommonUtil.isValid(leftEye) then
    table.insert(eyeTransforms, leftEye)
  end
  if L_CommonUtil.isValid(rightEye) then
    table.insert(eyeTransforms, rightEye)
  end
  self.eyes = eyeTransforms
  local solver = self.lookAtIK.solver
  local unchanged = solver.eyes ~= nil and solver.eyes.Length == #eyeTransforms
  if unchanged then
    for i, trans in ipairs(eyeTransforms) do
      if solver.eyes[i - 1] == nil or solver.eyes[i - 1].transform ~= trans then
        unchanged = false
        break
      end
    end
  end
  if unchanged then
    return
  end
  local eyeBones = {}
  for _, trans in ipairs(eyeTransforms) do
    local eye = C_IKSolverLookAt.LookAtBone()
    eye.transform = trans
    eye:Initiate(self.lookAtIK.transform)
    eye:StoreDefaultLocalState()
    table.insert(eyeBones, eye)
  end
  solver.eyes = eyeBones
end

function this:initHead()
  local go = self:getGameObject()
  if L_CommonUtil.isValid(go:GetComponent(typeof(C_LookAtIK))) then
    self.lookAtIK = go:PickComponent(typeof(C_LookAtIK))
    self.lookAtIK.enabled = true
    self.lookAtControl = go:PickComponent(typeof(C_LookAtController))
    self.lookAtControl.enabled = true
    local neck = L_GameUtil.findTranByName(go, "Neck")
    local spine = L_GameUtil.findTranByName(go, "Spine")
    local spine1 = L_GameUtil.findTranByName(go, "Spine1")
    local spineArr = {
      spine,
      spine1,
      neck
    }
    self.head = self.lookAtIK.solver.head.transform
    self.spineArr = spineArr
  else
    self.lookAtIK = go:PickComponent(typeof(C_LookAtIK))
    self.lookAtIK.enabled = true
    self.lookAtIK.fixTransforms = false
    self.lookAtControl = go:PickComponent(typeof(C_LookAtController))
    self.lookAtControl.enabled = true
    self.lookAtControl.ik = self.lookAtIK
    self.lookAtControl.pivotOffsetFromRoot = C_Vector3.zero
    local head = L_GameUtil.findTranByName(go, "Head")
    local neck = L_GameUtil.findTranByName(go, "Neck")
    local spine = L_GameUtil.findTranByName(go, "Spine")
    local spine1 = L_GameUtil.findTranByName(go, "Spine1")
    local spineArr = {
      spine,
      spine1,
      neck
    }
    if head == nil then
      return
    end
    self.head = head
    self.spineArr = spineArr
    self.lookAtIK.solver.bodyWeight = 0.4
    self.lookAtIK.solver.headWeight = 0.4
    self.lookAtIK.solver.eyesWeight = 0.2
    self.lookAtIK.solver.clampWeightEyes = 0.9
    self.lookAtIK.solver.clampWeightHead = 0.9
    self.lookAtIK.solver.clampWeight = 0.7
    self.lookAtIK.solver.head.transform = self.head
    local spineRootBone = C_IKSolverLookAt.LookAtBone()
    spineRootBone.transform = spine
    local spine1Bone = C_IKSolverLookAt.LookAtBone()
    spine1Bone.transform = spine1
    local neckBone = C_IKSolverLookAt.LookAtBone()
    neckBone.transform = neck
    self.lookAtIK.solver.spine = {
      spineRootBone,
      spine1Bone,
      neckBone
    }
  end
  self:refreshEyes()
end

function this:getHead()
  return self.head
end

function this:getHeadCenter()
  local center = L_Vector3.getTransformPoint(self.head, -0.06, 0, 0)
  return center
end

function this:enableIK(lookTran)
  if not self.head then
    return
  end
  self.lookAtControl.slerpSpeed = 0
  self.lookAtControl.target = nil
  self.lookAtControl.target = lookTran
  self.lookAtControl.slerpSpeed = 1
end

function this:enableIKImmediately(lookTran)
  if not self.head then
    return
  end
  self.lookAtControl.target = nil
  self.lookAtControl.weight = 1
  self.lookAtControl.weightSmoothTime = 0
  self.lookAtControl.smoothTurnTowardsTarget = false
  self.lookAtControl.target = lookTran
end

function this:setIKDistance(distance)
  self.lookAtIK.solver.lookatIkDistance = distance
end

function this:tryEnableIK(lookTran)
  if self.lookAtControl.target then
    return
  end
  self:enableIK(lookTran)
end

function this:disableIK()
  if not self.head then
    return
  end
  if L_CommonUtil.isValid(self.lookAtControl) then
    self.lookAtControl.target = nil
    self.lookAtControl.lastTarget = nil
  end
end

function this:getForwardIKPoint(reset)
  if self.ikPoint == nil then
    local trans = self:getTransform()
    self.ikPoint = trans:Find("ikPoint")
    if self.ikPoint then
    else
      self.ikPoint = C_GameObject("ikPoint").transform
      self.ikPoint:SetParent(trans)
    end
    reset = true
  end
  if reset then
    local trans = self:getTransform()
    local bindTrans = self.head or trans
    local pos = L_Vector3.getPos(bindTrans)
    L_Vector3.setPos(self.ikPoint, L_Vector3.getTemp(0, pos.y, 2))
    L_Vector3.setLocalRot(self.ikPoint, L_Vector3.getTemp())
  end
  return self.ikPoint
end

function this:removeForwardIKPoint()
  if self.ikPoint == nil then
    return
  end
  C_GameObject.Destroy(self.ikPoint.gameObject)
  self.ikPoint = nil
end

function this:addPostUpdate(action)
  if self.lookAtIK == nil then
    return
  end
  self.lookAtIK.solver.OnPostUpdate = action
end

function this:removePostUpdate(action)
  if self.lookAtIK == nil then
    return
  end
  self.lookAtIK.solver.OnPostUpdate = nil
end

return this
