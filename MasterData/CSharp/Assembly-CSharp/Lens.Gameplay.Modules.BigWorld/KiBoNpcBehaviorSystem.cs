using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoNpcBehaviorSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_Entity;

	private int delayId;

	private bool hasAnimCanPlay;

	private List<string> animNames = new List<string>();

	private int currentAnimIndex;

	public string className { get; set; } = "KiBoNpcBehaviorSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_Entity = entity;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.RobotKiBoSummon, OnRobotKiBoSummon);
	}

	private void OnRobotKiBoSummon(EBattleEvents id, VarList args)
	{
		if (delayId == 0)
		{
			animNames = AzurWorld.KiBoDuelSceneMgr.GetMapData().GetNpcSummonAction();
			if (animNames.Count != 0)
			{
				currentAnimIndex = 0;
				PlayNextAnimation();
			}
		}
	}

	private void PlayNextAnimation()
	{
		if (currentAnimIndex >= animNames.Count)
		{
			m_Entity.GetEntity<AliveEntity>().data.animator.CrossFade("Idle", 0.1f);
			delayId = 0;
			return;
		}
		float? animatorStateLength = m_Entity.GetEntity<AliveEntity>().data.animator.GetAnimatorStateLength(animNames.get_Item(currentAnimIndex), 0);
		if (!animatorStateLength.HasValue)
		{
			currentAnimIndex++;
			PlayNextAnimation();
			return;
		}
		m_Entity.GetEntity<AliveEntity>().data.animator.CrossFade(animNames.get_Item(currentAnimIndex), 0.1f);
		hasAnimCanPlay = true;
		TimerMgr.instance.Stop(delayId);
		delayId = TimerMgr.instance.Once(OnAnimationEnd, animatorStateLength.Value);
	}

	private void OnAnimationEnd(float deltaTime)
	{
		currentAnimIndex++;
		PlayNextAnimation();
	}

	public void PlayWorldAnimation(string animName, float maxTime, Action<bool> endCall = null, Action<int> createCall = null)
	{
		WorldPlayAnimationArgs worldPlayAnimationArgs = ClassManager.Get<WorldPlayAnimationArgs>();
		worldPlayAnimationArgs.operateType = EWorldPlayAnimationOperateType.Start;
		worldPlayAnimationArgs.animName = animName;
		worldPlayAnimationArgs.maxTime = maxTime;
		worldPlayAnimationArgs.endCall = endCall;
		worldPlayAnimationArgs.createCall = createCall;
		m_Entity.entity.Transmit(ETransmitType.WorldPlayAnimation, worldPlayAnimationArgs);
		worldPlayAnimationArgs.Free();
	}

	public void StopWorldAnimation(int rid)
	{
		WorldPlayAnimationArgs worldPlayAnimationArgs = ClassManager.Get<WorldPlayAnimationArgs>();
		worldPlayAnimationArgs.operateType = EWorldPlayAnimationOperateType.Stop;
		worldPlayAnimationArgs.handlerID = rid;
		m_Entity.entity.Transmit(ETransmitType.WorldPlayAnimation, worldPlayAnimationArgs);
		worldPlayAnimationArgs.Free();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public void OnReset()
	{
		TimerMgr.instance.Stop(delayId);
		delayId = 0;
		m_Entity = null;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.RobotKiBoSummon, OnRobotKiBoSummon);
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}
}
