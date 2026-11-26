using Azur.Core.Collection;
using Azur.GlobalDefine;
using Lengs.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigInjectToTargetBehaviorV2Data : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 299;

	public Hash128Key fingerprint => new Hash128Key(5833967937654613242uL, 9775473481122032422uL);

	public MyVector3 noTargetOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 raycastLaunchEuler => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 raycastLaunchOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 size => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public MyVector3 euler => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 96);

	public MyVector3 offset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 120);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 144);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString bindTransformNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 148);

	public string bindTransformName => bindTransformNameVS.value;

	public ConfigArray<ConfigDetectCountStruct> detectCountStructs => AzurConfigReadHelper.ReadArray<ConfigDetectCountStruct>(_pointerOffset, 152);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 156);

	public ConfigArray<UObjectId> toOwnElementDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 160);

	public ConfigArray<UObjectId> elementIdDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 164);

	public ConfigArray<int> toOwnElements => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 168);

	public ConfigArray<int> elementIds => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 172);

	public ConfigArray<ConfigKeyFrameData_InjectToTargetBehaviorV2Data> keyFrameDatas => AzurConfigReadHelper.ReadArray<ConfigKeyFrameData_InjectToTargetBehaviorV2Data>(_pointerOffset, 176);

	public ECollisionLayer collisionLayer => (ECollisionLayer)AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public EElementInjectType injectType => (EElementInjectType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public EEntityElementalType elementalType => (EEntityElementalType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public InjectToTargetBehaviorV2Data.EInjectDirectlyTargetType injectDirectlyTargetType => (InjectToTargetBehaviorV2Data.EInjectDirectlyTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public ELayerBit raycastLayerMask => (ELayerBit)AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public InjectToTargetBehaviorV2Data.ELockType lockType => (InjectToTargetBehaviorV2Data.ELockType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 200);

	public InjectToTargetBehaviorV2Data.EPositionType positionType => (InjectToTargetBehaviorV2Data.EPositionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 204);

	public ETargetType targetType => (ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 208);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 212);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 216);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 220);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 224);

	public int cutGrassMaxNum => AzurConfigReadHelper.ReadInt32(_pointerOffset, 228);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 232);

	public int interval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 236);

	public int toOwnInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 240);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 244);

	public int toOwnMaxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 248);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 252);

	public int maxTargetCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 256);

	public int damageEffectId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 260);

	public float verticalAngleUpLimit => AzurConfigReadHelper.ReadSingle(_pointerOffset, 264);

	public float onGroundMaxHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 268);

	public float onGroundMinHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 272);

	public float cutGrassMaxRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 276);

	public float ringAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 280);

	public float verticalAngleDownLimit => AzurConfigReadHelper.ReadSingle(_pointerOffset, 284);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 288);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 289);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 290);

	public bool useSelfSource => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 291);

	public bool useRaycast => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 292);

	public bool verticalFollowTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 293);

	public bool preventRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 294);

	public bool toGround => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 295);

	public bool unFollow => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 296);

	public bool enableCutGrass => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 297);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 298);

	public static bool operator ==(ConfigInjectToTargetBehaviorV2Data a, ConfigInjectToTargetBehaviorV2Data b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigInjectToTargetBehaviorV2Data a, ConfigInjectToTargetBehaviorV2Data b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigInjectToTargetBehaviorV2Data? a, ConfigInjectToTargetBehaviorV2Data? b)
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

	public static bool operator !=(ConfigInjectToTargetBehaviorV2Data? a, ConfigInjectToTargetBehaviorV2Data? b)
	{
		return !(a == b);
	}
}
