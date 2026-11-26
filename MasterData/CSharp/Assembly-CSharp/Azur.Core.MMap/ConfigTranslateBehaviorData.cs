using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigTranslateBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 77;

	public Hash128Key fingerprint => new Hash128Key(15442772955618744179uL, 14626087552338060147uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 4);

	public ConfigMyCurve distanceCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 8)
	};

	public ConfigMyCurve heightCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public TranslateBehaviorData.TranslateType type => (TranslateBehaviorData.TranslateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int time => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public float maxHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 52);

	public float speed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 56);

	public float moveDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 60);

	public float m_angleOffset => AzurConfigReadHelper.ReadSingle(_pointerOffset, 64);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 68);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 69);

	public bool stopWhenHit => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 70);

	public bool useIndicator => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 71);

	public bool stopSkillWhenEnd => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 72);

	public bool canBeAnyCollideStop => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 73);

	public bool ignoreBarrier => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 74);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 75);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public static bool operator ==(ConfigTranslateBehaviorData a, ConfigTranslateBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTranslateBehaviorData a, ConfigTranslateBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTranslateBehaviorData? a, ConfigTranslateBehaviorData? b)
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

	public static bool operator !=(ConfigTranslateBehaviorData? a, ConfigTranslateBehaviorData? b)
	{
		return !(a == b);
	}
}
