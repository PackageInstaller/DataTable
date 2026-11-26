using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

public class HeroInteractState : BaseState
{
	protected const float CROSS_ANIM_TIME = 0.1f;

	protected const float ANIM_END_NORMALIZED_TIME = 0.99f;

	private const string DefaultInteractAnim = "Interactive";

	private EntityHandle m_EntityHandle;

	private string m_InteractStartAnim;

	private string m_InteractLoopAnim;

	private string m_InteractEndAnim;

	private float m_InteractMaxLoopTime;

	private bool m_IsInLoop;

	private float m_PassTime;

	private bool m_HaveTriggerInteract;

	private bool m_HaveListenStateChange;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		m_EntityHandle = entityHandle;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_HaveTriggerInteract = false;
		m_HaveListenStateChange = false;
		m_IsInLoop = false;
		m_PassTime = 0f;
		m_InteractStartAnim = string.Empty;
		m_InteractLoopAnim = string.Empty;
		m_InteractEndAnim = string.Empty;
		m_InteractMaxLoopTime = 0f;
	}

	protected override void EnterDefaultPose()
	{
		m_HaveTriggerInteract = false;
		m_HaveListenStateChange = false;
		m_IsInLoop = false;
		m_PassTime = 0f;
		m_InteractMaxLoopTime = 0f;
		HeroInteractProperty interactProperty = m_EntityHandle.GetEntity<HeroEntity>().data.interactProperty;
		string arg = (string.IsNullOrEmpty(interactProperty.AnimName) ? "Interactive" : interactProperty.AnimName);
		m_InteractStartAnim = StringTool.Format("{0}_Start", arg);
		m_InteractLoopAnim = StringTool.Format("{0}_Loop", arg);
		m_InteractEndAnim = StringTool.Format("{0}_End", arg);
		m_InteractMaxLoopTime = interactProperty.LoopMaxTime;
		AddStateChangeListener();
		m_entity.entity.data.animator.CrossFade(m_InteractStartAnim, 0.1f);
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		ClearData();
		base.Leave(toStateId);
		m_entity.entity.data.animator.CrossFade("Idle", 0.1f);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		AnimatorStateInfo currentAnimatorStateInfo = m_entity.entity.data.animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.name != m_InteractStartAnim && !m_HaveTriggerInteract)
		{
			m_HaveTriggerInteract = true;
			m_EntityHandle.GetEntity<HeroEntity>().data.interactProperty.TriggerActionCall();
		}
		if (m_IsInLoop)
		{
			if (m_PassTime > m_InteractMaxLoopTime)
			{
				if (!m_entity.entity.data.animator.GetCurrentAnimatorStateInfo(0).name.Equals(m_InteractEndAnim))
				{
					m_entity.entity.data.animator.CrossFade(m_InteractEndAnim, 0.1f);
				}
				m_IsInLoop = false;
			}
			m_PassTime += blackBoard.deltaTime;
		}
		else if (currentAnimatorStateInfo.name == m_InteractEndAnim && currentAnimatorStateInfo.normalizedTime > 0.9900000095367432)
		{
			m_entity.entity.state.ChangeState(EFsmStateType.Idle);
		}
		StateForceChangeUpdate();
	}

	private void StateForceChangeUpdate()
	{
		HeroEntity entity = m_EntityHandle.GetEntity<HeroEntity>();
		if (entity.state.globalData.movementInput.magnitude > 0f)
		{
			if (entity.data.onWalk)
			{
				entity.data.animator.CrossFadeInFixedTime("Walk", 0.25f);
			}
			else
			{
				entity.data.animator.CrossFadeInFixedTime("Run", 0.25f);
			}
			entity.state.ChangeState(EFsmStateType.Run);
		}
	}

	private void ClearData()
	{
		m_HaveTriggerInteract = false;
		m_InteractStartAnim = string.Empty;
		m_InteractLoopAnim = string.Empty;
		m_InteractEndAnim = string.Empty;
		m_PassTime = 0f;
		m_IsInLoop = false;
		m_InteractMaxLoopTime = 0f;
		m_EntityHandle.GetEntity<HeroEntity>().data.interactProperty.Clear();
		RemoveStateChangeListener();
	}

	protected void AddStateChangeListener()
	{
		if (!m_HaveListenStateChange)
		{
			m_HaveListenStateChange = true;
			m_EntityHandle.GetEntity<HeroEntity>().handler.animatorStateChangeHandler.Add(OnStateChange);
		}
	}

	protected void RemoveStateChangeListener()
	{
		if (m_HaveListenStateChange)
		{
			m_HaveListenStateChange = false;
			m_EntityHandle.GetEntity<HeroEntity>().handler.animatorStateChangeHandler.Remove(OnStateChange);
		}
	}

	protected virtual void OnStateChange(int layer, StateNotifyType type, string stateName)
	{
		if (layer == 0 && type == StateNotifyType.Enter && stateName == m_InteractLoopAnim)
		{
			m_IsInLoop = true;
		}
	}
}
