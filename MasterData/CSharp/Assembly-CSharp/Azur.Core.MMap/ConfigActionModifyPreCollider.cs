using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigActionModifyPreCollider : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(10068974622133572960uL, 7053540410893900791uL);

	public Vector3 preCollisionSize => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 preColliderDir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 preColliderOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public ConfigArray<ConfigKeyFrameBulletCollisionInfo> preKeyBulletCollisionInfos => AzurConfigReadHelper.ReadArray<ConfigKeyFrameBulletCollisionInfo>(_pointerOffset, 36);

	public EBulletCollisionState preBulletCollisionState => (EBulletCollisionState)AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public EBulletCollisionType preCollisionType => (EBulletCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public float innerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public float preRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 52);

	public float height => AzurConfigReadHelper.ReadSingle(_pointerOffset, 56);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 60);

	public float preHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 64);

	public float preInnerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 68);

	public float preAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 72);

	public bool preFreezeColliderRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool preCollider => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool modifyPreColliderInfo => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool preFreezeColliderRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public bool preFreezeColliderRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public static bool operator ==(ConfigActionModifyPreCollider a, ConfigActionModifyPreCollider b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionModifyPreCollider a, ConfigActionModifyPreCollider b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionModifyPreCollider? a, ConfigActionModifyPreCollider? b)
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

	public static bool operator !=(ConfigActionModifyPreCollider? a, ConfigActionModifyPreCollider? b)
	{
		return !(a == b);
	}
}
