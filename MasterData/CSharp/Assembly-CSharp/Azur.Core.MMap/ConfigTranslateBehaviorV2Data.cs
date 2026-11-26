using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTranslateBehaviorV2Data : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 206;

	public Hash128Key fingerprint => new Hash128Key(17702046520031395064uL, 2099963191528519828uL);

	public Vector3 offsetPosition => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 reboundFxOffsetPosition => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 reboundFxOffsetEuler => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public Vector3 reboundFxScale => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 36);

	public VString reboundFxMediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 48);

	public string reboundFxMediaPackName => reboundFxMediaPackNameVS.value;

	public VString blackBoardNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string blackBoardName => blackBoardNameVS.value;

	public VString recordPosIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string recordPosIndex => recordPosIndexVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 60);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<UObjectId> reboundElementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 64);

	public ConfigArray<ConfigRandomPos> randomPositions => AzurConfigReadHelper.ReadArray<ConfigRandomPos>(_pointerOffset, 68);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 72);

	public ConfigMyCurve xDistanceCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 76)
	};

	public ConfigMyCurve zDistanceCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 80)
	};

	public ConfigMyCurve distanceCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 84)
	};

	public ConfigMyCurve heightCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 88)
	};

	public TranslateBehaviorV2Data.EAngleOffsetType posOffsetType => (TranslateBehaviorV2Data.EAngleOffsetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 92);

	public TranslateBehaviorV2Data.EAngleOffsetType angleOffsetType => (TranslateBehaviorV2Data.EAngleOffsetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public TranslateBehaviorV2Data.EOrientationType orientationType => (TranslateBehaviorV2Data.EOrientationType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public TranslateBehaviorV2Data.ETranslateTargetAxis targetAxis => (TranslateBehaviorV2Data.ETranslateTargetAxis)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public TranslateBehaviorV2Data.ETranslateTargetType targetType => (TranslateBehaviorV2Data.ETranslateTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public TranslateBehaviorV2Data.ETranslateType type => (TranslateBehaviorV2Data.ETranslateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int maxReboundCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int reboundFxDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int followItemId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public float m_angleOffset => AzurConfigReadHelper.ReadSingle(_pointerOffset, 156);

	public float reboundLossMoveDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 160);

	public float reboundLossSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 164);

	public float moveSpeed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 168);

	public float maxDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 172);

	public float spacing => AzurConfigReadHelper.ReadSingle(_pointerOffset, 176);

	public float maxHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 180);

	public float heightDiff => AzurConfigReadHelper.ReadSingle(_pointerOffset, 184);

	public float moveDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 188);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 192);

	public bool followForward => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 193);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 194);

	public bool ground => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 195);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 196);

	public bool toGround => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 197);

	public bool ignoreLookAt => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 198);

	public bool translateInCamera => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 199);

	public bool ignoreEntityCollision => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 200);

	public bool accumulatedVelocity => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 201);

	public bool customSpace => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 202);

	public bool addSpacingToCustomSpace => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 203);

	public bool awayFrom => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 204);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 205);

	public static bool operator ==(ConfigTranslateBehaviorV2Data a, ConfigTranslateBehaviorV2Data b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTranslateBehaviorV2Data a, ConfigTranslateBehaviorV2Data b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTranslateBehaviorV2Data? a, ConfigTranslateBehaviorV2Data? b)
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

	public static bool operator !=(ConfigTranslateBehaviorV2Data? a, ConfigTranslateBehaviorV2Data? b)
	{
		return !(a == b);
	}
}
