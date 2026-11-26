using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigRingShootDataConfig : IAzurConfig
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

	public int bodySize => 52;

	public Hash128Key fingerprint => new Hash128Key(2576024587415107787uL, 756004056369617911uL);

	public RingShootDataConfig.ShotMode shotMode => (RingShootDataConfig.ShotMode)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int shotTimeInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int pointLifeTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public int shotOnceBulletCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public int shotTotalTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int shotRoundCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int bulletId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public float angleOfCenter => AzurConfigReadHelper.ReadSingle(_pointerOffset, 28);

	public float outerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 32);

	public float innerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 36);

	public float startAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public float endAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public float pointMinDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 48);

	public static bool operator ==(ConfigRingShootDataConfig a, ConfigRingShootDataConfig b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigRingShootDataConfig a, ConfigRingShootDataConfig b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigRingShootDataConfig? a, ConfigRingShootDataConfig? b)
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

	public static bool operator !=(ConfigRingShootDataConfig? a, ConfigRingShootDataConfig? b)
	{
		return !(a == b);
	}
}
