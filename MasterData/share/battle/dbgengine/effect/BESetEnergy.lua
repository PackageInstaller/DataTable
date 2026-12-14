local System = require("System.System")
local BattleEffectServer = require("Battle.DbgEngine.Effect.BattleEffectServer")
local bc = require("Battle.BattleConst")
local BESetEnergy, Super = System.NewClass("BESetEnergy", BattleEffectServer)

function BESetEnergy:ctor(battleEngine, effectConfig)
  Super.ctor(self, battleEngine, effectConfig)
end

function BESetEnergy:Dispose()
  Super.Dispose(self)
end

function BESetEnergy:DoEffect()
  Super.DoEffect(self)
  if not self.cmdServer then
    self.battleEngine:Warn("BESetEnergy cmdServer is nil")
    return true
  end
  local targetValue = self.params[1]
  if not targetValue then
    self.battleEngine:Warn("BESetEnergy missing params[1], effectType: ", self.effectConfig and self.effectConfig.effectType)
    return true
  end
  local casterCamp = self.cmdServer:GetCasterCamp()
  local value = math.ceil(targetValue)
  local player = self.battleEngine.roleMgr:GetPlayer(casterCamp)
  if not player then
    return true
  end
  local extraData = self:GetPropertyChangeSource(bc.PropertyChangeReason.AttrSet, value)
  player.property:SetPropertySilent(bc.BattleProperty.energy, value, extraData)
  return true
end

return BESetEnergy
