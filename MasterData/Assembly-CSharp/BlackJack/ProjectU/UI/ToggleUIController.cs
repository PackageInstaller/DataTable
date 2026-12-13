using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public abstract class ToggleUIController : UIControllerBase, IToggleHandler
{
	public Action<bool> actionOnToggleChanged;

	protected bool m_isOn;

	public bool isOn => m_isOn;

	public UIToggleGroup toggleGroup { get; set; }

	public void SetToggle(bool _1, bool _1)
	{
		HandleToggleChanged(_1, _1);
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

	protected void HandleToggleChanged(bool _1, bool _1 = false)
	{
		m_isOn = _1;
		OnToggleViewChanged(m_isOn);
		if (!_1 && actionOnToggleChanged != null)
		{
			actionOnToggleChanged(m_isOn);
		}
	}

	protected abstract void OnToggleViewChanged(bool _1);
}
