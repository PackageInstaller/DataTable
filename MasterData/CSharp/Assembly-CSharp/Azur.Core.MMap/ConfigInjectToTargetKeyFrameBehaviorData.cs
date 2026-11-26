using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigInjectToTargetKeyFrameBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 146;

	public Hash128Key fingerprint => new Hash128Key(17713191375048312735uL, 12768231765869753918uL);

	public VString selectedStateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string selectedStateName => selectedStateNameVS.value;

	public VString selectedClipNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string selectedClipName => selectedClipNameVS.value;

	public VString effectPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string effectPath => effectPathVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<VString> customStrings => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 16);

	public ConfigArray<UObjectId> elementBaseDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 20);

	public ConfigArray<UObjectId> toOwnElementBaseDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 24);

	public ConfigArray<ConfigDetectCountStruct> detectCountStructs => AzurConfigReadHelper.ReadArray<ConfigDetectCountStruct>(_pointerOffset, 28);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 32);

	public ConfigArray<ConfigKeyFrameData_InjectToTargetKeyFrameBehaviorData> keyFrameDatas => AzurConfigReadHelper.ReadArray<ConfigKeyFrameData_InjectToTargetKeyFrameBehaviorData>(_pointerOffset, 36);

	public ConfigArray<Vector3Int> customVector3Ints => AzurConfigReadHelper.ReadArray<Vector3Int>(_pointerOffset, 40);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 44);

	public ConfigArray<MyFloat> customFloats => AzurConfigReadHelper.ReadArray<MyFloat>(_pointerOffset, 48);

	public ConfigArray<int> customInts => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 52);

	public ECollisionLayer collisionLayer => (ECollisionLayer)AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public EEntityElementalType elementalType => (EEntityElementalType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public ETargetType targetType => (ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public int cutGrassMaxNum => AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public int damageEffectId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public int interval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public int maxTargetCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int maxTotalCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int lockType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int toOwnMaxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int toOwnInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public float verticalAngleUpLimit => AzurConfigReadHelper.ReadSingle(_pointerOffset, 128);

	public float cutGrassMaxRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 132);

	public float verticalAngleDownLimit => AzurConfigReadHelper.ReadSingle(_pointerOffset, 136);

	public bool enableCutGrass => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 140);

	public bool verticalFollowTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 141);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 142);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 143);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 144);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 145);

	public static bool operator ==(ConfigInjectToTargetKeyFrameBehaviorData a, ConfigInjectToTargetKeyFrameBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigInjectToTargetKeyFrameBehaviorData a, ConfigInjectToTargetKeyFrameBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigInjectToTargetKeyFrameBehaviorData? a, ConfigInjectToTargetKeyFrameBehaviorData? b)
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

	public static bool operator !=(ConfigInjectToTargetKeyFrameBehaviorData? a, ConfigInjectToTargetKeyFrameBehaviorData? b)
	{
		return !(a == b);
	}
}
