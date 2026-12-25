namespace BlackJack.ProjectU.UI;

public class MessageBoxConfirmMask
{
	protected ulong m_updateMask = ulong.MaxValue;

	public void AddConfirmMask(int p1)
	{
		if (p1 < 64)
		{
			m_updateMask |= (ulong)(1L << p1);
		}
	}

	public void ClearConfirmMask(int p1)
	{
		if (p1 < 64)
		{
			m_updateMask &= (ulong)(~(1L << p1));
		}
	}

	public void ResetConfirmMask()
	{
		m_updateMask = ulong.MaxValue;
	}

	public bool IsNeedConfirm(int p1)
	{
		if (p1 < 64)
		{
			return (m_updateMask & (ulong)(1L << p1)) != 0;
		}
		return false;
	}
}
