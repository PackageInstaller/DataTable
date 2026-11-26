using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigBulletAdGroundParameter : IAzurConfig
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

	public int bodySize => 25;

	public Hash128Key fingerprint => new Hash128Key(3178713074158437216uL, 10072589828604613614uL);

	public BulletAdGroundParameter.EAdhereGroundType adhereGroundType => (BulletAdGroundParameter.EAdhereGroundType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public float groundHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 4);

	public float groundHeightUpRange => AzurConfigReadHelper.ReadSingle(_pointerOffset, 8);

	public float groundHeightDownRange => AzurConfigReadHelper.ReadSingle(_pointerOffset, 12);

	public float allowGroundHeightDifference => AzurConfigReadHelper.ReadSingle(_pointerOffset, 16);

	public float adhereToTheGroundVecSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 20);

	public bool forceAdGroundIgnoreRot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 24);

	public static bool operator ==(ConfigBulletAdGroundParameter a, ConfigBulletAdGroundParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletAdGroundParameter a, ConfigBulletAdGroundParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletAdGroundParameter? a, ConfigBulletAdGroundParameter? b)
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

	public static bool operator !=(ConfigBulletAdGroundParameter? a, ConfigBulletAdGroundParameter? b)
	{
		return !(a == b);
	}
}
