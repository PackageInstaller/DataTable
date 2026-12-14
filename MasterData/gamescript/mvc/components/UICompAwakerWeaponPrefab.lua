local Vector3 = CS.UnityEngine.Vector3
local GameObject = CS.UnityEngine.GameObject
local UIAnimationController = CS.Z1Client.UIAnimationController
local IsNull = CS.Z1Client.UnityEngineObjectExtensionForLua.IsNull
local T_Component = typeof(CS.UnityEngine.Component)
local UICompAwakerWeaponPrefab, Super = NewViewComponent("UICompAwakerWeaponPrefab")

function UICompAwakerWeaponPrefab:ctor(uiNode, view, path, scale, onCompleted)
  Super.ctor(self, uiNode, view)
  self.uiNode = uiNode
  self._path = path
  self._scale = scale
  self._onCompleted = onCompleted
end

function UICompAwakerWeaponPrefab:OnEnterComponent()
  if not self._path then
    return
  end
  local fileName = string.match(self._path, "/([^/]+)%.png")
  local prefabPath = "UI/UI_Weapon_Full/Weapon_Full_Prefab/" .. fileName .. ".prefab"
  self.binder:LoadAssetAsync(prefabPath, function(prefab)
    if self._unbind then
      return
    end
    if not prefab then
      return
    end
    if not self.uiNode or IsNull(self.uiNode) then
      return
    end
    self.weaponGO = GameObject.Instantiate(prefab, self.uiNode.transform)
    self.weaponGO.transform.localPosition = Vector3.zero
    self.weaponGO.transform.localEulerAngles = Vector3.zero
    self.weaponGO.transform.localScale = Vector3(self._scale, self._scale, self._scale)
    self.borderGO = self:FindChild(self.weaponGO, "Weapon_Full_Ani_Gold_06")
    self.delayGyroscopedCtrl = AddLuaCompOnce(self.weaponGO, DelayGyroscopedCtrl)
    if self.isFrozenGyroscopedCtrl then
      self:FrozenGyroscopedCtrl()
    end
    if IsNil(self.gyroscopeCtrl) then
      local comps = self.weaponGO:GetComponents(T_Component)
      for i = 0, comps.Length - 1 do
        local tName = comps[i]:GetType().FullName
        if "GyroUtils.GyroController" == tName then
          self.gyroscopeCtrl = comps[i]
          break
        end
      end
    end
    self:_SetBorderGOActivity(self.borderGO)
    self.animCtrl = self.weaponGO:GetComponent(typeof(UIAnimationController))
    self:_PlayAnim(self.animCtrl)
    if self._onCompleted then
      self._onCompleted(self.weaponGO)
    end
  end)
  self:BindEvent(EventMgr.Instance.OnFrozenWeaponGyroscope, function()
    if self.gyroscopeCtrl and not IsNil(self.gyroscopeCtrl) then
      self.gyroscopeCtrl.enabled = false
    end
  end)
  self:BindEvent(EventMgr.Instance.OnUnfrozenWeaponGyroscope, function()
    if self.gyroscopeCtrl and not IsNil(self.gyroscopeCtrl) then
      self.gyroscopeCtrl.enabled = true
    end
  end)
end

function UICompAwakerWeaponPrefab:OnExitComponent()
  if self.weaponGO then
    GameObject.Destroy(self.weaponGO)
    self.weaponGO = nil
  end
  self._unbind = true
  Super.OnExitComponent(self)
end

function UICompAwakerWeaponPrefab:FrozenGyroscopedCtrl()
  self.isFrozenGyroscopedCtrl = true
  if self.delayGyroscopedCtrl then
    self.delayGyroscopedCtrl:Frozen()
  end
end

function UICompAwakerWeaponPrefab:UnfrozenGyroscopedCtrl()
  self.isFrozenGyroscopedCtrl = false
  if self.delayGyroscopedCtrl then
    self.delayGyroscopedCtrl:Unfrozen()
  end
end

function UICompAwakerWeaponPrefab:ShowBorder()
  self.showBorder = true
  self:_SetBorderGOActivity(self.borderGO)
end

function UICompAwakerWeaponPrefab:HideBorder()
  self.showBorder = false
  self:_SetBorderGOActivity(self.borderGO)
end

function UICompAwakerWeaponPrefab:_SetBorderGOActivity(borderGO)
  if borderGO then
    if self.showBorder == nil then
      borderGO:SetActive(true)
    else
      borderGO:SetActive(self.showBorder)
    end
  end
end

function UICompAwakerWeaponPrefab:PlayAnim(animName)
  self.animName = animName
  self:_PlayAnim(self.animCtrl)
end

function UICompAwakerWeaponPrefab:_PlayAnim(animCtrl)
  if animCtrl and self.animName then
    animCtrl:PlayState(self.animName)
  end
end

return UICompAwakerWeaponPrefab
