using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.Units.World;

public class WorldUnitAnimComponent : AzurUnitComponent, IWorldUnitSwitchViewType, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private SceneComponent m_SceneComp;

	private WorldAnimHandlerManager m_WorldAnimHandlerManager;

	private WorldKiboAnimHandlerManager m_WorldKiboAnimHandlerManager;

	private string m_CurrentIdle = string.Empty;

	private WorldNpc m_WorldNpc => m_Target as WorldNpc;

	public string CurrentIdle => m_CurrentIdle;

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnWorldPause);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnWorldResume);
		m_CurrentIdle = "Idle";
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnWorldPause);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnWorldResume);
		Clear();
	}

	public void Init(SceneComponent sceneComp)
	{
		m_SceneComp = sceneComp;
		m_WorldAnimHandlerManager = new WorldAnimHandlerManager();
		m_WorldAnimHandlerManager.Init(m_SceneComp, this);
		m_WorldKiboAnimHandlerManager = new WorldKiboAnimHandlerManager();
		m_WorldKiboAnimHandlerManager.Init(m_SceneComp, this);
	}

	private void Clear()
	{
		m_WorldAnimHandlerManager?.Clear();
		m_WorldAnimHandlerManager = null;
		m_WorldKiboAnimHandlerManager?.Clear();
		m_WorldKiboAnimHandlerManager = null;
		m_SceneComp = null;
	}

	public void ResetForTimeSkip()
	{
		SceneComponent sceneComp = m_SceneComp;
		Clear();
		m_CurrentIdle = "Idle";
		Init(sceneComp);
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		m_WorldAnimHandlerManager?.Update(deltaTime);
		m_WorldKiboAnimHandlerManager?.Update(deltaTime);
	}

	public int PlayWorldAnimation(string animName, float waitTime, Action<bool> endCall = null, int weaponId = 0, float crossFadeTime = 0.2f)
	{
		return m_WorldAnimHandlerManager.PlayWorldAnimGroup(animName, waitTime, weaponId, endCall, crossFadeTime);
	}

	public void StopWorldAnimation(int handlerId)
	{
		m_WorldAnimHandlerManager.StopWorldAnimGroup(handlerId);
	}

	public void SetCurrentIdle(string stateName)
	{
		if (m_SceneComp != null && m_SceneComp.GetInstance<VATInstance>(out var instance))
		{
			instance.SetDefaultIdle(stateName);
		}
		m_CurrentIdle = stateName;
	}

	public EWorldNpcInstanceType GetNpcInstanceType()
	{
		if (m_WorldNpc != null)
		{
			return m_WorldNpc.NpcInstanceType;
		}
		return EWorldNpcInstanceType.None;
	}

	public void SetAnimatorInteger(string paramName, int value)
	{
		if (m_WorldNpc.WorldInstance is WorldEntity worldEntity)
		{
			worldEntity.worldData.animator.SetInteger(AnimParamHash.ToHash(paramName), value);
		}
		else if (m_WorldNpc.WorldInstance is VATInstance { UsesVATAnimator: not false } vATInstance)
		{
			vATInstance.VATAnimator.SetInteger(paramName, value);
		}
	}

	public int PlayKiboAction(string triggerName, float waitTime, bool hideHud = false, bool needAutoStop = true, Action<bool> endCall = null)
	{
		if (m_WorldNpc == null || m_WorldNpc.ObjectType != EWorldObjectType.NpcKiBo)
		{
			endCall?.Invoke(obj: false);
			return 0;
		}
		return m_WorldKiboAnimHandlerManager?.PlayKiboAction(triggerName, waitTime, hideHud, needAutoStop, endCall) ?? 0;
	}

	public void StopKiboAction(int handlerId)
	{
		m_WorldKiboAnimHandlerManager?.StopKiboAction(handlerId);
	}

	public int GetKiboActionActId(string triggerName)
	{
		if (string.IsNullOrEmpty(triggerName) || m_WorldNpc == null)
		{
			return 0;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_WorldNpc.SpawnerId);
		if (data == null)
		{
			return 0;
		}
		return TDWorldMonsterActionMapTable.GetActionActId(data.resourceId, triggerName);
	}

	public void OnSwitchViewType(EWorldNpcInstanceType instanceType)
	{
		switch (instanceType)
		{
		case EWorldNpcInstanceType.Entity:
			AnimationVATInstance2Entity();
			m_WorldAnimHandlerManager?.OnSwitchViewType(isEntity2VATInstance: false);
			m_WorldKiboAnimHandlerManager?.OnSwitchViewType(isEntity2VATInstance: false);
			break;
		case EWorldNpcInstanceType.VAT:
			AnimationEntity2VATInstance();
			m_WorldAnimHandlerManager?.OnSwitchViewType(isEntity2VATInstance: true);
			m_WorldKiboAnimHandlerManager?.OnSwitchViewType(isEntity2VATInstance: true);
			break;
		}
	}

	private void AnimationEntity2VATInstance()
	{
		if (m_SceneComp.TryGetCertainInstance<VATInstance>(ESceneViewType.WorldInstance, out var instance) && m_SceneComp.TryGetCertainInstance<WorldEntity>(ESceneViewType.WorldEntity, out var instance2))
		{
			PlayableAnimator animator = instance2.data.animator;
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			double normalizedTime = currentAnimatorStateInfo.normalizedTime;
			instance.PlayAnimAtNormalizedTime(currentAnimatorStateInfo.name, 0f, (float)normalizedTime);
			if (instance.UsesVATAnimator)
			{
				int integer = animator.blackBoard.GetInteger(AnimParamHash.WorldAct);
				instance.VATAnimator.SetInteger("WorldAct", integer);
			}
		}
	}

	private void AnimationVATInstance2Entity()
	{
		if (!m_SceneComp.TryGetCertainInstance<VATInstance>(ESceneViewType.WorldInstance, out var instance) || !m_SceneComp.TryGetCertainInstance<WorldEntity>(ESceneViewType.WorldEntity, out var instance2) || !instance)
		{
			return;
		}
		if ((bool)instance.Animator)
		{
			instance.Animator.GetCurrentAnimInfo(out var stateName, out var normalizedTime);
			if (!string.IsNullOrEmpty(stateName))
			{
				instance2.data.animator.Play(stateName, 0, normalizedTime);
			}
		}
		else if ((bool)instance.VATAnimator)
		{
			instance.VATAnimator.GetCurrentAnimatorStateInfo(out var stateName2, out var normalizedTime2, out var _);
			int integer = instance.VATAnimator.GetInteger("WorldAct");
			if (!string.IsNullOrEmpty(stateName2))
			{
				instance2.data.animator.Play(stateName2, 0, normalizedTime2);
				instance2.data.animator.SetInteger(AnimParamHash.WorldAct, integer);
			}
		}
	}

	private void OnWorldPause(EWorldEvent eWorldEvent, VarList args)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Animator) && m_SceneComp.GetInstance<VATInstance>(out var instance))
		{
			instance.PauseAnim();
		}
	}

	private void OnWorldResume(EWorldEvent eWorldEvent, VarList args)
	{
		if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Animator) && m_SceneComp.GetInstance<VATInstance>(out var instance))
		{
			instance.ResumeAnim();
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateRoundRobin(8, accumulateDeltaTimePerElement: true, shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
