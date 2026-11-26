namespace Azur.Gameplay.World;

public class WorldAnimOnce : WorldAnimHandlerBase
{
	private float m_WeaponShowTime;

	private bool m_IsLoopAnim;

	public override void OnReset()
	{
		base.OnReset();
		m_IsLoopAnim = false;
		m_WeaponShowTime = 0f;
	}

	public override void Update(float dt)
	{
		if (!m_IsLoopAnim)
		{
			base.Update(dt);
			return;
		}
		m_Timer += dt;
		if (!m_TimerComplete && m_WaitTime > 0f && m_Timer >= m_WaitTime)
		{
			m_TimerComplete = true;
			OnUpdate(dt);
			CheckComplete();
		}
	}

	protected override void CheckComplete()
	{
		if (m_IsLoopAnim && (m_TimerComplete || m_AnimComplete))
		{
			m_TimerComplete = true;
			m_AnimComplete = true;
		}
		base.CheckComplete();
	}

	protected override void ProcessAnimName(string originalAnimName, float waitTime)
	{
		m_AnimName = originalAnimName;
		m_WaitTime = waitTime;
	}

	protected override void OnPrePlay()
	{
		m_IsLoopAnim = m_Owner.IsLoopState(m_AnimName);
		if (m_IsLoopAnim)
		{
			m_AnimComplete = false;
		}
		if (m_BindWeaponHandlerId != 0)
		{
			float animLength = m_Owner.GetAnimLength(m_AnimName);
			m_WeaponShowTime = (m_IsLoopAnim ? (m_WaitTime - 1f) : (m_WaitTime - animLength));
		}
	}

	protected override void OnUpdate(float dt)
	{
		if (m_BindWeaponHandlerId != 0 && m_Timer > m_WeaponShowTime)
		{
			RecycleWeapon();
		}
	}
}
