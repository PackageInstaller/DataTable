local bg = require("Battle.DbgRender.BattleGlobal")
local bc = require("Battle.BattleConst")
local DataCenter = require("Data.DataCenter")
local BattleManager = require("Battle.BattleManager")
local Logger = require("Utility.Logger")
local EventMgr = require("Managers.EventManager.EventMgr")
local UIManager = require("Managers.UI.UIManager")
local Urls = require("Managers.UI.Urls")
local InBattleReconnectRepro = {}

local function IsGoAlive(go)
  if IsNil then
    return not IsNil(go)
  end
  if nil == go then
    return false
  end
  local ok, name = pcall(function()
    return go.name
  end)
  return ok and nil ~= name
end

local function SnapshotRoles()
  local roles = {}
  local aliveModels = 0
  local scene = bg.battleScene
  if not scene or not scene.roleList then
    return {
      roles = roles,
      aliveModels = 0,
      roleCount = 0
    }
  end
  for _, role in ipairs(scene.roleList) do
    local awakers = {}
    for _, awaker in ipairs(role.awakerList or {}) do
      local rootAlive = IsGoAlive(awaker.rootNode)
      if rootAlive then
        aliveModels = aliveModels + 1
      end
      local active = false
      if rootAlive then
        local ok, v = pcall(function()
          return awaker.rootNode.activeInHierarchy
        end)
        active = ok and v or false
      end
      table.insert(awakers, {
        uid = awaker.uid,
        tid = awaker.tid,
        rootAlive = rootAlive,
        rootActive = active
      })
    end
    local statusUiAlive = false
    if role.statusUI then
      statusUiAlive = IsGoAlive(role.statusUI.uiRoot) or IsGoAlive(role.statusUI.uiNode)
    end
    table.insert(roles, {
      uid = role.uid,
      tid = role.tid,
      camp = role.camp,
      roleType = role.roleType,
      statusUiAlive = statusUiAlive,
      awakers = awakers
    })
  end
  return {
    roles = roles,
    aliveModels = aliveModels,
    roleCount = #roles
  }
end

local function DestroyAllRoleModels()
  local scene = bg.battleScene
  if not scene or not scene.roleList then
    return 0
  end
  local n = 0
  for _, role in ipairs(scene.roleList) do
    for _, awaker in ipairs(role.awakerList or {}) do
      if IsGoAlive(awaker.rootNode) then
        CS.UnityEngine.GameObject.DestroyImmediate(awaker.rootNode)
        n = n + 1
      end
    end
  end
  return n
end

local function TryBuildRecoverMsg()
  local battleData = bg.battleData or {}
  local dc = bg.battleDataCenter
  local roleDataList = {}
  local monsterDataList = {}
  if dc and dc.roleDataModelMap then
    for _, model in pairs(dc.roleDataModelMap) do
      local packed = {
        uid = model.uid,
        tid = model.tid,
        camp = model.camp,
        roleType = model.roleType,
        battleFieldPos = model.battleFieldPos,
        level = model.level,
        properties = model.properties,
        awakerDataList = model.awakerDataList,
        oceanModel = model.oceanModel,
        schoolMap = model.schoolMap,
        curSkin = model.curSkin
      }
      if model.roleType == bc.RoleType.Monster then
        table.insert(monsterDataList, packed)
      else
        table.insert(roleDataList, packed)
      end
    end
  end
  if 0 == #roleDataList then
    table.insert(roleDataList, {
      uid = 0,
      tid = 0,
      camp = 1,
      roleType = 1,
      properties = {}
    })
  end
  return {
    battleUuid = battleData.battleUuid,
    battleUid = battleData.battleUid or battleData.battleUuid,
    roleDataList = roleDataList,
    monsterDataList = monsterDataList,
    cardDataList = {},
    relicDataList = {},
    stateDataList = {},
    boutDataList = {},
    lives = bg.battleRender and bg.battleRender.lives or 0,
    camp = dc and dc.GetMyCamp and dc:GetMyCamp() or 1,
    gender = dc and dc.gender,
    playerName = dc and dc.playerName
  }
end

