namespace IQIGame.Onigao.Framework;

public abstract class BasePacket
{
	protected bool m_active;

	public static readonly int HEAD_LENGTH = 4;

	public virtual bool Active
	{
		get
		{
			return m_active;
		}
		set
		{
			m_active = value;
		}
	}
}
