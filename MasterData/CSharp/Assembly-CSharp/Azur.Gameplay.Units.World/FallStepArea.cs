using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class FallStepArea : WorldUnit, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	private BoxRangeChecker m_boxRangeChecker;

	private bool m_lastIn;

	private Vector3 m_detectionCenter;

	private Vector3 m_detectionSize;

	private Quaternion m_detectionRotation;

	private float m_detectionBottomY;

	private const float m_yTolerance = 5f;

	private float m_lastTriggerTime;

	private const float m_triggerCD = 3f;

	private bool isCreateFinish;

	public override string ClassName => "FallStepArea";

	bool IUnitUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate(VarList varlist)
	{
		m_boxRangeChecker = ClassManager.Get<BoxRangeChecker>();
		base.OnCreate(varlist);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		ClassManager.Free(m_boxRangeChecker);
		m_boxRangeChecker = null;
		isCreateFinish = false;
		base.OnDispose(varlist);
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		WorldEntity worldEntity = worldInstance as WorldEntity;
		BoxCollider componentInChildren = worldEntity.transform.gameObject.GetComponentInChildren<BoxCollider>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
			m_detectionCenter = componentInChildren.center + worldEntity.transform.position;
			m_detectionSize = componentInChildren.size;
			m_detectionRotation = worldEntity.transform.rotation;
			m_detectionBottomY = m_detectionCenter.y - m_detectionSize.y / 2f;
			m_boxRangeChecker.Init(m_detectionCenter, m_detectionSize.x, m_detectionSize.y, m_detectionSize.z, m_detectionRotation);
		}
		m_lastIn = false;
		isCreateFinish = true;
		m_lastTriggerTime = 0f;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!GameFlow.inLoading && EntityManager.ControllingEntity != null && isCreateFinish && !JudgeIgnore())
		{
			Vector3 position = EntityManager.ControllingEntity.entity.transform.position;
			bool flag = CheckXZRange(position);
			bool flag2 = position.y < m_detectionBottomY + 5f;
			bool flag3 = m_boxRangeChecker.IsInRange(position);
			bool num = (flag & flag2) || (!m_lastIn & flag3);
			bool flag4 = Time.time - m_lastTriggerTime < 3f;
			if (num && !flag4)
			{
				TriggerFallStep();
				m_lastTriggerTime = Time.time;
				m_lastIn = true;
			}
			else
			{
				m_lastIn = (flag & flag2) | flag3;
			}
		}
	}

	private bool JudgeIgnore()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType != EWorldType.Dungeon)
		{
			return false;
		}
		return AzurWorld.PlayableUnitMgr.IsAnyPlayableSpeedNodeRunning();
	}

	private bool CheckXZRange(Vector3 position)
	{
		Vector3 vector = Quaternion.Inverse(m_detectionRotation) * (position - m_detectionCenter);
		if (Mathf.Abs(vector.x) < m_detectionSize.x / 2f)
		{
			return Mathf.Abs(vector.z) < m_detectionSize.z / 2f;
		}
		return false;
	}

	private void TriggerFallStep()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.World)
		{
			WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
		}
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		CSActiveBehavior cSActiveBehavior = ProtoFactory.Get<CSActiveBehavior>();
		cSActiveBehavior.type = 1u;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapActiveBehavior, cSActiveBehavior, null, isMask: false);
		WorldAdapter.ShowBlackMaskPro(0.2f, 2f, 1.5f, forbidInput: false);
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame();
	}

	void IUnitBaseUpdate<IUnitUpdate>.Update(in UpdateContext context)
	{
		OnUpdate(context.deltaTime);
	}
}
