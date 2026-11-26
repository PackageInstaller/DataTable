using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigEmoteBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 54;

	public Hash128Key fingerprint => new Hash128Key(11453297844298857648uL, 8618163366653788923uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public EmoteIndexType mouthEmote => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public EmoteIndexType emoteIndexType => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public EmoteIndexType eyeEmote => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public bool separateConfig => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 48);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 49);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 50);

	public bool resetToNormal => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 51);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 52);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 53);

	public static bool operator ==(ConfigEmoteBehaviorData a, ConfigEmoteBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigEmoteBehaviorData a, ConfigEmoteBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigEmoteBehaviorData? a, ConfigEmoteBehaviorData? b)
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

	public static bool operator !=(ConfigEmoteBehaviorData? a, ConfigEmoteBehaviorData? b)
	{
		return !(a == b);
	}
}
