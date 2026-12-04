namespace CustomGamePlay;

public class WeaponFireLogicMeleeComponent : BaseFireLogicComponent
{
	public bool m_DelayFiring;

	public bool m_EndDelayFiring;

	public virtual void Reset()
	{
		m_EndDelayFiring = false;
		m_DelayFiring = false;
	}
}
