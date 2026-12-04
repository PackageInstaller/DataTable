using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Collision2D;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BattleHaloController : TController
{
	private BattlePlayController _playCtrl;

	private readonly Dictionary<int, BattleHaloItem> _haloItems = new Dictionary<int, BattleHaloItem>();

	private readonly List<int> _mainHaloIds = new List<int>();

	private int _createHaloId;

	private bool _disposing;

	private readonly HashSet<(int targetGuid, int haloGuid, int buffGuid)> _activeBuffGuids = new HashSet<(int, int, int)>();

	private bool _dirty;

	public void Initialize(BattlePlayController playCtrl)
	{
		_playCtrl = playCtrl;
	}

	public void SetDirty()
	{
		if (!_disposing)
		{
			_dirty = true;
		}
	}

	public bool TryGetHalo(int mainHaloId, out BattleHaloItem haloItem)
	{
		return _haloItems.TryGetValue(mainHaloId, out haloItem);
	}

	public int AddHalo(Unit holder, int sourceBuffGuid, ETargetRelation targetRelation, int targetBuffId, LFloat haloRadius)
	{
		if (!_disposing && holder != null && !holder.removed)
		{
			Battle battle = holder.battle;
			if (battle == null || !battle.isDisposed)
			{
				int num = CreateCollider(holder.pos, ECollisionType.Circle, haloRadius, LFloat.zero, LFloat.zero, LFloat.zero, out var rotationAngle);
				if (num == 0)
				{
					return 0;
				}
				BattleHaloItem battleHaloItem = ClassPool<BattleHaloItem>.Get();
				battleHaloItem.guid = ++_createHaloId;
				battleHaloItem.sourceBuffGuid = sourceBuffGuid;
				battleHaloItem.targetRelation = targetRelation;
				battleHaloItem.targetBuffId = targetBuffId;
				battleHaloItem.shapeType = ECollisionType.Circle;
				battleHaloItem.holderGuid = holder.guid;
				battleHaloItem.collisionId = num;
				battleHaloItem.rotationAngle = rotationAngle;
				_haloItems.Add(battleHaloItem.guid, battleHaloItem);
				_mainHaloIds.Add(battleHaloItem.guid);
				_playCtrl?.resultCtrl?.Add(BattleUpdateFactory.CreateHalo(holder, 0, battleHaloItem.guid, targetRelation, targetBuffId, ECollisionType.Circle, haloRadius, LFloat.zero, LFloat.zero, LFloat.zero, sourceBuffGuid));
				SetDirty();
				return battleHaloItem.guid;
			}
		}
		return 0;
	}

	public bool TryAddChildHalo(int mainHaloId, ETargetRelation targetRelation, int targetBuffId, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4, out int childHaloId)
	{
		childHaloId = 0;
		if (_disposing || !TryGetHalo(mainHaloId, out var haloItem))
		{
			return false;
		}
		BattlePlayController playCtrl = _playCtrl;
		Unit unit = playCtrl?.unitCtrl?.GetUnit(haloItem.holderGuid);
		if (unit != null && !unit.removed)
		{
			Battle battle = unit.battle;
			if (battle == null || !battle.isDisposed)
			{
				int num = CreateCollider(unit.pos, shapeType, param1, param2, param3, param4, out var rotationAngle);
				if (num == 0)
				{
					return false;
				}
				BattleHaloItem battleHaloItem = ClassPool<BattleHaloItem>.Get();
				battleHaloItem.guid = ++_createHaloId;
				battleHaloItem.sourceBuffGuid = haloItem.sourceBuffGuid;
				battleHaloItem.targetRelation = targetRelation;
				battleHaloItem.targetBuffId = targetBuffId;
				battleHaloItem.holderGuid = unit.guid;
				battleHaloItem.shapeType = shapeType;
				battleHaloItem.rotationAngle = rotationAngle;
				battleHaloItem.collisionId = num;
				haloItem.children.Add(battleHaloItem);
				childHaloId = battleHaloItem.guid;
				playCtrl.resultCtrl?.Add(BattleUpdateFactory.CreateHalo(unit, mainHaloId, childHaloId, targetRelation, targetBuffId, shapeType, param1, param2, param3, param4, haloItem.sourceBuffGuid));
				if (haloItem.rotationAngle != LFloat.zero)
				{
					RotateHaloTree(battleHaloItem, haloItem.rotationAngle, unit.pos);
				}
				SetDirty();
				return true;
			}
		}
		return false;
	}

	public bool SetMainHaloAngle(int mainHaloId, LFloat targetAngle)
	{
		if (_disposing || !TryGetHalo(mainHaloId, out var haloItem))
		{
			return false;
		}
		BattlePlayController battlePlayController = parent as BattlePlayController;
		Unit unit = battlePlayController?.unitCtrl?.GetUnit(haloItem.holderGuid);
		if (unit != null && !unit.removed && !unit.IsDead(waitDead: true))
		{
			Battle battle = unit.battle;
			if ((battle == null || !battle.isDisposed) && RotateHaloTree(haloItem, targetAngle - haloItem.rotationAngle, unit.pos))
			{
				battlePlayController.resultCtrl?.Add(BattleUpdateFactory.CreateHaloRotate(unit, mainHaloId, haloItem.rotationAngle));
				SetDirty();
				return true;
			}
		}
		return false;
	}

	private bool RotateHaloTree(BattleHaloItem item, LFloat deltaAngle, LVector2 position)
	{
		LFloat lFloat = NormalizeAngle(item.rotationAngle + deltaAngle);
		if (lFloat == item.rotationAngle)
		{
			return false;
		}
		item.rotationAngle = lFloat;
		(parent as BattlePlayController)?.collisionCtrl?.SetColliderTransform(item.collisionId, position, lFloat);
		for (int i = 0; i < item.children.Count; i++)
		{
			RotateHaloTree(item.children.get_Item(i), deltaAngle, position);
		}
		return true;
	}

	private static LFloat NormalizeAngle(LFloat angle)
	{
		long num = 3600000L;
		long num2 = angle._val % num;
		return new LFloat(isUseRawVal: true, (num2 < 0) ? (num2 + num) : num2);
	}

	private int CreateCollider(LVector2 position, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4, out LFloat rotationAngle)
	{
		rotationAngle = LFloat.zero;
		ColliderPrefab prefab;
		switch (shapeType)
		{
		case ECollisionType.Circle:
			prefab = CollisionUtil.GetCirclePrefab(param1);
			break;
		case ECollisionType.Cube:
			prefab = CollisionUtil.GetCubePrefab(param1, param2, LVector2.up);
			rotationAngle = param3;
			break;
		case ECollisionType.Fan:
			prefab = CollisionUtil.GetFanPrefab(param1, param3);
			rotationAngle = param2;
			break;
		case ECollisionType.FanRing:
			prefab = CollisionUtil.GetFanRingPrefab(param1, param2, param4);
			rotationAngle = param3;
			break;
		default:
			return 0;
		}
		return ((parent as BattlePlayController)?.collisionCtrl?.AddTempCollider(prefab, position, rotationAngle)).GetValueOrDefault();
	}

	public void RemoveHalo(int mainHaloId)
	{
		if (_haloItems.Remove(mainHaloId, out var value))
		{
			_mainHaloIds.Remove(mainHaloId);
			BattlePlayController battlePlayController = parent as BattlePlayController;
			Unit unit = battlePlayController?.unitCtrl?.GetUnit(value.holderGuid);
			unit?.GetComponent<HaloComponent>(ETComponentType.HaloComponent)?.ForgetHalo(mainHaloId);
			if (!_disposing && (battlePlayController == null || battlePlayController.battle?.isDisposed != true) && unit != null)
			{
				battlePlayController?.resultCtrl?.Add(BattleUpdateFactory.CreateHaloStop(unit, 0, mainHaloId));
			}
			UnregisterColliders(value);
			ClassPool<BattleHaloItem>.Put(value);
			SetDirty();
		}
	}

	public void RemoveChildHalo(int mainHaloId, int childHaloId)
	{
		if (!TryGetHalo(mainHaloId, out var haloItem))
		{
			return;
		}
		for (int i = 0; i < haloItem.children.Count; i++)
		{
			BattleHaloItem battleHaloItem = haloItem.children.get_Item(i);
			if (battleHaloItem.guid == childHaloId)
			{
				haloItem.children.RemoveAt(i);
				BattlePlayController battlePlayController = parent as BattlePlayController;
				Unit unit = battlePlayController?.unitCtrl?.GetUnit(haloItem.holderGuid);
				if (!_disposing && (battlePlayController == null || battlePlayController.battle?.isDisposed != true) && unit != null)
				{
					battlePlayController?.resultCtrl?.Add(BattleUpdateFactory.CreateHaloStop(unit, mainHaloId, childHaloId));
				}
				UnregisterColliders(battleHaloItem);
				ClassPool<BattleHaloItem>.Put(battleHaloItem);
				SetDirty();
				break;
			}
		}
	}

	private void UnregisterColliders(BattleHaloItem item)
	{
		(parent as BattlePlayController)?.collisionCtrl?.RemoveCollider(item.collisionId);
		item.collisionId = 0;
		for (int i = 0; i < item.children.Count; i++)
		{
			UnregisterColliders(item.children.get_Item(i));
		}
	}

	private BattleHaloItem TryActive(BattleHaloItem haloItem, Unit target)
	{
		BattlePlayController playCtrl = _playCtrl;
		BattleCollisionController battleCollisionController = playCtrl?.collisionCtrl;
		Unit unit = ((haloItem == null) ? null : playCtrl?.unitCtrl?.GetUnit(haloItem.holderGuid));
		if (battleCollisionController == null || unit == null || haloItem.collisionId == 0 || target == null || unit.removed || unit.IsDead(waitDead: true) || target.removed || target.IsDead(waitDead: true) || target.IsTotem() || target.GetComponent<BuffComponent>(ETComponentType.BuffComponent) == null)
		{
			return null;
		}
		CollisionComponent component = target.GetComponent<CollisionComponent>(ETComponentType.CollisionComponent);
		if (component == null || component.collisionId == 0)
		{
			return null;
		}
		battleCollisionController.SetColliderTransform(haloItem.collisionId, unit.pos, haloItem.rotationAngle);
		for (int i = 0; i < haloItem.children.Count; i++)
		{
			BattleHaloItem battleHaloItem = haloItem.children.get_Item(i);
			if (battleHaloItem != null && battleHaloItem.collisionId != 0)
			{
				battleCollisionController.SetColliderTransform(battleHaloItem.collisionId, unit.pos, battleHaloItem.rotationAngle);
			}
		}
		for (int num = haloItem.children.Count - 1; num >= 0; num--)
		{
			BattleHaloItem battleHaloItem2 = haloItem.children.get_Item(num);
			if (battleHaloItem2 != null && battleHaloItem2.collisionId != 0 && CheckRelation(unit, target, battleHaloItem2.targetRelation) && battleCollisionController.CheckCollision(battleHaloItem2.collisionId, component.collisionId))
			{
				return battleHaloItem2;
			}
		}
		if (!CheckRelation(unit, target, haloItem.targetRelation))
		{
			return null;
		}
		if (!battleCollisionController.CheckCollision(haloItem.collisionId, component.collisionId))
		{
			return null;
		}
		return haloItem;
	}

	private bool CheckRelation(Unit holder, Unit target, ETargetRelation targetRelation)
	{
		ETargetRelation eTargetRelation = BattleUtil.CheckRelation(holder, target);
		return (targetRelation & eTargetRelation) != 0;
	}

	public void FullRefresh()
	{
		if (!_dirty)
		{
			return;
		}
		_dirty = false;
		try
		{
			RefreshInner();
		}
		catch
		{
			_dirty = true;
			throw;
		}
	}

	private void RefreshInner()
	{
		BattlePlayController battlePlayController = parent as BattlePlayController;
		if (battlePlayController?.unitCtrl == null)
		{
			return;
		}
		List<Unit> list = ListPool<Unit>.Get();
		List<(int, BattleHaloItem)> list2 = ListPool<(int, BattleHaloItem)>.Get();
		List<(int, int, int)> list3 = ListPool<(int, int, int)>.Get();
		try
		{
			list.AddRange(battlePlayController.unitCtrl.units);
			list3.AddRange(_activeBuffGuids);
			_activeBuffGuids.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				Unit unit = list.get_Item(i);
				if (unit == null || unit.removed || unit.IsDead(waitDead: true) || unit.IsTotem() || unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent) == null)
				{
					continue;
				}
				int count = list2.Count;
				for (int j = 0; j < _mainHaloIds.Count; j++)
				{
					BattleHaloItem haloItem = _haloItems.get_Item(_mainHaloIds.get_Item(j));
					BattleHaloItem battleHaloItem = TryActive(haloItem, unit);
					if (battleHaloItem != null && battleHaloItem.targetBuffId != 0)
					{
						AddExpectedBuff(list2, count, unit.guid, battleHaloItem);
					}
				}
			}
			int num = 0;
			while (num < list2.Count)
			{
				(int, BattleHaloItem) tuple = list2.get_Item(num);
				if (!InheritBuff(tuple.Item1, tuple.Item2, list3, changeMaker: false))
				{
					num++;
				}
				else
				{
					list2.RemoveAt(num);
				}
			}
			int num2 = 0;
			while (num2 < list2.Count)
			{
				(int, BattleHaloItem) tuple2 = list2.get_Item(num2);
				if (!InheritBuff(tuple2.Item1, tuple2.Item2, list3, changeMaker: true))
				{
					num2++;
				}
				else
				{
					list2.RemoveAt(num2);
				}
			}
			foreach (var item in list3)
			{
				Unit unit2 = battlePlayController.unitCtrl.GetUnit(item.Item1);
				if (unit2 != null && !unit2.removed)
				{
					BuffComponent component = unit2.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
					if (component != null && component.TryGet(item.Item3, out var buff))
					{
						component.Remove(buff);
					}
				}
			}
			foreach (var item2 in list2)
			{
				Unit unit3 = battlePlayController.unitCtrl.GetUnit(item2.Item2.holderGuid);
				Unit unit4 = battlePlayController.unitCtrl.GetUnit(item2.Item1);
				if (unit3 == null || unit3.removed || unit3.IsDead(waitDead: true) || unit4 == null || unit4.removed || unit4.IsDead(waitDead: true))
				{
					continue;
				}
				BuffComponent component2 = unit3.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
				BuffComponent component3 = unit4.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
				if (component2 != null && component3 != null)
				{
					int guid = item2.Item2.guid;
					BuffHandler buffHandler = BuffController.Add(component2, component3, item2.Item2.targetBuffId);
					if (buffHandler != null)
					{
						_activeBuffGuids.Add((item2.Item1, guid, buffHandler.guid));
					}
				}
			}
		}
		finally
		{
			ListPool<(int, int, int)>.Put(list3);
			ListPool<(int, BattleHaloItem)>.Put(list2);
			ListPool<Unit>.Put(list);
		}
	}

	private void AddExpectedBuff(List<(int targetGuid, BattleHaloItem halo)> expectedBuffs, int startIndex, int targetGuid, BattleHaloItem halo)
	{
		for (int i = startIndex; i < expectedBuffs.Count; i++)
		{
			if (expectedBuffs.get_Item(i).Item2.targetBuffId == halo.targetBuffId)
			{
				return;
			}
		}
		expectedBuffs.Add((targetGuid, halo));
	}

	private bool InheritBuff(int targetGuid, BattleHaloItem halo, List<(int targetGuid, int haloGuid, int buffGuid)> remainingBuffs, bool changeMaker)
	{
		BuffComponent buffComponent = _playCtrl.unitCtrl.GetUnit(targetGuid)?.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		BuffComponent buffComponent2 = ((!changeMaker) ? null : _playCtrl.unitCtrl.GetUnit(halo.holderGuid)?.GetComponent<BuffComponent>(ETComponentType.BuffComponent));
		if (buffComponent == null || (changeMaker && buffComponent2 == null))
		{
			return false;
		}
		for (int i = 0; i < remainingBuffs.Count; i++)
		{
			(int, int, int) tuple = remainingBuffs.get_Item(i);
			if (tuple.Item1 != targetGuid || (!changeMaker && tuple.Item2 != halo.guid) || !buffComponent.TryGet(tuple.Item3, out var buff))
			{
				continue;
			}
			if (changeMaker)
			{
				if (buff.buffID != halo.targetBuffId)
				{
					continue;
				}
				if (buff.maker != buffComponent2)
				{
					buff.SetMaker(buffComponent2);
					_playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateBuffChange(buff, 2, targetGuid));
				}
			}
			remainingBuffs.RemoveAt(i);
			_activeBuffGuids.Add((targetGuid, halo.guid, buff.guid));
			return true;
		}
		return false;
	}

	internal void BeginDispose()
	{
		_disposing = true;
		while (_mainHaloIds.Count > 0)
		{
			RemoveHalo(_mainHaloIds.get_Item(_mainHaloIds.Count - 1));
		}
		_dirty = false;
		_activeBuffGuids.Clear();
	}

	protected override void OnDispose()
	{
		BeginDispose();
	}
}
