local bg = require("Battle.DbgRender.BattleGlobal")
local bc = require("Battle.BattleConst")
local Logger = require("Utility.Logger")
local DeadMonsterUIRepro = {}
local TAG = "[DeadMonsterUIRepro]"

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

local function Log(fmt, ...)
  Logger.Error(TAG .. " " .. string.format(fmt, ...))
end

function DeadMonsterUIRepro.Run(onComplete)
  local result = {
    ok = false,
    reproduced = false,
    reason = ""
  }
  if not bg.battleScene or not bg.battleScene.roleList then
    result.reason = "当前不在战斗中，请先进入一场 PVE 战斗并击杀至少一个怪物"
    Log(result.reason)
    return result
  end
  local scene = bg.battleScene
  local roleMgr = bg.battleRender and bg.battleRender.roleMgr
  if not roleMgr or not roleMgr.InitAllMonster then
    result.reason = "找不到 PvERoleMgrClient，请确认是 PVE 战斗"
    Log(result.reason)
    return result
  end
  Log("===== 扫描 camp2 角色 =====")
  local deadMonsterUids = {}
  local monsterDataList = {}
  local deadCount = 0
  for _, role in ipairs(scene.roleList) do
    if role.camp == bc.BattleCamp.Camp2 then
      local hp = role.roleDataModel and role.roleDataModel:GetHp() or 0
      local dead = role.dead and role.dead.value or false
      Log("  uid=%s tid=%s hp=%s dead=%s", tostring(role.uid), tostring(role.tid), tostring(hp), tostring(dead))
      if hp <= 0 then
        deadCount = deadCount + 1
        table.insert(deadMonsterUids, role.uid)
        if role.config then
          table.insert(monsterDataList, role.config)
        end
      end
    end
  end
  if 0 == deadCount then
    result.reason = "当前没有已死亡的怪物（camp2），请先击杀至少一个怪物再运行"
    Log(result.reason)
    return result
  end
  Log("发现 %d 个死亡怪物，monsterDataList 共 %d 条", deadCount, #monsterDataList)
  Log("===== 调用 InitAllMonster（模拟重连）=====")
  roleMgr:InitAllMonster(monsterDataList)
  local afterUids = {}
  for _, role in ipairs(scene.roleList) do
    if role.camp == bc.BattleCamp.Camp2 then
      afterUids[role.uid] = true
    end
  end
  for _, uid in ipairs(deadMonsterUids) do
    local role = scene:GetRoleByUid(uid)
    if afterUids[uid] then
      Log("  死怪 uid=%s 仍在 roleList roleType=%s config.uid=%s", tostring(uid), tostring(role and role.roleType), tostring(role and role.config and role.config.uid))
    else
      Log("  死怪 uid=%s 已从 roleList 移除", tostring(uid))
    end
  end
  local recordMgr = bg.battleRender and bg.battleRender.recordMgr
  Log("===== 修改死怪 HP（三层同步）=====")
  for _, uid in ipairs(deadMonsterUids) do
    if recordMgr and recordMgr.realProperty and recordMgr.realProperty[uid] then
      local oldRec = recordMgr.realProperty[uid][bc.RoleProperty.hp]
      recordMgr.realProperty[uid][bc.RoleProperty.hp] = 1
      Log("  uid=%s recordMgr HP: %s → 1", tostring(uid), tostring(oldRec))
    end
    local role = scene:GetRoleByUid(uid)
    if role then
      local oldRT = role.realTimeHp
      role.realTimeHp = 1
      Log("  uid=%s realTimeHp: %s → 1", tostring(uid), tostring(oldRT))
      if role.roleDataModel then
        local oldDM = role.roleDataModel:GetHp()
        role.roleDataModel.properties[bc.RoleProperty.hp] = 1
        Log("  uid=%s dataModel HP: %s → 1", tostring(uid), tostring(oldDM))
      end
    end
  end
  Log("===== 调用 CreateAllRoleStatusUI（模拟重连 UI 重建）=====")
  scene:CreateAllRoleStatusUI()
  Log("===== CreateAllRoleStatusUI 后立即检查 =====")
  for _, uid in ipairs(deadMonsterUids) do
    local role = scene:GetRoleByUid(uid)
    if role then
      local hasStatusUI = role.statusUI ~= nil
      local uiRootAlive = hasStatusUI and IsGoAlive(role.statusUI.uiRoot) or false
      local hp = role.roleDataModel and role.roleDataModel:GetHp() or "nil"
      Log("  uid=%s statusUI=%s uiRoot=%s hp=%s roleType=%s dead=%s", tostring(uid), tostring(hasStatusUI), tostring(uiRootAlive), tostring(hp), tostring(role.roleType), tostring(role.dead and role.dead.value))
    else
      Log("  uid=%s role=nil（已从 roleList 移除）", tostring(uid))
    end
  end
  TimerManager.Instance:CreateTimer(0.5, 0, nil, function()
    Log("===== 0.5s 后检查结果 =====")
    local residualCount = 0
    for _, uid in ipairs(deadMonsterUids) do
      local role = scene:GetRoleByUid(uid)
      local uiAlive = false
      local detail = ""
      if role then
        local hasStatusUI = role.statusUI ~= nil
        if hasStatusUI then
          uiAlive = IsGoAlive(role.statusUI.uiRoot)
        end
        local hp = role.roleDataModel and role.roleDataModel:GetHp() or "nil"
        detail = string.format("statusUI=%s uiRoot=%s hp=%s dead=%s", tostring(hasStatusUI), tostring(uiAlive), tostring(hp), tostring(role.dead and role.dead.value))
        role.realTimeHp = 0
        if role.roleDataModel then
          role.roleDataModel.properties[bc.RoleProperty.hp] = 0
        end
      else
        detail = "role=nil"
      end
      if recordMgr and recordMgr.realProperty and recordMgr.realProperty[uid] then
        recordMgr.realProperty[uid][bc.RoleProperty.hp] = 0
      end
      if uiAlive then
        residualCount = residualCount + 1
        Log("★ UI 残留! uid=%s %s", tostring(uid), detail)
      else
        Log("  无残留 uid=%s %s", tostring(uid), detail)
      end
    end
    result.ok = true
    if residualCount > 0 then
      result.reproduced = true
      result.reason = string.format("已复现：%d 个死亡怪物中 %d 个血条 UI 残留（bug 未修复）", deadCount, residualCount)
    else
      result.reason = string.format("未复现：%d 个死亡怪物均无 UI 残留（bug 已修复）", deadCount)
    end
    Log("===== %s =====", result.reason)
    if onComplete then
      onComplete(result)
    end
  end)
  return result
end

return DeadMonsterUIRepro
