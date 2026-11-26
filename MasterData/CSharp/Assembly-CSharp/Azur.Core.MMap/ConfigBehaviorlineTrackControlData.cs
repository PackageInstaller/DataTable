using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigBehaviorlineTrackControlData : IAzurConfig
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

	public int bodySize => 30;

	public Hash128Key fingerprint => new Hash128Key(11239456265928054152uL, 17245750277369418417uL);

	public long subSkillUniqueId => AzurConfigReadHelper.ReadInt64(_pointerOffset, 0);

	public VString moveGroupVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string moveGroup => moveGroupVS.value;

	public ConfigArray<ConfigBehaviorlineControlData> behaviorlineControl => AzurConfigReadHelper.ReadArray<ConfigBehaviorlineControlData>(_pointerOffset, 12);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int trackIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int trackGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public bool mute => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 28);

	public bool multiplayerDisabled => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 29);

	public static bool operator ==(ConfigBehaviorlineTrackControlData a, ConfigBehaviorlineTrackControlData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBehaviorlineTrackControlData a, ConfigBehaviorlineTrackControlData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBehaviorlineTrackControlData? a, ConfigBehaviorlineTrackControlData? b)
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

	public static bool operator !=(ConfigBehaviorlineTrackControlData? a, ConfigBehaviorlineTrackControlData? b)
	{
		return !(a == b);
	}
}
