using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigSelfColliderKeyFrameBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 73;

	public Hash128Key fingerprint => new Hash128Key(2698912581578931110uL, 9386053703424093904uL);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<VString> customStrings => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 4);

	public ConfigArray<int> customInts => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public ConfigArray<MyFloat> customFloats => AzurConfigReadHelper.ReadArray<MyFloat>(_pointerOffset, 12);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 16);

	public ConfigArray<Vector3Int> customVector3Ints => AzurConfigReadHelper.ReadArray<Vector3Int>(_pointerOffset, 20);

	public ConfigArray<ConfigMyCurve> customCurves => AzurConfigReadHelper.ReadArray<ConfigMyCurve>(_pointerOffset, 24);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 28);

	public ConfigArray<ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData> keyFrameData => AzurConfigReadHelper.ReadArray<ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData>(_pointerOffset, 32);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int selectColliderIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 68);

	public bool needRevert => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 69);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 70);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 71);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 72);

	public static bool operator ==(ConfigSelfColliderKeyFrameBehaviorData a, ConfigSelfColliderKeyFrameBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSelfColliderKeyFrameBehaviorData a, ConfigSelfColliderKeyFrameBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSelfColliderKeyFrameBehaviorData? a, ConfigSelfColliderKeyFrameBehaviorData? b)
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

	public static bool operator !=(ConfigSelfColliderKeyFrameBehaviorData? a, ConfigSelfColliderKeyFrameBehaviorData? b)
	{
		return !(a == b);
	}
}
