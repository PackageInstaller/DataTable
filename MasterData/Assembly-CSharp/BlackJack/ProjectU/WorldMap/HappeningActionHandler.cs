using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.WorldMap;

public class HappeningActionHandler
{
	public List<WorldMapStepActionBase> m_actionBase = new List<WorldMapStepActionBase>();

	public Action m_stepEndAction;

	public void Init()
	{
	}

	public void UnInit()
	{
	}
}
