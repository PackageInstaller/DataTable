using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldPlayLoopAnimationHandler : BaseWorldPlayAnimationHandler
{
	private enum EAnimStatus
	{
		ENone,
		EStart,
		ELooping,
		EEnd
	}

	private string m_StartAnimName;

	private string m_LoopAnimName;

	private string m_EndAnimName;

	private EAnimStatus m_AnimStatus;

	private float m_StartPassTime;

	private float m_LoopPassTime;

	private float m_EndPassTime;

	private float m_WeaponEndShowTime;

	public override void OnReset()
	{
		base.OnReset();
		m_AnimStatus = EAnimStatus.ENone;
		m_StartPassTime = 0f;
		m_LoopPassTime = 0f;
		m_EndPassTime = 0f;
	}

	protected override void OnPreloadAnim()
	{
		base.OnPreloadAnim();
		InitAnimInfo();
		PreloadAnim(m_StartAnimName);
		PreloadAnim(m_LoopAnimName);
		PreloadAnim(m_EndAnimName);
	}

	protected override void OnStart()
	{
		m_LoopPassTime = 0f;
		m_EndPassTime = 0f;
		m_AnimStatus = EAnimStatus.EStart;
		m_WorldEntity.CrossFade(m_StartAnimName, 0.1f);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_AnimStatus == EAnimStatus.ELooping)
		{
			m_LoopPassTime += deltaTime;
			if (m_MaxTime > 0f && m_LoopPassTime > m_MaxTime)
			{
				m_AnimStatus = EAnimStatus.EEnd;
				m_WorldEntity.CrossFade(m_EndAnimName, 0.1f);
			}
		}
		else if (m_AnimStatus == EAnimStatus.EStart)
		{
			m_StartPassTime += deltaTime;
			if (IsWeaponInited && m_StartPassTime > 0.5f && !m_IsWeaponShowing)
			{
				ShowWeapon();
			}
		}
		else if (m_AnimStatus == EAnimStatus.EEnd)
		{
			m_EndPassTime += deltaTime;
			if (IsWeaponInited && m_EndPassTime > m_WeaponEndShowTime)
			{
				RecycleWeapon();
			}
		}
	}

	protected override void OnStop()
	{
		if (m_AnimStatus == EAnimStatus.ELooping)
		{
			if (m_WorldEntity.IsValid() && m_WorldEntity.data.animator.GetCurrentStateName(0) == m_LoopAnimName)
			{
				m_AnimStatus = EAnimStatus.EEnd;
				m_WorldEntity.CrossFade(m_EndAnimName, 0.1f);
			}
			else
			{
				End(success: false);
			}
		}
		else if (m_AnimStatus == EAnimStatus.EStart)
		{
			if (m_WorldEntity.IsValid() && m_WorldEntity.data.animator.GetCurrentStateName(0) == m_StartAnimName)
			{
				m_WorldEntity.CrossFade("Idle", 0.1f);
			}
			End(success: false);
		}
		else
		{
			End(success: false);
		}
	}

	protected override void OnStateChange(int layer, StateNotifyType type, string stateName)
	{
		if (layer != 0)
		{
			return;
		}
		switch (type)
		{
		case StateNotifyType.PrepEnter:
			if (stateName == m_LoopAnimName)
			{
				m_LoopPassTime = 0f;
				m_AnimStatus = EAnimStatus.ELooping;
			}
			break;
		case StateNotifyType.Enter:
			if (m_AnimStatus == EAnimStatus.EEnd && stateName != m_EndAnimName)
			{
				End(success: true);
			}
			break;
		}
	}

	private void InitAnimInfo()
	{
		m_StartAnimName = WorldAnimationConst.GetStartName(m_AnimName);
		m_LoopAnimName = WorldAnimationConst.GetLoopName(m_AnimName);
		m_EndAnimName = WorldAnimationConst.GetEndName(m_AnimName);
		RuntimeStateMotion state = m_WorldEntity.data.animator.GetState(m_EndAnimName);
		if (state != null)
		{
			m_WeaponEndShowTime = state.length - 1f;
		}
	}
}
