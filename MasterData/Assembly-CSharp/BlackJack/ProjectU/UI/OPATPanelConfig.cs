using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class OPATPanelConfig
{
	public Type m_panelType;

	public Type GetPanelType(ILBOperationalActivityBase _1)
	{
		return m_panelType;
	}
}
