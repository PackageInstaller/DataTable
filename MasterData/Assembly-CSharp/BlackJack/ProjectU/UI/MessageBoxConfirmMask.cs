namespace BlackJack.ProjectU.UI;

public class MessageBoxConfirmMask
{
	protected ulong m_updateMask = ulong.MaxValue;

	public void AddConfirmMask(int _1)
	{
		if (_1 < 64)
		{
			m_updateMask |= (ulong)(1L << _1);
		}
	}

	public void ClearConfirmMask(int _1)
	{
		if (_1 < 64)
		{
			m_updateMask &= (ulong)(~(1L << _1));
		}
	}

	public void ResetConfirmMask()
	{
		m_updateMask = ulong.MaxValue;
	}

	public bool IsNeedConfirm(int _1)
	{
		if (_1 < 64)
		{
			return (m_updateMask & (ulong)(1L << _1)) != 0;
		}
		return false;
	}
}
