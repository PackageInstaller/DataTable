using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class HaloComponent : TComponent
{
	private Unit _unit;

	private readonly List<int> _haloIds = new List<int>();

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as Unit;
	}

	protected override void OnDispose()
	{
		List<int> list = ListPool<int>.Get();
		try
		{
			list.AddRange(_haloIds);
			for (int i = 0; i < list.Count; i++)
			{
				RemoveHalo(list.get_Item(i));
			}
		}
		finally
		{
			ListPool<int>.Put(list);
		}
		_haloIds.Clear();
		_unit = null;
	}

	public int AddHalo(int sourceBuffGuid, ETargetRelation targetRelation, int targetBuffId, LFloat haloRadius)
	{
		int num = (_unit?.battle?.playCtrl?.haloCtrl)?.AddHalo(_unit, sourceBuffGuid, targetRelation, targetBuffId, haloRadius) ?? 0;
		if (num != 0)
		{
			_haloIds.Add(num);
		}
		return num;
	}

	public bool TryAddChildHalo(int sourceBuffGuid, ETargetRelation targetRelation, int targetBuffId, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4, out int mainHaloId, out int childHaloId)
	{
		mainHaloId = 0;
		childHaloId = 0;
		BattleHaloController battleHaloController = _unit?.battle?.playCtrl?.haloCtrl;
		if (battleHaloController == null)
		{
			return false;
		}
		for (int num = _haloIds.Count - 1; num >= 0; num--)
		{
			int num2 = _haloIds.get_Item(num);
			if (battleHaloController.TryGetHalo(num2, out var haloItem) && haloItem.sourceBuffGuid == sourceBuffGuid)
			{
				if (!battleHaloController.TryAddChildHalo(num2, targetRelation, targetBuffId, shapeType, param1, param2, param3, param4, out childHaloId))
				{
					return false;
				}
				mainHaloId = num2;
				return true;
			}
		}
		return false;
	}

	public void SetMainHalosAngleBySourceBuffId(int sourceBuffId, LFloat targetAngle)
	{
		if (sourceBuffId <= 0 || _unit == null || _unit.removed || _unit.IsDead(waitDead: true))
		{
			return;
		}
		Battle battle = _unit.battle;
		if (battle != null && battle.isDisposed)
		{
			return;
		}
		BattleHaloController battleHaloController = _unit.battle?.playCtrl?.haloCtrl;
		BuffComponent component = _unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (battleHaloController == null || component == null)
		{
			return;
		}
		for (int i = 0; i < _haloIds.Count; i++)
		{
			int mainHaloId = _haloIds.get_Item(i);
			if (battleHaloController.TryGetHalo(mainHaloId, out var haloItem) && component.TryGet(haloItem.sourceBuffGuid, out var buff) && buff.buffID == sourceBuffId)
			{
				battleHaloController.SetMainHaloAngle(mainHaloId, targetAngle);
			}
		}
	}

	public void RemoveHalo(int mainHaloId)
	{
		if (_haloIds.Remove(mainHaloId))
		{
			_unit?.battle?.playCtrl?.haloCtrl?.RemoveHalo(mainHaloId);
		}
	}

	public void RemoveChildHalo(int mainHaloId, int childHaloId)
	{
		if (_haloIds.Contains(mainHaloId))
		{
			_unit?.battle?.playCtrl?.haloCtrl?.RemoveChildHalo(mainHaloId, childHaloId);
		}
	}

	internal void ForgetHalo(int mainHaloId)
	{
		_haloIds.Remove(mainHaloId);
	}
}
