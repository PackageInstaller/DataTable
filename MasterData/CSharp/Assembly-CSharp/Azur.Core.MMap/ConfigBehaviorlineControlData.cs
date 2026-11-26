using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigBehaviorlineControlData : IAzurConfig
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

	public int bodySize => 63;

	public Hash128Key fingerprint => new Hash128Key(279623399016862616uL, 569254778291025846uL);

	public Color color => AzurConfigReadHelper.Read<Color>(_pointerOffset, 0);

	public VString trackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string trackName => trackNameVS.value;

	public VString nameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 20);

	public string name => nameVS.value;

	public VString lineIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string lineIndex => lineIndexVS.value;

	public ConfigArray<int> eventFrame => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 28);

	public ConfigArray<UObjectId> behaviorList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 32);

	public EBehaviorSaveType behaviorSaveType => (EBehaviorSaveType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int endFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int trackGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int trackIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 60);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 61);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 62);

	public static bool operator ==(ConfigBehaviorlineControlData a, ConfigBehaviorlineControlData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBehaviorlineControlData a, ConfigBehaviorlineControlData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBehaviorlineControlData? a, ConfigBehaviorlineControlData? b)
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

	public static bool operator !=(ConfigBehaviorlineControlData? a, ConfigBehaviorlineControlData? b)
	{
		return !(a == b);
	}
}
