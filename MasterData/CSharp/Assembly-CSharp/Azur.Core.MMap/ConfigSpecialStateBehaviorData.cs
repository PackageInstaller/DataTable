using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigSpecialStateBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 175;

	public Hash128Key fingerprint => new Hash128Key(10315596653610836376uL, 9459788073530932204uL);

	public ConfigBindBoneInfo yBindBoneInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigBindBoneInfo
				{
					pointerOffset = _pointerOffset
				};
			}
			return default;
		}
	}

	public ConfigBindBoneInfo zBindBoneInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigBindBoneInfo
				{
					pointerOffset = _pointerOffset + 13
				};
			}
			return default;
		}
	}

	public ConfigBindBoneInfo xBindBoneInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigBindBoneInfo
				{
					pointerOffset = _pointerOffset + 26
				};
			}
			return default;
		}
	}

	public Vector3 eulerAngle => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 39);

	public Vector3 position => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 51);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 63);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString stringParamVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 67);

	public string stringParam => stringParamVS.value;

	public VString bindBoneNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 71);

	public string bindBoneName => bindBoneNameVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 75);

	public ConfigArray<float> lookatIKAngle => AzurConfigReadHelper.ReadArray<float>(_pointerOffset, 79);

	public ConfigMyCurve gravityCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 83)
	};

	public EBattlePropertyType battlePropertyType => (EBattlePropertyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 87);

	public SpecialStateBehaviorData.EModifyBindBoneType modifyBindBoneType => (SpecialStateBehaviorData.EModifyBindBoneType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 91);

	public SpecialStateBehaviorData.ESpecialStateBehaviorType specialStateType => (SpecialStateBehaviorData.ESpecialStateBehaviorType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 95);

	public SpecialStateBehaviorData.SpecialState specialState => (SpecialStateBehaviorData.SpecialState)AzurConfigReadHelper.ReadInt32(_pointerOffset, 99);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 103);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 107);

	public int exitBlendTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 111);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 115);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 119);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 123);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 127);

	public int centerType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 131);

	public int monsterIdx => AzurConfigReadHelper.ReadInt32(_pointerOffset, 135);

	public int worldMapId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 139);

	public int storyId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 143);

	public int guideId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 147);

	public int intParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 151);

	public int intParam => AzurConfigReadHelper.ReadInt32(_pointerOffset, 155);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 159);

	public float floatParam => AzurConfigReadHelper.ReadSingle(_pointerOffset, 163);

	public bool useMonsterRotation => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 167);

	public bool useOverrideLookIKAngle => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 168);

	public bool boolParam1 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 169);

	public bool boolParam => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 170);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 171);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 172);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 173);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 174);

	public static bool operator ==(ConfigSpecialStateBehaviorData a, ConfigSpecialStateBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSpecialStateBehaviorData a, ConfigSpecialStateBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSpecialStateBehaviorData? a, ConfigSpecialStateBehaviorData? b)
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

	public static bool operator !=(ConfigSpecialStateBehaviorData? a, ConfigSpecialStateBehaviorData? b)
	{
		return !(a == b);
	}
}
