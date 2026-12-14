local System = require("System.System")
local BattleEffectServer = require("Battle.DbgEngine.Effect.BattleEffectServer")
local bc = require("Battle.BattleConst")
local BEChangeMonsterMiniIcon, Super = System.NewClass("BEChangeMonsterMiniIcon", BattleEffectServer)

function BEChangeMonsterMiniIcon:DoEffect()
  Super.DoEffect(self)
  local miniIcon = self.params and self.params[1]
  if not miniIcon or "" == miniIcon then
    self.battleEngine:Warn("BEChangeMonsterMiniIcon MiniIcon 参数为空")
    return false
  end
  for _, target in ipairs(self.targets) do
    if target:IsRoleType(bc.RoleType.Monster) then
      target:ChangeMiniIcon(miniIcon)
    end
  end
  return true
end

return BEChangeMonsterMiniIcon
