local System = require("System.System")
local BattleEffectServer = require("Battle.DbgEngine.Effect.BattleEffectServer")
local BETargetMarkTimeline, Super = System.NewClass("BETargetMarkTimeline", BattleEffectServer)

function BETargetMarkTimeline:ctor(battleEngine, effectConfig, effectArgs)
  Super.ctor(self, battleEngine, effectConfig, effectArgs)
end

function BETargetMarkTimeline:DoEffect()
  Super.DoEffect(self)
  local awakerTid = self.params and self.params[1]
  local skillId = self.params and self.params[2]
  if not awakerTid or not skillId then
    self.battleEngine.logger:WarningS("BETargetMarkTimeline params invalid {awakerTid} {skillId}", awakerTid, skillId)
    return false
  end
  local switchIdle = self.params[3] or 0
  local idleName = self.params[4]
  local caster = self.cmdServer and self.cmdServer:GetCaster()
  local camp = caster and caster.camp
  local awaker = self.battleEngine.roleMgr:GetAwakerByTid(awakerTid, camp)
  awaker = awaker or self.battleEngine.roleMgr:GetAwakerByTid(awakerTid)
  if not awaker then
    self.battleEngine.logger:WarningS("BETargetMarkTimeline awaker not found {awakerTid} {camp}", awakerTid, camp)
    return false
  end
  self.battleEngine.recordMgr:OnTargetMarkTimeline(awaker.uid, skillId, switchIdle, idleName)
  return true
end

return BETargetMarkTimeline
