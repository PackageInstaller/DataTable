using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigSetLockTargetBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 95;

	public Hash128Key fingerprint => new Hash128Key(18117272009683122456uL, 16924568069487035563uL);

	public Vector3 offset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<ConfigKeyFrameData_SetLockTargetBehaviorData> keyFrameDatas => AzurConfigReadHelper.ReadArray<ConfigKeyFrameData_SetLockTargetBehaviorData>(_pointerOffset, 16);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 20);

	public ConfigArray<ELockConditionType> lockConditionType => AzurConfigReadHelper.ReadArray<ELockConditionType>(_pointerOffset, 24);

	public ConfigArray<UObjectId> elementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 28);

	public ELockSelectTargetType lockSelectTargetType => (ELockSelectTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public ETargetType targetType => (ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public float useDirection => AzurConfigReadHelper.ReadSingle(_pointerOffset, 68);

	public float alertRange => AzurConfigReadHelper.ReadSingle(_pointerOffset, 72);

	public float range => AzurConfigReadHelper.ReadSingle(_pointerOffset, 76);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 80);

	public bool setWhenTargetNotNull => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 84);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 85);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 86);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 87);

	public bool lowerPriorityIfSelected => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 88);

	public bool cacheTargetPosition => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 89);

	public bool useCacheTargetPosition => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 90);

	public bool excludePet => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 91);

	public bool checkAngle => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 92);

	public bool onlyWhenTargetDyingOrDead => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 93);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 94);

	public static bool operator ==(ConfigSetLockTargetBehaviorData a, ConfigSetLockTargetBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSetLockTargetBehaviorData a, ConfigSetLockTargetBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSetLockTargetBehaviorData? a, ConfigSetLockTargetBehaviorData? b)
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

	public static bool operator !=(ConfigSetLockTargetBehaviorData? a, ConfigSetLockTargetBehaviorData? b)
	{
		return !(a == b);
	}
}
