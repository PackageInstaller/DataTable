using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigAudioBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 92;

	public Hash128Key fingerprint => new Hash128Key(18342068106404918479uL, 7051142740469790816uL);

	public VString audioNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string audioName => audioNameVS.value;

	public VString audioEventNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string audioEventName => audioEventNameVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString audioPackageVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string audioPackage => audioPackageVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 16);

	public ConfigArray<ConfigOffsetData> offsetData => AzurConfigReadHelper.ReadArray<ConfigOffsetData>(_pointerOffset, 20);

	public ConfigArray<ConfigAudioGroupData> AudioNameData => AzurConfigReadHelper.ReadArray<ConfigAudioGroupData>(_pointerOffset, 24);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int cdDevOffsetTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int cdTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int fadeOutDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int cdAddOffsetTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public uint AudioGroupID => AzurConfigReadHelper.ReadUInt32(_pointerOffset, 72);

	public uint FollowGroupID => AzurConfigReadHelper.ReadUInt32(_pointerOffset, 76);

	public bool reflectToID => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 81);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 82);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 83);

	public bool withTimeline => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 84);

	public bool stopOnStoryStart => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 85);

	public bool IsRandomSelect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 86);

	public bool useClipLength => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 87);

	public bool fadeOut => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 88);

	public bool cdOpen => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 89);

	public bool loop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 90);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 91);

	public static bool operator ==(ConfigAudioBehaviorData a, ConfigAudioBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAudioBehaviorData a, ConfigAudioBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAudioBehaviorData? a, ConfigAudioBehaviorData? b)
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

	public static bool operator !=(ConfigAudioBehaviorData? a, ConfigAudioBehaviorData? b)
	{
		return !(a == b);
	}
}
