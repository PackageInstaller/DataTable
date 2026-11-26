using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigActionModifyCollider : IAzurConfig
{
	private int _pointerOffset;

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 81;

	public Hash128Key fingerprint => new Hash128Key(15263749590579044024uL, 10656673471278855511uL);

	public Vector3 colliderDir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 collisionSize => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 colliderOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public ConfigArray<ConfigKeyFrameBulletCollisionInfo> keyBulletCollisionInfos => AzurConfigReadHelper.ReadArray<ConfigKeyFrameBulletCollisionInfo>(_pointerOffset, 36);

	public EBulletCollisionState bulletCollisionState => (EBulletCollisionState)AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public EBulletCollisionType collisionType => (EBulletCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int repeatCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public float innerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 52);

	public float repeatTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 56);

	public float repeatObstacleTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 60);

	public float height => AzurConfigReadHelper.ReadSingle(_pointerOffset, 64);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 68);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 72);

	public bool freezeColliderRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool modifyColliderInfo => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool freezeColliderRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool freezeColliderRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public bool collider => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public static bool operator ==(ConfigActionModifyCollider a, ConfigActionModifyCollider b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionModifyCollider a, ConfigActionModifyCollider b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionModifyCollider? a, ConfigActionModifyCollider? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigActionModifyCollider? a, ConfigActionModifyCollider? b)
	{
		return !(a == b);
	}
}
