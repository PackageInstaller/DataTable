local this = class("formationRuntimeData")
local tInsert = table.insert
local sConcat = string.concat
local C_MemoryCachePolicy = CS.Azur.Perf.MemoryCachePolicy
local lfuCache = require("ui.manager.formation.lfuCache")
local camBlendPath = "Program/UIScene/ast_FormationBlends.asset"
local anyCamName = "**ANY CAMERA**"

function this:ctor(sceneGo)
  self.formationScene = sceneGo
  self.editStatus = L_FormationConst.FormationEditStatus.Overlook
  self.isPetStatus = false
  self.heroPoints = {}
  self.petPoints = {}
  self.modelCache = nil
  self.heroCache = {}
  self.heroPrefabIds = {}
  self.heroEntityCache = {}
  self.petCache = {}
  self.petPrefabIds = {}
  self.selectEffectPoint = {}
  self.petFlashObj = {}
  self.placeHeroes = {}
  self.placePets = {}
  self.petTransMatJobs = {}
  self.focusIndex = nil
  self.focusEffect = {}
  self.admissionEffectMap = {}
  self.cameraNodeData = {}
  local lfuCacheMaxCount = C_MemoryCachePolicy.modelLfuCapacity
  if lfuCacheMaxCount == nil or lfuCacheMaxCount < 1 then
    lfuCacheMaxCount = 0
  end
  self.isLowMemory = lfuCacheMaxCount <= 0
  self.heroLfuCache = 0 < lfuCacheMaxCount and lfuCache.new(lfuCacheMaxCount) or nil
  self.petLfuCache = 0 < lfuCacheMaxCount and lfuCache.new(lfuCacheMaxCount) or nil
  self.heroEntityDicLfu = {}
  self.cameraDurationMap = {}
  self.formationType = nil
  self.formationIndex = nil
  self.needRevertFormationScene = false
  self.loadingEntityId = {}
  self.navigationEffectTrans = nil
  self.navigationEffects = {}
  self.navigationEffectPoints = {}
  self:_parseSceneModel()
end

function this:_parseSceneModel()
  local sceneTrans = self.formationScene.transform
  self.modelCache = sceneTrans:Find("pre_formation_ui_default/Model/Cache")
  self.cameraBlend = sceneTrans:Find("pre_formation_ui_default/CameraBlend").gameObject
  local pointTrans = sceneTrans:Find("pre_formation_ui_default/Model/Points")
  local selectEffectPointsTrans = sceneTrans:Find("pre_formation_ui_default/Model/SelectEffect")
  for i = 1, 3 do
    tInsert(self.heroPoints, pointTrans:Find(sConcat("point_hero_", i)))
    tInsert(self.petPoints, pointTrans:Find(sConcat("point_pet_", i)))
    tInsert(self.selectEffectPoint, selectEffectPointsTrans:Find(sConcat("pos", i)))
  end
  self.navigationEffectTrans = sceneTrans:Find("pre_formation_ui_default/Model/NavigationEffect")
  if self.navigationEffectTrans then
    self.navigationEffectTrans:ActiveTrans(C_InputManager.IsEnableGamePad)
    for i = 1, 9 do
      tInsert(self.navigationEffectPoints, self.navigationEffectTrans:Find(sConcat("pos", i)))
    end
  end
  local cameraNode = sceneTrans:Find("pre_formation_ui_default/Camera")
  self.cameraNodeData = {}
  for _, name in pairs(L_FormationConst.FormationCamName) do
    self.cameraNodeData[name] = {}
    self.cameraNodeData[name].obj = cameraNode:Find(name).gameObject
    self.cameraNodeData[name].camera = cameraNode:Find(name):GetComponent(typeof(CS.Cinemachine.CinemachineVirtualCameraBase))
    if L_FormationConst.FormationCamTargetName[name] then
      self.cameraNodeData[name].targetObj = cameraNode:Find(L_FormationConst.FormationCamTargetName[name]).gameObject
    end
  end
  self.cameraDurationMap = {}
  local blenderSettingsHandle = C_LuaUtility.LoadBattleCinemachineBlenderSettingsConfig(camBlendPath)
  local blenderSettings = blenderSettingsHandle.config
  local customBlends = blenderSettings.m_CustomBlends
  for ii = 0, customBlends.Length - 1 do
    local blend = customBlends[ii]
    local fromName = blend.m_From
    local toName = blend.m_To
    local time = blend.m_Blend.BlendTime
    if fromName == anyCamName and toName ~= anyCamName then
      for _, name in pairs(L_FormationConst.FormationCamName) do
        self.cameraDurationMap[name] = self.cameraDurationMap[name] or {}
        self.cameraDurationMap[name][toName] = time
      end
    elseif toName == anyCamName and fromName ~= anyCamName then
      self.cameraDurationMap[fromName] = self.cameraDurationMap[fromName] or {}
      for _, name in pairs(L_FormationConst.FormationCamName) do
        self.cameraDurationMap[fromName][name] = time
      end
    elseif toName ~= anyCamName and fromName ~= anyCamName then
      self.cameraDurationMap[fromName] = self.cameraDurationMap[fromName] or {}
      self.cameraDurationMap[fromName][toName] = time
    end
  end
  C_LuaUtility.DestroyBattleCinemachineBlenderSettingsConfig(blenderSettingsHandle)
