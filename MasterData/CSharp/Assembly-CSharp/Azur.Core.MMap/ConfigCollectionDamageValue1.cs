using Azur.Core.Collection;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Core.MMap;

public struct ConfigCollectionDamageValue1 : IAzurConfig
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

	public int bodySize => 12;

	public Hash128Key fingerprint => new Hash128Key(1497804912844282349uL, 5550218947222997008uL);

	public WorldConst.BreakItemToolType toolType => (WorldConst.BreakItemToolType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int damageRate => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int dropRate => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public static bool operator ==(ConfigCollectionDamageValue1 a, ConfigCollectionDamageValue1 b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCollectionDamageValue1 a, ConfigCollectionDamageValue1 b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCollectionDamageValue1? a, ConfigCollectionDamageValue1? b)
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

	public static bool operator !=(ConfigCollectionDamageValue1? a, ConfigCollectionDamageValue1? b)
	{
		return !(a == b);
	}
}
