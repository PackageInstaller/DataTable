using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigActionGetBulletParameter : IAzurConfig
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

	public int bodySize => 4;

	public Hash128Key fingerprint => new Hash128Key(7890171019645605769uL, 5523207775786491946uL);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 0);

	public static bool operator ==(ConfigActionGetBulletParameter a, ConfigActionGetBulletParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionGetBulletParameter a, ConfigActionGetBulletParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionGetBulletParameter? a, ConfigActionGetBulletParameter? b)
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

	public static bool operator !=(ConfigActionGetBulletParameter? a, ConfigActionGetBulletParameter? b)
	{
		return !(a == b);
	}
}