end

function this:refreshBlend()
  if self.cameraBlend then
    self.cameraBlend:SetActive(false)
    self.cameraBlend:SetActive(true)
  end
end

function this:destroy()
  for _, job in pairs(self.petTransMatJobs or {}) do
    co.stop(job)
  end
  table.clear(self.petTransMatJobs)
  self.petTransMatJobs = nil
  C_EntityManager.ClearUIHeroEntity()
  for i, v in pairs(self.loadingEntityId) do
    C_EntityManager.RemoveEntityWithEntityId(v)
  end
  self.loadingEntityId = nil
  for i, v in pairs(self.heroEntityCache) do
    if v then
      C_MJLog.LogInfo(string.format("编队UI角色entity销毁 entityId:%d", v.entityId), C_ELogModule.FormationUI)
      v:onDestroy()
      v = nil
    end
  end
  table.clear(self.heroEntityCache)
  self.heroEntityCache = nil
  for _, v in pairs(self.placePets or {}) do
    if v.entity then
      v.entity:onDestroy()
      v.entity = nil
    end
    if L_CommonUtil.isValid(v.obj) then
      C_PrefabManager:RecycleByLoader(v.obj)
    end
    v.obj = nil
  end
  for guid, obj in pairs(self.petCache or {}) do
    if L_CommonUtil.isValid(obj) then
      C_PrefabManager:RecycleByLoader(obj)
    end
  end
  table.clear(self.petCache)
  self.petCache = nil
  for i, v in pairs(self.placeHeroes) do
    if v.entity then
      C_MJLog.LogInfo(string.format("编队UI角色entity销毁 entityId:%d", v.entity.entityId), C_ELogModule.FormationUI)
      v.entity:setActive(false)
      v.entity:onDestroy()
      v.entity = nil
    end
  end
  table.clear(self.placeHeroes)
  self.placeHeroes = nil
  for i, v in pairs(self.heroPrefabIds) do
    C_PrefabManager:RecycleByLoader(v)
  end
  for i, v in pairs(self.petPrefabIds) do
    C_PrefabManager:RecycleByLoader(v)
  end
  if L_CommonUtil.isValid(self.formationScene) then
    C_GameObject.Destroy(self.formationScene)
  end
  self.formationScene = nil
  for _, go in pairs(self.focusEffect) do
    if L_CommonUtil.isValid(go) then
      C_GameObject.Destroy(go)
    end
  end
  table.clear(self.focusEffect)
  self.focusEffect = nil
  for _, v in pairs(self.placePets) do
    if L_CommonUtil.isValid(v.obj) then
      C_GameObject.Destroy(v.obj)
    end
    v.obj = nil
  end
  table.clear(self.placePets)
  self.placePets = nil
  for i, v in pairs(self.petFlashObj) do
    if L_CommonUtil.isValid(v) then
      L_ResPool:destroyGo(v)
    end
    self.petFlashObj[i] = nil
  end
  table.clear(self.petFlashObj)
  self.petFlashObj = nil
  self.cameraBlend = nil
  if self.heroLfuCache ~= nil then
    self.heroLfuCache:Clear()
  end
  self.heroLfuCache = nil
  self.heroEntityDicLfu = nil
  if self.petLfuCache ~= nil then
    self.petLfuCache:Clear()
  end
  self.petLfuCache = nil
  for _, go in pairs(self.navigationEffects) do
    if L_CommonUtil.isValid(go) then
      C_GameObject.Destroy(go)
    end
  end
end

return this
