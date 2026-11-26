using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class SocialState : BaseState
{
	private float? m_duration;

	private float m_currentTime;

	private int? m_socialActionId;

	public override void Enter(IFsmArgs args)
	{
		m_currentTime = 0f;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_socialActionId = entity.state?.GetInteger(entity.state.globalData.SocialActionId);
		if (m_socialActionId.HasValue)
		{
			DoSocialAction(m_socialActionId.Value);
		}
	}

	public void ReplaySocialAction(int actionId)
	{
		m_currentTime = 0f;
		m_socialActionId = actionId;
		DoSocialAction(actionId, forceReplay: true);
	}

	private void DoSocialAction(int actionId, bool forceReplay = false)
	{
		string action = TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetData(actionId).action;
		if (string.IsNullOrEmpty(action))
		{
			return;
		}
		m_duration = m_entity.GetEntity<AliveEntity>().data.animator.GetAnimatorStateLength(action, 0);
		if (!m_duration.HasValue)
		{
			if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_social_wheel_action_resource_lack"));
			}
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().data.animator.Play(action, -1, float.NegativeInfinity, enablePoseMatching: true, !forceReplay);
		}
	}

	protected override void EnterDefaultPose()
	{
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		int? num = entity.state?.GetInteger(entity.state.globalData.SocialActionId);
		if (num.HasValue && num != m_socialActionId)
		{
			m_currentTime = 0f;
			DoSocialAction(num.Value);
			m_socialActionId = num;
		}
		if (entity.data.characterControlProperty.GetMovementDirection() != Vector3.zero)
		{
			entity.data.animator.CrossFadeInFixedTime(entity.data.onWalk ? "Walk" : "Run", 0.25f);
			entity.state.ChangeState(EFsmStateType.Run);
		}
		if (m_duration.HasValue)
		{
			m_currentTime += blackBoard.deltaTime;
			if (m_currentTime >= m_duration.Value)
			{
				entity.data.animator.CrossFadeInFixedTime("Idle", 0.25f);
				entity.state.ChangeState(EFsmStateType.Idle);
			}
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			switch (m_entity.GetEntity<AliveEntity>().state.fsmConfig.GetFsmStateData(toStateId).stateType)
			{
			case EFsmStateType.Idle:
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Idle", 0.25f);
				break;
			case EFsmStateType.Run:
				m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime(m_entity.GetEntity<AliveEntity>().data.onWalk ? "Walk" : "Run", 0.25f);
				break;
			}
		}
	}
}
