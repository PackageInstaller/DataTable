using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Collision2D;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect : ITargetSelect, IReusableClass
{
	public delegate void CollisionQuery(ColliderPrefab prefab, LVector2 position, LFloat angle, List<IUnit> targets, Predicate<int> condition);

	public long guid;

	public List<IUnit> targets = new List<IUnit>(5);

	private Predicate<int> _condition;

	public LFloat centerRange = -LFloat.one;

	public LFloat selectRange = -LFloat.one;

	protected TargetSelectConfig config;

	public uint MaxStore => 5u;

	public bool inputSelect { get; set; }

	public virtual bool selectByUnit { get; }

	public virtual ETargetSelectType selectType { get; }

	public ETargetRelation targetRelation { get; set; } = ETargetRelation.Enemy;

	public IUnit self { get; set; }

	public virtual void OnReset()
	{
		targets.Clear();
		guid = 0L;
		targetRelation = ETargetRelation.Enemy;
		self = null;
		_condition = null;
		config = null;
		centerRange = -LFloat.one;
		selectRange = -LFloat.one;
		inputSelect = false;
	}

	public void Initialize(IUnit unit, TargetSelectConfig selectConfig)
	{
		Initialize(unit, selectConfig, selectConfig.customConfig);
	}

	public void Initialize(IUnit unit, TargetSelectConfig selectConfig, SkillCustomConfig customConfig)
	{
		config = selectConfig;
		guid = selectConfig.guid;
		self = unit;
		_condition = TargetCondition;
		targetRelation = (ETargetRelation)selectConfig.targetRelation;
		inputSelect = selectConfig.forceInput;
		OnInitialize(customConfig);
	}

	private bool TargetCondition(int unitGuid)
	{
		IUnit unit = null;
		foreach (IUnit unit2 in self.GetUnits(-1))
		{
			if (unit2.guid == unitGuid)
			{
				unit = unit2;
				break;
			}
		}
		if (unit == null || unit.unitType == EUnitType.Totem)
		{
			return false;
		}
		ETargetRelation eTargetRelation = BattleUtil.CheckRelation(self, unit);
		if ((targetRelation == ETargetRelation.None || (targetRelation & eTargetRelation) > ETargetRelation.None) && !TargetSelectUtil.ForbidSelectAction(unit))
		{
			return OnCondition(unit);
		}
		return false;
	}

	protected void CollisionCheck(ColliderPrefab prefab, LVector2 position, LFloat deg, List<IUnit> targets, CollisionQuery collision = null)
	{
		if (collision != null)
		{
			collision(prefab, position, deg, targets, _condition);
			return;
		}
		BattleCollisionController battleCollisionController = (self as Unit)?.battle?.playCtrl?.collisionCtrl;
		List<int> rAllUnitGuids = ListPool<int>.Get();
		int num = 0;
		try
		{
			if (battleCollisionController != null)
			{
				num = battleCollisionController.AddTempCollider(prefab, position, deg);
				if (num != 0)
				{
					battleCollisionController.CheckCollision(num, rAllUnitGuids, _condition);
				}
			}
			targets.RemoveAll((IUnit x) => !rAllUnitGuids.Contains(x.guid));
		}
		finally
		{
			if (num != 0)
			{
				battleCollisionController?.RemoveCollider(num);
			}
			ListPool<int>.Put(rAllUnitGuids);
		}
	}

	public virtual void TrySelect(SelectParam input, LVector2 selfPos, List<IUnit> outTargets, bool selectDead = false, CollisionQuery collision = null)
	{
		TargetSelectUtil.GetAllTargetsByRelation(self, targetRelation, outTargets, selectDead);
		OnFilter(input, selfPos, outTargets, collision);
	}

	public virtual void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> outTargets, CollisionQuery collision = null)
	{
	}

	public void Select(SelectParam input, bool selectDead)
	{
		targets.Clear();
		TrySelect(input, self.pos, targets, selectDead);
	}

	protected virtual void OnInitialize(IReadOnlyList<int> rTabConfig)
	{
	}

	protected virtual void OnInitialize(SkillCustomConfig customConfig)
	{
	}

	protected virtual bool OnCondition(IUnit rTarget)
	{
		return true;
	}

	public virtual void Free()
	{
		ClassPool.Put(this);
	}
}
