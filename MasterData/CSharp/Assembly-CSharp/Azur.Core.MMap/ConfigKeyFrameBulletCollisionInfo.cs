using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigKeyFrameBulletCollisionInfo : IAzurConfig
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

	public int bodySize => 56;

	public Hash128Key fingerprint => new Hash128Key(1776211134538646406uL, 9378106443411094622uL);

	public Vector3 collisionSize => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 dir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 offset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public float innerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public float height => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 52);

	public static bool operator ==(ConfigKeyFrameBulletCollisionInfo a, ConfigKeyFrameBulletCollisionInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigKeyFrameBulletCollisionInfo a, ConfigKeyFrameBulletCollisionInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigKeyFrameBulletCollisionInfo? a, ConfigKeyFrameBulletCollisionInfo? b)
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

	public static bool operator !=(ConfigKeyFrameBulletCollisionInfo? a, ConfigKeyFrameBulletCollisionInfo? b)
	{
		return !(a == b);
	}
}
