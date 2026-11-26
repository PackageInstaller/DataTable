using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldPlayOnceAnimationHandler : BaseWorldPlayAnimationHandler
{
	private bool m_IsLoopAnim;

	private float m_WeaponShowTime;

	protected override void OnPreloadAnim()
	{
		base.OnPreloadAnim();
		PreloadAnim(m_AnimName);
	}

	protected override void OnStart()
	{
		m_WorldEntity.CrossFade(m_AnimName, 0.1f);
		RuntimeStateMotion state = m_WorldEntity.data.animator.GetState(m_AnimName);
		m_IsLoopAnim = state.isLooping;
		m_WeaponShowTime = (m_IsLoopAnim ? (m_MaxTime - 1f) : (state.length - 1f));
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (IsWeaponInited)
		{
			if (!m_IsWeaponShowing && m_PassTime > 0.5f)
			{
				ShowWeapon();
			}
			if (m_WeaponShowTime > 0f && m_PassTime > m_WeaponShowTime)
			{
				RecycleWeapon();
			}
		}
		if (m_IsLoopAnim && m_MaxTime > 0f && m_PassTime > m_MaxTime)
		{
			if (!m_WorldEntity.worldData.IsSTPSpecialIdle)
			{
				m_WorldEntity.CrossFade(GetAnimCenterStateName(), 0.1f);
			}
			End(success: true);
		}
	}

	protected override void OnStateChange(int layer, StateNotifyType type, string stateName)
	{
		if (layer == 0 && type == StateNotifyType.Enter && stateName != m_AnimName)
		{
			End(success: true);
		}
	}
}
