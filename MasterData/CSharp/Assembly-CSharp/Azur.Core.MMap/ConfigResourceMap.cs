using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigResourceMap : IAzurConfig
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

	public int bodySize => 72;

	public Hash128Key fingerprint => new Hash128Key(11454296688900134882uL, 1575961634199412211uL);

	public ConfigArray<int> summonUnitID => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 0);

	public ConfigArray<ConfigSkillAnimation> allSkillAnimations => AzurConfigReadHelper.ReadArray<ConfigSkillAnimation>(_pointerOffset, 4);

	public ConfigArray<UObjectId> elements => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 8);

	public ConfigArray<int> bulletElements => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 12);

	public ConfigArray<int> bulletExtraPreloadCounts => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 16);

	public ConfigArray<VString> bullets => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 20);

	public ConfigArray<VString> graphs => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 24);

	public ConfigArray<ConfigPreloadHenShinInfo> henShinInfos => AzurConfigReadHelper.ReadArray<ConfigPreloadHenShinInfo>(_pointerOffset, 28);

	public ConfigArray<VString> hitEffects => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 32);

	public ConfigArray<VString> audios => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 36);

	public ConfigArray<VString> textures => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 40);

	public ConfigArray<VString> models => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 44);

	public ConfigArray<VString> timelines => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 48);

	public ConfigArray<VString> effects => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 52);

	public ConfigArray<int> extraSkills => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 56);

	public ConfigArray<int> summonItemUnitID => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 60);

	public ConfigArray<ConfigPreloadSummonInfo> allSummonInfos => AzurConfigReadHelper.ReadArray<ConfigPreloadSummonInfo>(_pointerOffset, 64);

	public ConfigArray<ConfigWeaponSkinEffectEntry> weaponSkinEffects => AzurConfigReadHelper.ReadArray<ConfigWeaponSkinEffectEntry>(_pointerOffset, 68);

	public static bool operator ==(ConfigResourceMap a, ConfigResourceMap b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigResourceMap a, ConfigResourceMap b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigResourceMap? a, ConfigResourceMap? b)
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

	public static bool operator !=(ConfigResourceMap? a, ConfigResourceMap? b)
	{
		return !(a == b);
	}
}
