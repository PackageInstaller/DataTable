using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigDetectCountStruct : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(13406408248369130265uL, 14356811970443490701uL);

	public EDetectWorldType worldType => (EDetectWorldType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int count => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public static bool operator ==(ConfigDetectCountStruct a, ConfigDetectCountStruct b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigDetectCountStruct a, ConfigDetectCountStruct b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigDetectCountStruct? a, ConfigDetectCountStruct? b)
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

	public static bool operator !=(ConfigDetectCountStruct? a, ConfigDetectCountStruct? b)
	{
		return !(a == b);
	}
}
