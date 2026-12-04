using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class BoundaryListenerComponent : BaseComponent
{
	[DontSerialize]
	private BoundaryListenerComponent_InBoundaryList_OnRepNotify _OnRep_InBoundaryList;

	[DontSerialize]
	public CombatActor BindCombatActor;

	[DontSerialize]
	public bool ForceResetEnter;

	[DontSerialize]
	public List<uint> FrameEnterList = new List<uint>();

	[DontSerialize]
	public List<uint> FrameExitList = new List<uint>();

	[DontSerialize]
	public List<uint> StayEntityList = new List<uint>();

	[DontSerialize]
	public HashSet<uint> StayEntitySet = new HashSet<uint>();

	[DontSerialize]
	public List<uint> CachedStayEntityList = new List<uint>();

	[DontSerialize]
	public HashSet<uint> CachedStayEntitySet = new HashSet<uint>();

	[DontSerialize]
	public int CurPlayerTeamNum;

	[DontSerialize]
	public int CurMonsterTeamNum;

	[DontSerialize]
	public EInBoundaryListenerTeam LastInBoudaryTeamType;

	[DontSerialize]
	public float RadiusSqr;

	[DontSerialize]
	public int CollisionTraceLayer;

	public EInBoundaryListenerTeam CurInBoudaryTeamType;

	[ValueChangeNotify]
	public VersionList<uint> InBoundaryList = new VersionList<uint>();

	public EBoundaryListenerShape ListenerShape;

	public float3 Center = float3.zero;

	public float Radius;

	public float3 HalfExtents = float3.zero;

	[DontSerialize]
	public List<float2> IrregularPoints;

	[DontSerialize]
	private float3 mBoundaryCenter = float3.zero;

	[DontSerialize]
	private quaternion mBoundaryRotation = quaternion.identity;

	[DontSerialize]
	private quaternion mInverseBoundaryRotation = quaternion.identity;

	[DontSerialize]
	public uint LastCheckFrame;

	[DontSerialize]
	private uint CalcBoundaryFrame;

	public BoundaryListenerComponent_InBoundaryList_OnRepNotify OnRep_InBoundaryList
	{
		get
		{
			if (_OnRep_InBoundaryList == null)
			{
				_OnRep_InBoundaryList = new BoundaryListenerComponent_InBoundaryList_OnRepNotify();
			}
			return _OnRep_InBoundaryList;
		}
	}

	public bool Has_OnRep_InBoundaryList => _OnRep_InBoundaryList != null;

	public void SetAndSimulateOnRepInBoundaryList(World world, VersionList<uint> newValue)
	{
		OnRep_InBoundaryList.SaveOldValueParam(InBoundaryList);
		OnRep_InBoundaryList.SaveNewValueParam(newValue);
		InBoundaryList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_InBoundaryList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_InBoundaryList?.Reset();
	}

	public float3 GetBoundaryCenter(World _world)
	{
		CheckCalcBoundaryParams(_world);
		return mBoundaryCenter;
	}

	public float GetIrregularHeightOffset(World _world)
	{
		return BindCombatActor.GetLogicPos().y + Center.y;
	}

	public quaternion GetBoundaryRotation(World _world)
	{
		CheckCalcBoundaryParams(_world);
		return mBoundaryRotation;
	}

	public quaternion GetInverseBoundaryRotation(World _world)
	{
		CheckCalcBoundaryParams(_world);
		return mInverseBoundaryRotation;
	}

	private void CheckCalcBoundaryParams(World _world)
	{
		if (_world != null && _world.CommandFrame != CalcBoundaryFrame)
		{
			CalcBoundaryCenter();
			CalcBoundaryRotation();
			CalcBoundaryFrame = _world.CommandFrame;
		}
	}

	private void CalcBoundaryCenter()
	{
		if (BindCombatActor == null)
		{
			mBoundaryCenter = float3.zero;
		}
		else
		{
			mBoundaryCenter = BindCombatActor.GetLogicPos() + (BindCombatActor.GetLogicRotation().ToQuaternion() * Center.ToVector3()).ToFloat3();
		}
	}

	private void CalcBoundaryRotation()
	{
		mBoundaryRotation = ((BindCombatActor == null) ? quaternion.identity : BindCombatActor.GetLogicRotation());
		mInverseBoundaryRotation = math.inverse(mBoundaryRotation);
	}

	public bool CalcInBoundaryMathematically(World _world, uint _targetEntityId, bool _ignoreHeight)
	{
		if (_world == null)
		{
			return false;
		}
		return CalcInBoundaryMathematically(_world, _world.GetEntity(_targetEntityId), _ignoreHeight);
	}

	public bool CalcInBoundaryMathematically(World _world, Entity _targetEntity, bool _ignoreHeight)
	{
		if (_world == null)
		{
			return false;
		}
		if (_targetEntity == null)
		{
			return false;
		}
		if (_ignoreHeight)
		{
			CombatActor combatActor = PawnUtil.GetCombatActor(_targetEntity);
			if (combatActor == null)
			{
				return false;
			}
			return SampleCalcInBoundaryMathematically(_world, combatActor.GetLogicPos());
		}
		return CalcInBoundaryMathematicallyWithHeight(_world, _targetEntity);
	}

	public bool SampleCalcInBoundaryMathematically(World _world, float3 logicPos)
	{
		if (EBoundaryListenerShape.Irregular == ListenerShape)
		{
			return CheckInIrregular(logicPos, ignoreHeight: true);
		}
		float3 float5 = logicPos - GetBoundaryCenter(_world);
		if (math.lengthsq(float5) > RadiusSqr)
		{
			return false;
		}
		if (EBoundaryListenerShape.Sphere == ListenerShape)
		{
			return true;
		}
		float3 float6 = math.rotate(GetInverseBoundaryRotation(_world), float5);
		if (math.abs(float6.x) > HalfExtents.x || math.abs(float6.y) > HalfExtents.y || math.abs(float6.z) > HalfExtents.z)
		{
			return false;
		}
		return true;
	}

	private bool CalcInBoundaryMathematicallyWithHeight(World _world, Entity _targetEntity)
	{
		if (BindCombatActor != null && BindCombatActor is CombatActorInteract combatActorInteract)
		{
			combatActorInteract.GetInstanceXls();
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(_targetEntity);
		if (combatActor == null)
		{
			return false;
		}
		if (EBoundaryListenerShape.Irregular == ListenerShape)
		{
			return CheckInIrregular(combatActor.GetLogicPos(), ignoreHeight: false, GetIrregularHeightOffset(_world), Radius);
		}
		float3 float5 = combatActor.GetLogicPos() - GetBoundaryCenter(_world);
		float num = math.lengthsq(float5);
		float3 float6 = math.rotate(GetInverseBoundaryRotation(_world), float5);
		if (num < RadiusSqr)
		{
			if (EBoundaryListenerShape.Sphere == ListenerShape)
			{
				return true;
			}
			if (EBoundaryListenerShape.OBB == ListenerShape && math.abs(float6.x) < HalfExtents.x && math.abs(float6.y) < HalfExtents.y && math.abs(float6.z) < HalfExtents.z)
			{
				return true;
			}
		}
		if (!(_targetEntity.GetEntityActor<IEntityActor>() is IColliderDetail colliderDetail))
		{
			return false;
		}
		float height = colliderDetail.GetHeight();
		float radius = colliderDetail.GetRadius();
		float num2 = math.max(radius, height) + Radius;
		if (num > num2 * num2)
		{
			return false;
		}
		float3 float7 = new float3(float6.x - radius, float6.y, float6.z - radius);
		float3 float8 = new float3(float6.x + radius, float6.y + height, float6.z + radius);
		float num3 = math.min(float8.x, math.max(float7.x, 0f));
		float num4 = math.min(float8.y, math.max(float7.y, 0f));
		float num5 = math.min(float8.z, math.max(float7.z, 0f));
		if (num3 * num3 + num4 * num4 + num5 * num5 > RadiusSqr)
		{
			return false;
		}
		if (EBoundaryListenerShape.Sphere == ListenerShape)
		{
			return true;
		}
		if (float8.x < 0f - HalfExtents.x || float7.x > HalfExtents.x)
		{
			return false;
		}
		if (float8.y < 0f - HalfExtents.y || float7.y > HalfExtents.y)
		{
			return false;
		}
		if (float8.z < 0f - HalfExtents.z || float7.z > HalfExtents.z)
		{
			return false;
		}
		return true;
	}

	private bool CheckInIrregular(float3 worldPos, bool ignoreHeight, float startPosY = 0f, float height = 0f)
	{
		if (!ignoreHeight && (worldPos.y < startPosY || worldPos.y > startPosY + height))
		{
			return false;
		}
		if (IrregularPoints == null || IrregularPoints.Count < 3)
		{
			return false;
		}
		float2 float5 = new float2(worldPos.x, worldPos.z);
		int num = 0;
		for (int i = 0; i < IrregularPoints.Count; i++)
		{
			float2 float6 = IrregularPoints[i];
			float2 float7 = IrregularPoints[(i + 1) % IrregularPoints.Count];
			if (float6.y > float5.y != float7.y > float5.y)
			{
				float num2 = (float7.x - float6.x) * (float5.y - float6.y) / (float7.y - float6.y) + float6.x;
				if (float5.x < num2)
				{
					num++;
				}
			}
		}
		return num % 2 == 1;
	}

	public bool CheckInBoundary(uint _entityId)
	{
		return StayEntitySet.Contains(_entityId);
	}

	public bool CheckInBoundary(Entity _entity)
	{
		if (_entity == null)
		{
			return false;
		}
		return CheckInBoundary(_entity.ID);
	}

	public void AddTraceLayer(int _entityTypeInt)
	{
		switch (_entityTypeInt)
		{
		case 3:
			CollisionTraceLayer |= 8;
			CollisionTraceLayer |= 16;
			break;
		case 1001:
			CollisionTraceLayer |= 8;
			CollisionTraceLayer |= 16;
			break;
		case 1003:
			CollisionTraceLayer |= 64;
			break;
		case 1013:
			CollisionTraceLayer |= 256;
			break;
		}
	}

	public bool CheckTraceLayer(int _entityTypeInt)
	{
		switch (_entityTypeInt)
		{
		case 3:
			if ((CollisionTraceLayer & 8) <= 0)
			{
				return (CollisionTraceLayer & 0x10) > 0;
			}
			return true;
		case 1001:
			if ((CollisionTraceLayer & 8) <= 0)
			{
				return (CollisionTraceLayer & 0x10) > 0;
			}
			return true;
		case 1003:
			return (CollisionTraceLayer & 0x40) > 0;
		case 1013:
			return (CollisionTraceLayer & 0x100) > 0;
		default:
			return false;
		}
	}

	public void ResetTraceLayer()
	{
		CollisionTraceLayer = 0;
	}

	public void ResetList()
	{
		FrameEnterList.Clear();
		FrameExitList.Clear();
		StayEntityList.Clear();
		StayEntitySet.Clear();
		CachedStayEntityList.Clear();
		CachedStayEntitySet.Clear();
		InBoundaryList.Clear();
	}

	public override void OnReset()
	{
		ResetTraceLayer();
		ResetList();
		ForceResetEnter = false;
		LastCheckFrame = 0u;
		BindCombatActor = null;
		ListenerShape = EBoundaryListenerShape.None;
		Center = float3.zero;
		Radius = 0f;
		RadiusSqr = 0f;
		HalfExtents = float3.zero;
		CalcBoundaryFrame = 0u;
		mBoundaryCenter = float3.zero;
		mBoundaryRotation = quaternion.identity;
		mInverseBoundaryRotation = quaternion.identity;
		CurPlayerTeamNum = 0;
		CurMonsterTeamNum = 0;
		LastInBoudaryTeamType = EInBoundaryListenerTeam.NoPlayerOrMonster;
		CurInBoudaryTeamType = EInBoundaryListenerTeam.NoPlayerOrMonster;
	}
}
