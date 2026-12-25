using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public abstract class ToggleUIController : UIControllerBase, IToggleHandler
{
	public Action<bool> actionOnToggleChanged;

	protected bool m_isOn;

	public bool isOn => m_isOn;

	public UIToggleGroup toggleGroup { get; set; }

	public void SetToggle(bool p1, bool p2)
	{
		HandleToggleChanged(p1, p2);
	}

	protected virtual void OnClicked()
	{
		if (toggleGroup != null)
		{
			toggleGroup.OnToggleClicked(this);
		}
		else
		{
			HandleToggleChanged(!m_isOn);
		}
	}

	protected void HandleToggleChanged(bool p1, bool p2 = false)
	{
		m_isOn = p1;
		OnToggleViewChanged(m_isOn);
		if (!p2 && actionOnToggleChanged != null)
		{
			actionOnToggleChanged(m_isOn);
		}
	}

	protected abstract void OnToggleViewChanged(bool p1);
}
