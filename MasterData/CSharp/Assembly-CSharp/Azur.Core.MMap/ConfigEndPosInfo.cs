using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigEndPosInfo : IAzurConfig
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

	public int bodySize => 26;

	public Hash128Key fingerprint => new Hash128Key(4590397806170561150uL, 17879145116352352721uL);

	public Vector3 noTargetOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 reboundOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public bool noTargetAdground => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 24);

	public bool evadeAdGround => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 25);

	public static bool operator ==(ConfigEndPosInfo a, ConfigEndPosInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigEndPosInfo a, ConfigEndPosInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigEndPosInfo? a, ConfigEndPosInfo? b)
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

	public static bool operator !=(ConfigEndPosInfo? a, ConfigEndPosInfo? b)
	{
		return !(a == b);
	}
}
