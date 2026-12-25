using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FlopGameGridDoorItemUIController : FlopGameGridItemUIBaseController
{
	public string m_resName;

	public Grid2D Pos { get; private set; }

	protected override void ShowInternal()
	{
		Pos = m_gridInfo.Pos;
		_ = m_gridInfo.GridState;
		if (!GameStaticVar.gamePlayer._0024Dde(m_gridInfo.Pos, m_gridInfo.EventId, 0, out var _))
		{
			m_panelState.SetToUIStateExtra("Lock", p2: true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", p2: true);
		}
	}

	public override void ShowOpenAni(Action p1)
	{
	}
}
