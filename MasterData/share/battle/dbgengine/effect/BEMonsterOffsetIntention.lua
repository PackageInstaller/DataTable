local System = require("System.System")
local BattleEffectServer = require("Battle.DbgEngine.Effect.BattleEffectServer")
local BEMonsterOffsetIntention, Super = System.NewClass("BEMonsterOffsetIntention", BattleEffectServer)

function BEMonsterOffsetIntention:ctor(battleEngine, effectConfig)
  Super.ctor(self, battleEngine, effectConfig)
end

function BEMonsterOffsetIntention:DoEffect()
  Super.DoEffect(self)
  local offset = self.params[1]
  if nil == offset then
    offset = 1
  end
  for _, target in ipairs(self.targets) do
    if target.monsterBehaviorComp then
      target.monsterBehaviorComp:OffsetIntention(offset)
    end
  end
  return true
end

return BEMonsterOffsetIntention
