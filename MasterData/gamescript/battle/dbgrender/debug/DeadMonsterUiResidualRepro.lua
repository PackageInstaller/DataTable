local bg = require("Battle.DbgRender.BattleGlobal")
local bc = require("Battle.BattleConst")
local DataCenter = require("Data.DataCenter")
local BattleManager = require("Battle.BattleManager")
local Logger = require("Utility.Logger")
local EventMgr = require("Managers.EventManager.EventMgr")
local DeadMonsterUiResidualRepro = {}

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

local function IsStatusUiAlive(role)
  if not role or not role.statusUI then
    return false
  end
  return IsGoAlive(role.statusUI.uiRoot) or IsGoAlive(role.statusUI.uiNode)
end

local function FindFirstAliveMonsterRole()
  local scene = bg.battleScene
  if not scene or not scene.roleList then
    return nil
  end
  for _, role in ipairs(scene.roleList) do
    if role.camp == bc.BattleCamp.Camp2 and role.roleType == bc.RoleType.Monster then
      local model = not role.roleDataModel and bg.battleDataCenter and bg.battleDataCenter:GetRoleDataModel(role.uid)
      local hp = model and model:GetHp() or 0
      if hp > 0 then
        return role, model
      end
    end
  end
  return nil
end

local function SnapshotDeadTarget(uid)
  local scene = bg.battleScene
  local inRoleList = false
  local statusUiAlive = false
  local hp
  if scene and scene.roleList then
    for _, role in ipairs(scene.roleList) do
      if role.uid == uid then
        inRoleList = true
        statusUiAlive = IsStatusUiAlive(role)
        break
      end
    end
  end
  local model = bg.battleDataCenter and bg.battleDataCenter:GetRoleDataModel(uid)
  if model and model.GetHp then
    hp = model:GetHp()
  end
  return {
    uid = uid,
    inRoleList = inRoleList,
    statusUiAlive = statusUiAlive,
    hp = hp
  }
end

local function SimulateMonsterDiedDuringDisconnect(role, model)
  if model and model.SetProperty then
    model:SetProperty(bc.RoleProperty.hp, 0)
  end
  if role.realTimeHp ~= nil then
    role.realTimeHp = 0
  end
  if role.dead then
    role.dead.value = true
  end
  for _, awaker in ipairs(role.awakerList or {}) do
    if awaker.SetToDeadState then
      awaker:SetToDeadState()
    end
  end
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
    Logger.Error("[DeadMonsterUiResidualRepro] rd_RecoverBattle error", err)
  end
end

function DeadMonsterUiResidualRepro.Run(opts)
  opts = opts or {}
  local result = {ok = false, reproduced = false}
  local bm = BattleManager.Instance
  if not (bm and bm.battleRender) or not bg.battleScene then
    result.reason = "当前不在战斗中，请先进入一场 PvE 战斗再跑"
    Logger.Error("[DeadMonsterUiResidualRepro]", result.reason)
    return result
  end
  if bg.isPVP then
    result.reason = "本复现仅覆盖 PvE 同场重连路径，请在 PvE 战斗中执行"
    Logger.Error("[DeadMonsterUiResidualRepro]", result.reason)
    return result
  end
  local targetRole, targetModel = FindFirstAliveMonsterRole()
  if not targetRole then
    result.reason = "场上没有 HP>0 的小怪，请先打出至少一只活怪再跑"
    Logger.Error("[DeadMonsterUiResidualRepro]", result.reason)
    return result
  end
  local targetUid = targetRole.uid
  result.targetUid = targetUid
  result.targetTid = targetRole.tid
  result.before = SnapshotDeadTarget(targetUid)
  result.before.statusUiAlive = IsStatusUiAlive(targetRole)
  local removeRoleCalled = false
  local createStatusUiForDead = false
  local scene = bg.battleScene
  local oldRemoveRole = scene.RemoveRole
  local oldCreateAllRoleStatusUI = scene.CreateAllRoleStatusUI
  
  function scene:RemoveRole(roleUid, ...)
    if roleUid == targetUid then
      removeRoleCalled = true
    end
    return oldRemoveRole(self, roleUid, ...)
  end
  
  function scene:CreateAllRoleStatusUI(...)
    local ret = oldCreateAllRoleStatusUI(self, ...)
    local snap = SnapshotDeadTarget(targetUid)
    if snap.inRoleList and snap.statusUiAlive then
      createStatusUiForDead = true
    end
    return ret
  end
  
  local ok, err = xpcall(function()
    SimulateMonsterDiedDuringDisconnect(targetRole, targetModel)
    result.afterDeath = SnapshotDeadTarget(targetUid)
    result.afterDeath.statusUiAlive = IsStatusUiAlive(targetRole)
    SimulateInBattleRecover(result)
  end, debug.traceback)
  scene.RemoveRole = oldRemoveRole
  scene.CreateAllRoleStatusUI = oldCreateAllRoleStatusUI
  if ok then
  end
  result.runError = tostring(err)
  result.removeRoleCalled = removeRoleCalled
  result.createStatusUiForDead = createStatusUiForDead
  result.after = SnapshotDeadTarget(targetUid)
  result.reproduced = result.after.inRoleList and result.after.statusUiAlive
  result.ok = true
  if result.reproduced then
    result.reason = string.format("已复现：uid=%s 死怪仍在 roleList 且 statusUI 存活（RemoveRole=%s）", tostring(targetUid), tostring(removeRoleCalled))
  else
    result.reason = string.format("修复生效：uid=%s inRoleList=%s statusUiAlive=%s RemoveRole=%s", tostring(targetUid), tostring(result.after.inRoleList), tostring(result.after.statusUiAlive), tostring(removeRoleCalled))
  end
  Logger.Error("[DeadMonsterUiResidualRepro] " .. result.reason)
  return result
end

return DeadMonsterUiResidualRepro
