using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Collision2D;
using LFloatMath.Math;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderCollisionController : BattleRenderBaseController
{
	private struct CollisionPairCache
	{
		public uint unitColliderVersion;

		public uint sourceColliderVersion;

		public bool collided;
	}

	private const int CollisionRefreshFrameInterval = 3;

	private readonly BetterLinkedList<ColliderProxy> _unitProxies = new BetterLinkedList<ColliderProxy>();

	private readonly Dictionary<int, ColliderProxy> _colliderProxies = new Dictionary<int, ColliderProxy>();

	private readonly Dictionary<int, UnitView> _unitByColliderId = new Dictionary<int, UnitView>();

	private readonly Dictionary<int, HashSet<UnitView>> _onHit = new Dictionary<int, HashSet<UnitView>>();

	private readonly Dictionary<int, Predicate<UnitView>> _tempCollisions = new Dictionary<int, Predicate<UnitView>>();

	private readonly HashSet<int> _inactiveTempCollisions = new HashSet<int>();

	private readonly Dictionary<int, uint> _colliderVersions = new Dictionary<int, uint>();

	private readonly Dictionary<int, Dictionary<int, CollisionPairCache>> _collisionCache = new Dictionary<int, Dictionary<int, CollisionPairCache>>();

	private int _tempProxyID = 1;

	private uint _unitVersion;

	private int _frame = -1;

	private List<CharacterController> _obstructCharacters = new List<CharacterController>();

	private List<CharacterController> _ignoreCharacters = new List<CharacterController>();

	private Predicate<CharacterController> _characterRemoveNull;

	public bool dirty { get; private set; }

	public uint unitVersion => _unitVersion;

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		foreach (ColliderProxy value in _colliderProxies.Values)
		{
			ColliderProxy.Free(value);
		}
		for (int i = 0; i < _ignoreCharacters.Count; i++)
		{
			CharacterController characterController = _ignoreCharacters.get_Item(i);
			if (characterController == null)
			{
				continue;
			}
			for (int j = 0; j < _obstructCharacters.Count; j++)
			{
				CharacterController characterController2 = _obstructCharacters.get_Item(j);
				if (characterController2 != null)
				{
					Physics.IgnoreCollision(characterController, characterController2, ignore: false);
				}
			}
		}
		_unitProxies.Clear();
		_colliderProxies.Clear();
		_unitByColliderId.Clear();
		_tempCollisions.Clear();
		_onHit.Clear();
		_inactiveTempCollisions.Clear();
		_colliderVersions.Clear();
		_collisionCache.Clear();
		_tempProxyID = 1;
		_unitVersion = 0u;
		dirty = false;
		_frame = -1;
		_obstructCharacters.Clear();
		_ignoreCharacters.Clear();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		_unitProxies.Clear();
		foreach (ColliderProxy value in _colliderProxies.Values)
		{
			ColliderProxy.Free(value);
		}
		_colliderProxies.Clear();
		_unitByColliderId.Clear();
		_tempCollisions.Clear();
		_onHit.Clear();
		_inactiveTempCollisions.Clear();
		_colliderVersions.Clear();
		_collisionCache.Clear();
		_unitVersion = 0u;
		dirty = false;
		_frame = -1;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (dirty && _frame++ % 3 == 0)
		{
			RefreshDirtyCollision();
		}
	}

	public int AddUnitCollider(UnitView unit, ColliderPrefab prefab, LVector2 position, LFloat deg)
	{
		if (unit == null || prefab == null)
		{
			return 0;
		}
		int num = AddCollider(prefab, position, deg);
		if (num != 0)
		{
			ColliderProxy value = _colliderProxies.get_Item(num);
			_unitProxies.AddLast(value);
			_unitByColliderId.set_Item(num, unit);
			IncreaseUnitVersion();
		}
		return num;
	}

	public void FilterTargets(ColliderPrefab shape, LVector2 position, LFloat angle, List<IUnit> targets, Predicate<int> condition)
	{
		int num = AddTempCollider(shape, position, angle);
		try
		{
			for (int num2 = targets.Count - 1; num2 >= 0; num2--)
			{
				UnitView unitView = (UnitView)targets.get_Item(num2);
				CollisionViewComponent component = unitView.GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent);
				if (!condition(unitView.guid) || component == null || !CheckCollision(num, component.collisionId))
				{
					targets.RemoveAt(num2);
				}
			}
		}
		finally
		{
			RemoveCollider(num);
		}
	}

	public int AddTempCollider(ColliderPrefab prefab, LVector2 position, LFloat deg)
	{
		if (prefab != null)
		{
			return AddCollider(prefab, position, deg);
		}
		return 0;
	}

	public int AddTempCollider(ColliderPrefab prefab, LVector2 position, LFloat deg, Predicate<UnitView> condition)
	{
		if (prefab == null)
		{
			return 0;
		}
		int num = AddCollider(prefab, position, deg);
		if (num != 0)
		{
			_tempCollisions.set_Item(num, condition);
		}
		return num;
	}

	private int AddCollider(ColliderPrefab prefab, LVector2 position, LFloat deg)
	{
		ColliderProxy colliderProxy = ColliderProxy.Fetch();
		colliderProxy.Init(prefab, position);
		colliderProxy.IsStatic = false;
		colliderProxy.LayerType = 0;
		colliderProxy.deg = deg;
		int num = (colliderProxy.Id = ++_tempProxyID);
		_colliderProxies.Add(num, colliderProxy);
		_colliderVersions.set_Item(num, 1u);
		MarkDirty();
		return num;
	}

	public void SetColliderTransform(int collisionId, LVector2 position, LFloat deg)
	{
		if (_colliderProxies.TryGetValue(collisionId, out var value) && (!(value.pos == position) || !(value.deg == deg)))
		{
			value.pos = position;
			value.deg = deg;
			MarkDirty();
			if (_colliderVersions.TryGetValue(collisionId, out var value2))
			{
				value2++;
				_colliderVersions.set_Item(collisionId, (value2 == 0) ? 1u : value2);
			}
			if (_collisionCache.TryGetValue(collisionId, out var value3))
			{
				value3.Clear();
			}
			if (_unitByColliderId.ContainsKey(collisionId))
			{
				IncreaseUnitVersion();
			}
		}
	}

	public void SetTempColliderTransform(int collisionId, LVector2 position, LFloat deg)
	{
		if (_colliderProxies.ContainsKey(collisionId) && !_unitByColliderId.ContainsKey(collisionId))
		{
			SetColliderTransform(collisionId, position, deg);
		}
	}

	public void SetTempColliderActive(int collisionId, bool active)
	{
		if (!_colliderProxies.ContainsKey(collisionId) || _unitByColliderId.ContainsKey(collisionId))
		{
			return;
		}
		if (active)
		{
			if (_inactiveTempCollisions.Remove(collisionId))
			{
				MarkDirty();
			}
		}
		else if (_inactiveTempCollisions.Add(collisionId))
		{
			_onHit.Remove(collisionId);
			MarkDirty();
		}
	}

	public bool TryGetHit(int collisionId, out HashSet<UnitView> hits)
	{
		return _onHit.TryGetValue(collisionId, out hits);
	}

	public int CreateOrUpdateCircleCollision(int collisionId, LFloat radius, LVector2 position, Predicate<UnitView> condition)
	{
		return ModifyTempCollision_Circle(collisionId, radius, position, condition);
	}

	public void MarkDirty()
	{
		dirty = true;
	}

	public void RefreshDirtyCollision()
	{
		dirty = false;
		try
		{
			CheckCollision();
		}
		catch
		{
			MarkDirty();
			throw;
		}
	}

	private void SetTempCollisionCondition(int collisionId, Predicate<UnitView> condition)
	{
		if (_tempCollisions.get_Item(collisionId) != condition)
		{
			_tempCollisions.set_Item(collisionId, condition);
			MarkDirty();
		}
	}

	private int ModifyTempCollision_Circle(int collisionID, LFloat fRadius, LVector2 rPos, Predicate<UnitView> condition)
	{
		if (collisionID > 0 && _tempCollisions.ContainsKey(collisionID) && _colliderProxies.TryGetValue(collisionID, out var value))
		{
			CCircle obj = value.Prefab.collider as CCircle;
			if (obj != null && obj.radius == fRadius)
			{
				SetTempCollisionCondition(collisionID, condition);
				SetColliderTransform(collisionID, rPos, LFloat.zero);
				return collisionID;
			}
			RemoveTempCollision(collisionID);
		}
		return AddTempCollider(CollisionUtil.GetCirclePrefab(fRadius), rPos, LFloat.zero, condition);
	}

	private int ModifyTempCollision_Cub(int collisionID, LFloat width, LFloat height, LVector2 aspect, LVector2 rPos, Predicate<UnitView> condition)
	{
		LVector2 normalized = aspect.normalized;
		rPos += height / 2 * normalized;
		LFloat deg = LMath.AngleIntUp(normalized);
		if (collisionID > 0 && _tempCollisions.ContainsKey(collisionID) && _colliderProxies.TryGetValue(collisionID, out var value))
		{
			COBB cOBB = value.Prefab.collider as COBB;
			LFloat? lFloat = cOBB?.size.x;
			LFloat lFloat2 = width / 2;
			if (lFloat.HasValue && (!lFloat.HasValue || lFloat.GetValueOrDefault() == lFloat2) && cOBB.size.y == height / 2)
			{
				SetTempCollisionCondition(collisionID, condition);
				SetColliderTransform(collisionID, rPos, deg);
				return collisionID;
			}
			RemoveTempCollision(collisionID);
		}
		return AddTempCollider(CollisionUtil.GetCubePrefab(width / 2, height / 2, LVector2.up), rPos, deg, condition);
	}

	private int ModifyTempCollision_Fan(int collisionID, LFloat fRadius, LFloat fAngle, LVector2 rForward, LVector2 rPos, Predicate<UnitView> condition)
	{
		LFloat deg = LMath.AngleIntUp(rForward);
		if (collisionID > 0 && _tempCollisions.ContainsKey(collisionID) && _colliderProxies.TryGetValue(collisionID, out var value))
		{
			if (value.Prefab.collider is CFan cFan && cFan.radius == fRadius && cFan.angle == fAngle)
			{
				SetTempCollisionCondition(collisionID, condition);
				SetColliderTransform(collisionID, rPos, deg);
				return collisionID;
			}
			RemoveTempCollision(collisionID);
		}
		return AddTempCollider(CollisionUtil.GetFanPrefab(fRadius, fAngle), rPos, deg, condition);
	}

	private int ModifyTempCollision_FanRing(int collisionID, LFloat innerRadius, LFloat outerRadius, LFloat angle, LVector2 forward, LVector2 position, Predicate<UnitView> condition)
	{
		LFloat deg = LMath.AngleIntUp(forward);
		if (collisionID > 0 && _tempCollisions.ContainsKey(collisionID) && _colliderProxies.TryGetValue(collisionID, out var value))
		{
			if (value.Prefab.collider is CFanRing cFanRing && cFanRing.innerRadius == innerRadius && cFanRing.radius == outerRadius && cFanRing.angle == angle)
			{
				SetTempCollisionCondition(collisionID, condition);
				SetColliderTransform(collisionID, position, deg);
				return collisionID;
			}
			RemoveTempCollision(collisionID);
		}
		return AddTempCollider(CollisionUtil.GetFanRingPrefab(innerRadius, outerRadius, angle), position, deg, condition);
	}

	public void RemoveCollider(int collisionID)
	{
		if (!_colliderProxies.Remove(collisionID, out var value))
		{
			return;
		}
		if (_unitByColliderId.Remove(collisionID, out var value2))
		{
			_unitProxies.Remove(value);
			foreach (HashSet<UnitView> value3 in _onHit.Values)
			{
				value3.Remove(value2);
			}
			IncreaseUnitVersion();
		}
		_tempCollisions.Remove(collisionID);
		_onHit.Remove(collisionID);
		_inactiveTempCollisions.Remove(collisionID);
		_colliderVersions.Remove(collisionID);
		RemoveCollisionCache(collisionID);
		ColliderProxy.Free(value);
		MarkDirty();
	}

	public void RemoveTempCollision(int collisionID)
	{
		if (_colliderProxies.ContainsKey(collisionID) && !_unitByColliderId.ContainsKey(collisionID))
		{
			RemoveCollider(collisionID);
		}
	}

	private void RemoveCollisionCache(int collisionId)
	{
		_collisionCache.Remove(collisionId);
		foreach (Dictionary<int, CollisionPairCache> value in _collisionCache.Values)
		{
			value.Remove(collisionId);
		}
	}

	public void RefreshIndicatorCollision(UnitView unit, TargetSelectConfig select, Vector3 pos, Vector3 aspect, BattleSceneEntityView indicator, Predicate<UnitView> condition, ref int collisionID)
	{
		if (select == null || indicator == null)
		{
			return;
		}
		switch ((ETargetSelectType)select.type)
		{
		case ETargetSelectType.Circle:
		case ETargetSelectType.SelfCircle:
			if (indicator.comp is ExCircleRegion exCircleRegion)
			{
				collisionID = ModifyTempCollision_Circle(collisionID, exCircleRegion.Radius.ToLFloat(), pos.ToLVector2XZ(), condition);
			}
			break;
		case ETargetSelectType.Fan:
			if (select.customConfig is TargetSelect_Fan_ConfigData && indicator.comp is ExArcRegion exArcRegion)
			{
				collisionID = ModifyTempCollision_Fan(collisionID, exArcRegion.Radius.ToLFloat(), exArcRegion.Arc.ToLFloat(), aspect.ToLVector2XZ(), pos.ToLVector2XZ(), condition);
			}
			break;
		case ETargetSelectType.FanRing:
			if (select.customConfig is TargetSelect_FanRing_ConfigData && indicator.comp is ExArcRegion exArcRegion2)
			{
				collisionID = ModifyTempCollision_FanRing(collisionID, exArcRegion2.InnerRadius.ToLFloat(), exArcRegion2.Radius.ToLFloat(), exArcRegion2.Arc.ToLFloat(), aspect.ToLVector2XZ(), pos.ToLVector2XZ(), condition);
			}
			break;
		case ETargetSelectType.Cub:
			if (select.customConfig is TargetSelect_Cub_ConfigData && indicator.comp is ExLineRegion exLineRegion)
			{
				collisionID = ModifyTempCollision_Cub(collisionID, exLineRegion.Width.ToLFloat(), exLineRegion.Length.ToLFloat(), aspect.ToLVector2XZ(), pos.ToLVector2XZ(), condition);
			}
			break;
		}
	}

	public int GetHitUnitNum(int collisionID)
	{
		if (_onHit.TryGetValue(collisionID, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	private void CheckCollision()
	{
		if (_unitProxies.Count <= 0)
		{
			_onHit.Clear();
			return;
		}
		foreach (KeyValuePair<int, Predicate<UnitView>> tempCollision in _tempCollisions)
		{
			if (_inactiveTempCollisions.Contains(tempCollision.Key))
			{
				continue;
			}
			if (!_onHit.TryGetValue(tempCollision.Key, out var value))
			{
				value = new HashSet<UnitView>();
				_onHit.set_Item(tempCollision.Key, value);
			}
			_colliderProxies.TryGetValue(tempCollision.Key, out var value2);
			for (BetterLinkedListNode<ColliderProxy> betterLinkedListNode = _unitProxies.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
			{
				ColliderProxy value3 = betterLinkedListNode.value;
				int id = value3.Id;
				if (_unitByColliderId.TryGetValue(id, out var value4))
				{
					Predicate<UnitView> value5 = tempCollision.Value;
					if ((value5 == null || value5(value4)) && CheckCollisionCached(value2, value3))
					{
						value.Add(value4);
					}
					else
					{
						value.Remove(value4);
					}
				}
			}
		}
	}

	public bool CheckCollision(int sourceCollisionId, int unitCollisionId)
	{
		if (!_inactiveTempCollisions.Contains(sourceCollisionId) && !_inactiveTempCollisions.Contains(unitCollisionId))
		{
			return CheckCollisionCached(sourceCollisionId, unitCollisionId);
		}
		return false;
	}

	private bool CheckCollisionCached(int sourceCollisionId, int unitCollisionId)
	{
		if (!_colliderProxies.TryGetValue(sourceCollisionId, out var value) || !_colliderProxies.TryGetValue(unitCollisionId, out var value2))
		{
			return false;
		}
		return CheckCollisionCached(value, value2);
	}

	private bool CheckCollisionCached(ColliderProxy source, ColliderProxy unitCollider)
	{
		if (source == null || unitCollider == null || source.Id == unitCollider.Id)
		{
			return false;
		}
		int id = source.Id;
		int id2 = unitCollider.Id;
		if (!_colliderVersions.TryGetValue(id, out var value) || !_colliderVersions.TryGetValue(id2, out var value2))
		{
			return false;
		}
		if (!_collisionCache.TryGetValue(id2, out var value3))
		{
			value3 = new Dictionary<int, CollisionPairCache>();
			_collisionCache.Add(id2, value3);
		}
		if (value3.TryGetValue(id, out var value4) && value4.unitColliderVersion == value2 && value4.sourceColliderVersion == value)
		{
			return value4.collided;
		}
		bool flag = CollisionHelper.CheckCollision(source.Prefab, source.Transform2D, unitCollider.Prefab, unitCollider.Transform2D);
		value3.set_Item(id, new CollisionPairCache
		{
			unitColliderVersion = value2,
			sourceColliderVersion = value,
			collided = flag
		});
		return flag;
	}

	private void IncreaseUnitVersion()
	{
		_unitVersion++;
		if (_unitVersion == 0)
		{
			_unitVersion = 1u;
		}
	}

	public void AddCharacter(CharacterController character)
	{
		if (!_obstructCharacters.Contains(character))
		{
			_obstructCharacters.Add(character);
		}
		for (int i = 0; i < _ignoreCharacters.Count; i++)
		{
			Physics.IgnoreCollision(character, _ignoreCharacters.get_Item(i));
		}
	}

	public void RemoveCharacter(CharacterController character)
	{
		_obstructCharacters.Remove(character);
		_ignoreCharacters.Remove(character);
	}

	public void IgnoreCharacter(CharacterController character, bool ignore)
	{
		if (_characterRemoveNull == null)
		{
			_characterRemoveNull = (CharacterController x) => !x;
		}
		_obstructCharacters.RemoveAll(_characterRemoveNull);
		if (ignore)
		{
			_obstructCharacters.Remove(character);
			if (!_ignoreCharacters.Contains(character))
			{
				_ignoreCharacters.Add(character);
			}
			for (int num = 0; num < _obstructCharacters.Count; num++)
			{
				Physics.IgnoreCollision(character, _obstructCharacters.get_Item(num));
			}
		}
		else
		{
			if (!_obstructCharacters.Contains(character))
			{
				_obstructCharacters.Add(character);
			}
			_ignoreCharacters.Remove(character);
			for (int num2 = 0; num2 < _obstructCharacters.Count; num2++)
			{
				Physics.IgnoreCollision(character, _obstructCharacters.get_Item(num2), ignore: false);
			}
		}
	}
}