local function SimulateInBattleRecover(result)
  local battleRender = bg.battleRender
  local msgData = TryBuildRecoverMsg()
  DataCenter.barrierData.InBattle = true
  if not bg.isPVP and EventMgr.Instance.SkipEntranceAniEvent then
    EventMgr.Instance.SkipEntranceAniEvent:Dispatch()
  end
  local ok, err = xpcall(function()
    battleRender:rd_RecoverBattle(msgData)
  end, debug.traceback)
  if not ok then
    result.recoverError = tostring(err)
    Logger.Error("[InBattleReconnectRepro] rd_RecoverBattle error", err)
    if bg.isPVE and Urls.DbgBattlePanel then
      pcall(function()
        UIManager.Instance:Reopen(Urls.DbgBattlePanel)
      end)
    end
    if bg.battleScene and bg.battleScene.OnBattleRecover then
      pcall(function()
        bg.battleScene:OnBattleRecover()
      end)
    end
  end
end

local function SimulateDuplicateEnterBattle(result)
  local bm = BattleManager.Instance
  local battleRenderBefore = bm.battleRender
  local ok, err = xpcall(function()
    bm:EnterBattle(bg.battleData, true)
  end, debug.traceback)
  if ok then
  end
  result.duplicateEnterError = tostring(err)
  result.battleRenderUnchanged = nil ~= battleRenderBefore and bm.battleRender == battleRenderBefore
end

function InBattleReconnectRepro.Run(opts)
  opts = opts or {}
  local destroyModels = opts.destroyModels
  if nil == destroyModels then
    destroyModels = true
  end
  local result = {
    ok = false,
    reproduced = false,
    destroyModels = destroyModels
  }
  local bm = BattleManager.Instance
  if not (bm and bm.battleRender) or not bg.battleScene then
    result.reason = "当前不在战斗中，请先进入一场战斗再跑"
    Logger.Error("[InBattleReconnectRepro]", result.reason)
    return result
  end
  result.inBattle = DataCenter.barrierData and DataCenter.barrierData.InBattle or false
  result.battleTid = bg.battleData and bg.battleData.battleTid
  result.battleUuid = not bg.battleData or bg.battleData.battleUuid or bg.battleData.battleUid
  result.before = SnapshotRoles()
  local initAllRoleCalled = false
  local createRoleCalled = false
  local duplicateEnterHit = false
  local roleMgr = bm.battleRender.roleMgr
  local scene = bg.battleScene
  local oldInitAllRole = roleMgr and roleMgr.InitAllRole
  local oldCreaterRole = scene.CreaterRole
  local oldLoggerError = Logger.Error
  if oldInitAllRole then
    function roleMgr:InitAllRole(...)
      initAllRoleCalled = true
      
      return oldInitAllRole(self, ...)
    end
  end
  
  function scene:CreaterRole(...)
    createRoleCalled = true
    return oldCreaterRole(self, ...)
  end
  
  function Logger.Error(...)
    local n = select("#", ...)
    for i = 1, n do
      if tostring(select(i, ...)):find("重复进入战斗", 1, true) then
        duplicateEnterHit = true
      end
    end
    return oldLoggerError(...)
  end
  
  local destroyed = 0
  local ok, err = xpcall(function()
    if destroyModels then
      destroyed = DestroyAllRoleModels()
    end
    SimulateInBattleRecover(result)
    SimulateDuplicateEnterBattle(result)
  end, debug.traceback)
  roleMgr.InitAllRole = oldInitAllRole
  scene.CreaterRole = oldCreaterRole
  Logger.Error = oldLoggerError
  if ok then
  end
  result.runError = tostring(err)
  result.destroyedCount = destroyed
  result.initAllRoleCalled = initAllRoleCalled
  result.createRoleCalled = createRoleCalled
  result.duplicateEnterHit = duplicateEnterHit
  result.after = SnapshotRoles()
  local modelsMissing = 0 == result.after.aliveModels
  local notRebuilt = not initAllRoleCalled and not createRoleCalled
  result.reproduced = modelsMissing and notRebuilt and duplicateEnterHit
  result.ok = true
  if result.reproduced then
    result.reason = string.format("已复现：模型存活 %s→%s，InitAllRole=%s CreaterRole=%s 重复进入战斗=%s", tostring(result.before.aliveModels), tostring(result.after.aliveModels), tostring(initAllRoleCalled), tostring(createRoleCalled), tostring(duplicateEnterHit))
  else
    result.reason = string.format("未打出完整症状：模型存活 %s→%s，InitAllRole=%s CreaterRole=%s 重复进入战斗=%s", tostring(result.before.aliveModels), tostring(result.after.aliveModels), tostring(initAllRoleCalled), tostring(createRoleCalled), tostring(duplicateEnterHit))
  end
  Logger.Error("[InBattleReconnectRepro] " .. result.reason)
  return result
end

return InBattleReconnectRepro
