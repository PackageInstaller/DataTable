using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigDisplacementElementKeyFrameData : IAzurConfig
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

	public int bodySize => 16;

	public Hash128Key fingerprint => new Hash128Key(13516873048608612965uL, 17341309774950025595uL);

	public Vector3 movePos => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public static bool operator ==(ConfigDisplacementElementKeyFrameData a, ConfigDisplacementElementKeyFrameData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigDisplacementElementKeyFrameData a, ConfigDisplacementElementKeyFrameData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigDisplacementElementKeyFrameData? a, ConfigDisplacementElementKeyFrameData? b)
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

	public static bool operator !=(ConfigDisplacementElementKeyFrameData? a, ConfigDisplacementElementKeyFrameData? b)
	{
		return !(a == b);
	}
}
