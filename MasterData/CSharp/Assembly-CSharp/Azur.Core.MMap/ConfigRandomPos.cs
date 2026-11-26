using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigRandomPos : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(5337440518596927204uL, 13696314464728158810uL);

	public Vector3 offsetPos => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public int weight => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public static bool operator ==(ConfigRandomPos a, ConfigRandomPos b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigRandomPos a, ConfigRandomPos b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigRandomPos? a, ConfigRandomPos? b)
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

	public static bool operator !=(ConfigRandomPos? a, ConfigRandomPos? b)
	{
		return !(a == b);
	}
}
