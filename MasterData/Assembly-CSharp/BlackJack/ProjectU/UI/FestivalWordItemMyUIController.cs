using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FestivalWordItemMyUIController : FestivalWordItemBaseUIController
{
	public CoupletsScrollType ScrollType { get; private set; }

	public WordFillInfo FillInfo { get; private set; }

	public void SetMyInfo(CoupletsScrollType p1, WordFillInfo p2)
	{
		ScrollType = p1;
		FillInfo = p2;
	}

	public void PlayLightAni(Action p1)
	{
		m_panelState.SetToUIStateExtra("Light", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	protected override void UpdateState()
	{
		if (FillInfo == null)
		{
			m_panelState.SetToUIStateExtra("OnlyFont");
		}
		else
		{
			m_panelState.SetToUIStateExtra(m_isGet ? "Normal" : "Grey");
		}
	}
}
