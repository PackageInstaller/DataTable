using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientInGameScanSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, IMonoUpdateSystem, ILeaveStateSystem
{
	private const int EntranceVFXConfigId = 700001;

	private const int BoxVFXConfigId = 200020;

	private float BoxInfoDelayTime = 1f;

	private float BoxInfoOffsetTime = 0.8f;

	private Entity targetBoxEntity;

	private long boxVFXToken;

	private float leftTime;

	private bool mWaitLocalRole;

	public float scanRimSpeed = 5f;

	public void EnterState()
	{
		mWaitLocalRole = true;
		_TryDoScan();
	}

	public void MonoUpdate(float _dt)
	{
		_TryDoScan();
		if (targetBoxEntity == null)
		{
			return;
		}
		leftTime -= _dt;
		if (!(leftTime < 0f))
		{
			return;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(targetBoxEntity);
		if (combatActor != null)
		{
			PlayTreasureBoxVFX(targetBoxEntity, combatActor.GetLogicPos());
			MonoSingleton<UIViewManager>.Instance.OpenScreen("TreasureBoxoTipPanelController", new CommmonIntParamData
			{
				value = 110040
			});
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenShow("DirectionGuideMultiPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.ShowScreen("DirectionGuideMultiPanelController");
			}
		}
		targetBoxEntity = null;
	}

	public void LeaveState()
	{
		if (boxVFXToken > 0)
		{
			VFXUtils.DeSpawnVFX(GetWorld(), boxVFXToken);
			boxVFXToken = 0L;
		}
	}

	private void _TryDoScan()
	{
		if (!mWaitLocalRole)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(GetWorld());
		if (entity == null)
		{
			return;
		}
		mWaitLocalRole = false;
		float3 logicPosition = entity.GetComponent<TransformPositionComponent>().LogicPosition;
		PlayEntranceVFX(entity);
		float num = 0f;
		IMatcher matcher = Matcher.AnyOfTags(1009);
		Entity[] entities = _context.GetGroup(matcher).GetEntities();
		foreach (Entity entity2 in entities)
		{
			InteractEntityActor4Client entityActor = GetWorld().GetEntityActor<InteractEntityActor4Client>(entity2);
			if (entityActor == null)
			{
				continue;
			}
			_ = entity2.GetComponent<InteractModelDataComponent>()?.InstanceXls;
			if (entityActor.CheckSubLogicType(EInteractTypeEnum.TreasureBox))
			{
				float3 logicPos = PawnUtil.GetCombatActor(entity2).GetLogicPos();
				float num2 = Calcu2DDisSqr(logicPosition, logicPos);
				if (targetBoxEntity == null)
				{
					targetBoxEntity = entity2;
					num = num2;
				}
				else if (num2 < num)
				{
					targetBoxEntity = entity2;
					num = num2;
				}
			}
		}
		float x = math.sqrt(num);
		if (scanRimSpeed > 0f)
		{
			leftTime = CalculateTimeToReachDistance(x) - BoxInfoOffsetTime;
		}
		else
		{
			leftTime = BoxInfoDelayTime;
		}
	}

	private void PlayEntranceVFX(Entity roleEntity)
	{
		RoleEntityActor4Client entityActor = GetWorld().GetEntityActor<RoleEntityActor4Client>(roleEntity);
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = 700001;
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = roleEntity.ID);
		oneObject.Position = entityActor.GetAvatarPosition();
		if (CameraUtil.GetCameraEntityActor(GetWorld()) is CameraEntityActor4Client cameraEntityActor4Client)
		{
			oneObject.Parent = cameraEntityActor4Client.Camera.transform;
		}
		VFXUtils.SpawnAsyncVFX(GetWorld(), oneObject);
	}

	private void PlayTreasureBoxVFX(Entity boxEntity, float3 pos)
	{
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = 200020;
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = boxEntity.ID);
		oneObject.Position = pos;
		oneObject.Rotation = new quaternion(0f, 0f, 0f, 1f);
		oneObject.Scale = new float3(2.5f, 2.5f, 2.5f);
		boxVFXToken = VFXUtils.SpawnAsyncVFX(GetWorld(), oneObject);
	}

	private float Calcu2DDisSqr(float3 pos1, float3 pos2)
	{
		float num = pos1.x - pos2.x;
		float num2 = pos1.z - pos2.z;
		return num * num + num2 * num2;
	}

	public float CalculateTimeToReachDistance(float x)
	{
		float num = math.pow(x / (scanRimSpeed * 0.6f), 1f / 3f);
		if (num > 10f)
		{
			num = x / (scanRimSpeed * 60f);
		}
		return num;
	}
}
