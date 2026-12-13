using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class UIToggleItemBase : UIControllerBase
{
	public bool m_isSelected;

	public Func<bool> m_clickableCheckFunc;

	public Action m_selectionChangeAction;

	public virtual string ToggleName => "";

	public virtual void SetSelected(bool _1, bool _1 = true)
	{
		m_isSelected = _1;
		if (_1 && m_selectionChangeAction != null)
		{
			m_selectionChangeAction();
		}
	}

	public void OnToggleClick()
	{
		if (CanBeClicked())
		{
			if (m_clickableCheckFunc == null || m_clickableCheckFunc())
			{
				SetSelected(!m_isSelected);
			}
		}
		else
		{
			SetSelected(m_isSelected);
		}
	}

	public virtual bool CanBeClicked()
	{
		return true;
	}

	public void Init()
	{
		m_isSelected = false;
		m_clickableCheckFunc = null;
	}
}
