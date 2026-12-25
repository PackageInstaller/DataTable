namespace BlackJack.ProjectU.UI;

public abstract class LockableToggleUIController : ToggleUIController
{
	private bool m_isLocked;

	public bool isLocked
	{
		get
		{
			return m_isLocked;
		}
		set
		{
			m_isLocked = value;
			OnViewChanged(m_isOn, m_isLocked);
		}
	}

	protected abstract void OnViewChanged(bool p1, bool p2);

	protected sealed override void OnToggleViewChanged(bool p1)
	{
		OnViewChanged(p1, m_isLocked);
	}

	protected override void OnClicked()
	{
		if (m_isLocked)
		{
			OnClickLocked();
		}
		else
		{
			base.OnClicked();
		}
	}

	protected virtual void OnClickLocked()
	{
	}
}
