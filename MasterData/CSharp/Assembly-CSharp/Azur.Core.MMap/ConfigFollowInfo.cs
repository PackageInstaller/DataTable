using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigFollowInfo : IAzurConfig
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

	public int bodySize => 24;

	public Hash128Key fingerprint => new Hash128Key(12707358114542228270uL, 10489414942635479599uL);

	public Vector3 followOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 followRotation => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public static bool operator ==(ConfigFollowInfo a, ConfigFollowInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigFollowInfo a, ConfigFollowInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigFollowInfo? a, ConfigFollowInfo? b)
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

	public static bool operator !=(ConfigFollowInfo? a, ConfigFollowInfo? b)
	{
		return !(a == b);
	}
}
