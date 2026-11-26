using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigRotationInfo : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(1082737686433972341uL, 12038657117940119740uL);

	public BulletConditionObject.ERotationType rotationType => (BulletConditionObject.ERotationType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 4);

	public static bool operator ==(ConfigRotationInfo a, ConfigRotationInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigRotationInfo a, ConfigRotationInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigRotationInfo? a, ConfigRotationInfo? b)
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

	public static bool operator !=(ConfigRotationInfo? a, ConfigRotationInfo? b)
	{
		return !(a == b);
	}
}
