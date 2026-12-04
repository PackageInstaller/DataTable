using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class AIComponent : TComponent, IBehaviourSubject
{
	public bool active;

	public Unit unit;

	private bool _behaviorTreeActive;

	private BattleAIController mAICtrl => unit.battle.playCtrl.aiCtrl;

	private BattleAgent battleAgent => agent as BattleAgent;

	public IBehaviourAgent agent { get; set; }

	public bool isBehavTreeActive => _behaviorTreeActive;

	public void Initialize(bool defaultActive, string btPath)
	{
		active = defaultActive;
		if (!string.IsNullOrEmpty(btPath))
		{
			mAICtrl.aiMgr.AddAgent<BattleAgent>(this, "Battle/" + btPath);
		}
	}

	protected override void OnDispose()
	{
		if (agent != null)
		{
			mAICtrl.aiMgr.RemoveAgentFrom(this);
		}
	}

	public BattleSkillPOD GetAIInput(List<LVector2Int> path, int skillID = 0)
	{
		List<int> list = ListPool<int>.Get();
		_behaviorTreeActive = true;
		int orderSkill = this.unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).GetOrderSkill(this.unit.battle.playCtrl.realRound);
		if (skillID > 0)
		{
			list.Add(skillID);
		}
		else if (orderSkill > 0)
		{
			list.Add(orderSkill);
		}
		else if (battleAgent != null)
		{
			battleAgent.btexec();
			Dictionary<int, int> rPriorityDict = battleAgent.skillPriority;
			foreach (KeyValuePair<int, int> item in rPriorityDict)
			{
				list.Add(item.Key);
			}
			list.Sort((int x, int y) => -rPriorityDict.get_Item(x).CompareTo(rPriorityDict.get_Item(y)));
			battleAgent.Clear();
		}
		_behaviorTreeActive = false;
		LVector2 pos = this.unit.pos;
		CheckAI(pos, list, out var skillID2, out var targetGuid, out var executePos, out var moveTarget, path);
		ListPool<int>.Put(list);
		Unit unit = this.unit.battle.playCtrl.unitCtrl.GetUnit(targetGuid);
		LVector2 pos2 = LVector2.zero;
		if (unit != null)
		{
			pos2 = unit.pos - moveTarget;
		}
		return new BattleSkillPOD
		{
			skillId = skillID2,
			unitId = this.unit.guid,
			pos = moveTarget.ToPOD(),
			targetId = targetGuid,
			targetAspect = pos2.ToPOD(),
			targetPos = executePos.ToPOD()
		};
	}

	private void CheckAI(LVector2 moveStartPos, List<int> skillList, out int skillID, out int targetGuid, out LVector2 executePos, out LVector2 moveTarget, List<LVector2Int> path)
	{
		List<Skill> list = ListPool<Skill>.Get();
		SkillComponent component = unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent);
		if (skillList.Count > 0)
		{
			for (int i = 0; i < skillList.Count; i++)
			{
				if (component.TryGetSkill(skillList.get_Item(i), out var skill) && skill.activeSkill && skill.CanUsed())
				{
					list.Add(skill);
				}
			}
		}
		else
		{
			for (int j = 0; j < component.skills.Count; j++)
			{
				Skill skill2 = component.skills.get_Item(j);
				if (skill2.activeSkill && skill2.CanUsed() && skill2.config.SkillSlotPriiority >= 0 && !skill2.config.Passive)
				{
					list.Add(skill2);
				}
			}
			list.Sort((Skill x, Skill y) => -x.config.SkillSlotPriiority.CompareTo(y.config.SkillSlotPriiority));
		}
		List<int> list2 = ListPool<int>.Get();
		try
		{
			BattleMapController mapCtrl = unit.battle.playCtrl.mapCtrl;
			skillID = (targetGuid = 0);
			executePos = unit.pos;
			LVector2 lVector;
			if (path.Count <= 0)
			{
				lVector = unit.pos;
			}
			else
			{
				int index = path.Count - 1;
				lVector = mapCtrl.MapToWorldPos(path.get_Item(index));
			}
			moveTarget = lVector;
			if (list.Count == 0)
			{
				return;
			}
			foreach (Skill item in list)
			{
				list2.Add(item.skillID);
			}
			LFloat maxMove = unit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Get(EAttributeType.MoveRange) / LFloat.thousand;
			BattleAIUtil.CheckAI(unit, moveStartPos, list2, maxMove, mapCtrl.Map, mapCtrl.startPos, path, out var result);
			skillID = result.skillId;
			targetGuid = result.targetId;
			executePos = result.targetPosition;
			moveTarget = result.moveTarget;
		}
		finally
		{
			ListPool<int>.Put(list2);
			ListPool<Skill>.Put(list);
		}
	}

	public void TryAIMove(LVector2 target, out LVector2 moveTarget, List<LVector2Int> path)
	{
		LFloat maxStartDistance = unit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Get(EAttributeType.MoveRange) / LFloat.thousand;
		LVector2 lVector = (moveTarget = unit.pos);
		BattleMapController mapCtrl = unit.battle.playCtrl.mapCtrl;
		mapCtrl.FindPath(lVector, target, unit.radius, unit.guid, path, maxStartDistance, 0);
		if (path.Count <= 0)
		{
			path.Add(mapCtrl.WorldToMapPos(lVector));
		}
		int index = path.Count - 1;
		moveTarget = mapCtrl.MapToWorldPos(path.get_Item(index));
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as Unit;
	}
}
