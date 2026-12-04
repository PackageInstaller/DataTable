using System;
using System.Collections.Generic;
using LFloatMath.Collision2D;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public static class CollisionUtil
{
	private readonly struct ColliderPrefabKey(LFloat param1, LFloat param2, LFloat param3, LFloat param4) : IEquatable<ColliderPrefabKey>
	{
		private readonly long _param1 = param1._val;

		private readonly long _param2 = param2._val;

		private readonly long _param3 = param3._val;

		private readonly long _param4 = param4._val;

		public bool Equals(ColliderPrefabKey other)
		{
			if (_param1 == other._param1 && _param2 == other._param2 && _param3 == other._param3)
			{
				return _param4 == other._param4;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is ColliderPrefabKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			int num = 17 * 31;
			long param = _param1;
			int num2 = (num + param.GetHashCode()) * 31;
			param = _param2;
			int num3 = (num2 + param.GetHashCode()) * 31;
			param = _param3;
			int num4 = (num3 + param.GetHashCode()) * 31;
			param = _param4;
			return num4 + param.GetHashCode();
		}
	}

	private static Dictionary<ECollisionType, Dictionary<ColliderPrefabKey, ColliderPrefab>> _prefabCache = new Dictionary<ECollisionType, Dictionary<ColliderPrefabKey, ColliderPrefab>>();

	public static ColliderPrefab GetCirclePrefab(LFloat rRadius)
	{
		return GetPrefab(ECollisionType.Circle, rRadius, default, default, default);
	}

	public static ColliderPrefab GetCubePrefab(LFloat halfWidth, LFloat halfHeight, LVector2 up)
	{
		return GetPrefab(ECollisionType.Cube, halfWidth, halfHeight, up.x, up.y);
	}

	public static ColliderPrefab GetFanPrefab(LFloat rRadius, LFloat rAngle)
	{
		return GetPrefab(ECollisionType.Fan, rRadius, rAngle, default, default);
	}

	public static ColliderPrefab GetFanRingPrefab(LFloat innerRadius, LFloat outerRadius, LFloat angle)
	{
		return GetPrefab(ECollisionType.FanRing, innerRadius, outerRadius, angle, LFloat.zero);
	}

	private static ColliderPrefab GetPrefab(ECollisionType rType, LFloat rParam1, LFloat rParam2, LFloat rParam3, LFloat rParam4)
	{
		ColliderPrefabKey colliderKey = GetColliderKey(rParam1, rParam2, rParam3, rParam4);
		if (_prefabCache.TryGetValue(rType, out var value))
		{
			if (value.TryGetValue(colliderKey, out var value2))
			{
				return value2;
			}
		}
		else
		{
			value = new Dictionary<ColliderPrefabKey, ColliderPrefab>();
			_prefabCache.Add(rType, value);
		}
		ColliderPrefab colliderPrefab = CreatePrefab(rType, rParam1, rParam2, rParam3, rParam4);
		_prefabCache.get_Item(rType).set_Item(colliderKey, colliderPrefab);
		return colliderPrefab;
	}

	private static ColliderPrefab CreatePrefab(ECollisionType rType, LFloat rParam1, LFloat rParam2, LFloat rParam3, LFloat rParam4)
	{
		ColliderPrefab colliderPrefab = new ColliderPrefab();
		switch (rType)
		{
		case ECollisionType.Circle:
			colliderPrefab.parts.Add(new ColliderPart
			{
				transform = new CTransform2D(LVector2.zero),
				collider = new CCircle(rParam1)
			});
			break;
		case ECollisionType.Cube:
			colliderPrefab.parts.Add(new ColliderPart
			{
				transform = new CTransform2D(LVector2.zero),
				collider = new COBB(new LVector2(rParam1, rParam2), new LVector2(rParam3, rParam4))
			});
			break;
		case ECollisionType.Fan:
			colliderPrefab.parts.Add(new ColliderPart
			{
				transform = new CTransform2D(LVector2.zero),
				collider = new CFan(rParam1, rParam2, LVector2.up)
			});
			break;
		case ECollisionType.FanRing:
			colliderPrefab.parts.Add(new ColliderPart
			{
				transform = new CTransform2D(LVector2.zero),
				collider = new CFanRing(rParam1, rParam2, rParam3, LVector2.up)
			});
			break;
		}
		return colliderPrefab;
	}

	private static ColliderPrefabKey GetColliderKey(LFloat param1, LFloat param2, LFloat param3, LFloat param4)
	{
		return new ColliderPrefabKey(param1, param2, param3, param4);
	}
}
