using BProto.V.Combat;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdAttack : DCombatCmd
{
	public SkillAction skillAction;

	public DCombater target;

	public Collider targetHitBody;

	public Vector3 refDir;

	private bool _executed;

	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Attack;

	protected override int Priority => 2;

	public override bool ComparePriority(DCombatCmd cmd)
	{
		if (cmd.Type == DCombatDefine.Cmd.Attack)
		{
			DCombatCmdAttack dCombatCmdAttack = cmd as DCombatCmdAttack;
			if (skillAction.Owner.Data.type == 3 && dCombatCmdAttack.skillAction.Owner.Data.type == 1)
			{
				return true;
			}
			return skillAction.Data.priority > dCombatCmdAttack.skillAction.Data.priority;
		}
		return base.ComparePriority(cmd);
	}

	public override void Parse(CombatAction protoAction)
	{
		skillAction = _core.Self.FindSkillAction(protoAction.Attack.SkillActionId);
		target = Singleton<DCombatManager>.Get().GetValidCombater(protoAction.Attack.Target);
		if (target != null)
		{
			targetHitBody = target.BindChar.ActiveModel.CachedTrans.Find(protoAction.Attack.HitBoxPath).GetComponent<Collider>();
		}
		refDir = ProtoToVector3(protoAction.Attack.RefDir);
	}

	public override CombatAction Produce()
	{
		CombatAction combatAction = new CombatAction
		{
			RemoteSerial = _core.BindChar.RemoteSerial,
			CmdType = CombatCmdType.Attack,
			Attack = new CombatCmdAttack()
		};
		combatAction.Attack.SkillActionId = skillAction.Data.ID;
		if (target != null)
		{
			combatAction.Attack.Target = target.BindChar.RemoteSerial;
			combatAction.Attack.HitBoxPath = Misc.FindTransformPath(target.BindChar.ActiveModel.CachedTrans, targetHitBody.transform);
		}
		combatAction.Attack.RefDir = Vector3ToProto(refDir);
		return combatAction;
	}

	public override void Exec()
	{
		DCombater self = Core.Self;
		if (self == null || !self.CheckSkillState(skillAction) || !self.CanAttack(skillAction))
		{
			return;
		}
		_executed = true;
		Core.attackParams.nextSkillAction = skillAction;
		Core.attackParams.target = target;
		Core.attackParams.targetHitBody = targetHitBody;
		Core.attackParams.refDir = refDir;
		self.SetState(DCombatDefine.State.Attack);
		if (skillAction == null || skillAction.Data == null || skillAction.Owner == null || skillAction.Owner.Data == null)
		{
			return;
		}
		self.CheckSkillAux(21, self, target, new long[1] { skillAction.Data.ID }, null, skillAction.Owner.Data.alias);
		DCombatTeam team = self.Team;
		if (team == null)
		{
			return;
		}
		foreach (DCombater item in team.GetAllAliveStandingCombater())
		{
			int type = skillAction.Owner.Data.type;
			if (item != self)
			{
				item.CheckSkillAux(36, self, target, new long[1] { type });
			}
			item.CheckSkillAux(44, self, target, new long[1] { type }, null, skillAction.Owner.Data.alias);
		}
	}

	public override void Dispose()
	{
		if (State == DCombatDefine.CmdState.Exec && !_executed)
		{
			Core.Self.UnlockSkillPoint(skillAction);
		}
		_executed = false;
		base.Dispose();
	}
}
