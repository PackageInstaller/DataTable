using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigSkillTimelineData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 85;

	public Hash128Key fingerprint => new Hash128Key(1491044377692485236uL, 10240589492017232896uL);

	public VString timelinePathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string timelinePath => timelinePathVS.value;

	public VString leftTimelinePathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string leftTimelinePath => leftTimelinePathVS.value;

	public VString rightTimelinePathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string rightTimelinePath => rightTimelinePathVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 16);

	public ConfigMyCurve curve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 20)
	};

	public SkillTimelineData.ESkillTimelineTag tags => (SkillTimelineData.ESkillTimelineTag)AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public ETimelineBindType timelineBindType => (ETimelineBindType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int hide2DUIFlags => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int CancelCameraFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int curveTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public int hideUnitFlags => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public bool forceHighestPriority => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool CanCancelCamera => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool enableInLookAt => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool needFollow => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 81);

	public bool fitTimelineBySide => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 82);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 83);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 84);

	public static bool operator ==(ConfigSkillTimelineData a, ConfigSkillTimelineData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSkillTimelineData a, ConfigSkillTimelineData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSkillTimelineData? a, ConfigSkillTimelineData? b)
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

	public static bool operator !=(ConfigSkillTimelineData? a, ConfigSkillTimelineData? b)
	{
		return !(a == b);
	}
}
