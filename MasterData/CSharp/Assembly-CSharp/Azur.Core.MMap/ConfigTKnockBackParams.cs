using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Core.MMap;

public struct ConfigTKnockBackParams : IAzurConfig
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

	public int bodySize => 17;

	public Hash128Key fingerprint => new Hash128Key(445242915934634063uL, 3378032835690026593uL);

	public TKnockBackParams.DirectionType directionType => (TKnockBackParams.DirectionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int level => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int angle => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int force => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public bool active => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 16);

	public static bool operator ==(ConfigTKnockBackParams a, ConfigTKnockBackParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTKnockBackParams a, ConfigTKnockBackParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTKnockBackParams? a, ConfigTKnockBackParams? b)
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

	public static bool operator !=(ConfigTKnockBackParams? a, ConfigTKnockBackParams? b)
	{
		return !(a == b);
	}
}
