using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigLinkBulletInfo : IAzurConfig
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

	public int bodySize => 41;

	public Hash128Key fingerprint => new Hash128Key(388691607517459713uL, 10169608801838374847uL);

	public ConfigLinkElementEffect linkElementEffect => new ConfigLinkElementEffect
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 0)
	};

	public EForkedTargetDeadProcess forkedTargetDeadProcess => (EForkedTargetDeadProcess)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public LinkBulletInfo.ELinkBulletCollisionType collisionType => (LinkBulletInfo.ELinkBulletCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public LinkBulletInfo.ELinkBulletCollisionType preCollisionType => (LinkBulletInfo.ELinkBulletCollisionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public ELinkTargetDeadProcess linkTargetDeadProcess => (ELinkTargetDeadProcess)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public LinkBulletInfo.ELinkType linkType => (LinkBulletInfo.ELinkType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public LinkBulletInfo.EStartPointType startPointType => (LinkBulletInfo.EStartPointType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int maxLimit => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int interval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public bool closeLink => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 40);

	public static bool operator ==(ConfigLinkBulletInfo a, ConfigLinkBulletInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigLinkBulletInfo a, ConfigLinkBulletInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigLinkBulletInfo? a, ConfigLinkBulletInfo? b)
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

	public static bool operator !=(ConfigLinkBulletInfo? a, ConfigLinkBulletInfo? b)
	{
		return !(a == b);
	}
}
