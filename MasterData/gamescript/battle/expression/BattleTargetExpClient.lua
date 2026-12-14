local BP = bc.BattleProperty
local BattleTargetExpClient, Super = System.NewClass("BattleTargetExpClient", BaseExpression)
local MaxAwakerUpgradeLevel

local function GetMaxAwakerUpgradeLevel()
  if MaxAwakerUpgradeLevel then
    return MaxAwakerUpgradeLevel
  end
  local max = 0
  for k in pairs(DT.AwakerUpgrade or {}) do
    if type(k) == "number" and k > max then
      max = k
    end
  end
  MaxAwakerUpgradeLevel = max
  return max
end

local function GetAwakerUpgradeCfg(level)
  if not level or level <= 0 then
    return nil
  end
  local cfg = DT.AwakerUpgrade[level]
  if cfg then
    return cfg
  end
  local maxLevel = GetMaxAwakerUpgradeLevel()
  if level > maxLevel and maxLevel > 0 then
    return DT.AwakerUpgrade[maxLevel]
  end
  return nil
end

function BattleTargetExpClient:ctor(cmdParser, targets)
  Super.ctor(self)
  self.targets = targets
  self.cmdParser = cmdParser
  self.memberValues = {}
  self.cmdFuncs = {}
  Super.InitGetter(self)
end

function BattleTargetExpClient:NormalizeTarget(target)
  if not target then
    return nil
  end
  if type(target) == "number" then
    return CopyAwakerDataUtils.GetBattleAwakerData(target) or AwakerDataUtils.GetAwakerData(target)
  end
  return target
end

function BattleTargetExpClient:GetTarget()
  local targets = rawget(self, "targets")
  return self:NormalizeTarget(targets[1])
end

function BattleTargetExpClient:GetTargetPropertyValue(target, propertyName)
  if not target or not propertyName then
    return 0
  end
  if target.GetProperty then
    return target:GetProperty(propertyName) or 0
  end
  if target.attrs then
    return target.attrs[propertyName] or 0
  end
  return 0
end

function BattleTargetExpClient:GetAttr(attrName)
  local target = self:GetTarget()
  if "TargetCmdOwner" == attrName then
    local cmdOwner = self:NormalizeTarget(target and target.awaker)
    if cmdOwner and self.cmdParser and self.cmdParser.GetAwaker then
      cmdOwner = self.cmdParser:GetAwaker(cmdOwner)
    end
    return BattleTargetExpClient(self.cmdParser, {cmdOwner})
  end
  if not target then
    return 0
  end
  if "TargetCount" == attrName then
    return #self.targets
  end
  if "ID" == attrName then
    return target.tid or target.awaker and target.awaker.tid or 0
  end
  if "School" == attrName then
    if not target.GetSchoolConfigId then
      if target.tid then
        local awakerCfg = DT.AwakerConfig[target.tid]
        if awakerCfg then
          return awakerCfg.School
        end
      end
      if SceneMgr.Instance and SceneMgr.Instance:IsInCopies() then
        local playerRole = bg.battleDataCenter:GetPlayerRoleDataModel(bc.BattleCamp.Camp1)
        return playerRole.schoolConfigId
      end
      return 0
    end
    return target:GetSchoolConfigId()
  end
  if "tentacle_dmg" == attrName and target.GetTentacleDmg then
    return target:GetTentacleDmg()
  end
  if "AtkForce" == attrName then
    local atk = self:GetTargetPropertyValue(target, BP.atk)
    local atkPer = self:GetTargetPropertyValue(target, BP.atk_per)
    return math.ceil(atk * (1 + atkPer / 100))
  end
  if "DefForce" == attrName then
    local def = self:GetTargetPropertyValue(target, BP.def)
    local defPer = self:GetTargetPropertyValue(target, BP.def_per)
    return math.ceil(def * (1 + defPer / 100))
  end
  return self:GetTargetPropertyValue(target, attrName)
end

function BattleTargetExpClient:GetBreakLevel()
  local target = self:GetTarget()
  if not target then
    return 0
  end
  local breakSkillLevel = BattleSkillUtils.GetBreakSkillLevel(target)
  return breakSkillLevel or 0
end

function BattleTargetExpClient:GetPotencyLevel()
  local target = self:GetTarget()
  if not target then
    return 0
  end
  local _, potencyLevel = BattleSkillUtils.GetBreakAndPotencyLevel(target)
  return potencyLevel or 0
end

function BattleTargetExpClient:__GetExistStateBaseLayer(stateId)
  local env = self.cmdParser and self.cmdParser.parserEnv
  local map = env and env.existStateLayerMap
  if map and nil ~= map[stateId] then
    return map[stateId]
  end
  return nil
end

function BattleTargetExpClient:GetStateLayer(stateId)
  local target = self:GetTarget()
  local layer = 0
  if target and type(target) == "table" then
    local isPlayer = target.IsRoleType and target:IsRoleType(bc.RoleType.Player) or target.roleType == bc.RoleType.Player
    if bg.battleScene then
      local stateList = bg.battleDataCenter.stateData:GetStateListByOwner(target.uid or 0)
      for _, state in ipairs(stateList) do
        if state.stateId == stateId then
          layer = state.layer or 0
          break
        end
      end
    elseif isPlayer then
      if target.GetStateLayer then
        layer = target:GetStateLayer(stateId)
      else
        layer = StateDataUtils.GetPlayerStateLayer(stateId)
      end
    elseif WorldStageManager.Instance:IsInStage() then
      if target.uid then
        layer = StateDataUtils.GetLayerByOwner(stateId, target.uid)
      else
        layer = StateDataUtils.GetLayer(stateId)
      end
    elseif target.uid then
      layer = StateDataUtils.GetLayerByOwner(stateId, target.uid)
    else
      layer = StateDataUtils.GetLayer(stateId)
    end
  end
  if not layer or layer <= 0 then
    local baseLayer = self:__GetExistStateBaseLayer(stateId)
    if nil ~= baseLayer then
      return baseLayer
    end
  end
  return layer or 0
end

function BattleTargetExpClient:GetStateParam(stateId, index)
  local target = self:GetTarget()
  if not target then
    return 0
  end
  if type(target) ~= "table" then
    return 0
  end
  local isPlayer = target.IsRoleType and target:IsRoleType(bc.RoleType.Player) or target.roleType == bc.RoleType.Player
  if bg.battleScene then
    local stateList = bg.battleDataCenter.stateData:GetStateListByOwner(target.uid or 0)
    for _, state in ipairs(stateList) do
      if state.stateId == stateId and state.layer then
        return state.stateParams[index] or 0
      end
    end
    return 0
  end
  if isPlayer then
    return StateDataUtils.GetPlayerStateParam(stateId, index)
  end
  if target.uid then
    return StateDataUtils.GetStateParamByOwner(stateId, index, target.uid)
  end
  for _, state in ipairs(DataCenter.stateData.stateList) do
    if state.stateId == stateId then
      return state.stateParams and state.stateParams[index] or 0
    end
  end
  return 0
end

function BattleTargetExpClient:GetAwakerSkillMultiplier()
  local target = self:GetTarget()
  if not target then
    return 0
  end
  local cfg = GetAwakerUpgradeCfg(target.level)
  return cfg and cfg.SkillMultiplier or 0
end

return BattleTargetExpClient
