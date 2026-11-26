using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Npc;

public class TurnState : BaseState
{
	public const float CAN_TURN_ANGLE = 30f;

	public const float CAN_TURN_DOT = 0.866f;

	public const string TURN_ANIM_STATE = "story_turn";

	private bool m_HaveTurn;

	private bool m_HaveListenStateChange;

	private string m_WaitAnim;

	private ReferenceClipLoadTaskHandle m_LoadTaskHandle;

	private bool m_IsPreloading;

	protected override void EnterDefaultPose()
	{
		m_HaveTurn = false;
		string currentStateName = m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentStateName(0);
		if (currentStateName.EndsWith("_end"))
		{
			m_WaitAnim = currentStateName;
			AddStateChangeListener();
		}
		else
		{
			PreloadAnim();
		}
	}

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
	}

	public override void OnUpdate()
	{
		if (m_IsPreloading)
		{
			CheckPreloadStatus();
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return m_HaveTurn;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		RemoveStateChangeListener();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetFloat(entity.state.globalData.MoveDirection, 0f);
		ReleaseAnimPreload();
	}

	public override void OnReset()
	{
		m_HaveTurn = false;
		RemoveStateChangeListener();
		ReleaseAnimPreload();
		base.OnReset();
	}

	protected void AddStateChangeListener()
	{
		if (!m_HaveListenStateChange)
		{
			m_HaveListenStateChange = true;
			m_entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Add(OnStateChange);
		}
	}

	protected void RemoveStateChangeListener()
	{
		if (m_HaveListenStateChange)
		{
			m_HaveListenStateChange = false;
			m_entity.GetEntity<AliveEntity>().handler.animatorStateChangeHandler.Remove(OnStateChange);
		}
	}

	protected virtual void OnStateChange(int layer, StateNotifyType type, string stateName)
	{
		if (layer != 0)
		{
			return;
		}
		switch (type)
		{
		case StateNotifyType.Enter:
			if (m_WaitAnim != stateName)
			{
				RemoveStateChangeListener();
				PreloadAnim();
			}
			break;
		case StateNotifyType.Exit:
			if (m_WaitAnim == stateName)
			{
				RemoveStateChangeListener();
				PreloadAnim();
			}
			break;
		}
	}

	private void PreloadAnim()
	{
		m_IsPreloading = true;
		ReferenceClipLoadTaskHandle loadTaskHandle = AnimatorControllerManager.AsyncLoadClip(m_entity.GetEntity<AliveEntity>().data.controllerHash, "story_turn", StatePriority.Lod1);
		if (loadTaskHandle.isValid)
		{
			m_LoadTaskHandle = loadTaskHandle;
		}
		CheckPreloadStatus();
	}

	protected void CheckPreloadStatus()
	{
		if (!m_LoadTaskHandle.isValid || m_LoadTaskHandle.status == ReferenceClipLoadStatus.Completed)
		{
			m_IsPreloading = false;
			DoTurnInternal();
		}
	}

	private void ReleaseAnimPreload()
	{
		m_LoadTaskHandle.Release();
		m_IsPreloading = false;
	}

	private void DoTurnInternal()
	{
		m_HaveTurn = true;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		float moveDirection = entity.state.globalData.moveDirection;
		entity.data.animator.SetFloat(AnimParamHash.MoveDirection, moveDirection);
		entity.data.animator.CrossFadeInFixedTime("story_turn", 0.1f);
	}
}
