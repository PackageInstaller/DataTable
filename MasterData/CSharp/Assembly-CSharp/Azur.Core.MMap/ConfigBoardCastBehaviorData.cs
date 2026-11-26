using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigBoardCastBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 78;

	public Hash128Key fingerprint => new Hash128Key(3100736646236577492uL, 605459802027678566uL);

	public ConfigSetBehaviorTreeInfo setBehaviorTreeInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigSetBehaviorTreeInfo
				{
					pointerOffset = _pointerOffset
				};
			}
			return default;
		}
	}

	public VString stringValueVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 17);

	public string stringValue => stringValueVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 21);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 25);

	public BoardCastBehaviorData.BoardCastType boardCastType => (BoardCastBehaviorData.BoardCastType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 29);

	public EBoardCastEventType eventType => (EBoardCastEventType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 33);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 37);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 41);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 45);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 49);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 53);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 57);

	public int value => AzurConfigReadHelper.ReadInt32(_pointerOffset, 61);

	public int eventID => AzurConfigReadHelper.ReadInt32(_pointerOffset, 65);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 69);

	public bool boolValue => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 73);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 74);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 75);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public static bool operator ==(ConfigBoardCastBehaviorData a, ConfigBoardCastBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBoardCastBehaviorData a, ConfigBoardCastBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBoardCastBehaviorData? a, ConfigBoardCastBehaviorData? b)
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

	public static bool operator !=(ConfigBoardCastBehaviorData? a, ConfigBoardCastBehaviorData? b)
	{
		return !(a == b);
	}
}
