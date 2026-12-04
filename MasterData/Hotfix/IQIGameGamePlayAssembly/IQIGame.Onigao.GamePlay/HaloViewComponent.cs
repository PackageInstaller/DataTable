using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HaloViewComponent : TComponent
{
	private UnitView _unit;

	private readonly List<int> _haloIds = new List<int>();

	private LVector2 _lastPosition;

	public bool hasHalo => _haloIds.Count > 0;

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as UnitView;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_unit == null || _unit.disposed || !hasHalo)
		{
			return;
		}
		BattleRenderHaloController battleRenderHaloController = Singleton<BattleManager>.Instance?.ctrl?.haloCtrl;
		if (battleRenderHaloController == null)
		{
			return;
		}
		LVector2 collisionPosition = BattleRenderHaloController.GetCollisionPosition(_unit);
		if (_lastPosition != collisionPosition)
		{
			_lastPosition = collisionPosition;
			battleRenderHaloController.MarkDirty();
		}
		if (deltaTime <= 0f || _unit.IsDead())
		{
			return;
		}
		BuffViewComponent component = _unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < _haloIds.Count; i++)
		{
			if (battleRenderHaloController.TryGetHalo(_haloIds.get_Item(i), out var haloItem) && haloItem.rotateDirty && component.TryGet(haloItem.sourceBuffGuid, out var view))
			{
				Quaternion quaternion = Quaternion.Lerp(view.effectRotation, haloItem.rotation, 0.1f);
				if (Quaternion.Angle(quaternion, haloItem.rotation) < 0.01f)
				{
					quaternion = haloItem.rotation;
					haloItem.rotateDirty = false;
				}
				component.SetEffectRotation(haloItem.sourceBuffGuid, quaternion);
			}
		}
	}

	public int AddHalo(int id, ETargetRelation targetRelation, int targetBuffId, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4, int sourceBuffGuid = 0)
	{
		int num = (Singleton<BattleManager>.Instance?.ctrl?.haloCtrl)?.AddHalo(_unit, id, sourceBuffGuid, targetRelation, targetBuffId, shapeType, param1, param2, param3, param4) ?? 0;
		if (num != 0 && !_haloIds.Contains(num))
		{
			_haloIds.Add(num);
		}
		return num;
	}

	public bool AddChildHalo(int parentHaloId, int childHaloId, ETargetRelation targetRelation, int targetBuffId, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4)
	{
		if (_haloIds.Contains(parentHaloId))
		{
			return Singleton<BattleManager>.Instance?.ctrl?.haloCtrl?.AddChildHalo(parentHaloId, childHaloId, targetRelation, targetBuffId, shapeType, param1, param2, param3, param4) == true;
		}
		return false;
	}

	public bool SetMainHaloAngle(int haloId, LFloat targetAngle)
	{
		if (_haloIds.Contains(haloId))
		{
			return Singleton<BattleManager>.Instance?.ctrl?.haloCtrl?.SetMainHaloAngle(haloId, targetAngle) == true;
		}
		return false;
	}

	public void RemoveHalo(int mainHaloId)
	{
		if (_haloIds.Remove(mainHaloId))
		{
			Singleton<BattleManager>.Instance?.ctrl?.haloCtrl?.RemoveHalo(mainHaloId);
		}
	}

	public void RemoveChildHalo(int mainHaloId, int childHaloId)
	{
		if (_haloIds.Contains(mainHaloId))
		{
			Singleton<BattleManager>.Instance?.ctrl?.haloCtrl?.RemoveChildHalo(mainHaloId, childHaloId);
		}
	}

	public void OnDead(bool fakeDead)
	{
		if (fakeDead)
		{
			BattleRenderHaloController battleRenderHaloController = Singleton<BattleManager>.Instance?.ctrl?.haloCtrl;
			for (int i = 0; i < _haloIds.Count; i++)
			{
				battleRenderHaloController?.SetHaloActive(_haloIds.get_Item(i), active: false);
			}
		}
		else
		{
			ClearHalos();
		}
	}

	internal void ForgetHalo(int mainHaloId)
	{
		_haloIds.Remove(mainHaloId);
	}

	private void ClearHalos()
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
	}

	protected override void OnDispose()
	{
		ClearHalos();
		_lastPosition = LVector2.zero;
		_unit = null;
	}
}
