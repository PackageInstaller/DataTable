local System = require("System.System")
local BEAddStateParent = require("Battle.DbgEngine.Effect.BEAddStateParent")
local bc = require("Battle.BattleConst")
local BEAddStateByFormula, Super = System.NewClass("BEAddStateByFormula", BEAddStateParent)

function BEAddStateByFormula:CalcStateLayerByDamgeFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealDmg(layer, target, false, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByHealFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealHeal(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByBlockFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealBlock(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerUltiEnergyFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealUltiEnergy(layer, target, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByPoisonFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealPoison(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByCounterattackFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealCounterattack(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByPowerFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealPower(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByTentaclePowerFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealTentaclePower(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByExhaustionFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealExhaustion(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByFateCutFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealFateCut(layer, target, nil, formulaSubType)
end

function BEAddStateByFormula:CalcStateLayerByCorrosionFormula(target, layer, formulaSubType)
  return self.cmdServer:GetRealCorrosion(layer, target, nil, formulaSubType)
end

local FORMULA_SKIP_CASTER_STATE_LAYER_PER = {
  UsePoisonFormula = true,
  UseCounterattackFormula = true,
  UsePowerFormula = true,
  UseTentacleFormula = true,
  UseExhaustionFormula = true,
  UseFateCutFormula = true,
  UseCorrosionFormula = true
}
local FORMULA_FUNC = {
  UseDmgFormula = BEAddStateByFormula.CalcStateLayerByDamgeFormula,
  UseHealFormula = BEAddStateByFormula.CalcStateLayerByHealFormula,
  UseBlockFormula = BEAddStateByFormula.CalcStateLayerByBlockFormula,
  UseUltiEneFormula = BEAddStateByFormula.CalcStateLayerUltiEnergyFormula,
  UsePoisonFormula = BEAddStateByFormula.CalcStateLayerByPoisonFormula,
  UseCounterattackFormula = BEAddStateByFormula.CalcStateLayerByCounterattackFormula,
  UsePowerFormula = BEAddStateByFormula.CalcStateLayerByPowerFormula,
  UseTentacleFormula = BEAddStateByFormula.CalcStateLayerByTentaclePowerFormula,
  UseExhaustionFormula = BEAddStateByFormula.CalcStateLayerByExhaustionFormula,
  UseFateCutFormula = BEAddStateByFormula.CalcStateLayerByFateCutFormula,
  UseCorrosionFormula = BEAddStateByFormula.CalcStateLayerByCorrosionFormula
}

function BEAddStateByFormula:DoEffect()
  Super.DoEffect(self)
  self.effectConfig.noDirectCmd = true
  local targets = self.targets
  local stateId = self.params[1]
  local formulaType = self.params[2]
  local formulaSubType = self.params[3] or bc.FormulaSubType.All
  local layer = math.ceil(self.params[4] or 1)
  local minLayer = self.params[5] or 0
  if not targets then
    return false
  end
  if layer <= 0 then
    return true
  end
  local n = 6
  local stateParams = {}
  if n <= #self.params then
    for i = n, #self.params do
      table.insert(stateParams, self.params[i])
    end
  end
  self.effectConfig.formulaType = formulaType
  self.effectConfig.skipCasterStateLayerPerAfterFormula = true == FORMULA_SKIP_CASTER_STATE_LAYER_PER[formulaType]
  for _, target in ipairs(targets) do
    local thisLayer = layer
    if formulaType and FORMULA_FUNC[formulaType] then
      thisLayer = FORMULA_FUNC[formulaType](self, target, thisLayer, formulaSubType)
    end
    self:AddState(target, stateId, thisLayer, stateParams, minLayer)
  end
  return true
end

return BEAddStateByFormula
