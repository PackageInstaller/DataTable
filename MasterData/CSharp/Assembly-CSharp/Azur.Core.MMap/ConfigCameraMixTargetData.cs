using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigCameraMixTargetData : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(15007830170269066264uL, 512788031741489581uL);

	public VString FocusNodeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string FocusNode => FocusNodeVS.value;

	public ECameraGroupTargetType targetType => (ECameraGroupTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public float Weight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 8);

	public float Radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 12);

	public static bool operator ==(ConfigCameraMixTargetData a, ConfigCameraMixTargetData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCameraMixTargetData a, ConfigCameraMixTargetData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCameraMixTargetData? a, ConfigCameraMixTargetData? b)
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

	public static bool operator !=(ConfigCameraMixTargetData? a, ConfigCameraMixTargetData? b)
	{
		return !(a == b);
	}
}
