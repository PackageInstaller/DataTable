using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigFrameCountData : IAzurConfig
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

	public int bodySize => 8;

	public Hash128Key fingerprint => new Hash128Key(16017333089407645963uL, 11061980071607477326uL);

	public int key => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public static bool operator ==(ConfigFrameCountData a, ConfigFrameCountData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigFrameCountData a, ConfigFrameCountData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigFrameCountData? a, ConfigFrameCountData? b)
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

	public static bool operator !=(ConfigFrameCountData? a, ConfigFrameCountData? b)
	{
		return !(a == b);
	}
}
