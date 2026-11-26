using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigHeroReboundBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 61;

	public Hash128Key fingerprint => new Hash128Key(16625022776429313809uL, 3261147272800472322uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public ConfigReboundConfig ignoreReboundMarkConfig => new ConfigReboundConfig
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 8)
	};

	public ConfigReboundConfig normalReboundConfig => new ConfigReboundConfig
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public ConfigReboundConfig bulletReboundConfig => new ConfigReboundConfig
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public ConfigReboundConfig consecutiveReboundConfig => new ConfigReboundConfig
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 20)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int supportedReboundTypes => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public bool IgnoreReboundMark => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 56);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 57);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 58);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 59);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 60);

	public bool IsReboundTypeSupported(HeroReboundBehaviorData.ReboundType type)
	{
		if (IgnoreReboundMark)
		{
			return true;
		}
		return (supportedReboundTypes & (1 << (int)type)) != 0;
	}

	public ConfigReboundConfig GetReboundConfig(HeroReboundBehaviorData.ReboundType type)
	{
		if (IgnoreReboundMark)
		{
			return ignoreReboundMarkConfig;
		}
		return type switch
		{
			HeroReboundBehaviorData.ReboundType.Normal => normalReboundConfig, 
			HeroReboundBehaviorData.ReboundType.Consecutive => consecutiveReboundConfig, 
			HeroReboundBehaviorData.ReboundType.Bullet => bulletReboundConfig, 
			_ => default, 
		};
	}

	public static bool operator ==(ConfigHeroReboundBehaviorData a, ConfigHeroReboundBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigHeroReboundBehaviorData a, ConfigHeroReboundBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigHeroReboundBehaviorData? a, ConfigHeroReboundBehaviorData? b)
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

	public static bool operator !=(ConfigHeroReboundBehaviorData? a, ConfigHeroReboundBehaviorData? b)
	{
		return !(a == b);
	}
}
