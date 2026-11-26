using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.World;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("家园宠物移动", 0)]
[Description("家园宠物移动")]
public class HomePetMove : HomeUpdateBaseAction
{
	public enum EHomePetMoveType
	{
		Position,
		ToPlayer,
		ToWarehouse
	}

	[Name("移动目标类型", 0)]
	public EHomePetMoveType targetKind;

	[Name("目标坐标", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> targetPosition;

	[Name("移动速度类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveSpeedType = EWorldMoveSpeedType.Custom;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("直接闪现", 0)]
	public BBParameter<bool> isBlink;

	[Name("被堵后也不闪现", 0)]
	public BBParameter<bool> noBlink;

	protected EntityHandle m_moveEntity;

	private DoMoveHandler m_moveHandler;

	private float lastCheckTime;

	private Vector3 lastCheckPos;

	private ulong petGuid;

	protected override string info => $"家园宠物移动 [{targetKind}]";

	protected override EStartStatus OnStart()
	{
		m_moveEntity = null;
		lastCheckTime = TimeManager.globalTime;
		lastCheckPos = entity.GetEntity<AliveEntity>().transform.position;
		if (entity.entity is HomePetEntity homePetEntity && homePetEntity != null)
		{
			petGuid = (homePetEntity?.homePetData?.GetPetObject()?.storeData?.guid).GetValueOrDefault();
			if (isBlink.GetValue())
			{
				BlinkToTarget();
				return EStartStatus.Success;
			}
			if (NavmeshHelper.SamplePosition(targetPosition.value, out var nearest, 3f))
			{
				targetPosition.SetValue(nearest);
			}
			if (targetKind == EHomePetMoveType.Position && CheckIsArrived())
			{
				EndAction();
				return EStartStatus.Success;
			}
			m_moveEntity = entity;
			DoMoveHandlerFactory movementProvider = homePetEntity.movementProvider;
			m_moveHandler = ClassManager.Get<DoMoveHandler>();
			DoMoveSystem system = entity.GetEntity<AliveEntity>().GetSystem<DoMoveSystem>();
			system.PostDataInterpolatedType = DoMoveSystem.PostPipelineType.Simple;
			HomePetPathMoveBehavior homePetPathMoveBehavior = movementProvider.HomePetPathMove(targetPosition.value);
			homePetPathMoveBehavior.IsFindPath = true;
			homePetPathMoveBehavior.FindPathInternalTime = 500f;
			homePetPathMoveBehavior.SetWorldMoveSpeed(moveSpeedType.GetValue(), moveSpeed.GetValue());
			homePetPathMoveBehavior.getDestFunc = _GetEndPos;
			List<SteeringBehavior> list = m_moveHandler.CreateOrGetNewBehaviors();
			list.Add(homePetPathMoveBehavior);
			list.Add(movementProvider.LookAtMoveDir());
			m_moveHandler.Init(movementProvider, list);
			m_moveHandler.WithAutoFinish(autoFinish: true);
			m_moveHandler.WithAngularVelocity(33000f);
			m_moveHandler.WithDirChangeSlerpTime(30000f);
			system.AddBehavior(m_moveHandler);
			EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildPosSync, InteruptMove);
			AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.PlayerGetInPetRange, InteruptMove);
			return EStartStatus.Running;
		}
		Debug.LogError("HomePetMove: worldEntity is null");
		return EStartStatus.Failure;
	}

	private void InteruptMove(EHomeStoreEvent id, VarList args)
	{
		if (petGuid != 0 && AzurWorld.HomeMgr.PetModule.IsPetInHomeBuildArea(petGuid))
		{
			EndAction(success: false);
		}
	}

	private void InteruptMove(EHomeEvents id, VarList args)
	{
		EndAction(success: false);
	}

	public Vector3 GetToPlayerPos()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return entity.GetEntity<AliveEntity>().transform.position;
		}
		Vector3 vector = controllingEntity.entity.transform.position - entity.GetEntity<AliveEntity>().transform.position;
		return vector.normalized * (vector.magnitude - 2f) + entity.GetEntity<AliveEntity>().transform.position;
	}

	public Vector3 CheckWarehousePos()
	{
		if (entity == null)
		{
			return Vector3.zero;
		}
		List<BaseHomeBuild> homeBuildsByType = AzurWorld.HomeMgr.GetHomeBuildsByType(WorldMapBuildType.WmbtStorehouse);
		BaseHomeBuild baseHomeBuild = null;
		float num = 100000000f;
		foreach (BaseHomeBuild item in homeBuildsByType)
		{
			float sqrMagnitude = (item.root.position - entity.GetEntity<AliveEntity>().transform.position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				baseHomeBuild = item;
			}
		}
		if (baseHomeBuild != null)
		{
			Vector3 vector = baseHomeBuild.buildNode.transform.position - entity.GetEntity<AliveEntity>().transform.position;
			return vector.normalized * (vector.magnitude - 3.5f) + entity.GetEntity<AliveEntity>().transform.position;
		}
		return Vector3.zero;
	}

	protected override bool OnPlay()
	{
		if (TimeManager.globalTime - lastCheckTime > 2f)
		{
			lastCheckPos.y = entity.GetEntity<AliveEntity>().transform.position.y;
			if ((entity.GetEntity<AliveEntity>().transform.position - lastCheckPos).sqrMagnitude < 0.1f)
			{
				BlinkToTarget();
				OnEndPlay(CheckIsArrived());
				return CheckIsArrived();
			}
			lastCheckPos = entity.GetEntity<AliveEntity>().transform.position;
			lastCheckTime = TimeManager.globalTime;
		}
		if (m_moveHandler.GetSteeringBehavior<HomePetPathMoveBehavior>() is HomePetPathMoveBehavior homePetPathMoveBehavior && homePetPathMoveBehavior != null && homePetPathMoveBehavior.IsFinished())
		{
			BlinkToTarget();
			OnEndPlay();
			return true;
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (m_moveHandler != null)
		{
			m_moveHandler.Kill();
			m_moveHandler = null;
		}
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildPosSync, InteruptMove);
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.PlayerGetInPetRange, InteruptMove);
	}

	private Vector3 _GetEndPos()
	{
		if (targetKind == EHomePetMoveType.Position)
		{
			return targetPosition.value;
		}
		if (targetKind == EHomePetMoveType.ToWarehouse)
		{
			return CheckWarehousePos();
		}
		if (targetKind == EHomePetMoveType.ToPlayer)
		{
			return GetToPlayerPos();
		}
		return Vector3.zero;
	}

	private bool CheckIsArrived()
	{
		if (entity != null)
		{
			Vector3 vector = _GetEndPos();
			float num = entity.GetEntity<AliveEntity>().transform.position.x - vector.x;
			float num2 = entity.GetEntity<AliveEntity>().transform.position.z - vector.z;
			if ((double)(num * num + num2 * num2) < 0.2)
			{
				return true;
			}
		}
		return false;
	}

	private void BlinkToTarget()
	{
		if (entity != null && !noBlink.GetValue())
		{
			if (CheckIsArrived())
			{
				entity.GetEntity<AliveEntity>().SafeSetPosition(_GetEndPos());
			}
			else
			{
				entity.GetEntity<AliveEntity>().SetPosition(_GetEndPos());
				MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.petSwitchEnterEffectName, timeInSeconds: BattleConfigManager.Data.petFlashEffectDuration, entity: entity.GetEntity<AliveEntity>().BindHandle, bindType: EEffectBindType.World, bindPoint: "Spine", pos: Vector3.zero, target: EEffectBindTarget.Self, isUseWorldEffectScale: true);
			}
		}
	}
}
