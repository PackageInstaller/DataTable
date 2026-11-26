using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigMoveControlBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 65;

	public Hash128Key fingerprint => new Hash128Key(12282405166518282222uL, 747361519193032805uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public ConfigToggleableValue_Boolean autoMove => new ConfigToggleableValue_Boolean
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 8)
	};

	public ConfigToggleableValue_TranslationMethod translationMethod => new ConfigToggleableValue_TranslationMethod
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public ConfigToggleableValue_Single moveSpeed => new ConfigToggleableValue_Single
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public ConfigToggleableValue_Single moveSpeedSharpness => new ConfigToggleableValue_Single
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 20)
	};

	public ConfigToggleableValue_Single rotationAngleSpeed => new ConfigToggleableValue_Single
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 24)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 56);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 57);

	public bool useNewMoveControl => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 58);

	public bool forwardMove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 59);

	public bool canRotate => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 60);

	public bool canMove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 61);

	public bool muteApplyRootMotion => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 62);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 63);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 64);

	public static bool operator ==(ConfigMoveControlBehaviorData a, ConfigMoveControlBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigMoveControlBehaviorData a, ConfigMoveControlBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigMoveControlBehaviorData? a, ConfigMoveControlBehaviorData? b)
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

	public static bool operator !=(ConfigMoveControlBehaviorData? a, ConfigMoveControlBehaviorData? b)
	{
		return !(a == b);
	}
}
