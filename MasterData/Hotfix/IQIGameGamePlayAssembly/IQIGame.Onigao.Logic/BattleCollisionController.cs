using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Collision2D;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BattleCollisionController : TController
{
	private struct CollisionPairCache
	{
		public uint unitColliderVersion;

		public uint sourceColliderVersion;

		public bool collided;
	}

	private readonly BetterLinkedList<ColliderProxy> _unitProxies = new BetterLinkedList<ColliderProxy>();

	private readonly Dictionary<int, ColliderProxy> _colliderProxies = new Dictionary<int, ColliderProxy>();

	private readonly BetterLinkedList<ColliderProxy> _obstructs = new BetterLinkedList<ColliderProxy>();

	private int _colliderProxyId;

	private readonly Dictionary<int, int> _unitByColliderId = new Dictionary<int, int>();

	private readonly Dictionary<int, uint> _colliderVersions = new Dictionary<int, uint>();

	private readonly Dictionary<int, Dictionary<int, CollisionPairCache>> _collisionCache = new Dictionary<int, Dictionary<int, CollisionPairCache>>();

	public void Initialize(int battleSceneID)
	{
		BattleSceneConfig sceneConfig = BattleSceneGlobal.GetSceneConfig(TableCenter.battleScene.Get(battleSceneID).BattleSceneFile);
		for (int i = 0; i < sceneConfig.obstruct.Count; i++)
		{
			BattleSceneObstruct battleSceneObstruct = sceneConfig.obstruct.get_Item(i);
			switch (battleSceneObstruct.type)
			{
			case ECollisionType.Circle:
				CreateCircleObstruct(battleSceneObstruct.pos.ToLVector2(), new LFloat(isUseRawVal: true, battleSceneObstruct.param.get_Item(0)));
				break;
			case ECollisionType.Cube:
				CreateCubeObstruct(battleSceneObstruct.pos.ToLVector2(), new LFloat(isUseRawVal: true, battleSceneObstruct.param.get_Item(0)), new LFloat(isUseRawVal: true, battleSceneObstruct.param.get_Item(1)));
				break;
			}
		}
	}

	public int AddUnitCollider(int unitGuid, ColliderPrefab prefab, LVector2 position, LFloat deg)
	{
		if (unitGuid == 0 || prefab == null)
		{
			return 0;
		}
		int num = AddCollider(prefab, position, deg);
		if (num != 0)
		{
			ColliderProxy value = _colliderProxies.get_Item(num);
			_unitProxies.AddLast(value);
			_unitByColliderId.set_Item(num, unitGuid);
		}
		return num;
	}

	public int AddTempCollider(ColliderPrefab prefab, LVector2 position, LFloat deg)
	{
		if (prefab != null)
		{
			return AddCollider(prefab, position, deg);
		}
		return 0;
	}

	private int AddCollider(ColliderPrefab prefab, LVector2 position, LFloat deg)
	{
		ColliderProxy colliderProxy = ColliderProxy.Fetch();
		colliderProxy.Init(prefab, position);
		colliderProxy.IsStatic = false;
		colliderProxy.LayerType = 0;
		colliderProxy.deg = deg;
		int num = (colliderProxy.Id = ++_colliderProxyId);
		_colliderProxies.Add(num, colliderProxy);
		_colliderVersions.set_Item(num, 1u);
		return num;
	}

	public void SetColliderTransform(int collisionId, LVector2 position, LFloat deg)
	{
		if (_colliderProxies.TryGetValue(collisionId, out var value) && (!(value.pos == position) || !(value.deg == deg)))
		{
			value.pos = position;
			value.deg = deg;
			if (_colliderVersions.TryGetValue(collisionId, out var value2))
			{
				value2++;
				_colliderVersions.set_Item(collisionId, (value2 == 0) ? 1u : value2);
			}
			if (_collisionCache.TryGetValue(collisionId, out var value3))
			{
				value3.Clear();
			}
		}
	}

	public void RemoveCollider(int collisionId)
	{
		if (_colliderProxies.Remove(collisionId, out var value))
		{
			if (_unitByColliderId.Remove(collisionId))
			{
				_unitProxies.Remove(value);
			}
			_colliderVersions.Remove(collisionId);
			RemoveCollisionCache(collisionId);
			FreeCollider(value);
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

	public bool CheckCollision(int collisionId, int unitCollisionId)
	{
		return CheckCollisionCached(collisionId, unitCollisionId);
	}

	private bool CheckCollisionCached(int sourceCollisionId, int unitCollisionId)
	{
		if (sourceCollisionId == unitCollisionId || !_colliderProxies.TryGetValue(sourceCollisionId, out var value) || !_colliderProxies.TryGetValue(unitCollisionId, out var value2) || !_colliderVersions.TryGetValue(sourceCollisionId, out var value3) || !_colliderVersions.TryGetValue(unitCollisionId, out var value4))
		{
			return false;
		}
		if (!_collisionCache.TryGetValue(unitCollisionId, out var value5))
		{
			value5 = new Dictionary<int, CollisionPairCache>();
			_collisionCache.Add(unitCollisionId, value5);
		}
		if (value5.TryGetValue(sourceCollisionId, out var value6) && value6.unitColliderVersion == value4 && value6.sourceColliderVersion == value3)
		{
			return value6.collided;
		}
		bool flag = CollisionHelper.CheckCollision(value.Prefab, value.Transform2D, value2.Prefab, value2.Transform2D);
		value5.set_Item(sourceCollisionId, new CollisionPairCache
		{
			unitColliderVersion = value4,
			sourceColliderVersion = value3,
			collided = flag
		});
		return flag;
	}

	private void CreateCircleObstruct(LVector2 pos, LFloat radius)
	{
		ColliderProxy colliderProxy = ColliderProxy.Fetch();
		colliderProxy.Init(CollisionUtil.GetCirclePrefab(radius), pos);
		colliderProxy.IsStatic = true;
		colliderProxy.LayerType = 0;
		_obstructs.AddLast(colliderProxy);
	}

	private void CreateCubeObstruct(LVector2 pos, LFloat halfWidth, LFloat halfHeight)
	{
		ColliderProxy colliderProxy = ColliderProxy.Fetch();
		colliderProxy.Init(CollisionUtil.GetCubePrefab(halfWidth, halfHeight, LVector2.up), pos);
		colliderProxy.IsStatic = false;
		colliderProxy.LayerType = 0;
		_obstructs.AddLast(colliderProxy);
	}

	public bool CheckCollision(int collisionId, List<int> targetUnitGuids, Predicate<int> condition = null)
	{
		if (!_colliderProxies.TryGetValue(collisionId, out var value) || _unitProxies.Count <= 0)
		{
			return false;
		}
		bool result = false;
		for (BetterLinkedListNode<ColliderProxy> betterLinkedListNode = _unitProxies.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			ColliderProxy value2 = betterLinkedListNode.value;
			int value3 = 0;
			if (value != value2 && _unitByColliderId.TryGetValue(value2.Id, out value3) && (condition == null || condition(value3)) && CollisionHelper.CheckCollision(value.Prefab, value.Transform2D, value2.Prefab, value2.Transform2D))
			{
				targetUnitGuids?.Add(value3);
				result = true;
			}
		}
		return result;
	}

	public bool RayCast(Ray2D ray, out LRaycastHit2D ret, out int hitUnitGuid, LFloat maxDistance, int selfCollisionId)
	{
		ret = default;
		LFloat t = LFloat.one;
		hitUnitGuid = 0;
		if (DoRaycast(ray, out t, out var hitCollisionId, maxDistance, selfCollisionId))
		{
			ret.point = ray.origin + ray.direction * t;
			ret.distance = t * ray.direction.magnitude;
			ret.colliderId = hitCollisionId;
			_unitByColliderId.TryGetValue(hitCollisionId, out hitUnitGuid);
			return true;
		}
		return false;
	}

	private bool DoRaycast(Ray2D ray, out LFloat t, out int hitCollisionId, LFloat maxDistance, int selfCollisionId)
	{
		t = maxDistance;
		bool result = false;
		hitCollisionId = 0;
		if (_unitProxies.Count > 0)
		{
			for (BetterLinkedListNode<ColliderProxy> betterLinkedListNode = _unitProxies.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
			{
				ColliderProxy value = betterLinkedListNode.value;
				if (value.Id != selfCollisionId)
				{
					CCircle cCircle = value.Prefab.collider as CCircle;
					CTransform2D transform2D = value.Transform2D;
					if (cCircle != null && Utils.TestRayCircle(transform2D.pos, cCircle.radius, ray.origin, ray.direction, out var t2) && t2 <= maxDistance && t >= t2)
					{
						t = t2;
						hitCollisionId = value.Id;
						result = true;
					}
				}
			}
		}
		if (_obstructs.Count > 0)
		{
			for (BetterLinkedListNode<ColliderProxy> betterLinkedListNode2 = _obstructs.FirstNode; betterLinkedListNode2 != null; betterLinkedListNode2 = betterLinkedListNode2.next)
			{
				ColliderProxy value2 = betterLinkedListNode2.value;
				CTransform2D transform2D2 = value2.Transform2D;
				CBaseShape collider = value2.Prefab.collider;
				LFloat tmin;
				if (!(collider is COBB cOBB))
				{
					if (collider is CCircle cCircle2 && Utils.TestRayCircle(transform2D2.pos, cCircle2.radius, ray.origin, ray.direction, out var t3) && t3 <= maxDistance && t >= t3)
					{
						t = t3;
						hitCollisionId = 0;
						result = true;
					}
				}
				else if (Utils.TestRayOBB(ray.origin, ray.direction, transform2D2.pos, cOBB.size, cOBB.deg, out tmin) && tmin <= maxDistance && t >= tmin)
				{
					t = tmin;
					hitCollisionId = 0;
					result = true;
				}
			}
		}
		return result;
	}

	private void FreeCollider(ColliderProxy collider)
	{
		if (collider != null)
		{
			ColliderProxy.Free(collider);
		}
	}

	protected override void OnDispose()
	{
		_unitProxies.Clear();
		foreach (ColliderProxy value in _colliderProxies.Values)
		{
			FreeCollider(value);
		}
		_colliderProxies.Clear();
		_colliderProxyId = 0;
		_colliderVersions.Clear();
		_collisionCache.Clear();
		_unitByColliderId.Clear();
		for (BetterLinkedListNode<ColliderProxy> betterLinkedListNode = _obstructs.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			FreeCollider(betterLinkedListNode.value);
		}
		_obstructs.Clear();
	}
}
