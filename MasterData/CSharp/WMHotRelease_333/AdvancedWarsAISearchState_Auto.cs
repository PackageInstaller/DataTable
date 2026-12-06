using System.Collections.Generic;
using System.Linq;

public class AdvancedWarsAISearchState_Auto : EnemyBaseAISearchState
{
	public string[] gridEffectNames = new string[3]
	{
		GridEffect.DX84,
		GridEffect.DX85,
		GridEffect.DX86
	};

	private Dictionary<string, List<BaseUnitCtrl>> _canAttackEnemysDic = new Dictionary<string, List<BaseUnitCtrl>>();

	private List<BaseUnitCtrl> _skillFilterTargets = new List<BaseUnitCtrl>();

	private bool _isSkillAttack;

	private bool _isRepareType;

	private int[] _cannotNormalAttackArr = new int[1] { 1142 };

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		_canAttackEnemysDic.Clear();
		_isRepareType = LogicCache.DicAdvancedWarsAttackConfig.get_Item((int)_unit.model.ArmySoldier).get_Item("attack_enemy") == "1";
		List<BaseUnitCtrl> list = ((!_isRepareType) ? UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce) : UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true));
		string[] array = gridEffectNames;
		foreach (string key in array)
		{
			_canAttackEnemysDic.Add(key, new List<BaseUnitCtrl>());
		}
		foreach (BaseUnitCtrl item in list)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(item.model.pos);
			string[] array2 = gridEffectNames;
			foreach (string text in array2)
			{
				if (byPos.data.HasEffect(text))
				{
					_canAttackEnemysDic.get_Item(text).Add(item);
				}
			}
		}
		_isSkillAttack = true;
		if (TryIssueSkill())
		{
			return;
		}
		_isSkillAttack = false;
		BaseUnitCtrl firstAttackTarget = GetFirstAttackTarget(_canAttackEnemysDic, _unit.model.ArmySoldier);
		if (firstAttackTarget != null && _unit.model.ArmySoldier != ArmySoldier.AirBomber && !_cannotNormalAttackArr.Contains(_unit.model.cardId))
		{
			if (_isRepareType)
			{
				AIEventParam.SetRepairPerformProcessParam(_unit, firstAttackTarget);
			}
			else
			{
				AIEventParam.SetAttackPerformProcessParam(_unit, firstAttackTarget);
			}
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
	}

	private BaseUnitCtrl GetPriorityTarget(Dictionary<string, List<BaseUnitCtrl>> canAttackEnemysDic, List<List<string>> linePriorities, List<List<ArmyType>> armyTypePriorities)
	{
		foreach (List<string> linePriority in linePriorities)
		{
			List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
			foreach (string item in linePriority)
			{
				if (canAttackEnemysDic.ContainsKey(item))
				{
					list.AddRange(canAttackEnemysDic.get_Item(item));
				}
			}
			foreach (List<ArmyType> armyTypePriority in armyTypePriorities)
			{
				List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
				foreach (BaseUnitCtrl item2 in list)
				{
					if ((!_isRepareType || (int)item2.model.Hp < (int)item2.model.MaxHp || (int)item2.model.Armor < (int)item2.model.MaxArmor) && item2.model.ArmyTypes.Intersect(armyTypePriority).Any() && (_skillFilterTargets.Contains(item2) || !_isSkillAttack))
					{
						list2.Add(item2);
					}
				}
				if (list2.Count > 0)
				{
					return GetLowestHPTarget(list2);
				}
			}
		}
		return null;
	}

	private BaseUnitCtrl GetFirstAttackTarget(Dictionary<string, List<BaseUnitCtrl>> canAttackEnemysDic, ArmySoldier armySoldier)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAdvancedWarsAttackConfig.get_Item((int)armySoldier);
		if (readOnlyDictionary == null || readOnlyDictionary.get_Item("line_priorities") == string.Empty || readOnlyDictionary.get_Item("armytype_priorities") == string.Empty)
		{
			return null;
		}
		List<List<string>> list = new List<List<string>>();
		List<List<ArmyType>> list2 = new List<List<ArmyType>>();
		string[] array = readOnlyDictionary.get_Item("line_priorities").Split('#');
		foreach (string text in array)
		{
			List<string> list3 = new List<string>();
			string[] array2 = text.Split(';');
			foreach (string item in array2)
			{
				list3.Add(item);
			}
			list.Add(list3);
		}
		string[] array3 = readOnlyDictionary.get_Item("armytype_priorities").Split('#');
		foreach (string text2 in array3)
		{
			List<ArmyType> list4 = new List<ArmyType>();
			string[] array4 = text2.Split(';');
			foreach (string s in array4)
			{
				list4.Add((ArmyType)int.Parse(s));
			}
			list2.Add(list4);
		}
		return GetPriorityTarget(canAttackEnemysDic, list, list2);
	}

	private BaseUnitCtrl GetLowestHPTarget(List<BaseUnitCtrl> targets)
	{
		BaseUnitCtrl result = null;
		int num = int.MaxValue;
		foreach (BaseUnitCtrl target in targets)
		{
			if ((int)target.model.Hp < num)
			{
				num = target.model.Hp;
				result = target;
			}
		}
		return result;
	}

	public override bool TryIssueSkill(bool checkMoveUseSkill = true)
	{
		List<SkillInfo> allSkillsReadyToIssue = GetAllSkillsReadyToIssue();
		for (int i = 0; i < allSkillsReadyToIssue.Count; i++)
		{
			if (TryIssueOneSkill(allSkillsReadyToIssue.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	protected bool TryIssueOneSkill(SkillInfo skillInfo)
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
		if (activeSkill.SkillDisabled || SkillLogicHelper.GetSKillCD(activeSkill) > 0)
		{
			return false;
		}
		PreGetSkillTargets(skillInfo, _unit.model.pos);
		if (skillInfo.skBase.IsGrids)
		{
			return false;
		}
		_skillFilterTargets.Clear();
		foreach (List<BaseUnitCtrl> value in _canAttackEnemysDic.Values)
		{
			_skillFilterTargets.AddRange(value);
		}
		_skillFilterTargets = SkillTargetsHelper.FilterOutArmiesInConfig(_unit.model, _skillFilterTargets, skillInfo.skBase.SkillTargets);
		SkillRangeType skillRangeType = skillInfo.skBase.SkillRangeType;
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		switch (skillRangeType)
		{
		case SkillRangeType.Single:
		{
			BaseUnitCtrl firstAttackTarget = GetFirstAttackTarget(_canAttackEnemysDic, _unit.model.ArmySoldier);
			if (firstAttackTarget != null)
			{
				list.Add(firstAttackTarget);
			}
			break;
		}
		case SkillRangeType.Field:
			list.AddRange(_skillFilterTargets);
			break;
		case SkillRangeType.Self:
			list.Add(_unit);
			break;
		}
		if (list.Count > 0)
		{
			if (!CheckExtraIssueCondition(skillInfo, list))
			{
				return false;
			}
			_unit.SetPosTeleportEnd();
			AIEventParam.SetIssuePerformProcessParam(_unit, list, skillInfo);
			return true;
		}
		return false;
	}

	private bool CheckExtraIssueCondition(SkillInfo skillInfo, List<BaseUnitCtrl> accackTargets)
	{
		bool result = true;
		if (skillInfo.skBase.SkillType == SkillType.Recover)
		{
			result = false;
			foreach (BaseUnitCtrl accackTarget in accackTargets)
			{
				if ((int)accackTarget.model.Hp < (int)accackTarget.model.MaxHp || (int)accackTarget.model.Armor < (int)accackTarget.model.MaxArmor)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	protected List<SkillInfo> GetAllSkillsReadyToIssue()
	{
		List<SkillInfo> list = new List<SkillInfo>();
		list.AddRange(_unit.model.ActiveSkill);
		return list;
	}
}
