using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Collision2D;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderHaloController : BattleRenderBaseController
{
	private readonly Dictionary<int, BattleHaloViewItem> _haloItems = new Dictionary<int, BattleHaloViewItem>();

	private readonly List<int> _mainHaloIds = new List<int>();

	private bool _dirty = true;

	private Dictionary<int, HashSet<int>> _targetsByBuffId = new Dictionary<int, HashSet<int>>();

	private Dictionary<int, HashSet<int>> _previousTargetsByBuffId = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, int> _unitState = new Dictionary<int, int>();

	private uint _unitCollisionVersion;

	protected override UniTask OnInitialize(CancellationToken loadingCancel)
	{
		MsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_UnitAdd, OnUnitChanged);
		MsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_UnitRemove, OnUnitChanged);
		MsgDispatcher.AddListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		return base.OnInitialize(loadingCancel);
	}

	public void MarkDirty()
	{
		_dirty = true;
	}

	public bool TryGetHalo(int mainHaloId, out BattleHaloViewItem haloItem)
	{
		return _haloItems.TryGetValue(mainHaloId, out haloItem);
	}

	public int AddHalo(UnitView holder, int id, int sourceBuffGuid, ETargetRelation targetRelation, int targetBuffId, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4)
	{
		if (holder == null || holder.disposed || id == 0)
		{
			return 0;
		}
		bool flag = !TryGetHalo(id, out var haloItem);
		if (!flag && haloItem.holderGuid != holder.guid)
		{
			return 0;
		}
		int num = CreateCollider(GetCollisionPosition(holder), shapeType, param1, param2, param3, param4, out var rotationAngle);
		if (num == 0)
		{
			return 0;
		}
		if (flag)
		{
			haloItem = ClassPool<BattleHaloViewItem>.Get();
			haloItem.guid = id;
			_haloItems.Add(id, haloItem);
			_mainHaloIds.Add(id);
		}
		else
		{
			ctrl?.collisionCtrl?.RemoveCollider(haloItem.collisionId);
		}
		haloItem.sourceBuffGuid = sourceBuffGuid;
		haloItem.targetRelation = targetRelation;
		haloItem.targetBuffId = targetBuffId;
		haloItem.shapeType = shapeType;
		haloItem.holderGuid = holder.guid;
		haloItem.collisionId = num;
		haloItem.rotationAngle = rotationAngle;
		MarkDirty();
		return id;
	}

	public bool AddChildHalo(int mainHaloId, int childHaloId, ETargetRelation targetRelation, int targetBuffId, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4)
	{
		if (!TryGetHalo(mainHaloId, out var haloItem))
		{
			return false;
		}
		for (int i = 0; i < haloItem.children.Count; i++)
		{
			if (haloItem.children.get_Item(i).guid == childHaloId)
			{
				return true;
			}
		}
		UnitView unitView = ctrl?.data?.GetUnit(haloItem.holderGuid);
		if (unitView == null || unitView.disposed)
		{
			return false;
		}
		int num = CreateCollider(GetCollisionPosition(unitView), shapeType, param1, param2, param3, param4, out var rotationAngle);
		if (num == 0)
		{
			return false;
		}
		BattleHaloViewItem battleHaloViewItem = ClassPool<BattleHaloViewItem>.Get();
		battleHaloViewItem.guid = childHaloId;
		battleHaloViewItem.targetRelation = targetRelation;
		battleHaloViewItem.targetBuffId = targetBuffId;
		battleHaloViewItem.holderGuid = unitView.guid;
		battleHaloViewItem.shapeType = shapeType;
		battleHaloViewItem.collisionId = num;
		battleHaloViewItem.rotationAngle = rotationAngle;
		haloItem.children.Add(battleHaloViewItem);
		if (haloItem.rotationAngle != LFloat.zero)
		{
			RotateHaloTree(battleHaloViewItem, haloItem.rotationAngle, GetCollisionPosition(unitView));
		}
		MarkDirty();
		return true;
	}

	public bool SetMainHaloAngle(int mainHaloId, LFloat targetAngle)
	{
		if (!TryGetHalo(mainHaloId, out var haloItem))
		{
			return false;
		}
		UnitView unitView = ctrl?.data?.GetUnit(haloItem.holderGuid);
		if (unitView == null || unitView.disposed || !RotateHaloTree(haloItem, targetAngle - haloItem.rotationAngle, GetCollisionPosition(unitView)))
		{
			return false;
		}
		MarkDirty();
		return true;
	}

	private bool RotateHaloTree(BattleHaloViewItem item, LFloat deltaAngle, LVector2 position)
	{
		long num = 3600000L;
		long num2 = (item.rotationAngle + deltaAngle)._val % num;
		LFloat lFloat = new LFloat(isUseRawVal: true, (num2 < 0) ? (num2 + num) : num2);
		if (lFloat == item.rotationAngle)
		{
			return false;
		}
		item.rotationAngle = lFloat;
		ctrl?.collisionCtrl?.SetTempColliderTransform(item.collisionId, position, lFloat);
		for (int i = 0; i < item.children.Count; i++)
		{
			RotateHaloTree(item.children.get_Item(i), deltaAngle, position);
		}
		return true;
	}

	internal static LVector2 GetCollisionPosition(UnitView holder)
	{
		return holder.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent)?.position.ToLVector2XZ() ?? holder.pos;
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
		return (ctrl?.collisionCtrl?.AddTempCollider(prefab, position, rotationAngle)).GetValueOrDefault();
	}

	public void RemoveHalo(int mainHaloId)
	{
		if (_haloItems.Remove(mainHaloId, out var value))
		{
			_mainHaloIds.Remove(mainHaloId);
			(ctrl?.data?.GetUnit(value.holderGuid))?.GetComponent<HaloViewComponent>(ETComponentType.HaloViewComponent)?.ForgetHalo(mainHaloId);
			UnregisterColliders(value);
			ClassPool<BattleHaloViewItem>.Put(value);
			MarkDirty();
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
			BattleHaloViewItem battleHaloViewItem = haloItem.children.get_Item(i);
			if (battleHaloViewItem.guid == childHaloId)
			{
				haloItem.children.RemoveAt(i);
				UnregisterColliders(battleHaloViewItem);
				ClassPool<BattleHaloViewItem>.Put(battleHaloViewItem);
				MarkDirty();
				break;
			}
		}
	}

	private void UnregisterColliders(BattleHaloViewItem item)
	{
		ctrl?.collisionCtrl?.RemoveCollider(item.collisionId);
		item.collisionId = 0;
		for (int i = 0; i < item.children.Count; i++)
		{
			UnregisterColliders(item.children.get_Item(i));
		}
	}

	public void SetHaloActive(int mainHaloId, bool active)
	{
		if (TryGetHalo(mainHaloId, out var haloItem))
		{
			SetCollisionActive(haloItem, ctrl?.collisionCtrl, active);
			MarkDirty();
		}
	}

	private void SetCollisionActive(BattleHaloViewItem item, BattleRenderCollisionController collisionCtrl, bool active)
	{
		if (item != null && collisionCtrl != null)
		{
			collisionCtrl.SetTempColliderActive(item.collisionId, active);
			for (int i = 0; i < item.children.Count; i++)
			{
				SetCollisionActive(item.children.get_Item(i), collisionCtrl, active);
			}
		}
	}

	private BattleHaloViewItem TryActive(BattleHaloViewItem haloItem, UnitView target)
	{
		BattleRenderCollisionController battleRenderCollisionController = ctrl?.collisionCtrl;
		UnitView unitView = ((haloItem == null) ? null : ctrl?.data?.GetUnit(haloItem.holderGuid));
		if (battleRenderCollisionController == null || unitView == null || haloItem.collisionId == 0 || target == null || unitView.disposed || unitView.IsDead() || target.disposed || target.IsDead() || target.unitType == EUnitType.Totem || target.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent) == null)
		{
			return null;
		}
		CollisionViewComponent component = target.GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent);
		if (component == null || component.collisionId == 0)
		{
			return null;
		}
		LVector2 collisionPosition = GetCollisionPosition(unitView);
		battleRenderCollisionController.SetTempColliderActive(haloItem.collisionId, active: true);
		battleRenderCollisionController.SetTempColliderTransform(haloItem.collisionId, collisionPosition, haloItem.rotationAngle);
		for (int i = 0; i < haloItem.children.Count; i++)
		{
			BattleHaloViewItem battleHaloViewItem = haloItem.children.get_Item(i);
			if (battleHaloViewItem != null && battleHaloViewItem.collisionId != 0)
			{
				battleRenderCollisionController.SetTempColliderActive(battleHaloViewItem.collisionId, active: true);
				battleRenderCollisionController.SetTempColliderTransform(battleHaloViewItem.collisionId, collisionPosition, battleHaloViewItem.rotationAngle);
			}
		}
		for (int num = haloItem.children.Count - 1; num >= 0; num--)
		{
			BattleHaloViewItem battleHaloViewItem2 = haloItem.children.get_Item(num);
			if (battleHaloViewItem2 != null && battleHaloViewItem2.collisionId != 0 && CheckRelation(unitView, target, battleHaloViewItem2.targetRelation) && battleRenderCollisionController.CheckCollision(battleHaloViewItem2.collisionId, component.collisionId))
			{
				return battleHaloViewItem2;
			}
		}
		if (!CheckRelation(unitView, target, haloItem.targetRelation))
		{
			return null;
		}
		if (!battleRenderCollisionController.CheckCollision(haloItem.collisionId, component.collisionId))
		{
			return null;
		}
		return haloItem;
	}

	private bool CheckRelation(UnitView holder, UnitView target, ETargetRelation targetRelation)
	{
		if (target == null || target.disposed || target.IsDead() || target.unitType == EUnitType.Totem)
		{
			return false;
		}
		if (holder == target)
		{
			return (targetRelation & ETargetRelation.Self) != 0;
		}
		ETargetRelation eTargetRelation = BattleUtil.CheckTeamRelation(holder.teamIndex, target.teamIndex);
		return (targetRelation & eTargetRelation) != 0;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (ctrl?.data != null && ctrl.collisionCtrl != null)
		{
			List<UnitView> units = ctrl.data.units;
			if (!_dirty && (_unitCollisionVersion != ctrl.collisionCtrl.unitVersion || UnitStateChanged(units)))
			{
				MarkDirty();
			}
			FullRefresh();
		}
	}

	public void FullRefresh()
	{
		if (!_dirty || ctrl?.data == null || ctrl.collisionCtrl == null)
		{
			return;
		}
		_dirty = false;
		try
		{
			RefreshInner();
			CacheUnitState(ctrl.data.units);
			_unitCollisionVersion = ctrl.collisionCtrl.unitVersion;
		}
		catch
		{
			MarkDirty();
			throw;
		}
	}

	private void RefreshInner()
	{
		List<UnitView> list = ListPool<UnitView>.Get();
		try
		{
			list.AddRange(ctrl.data.units);
			ClearRefreshCache();
			for (int i = 0; i < list.Count; i++)
			{
				UnitView unitView = list.get_Item(i);
				if (unitView == null || unitView.disposed || unitView.IsDead() || unitView.unitType == EUnitType.Totem || unitView.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent) == null)
				{
					continue;
				}
				for (int j = 0; j < _mainHaloIds.Count; j++)
				{
					BattleHaloViewItem haloItem = _haloItems.get_Item(_mainHaloIds.get_Item(j));
					BattleHaloViewItem battleHaloViewItem = TryActive(haloItem, unitView);
					if (battleHaloViewItem != null && battleHaloViewItem.targetBuffId != 0)
					{
						GetTargetSet(battleHaloViewItem.targetBuffId).Add(unitView.guid);
					}
				}
			}
			ApplyDifference();
			SwapTargetBuffers();
		}
		finally
		{
			ClearRefreshCache();
			ListPool<UnitView>.Put(list);
		}
	}

	private HashSet<int> GetTargetSet(int buffId)
	{
		if (!_targetsByBuffId.TryGetValue(buffId, out var value))
		{
			value = HashSetPool<int>.Get();
			_targetsByBuffId.Add(buffId, value);
		}
		return value;
	}

	private void ClearRefreshCache()
	{
		foreach (HashSet<int> value in _targetsByBuffId.Values)
		{
			HashSetPool<int>.Put(value);
		}
		_targetsByBuffId.Clear();
	}

	public bool IsPreviewTarget(UnitView unit, int buffId)
	{
		if (unit != null && _previousTargetsByBuffId.TryGetValue(buffId, out var value))
		{
			return value.Contains(unit.guid);
		}
		return false;
	}

	private void ApplyDifference()
	{
		foreach (KeyValuePair<int, HashSet<int>> item in _previousTargetsByBuffId)
		{
			_targetsByBuffId.TryGetValue(item.Key, out var value);
			foreach (int item2 in item.Value)
			{
				if (value == null || !value.Contains(item2))
				{
					ctrl.data.GetUnit(item2)?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent)?.PreviewRemove(item.Key);
				}
			}
		}
		foreach (KeyValuePair<int, HashSet<int>> item3 in _targetsByBuffId)
		{
			_previousTargetsByBuffId.TryGetValue(item3.Key, out var value2);
			foreach (int item4 in item3.Value)
			{
				if (value2 == null || !value2.Contains(item4))
				{
					ctrl.data.GetUnit(item4)?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent)?.PreviewAdd(item3.Key);
				}
			}
		}
	}

	private void SwapTargetBuffers()
	{
		Dictionary<int, HashSet<int>> previousTargetsByBuffId = _previousTargetsByBuffId;
		Dictionary<int, HashSet<int>> targetsByBuffId = _targetsByBuffId;
		_targetsByBuffId = previousTargetsByBuffId;
		_previousTargetsByBuffId = targetsByBuffId;
		ClearRefreshCache();
	}

	private bool UnitStateChanged(IReadOnlyList<UnitView> units)
	{
		if (_unitState.Count != units.Count)
		{
			return true;
		}
		for (int i = 0; i < units.Count; i++)
		{
			UnitView unitView = units.get_Item(i);
			int unitState = GetUnitState(unitView);
			if (!_unitState.TryGetValue(unitView.guid, out var value) || value != unitState)
			{
				return true;
			}
		}
		return false;
	}

	private void CacheUnitState(IReadOnlyList<UnitView> units)
	{
		_unitState.Clear();
		for (int i = 0; i < units.Count; i++)
		{
			UnitView unitView = units.get_Item(i);
			_unitState.set_Item(unitView.guid, GetUnitState(unitView));
		}
	}

	private int GetUnitState(UnitView unit)
	{
		if (unit == null || unit.disposed)
		{
			return int.MinValue;
		}
		return unit.teamIndex * 2 + (unit.IsDead() ? 1 : 0);
	}

	private void OnUnitChanged(UnitView unit)
	{
		MarkDirty();
	}

	private void OnUnitActive(UnitView unit, bool active)
	{
		MarkDirty();
	}

	internal void Clear()
	{
		while (_mainHaloIds.Count > 0)
		{
			RemoveHalo(_mainHaloIds.get_Item(_mainHaloIds.Count - 1));
		}
		foreach (KeyValuePair<int, HashSet<int>> item in _previousTargetsByBuffId)
		{
			foreach (int item2 in item.Value)
			{
				ctrl?.data?.GetUnit(item2)?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent)?.PreviewRemove(item.Key);
			}
			HashSetPool<int>.Put(item.Value);
		}
		_previousTargetsByBuffId.Clear();
		ClearRefreshCache();
		_unitState.Clear();
		_unitCollisionVersion = 0u;
		_dirty = false;
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		Clear();
	}

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<UnitView>(MsgEventType.BattleView_UnitAdd, OnUnitChanged);
		MsgDispatcher.RemoveListener<UnitView>(MsgEventType.BattleView_UnitRemove, OnUnitChanged);
		MsgDispatcher.RemoveListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		Clear();
		base.OnDispose();
	}
}
