using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FestivalWordItemMyUIController : FestivalWordItemBaseUIController
{
	public CoupletsScrollType ScrollType { get; private set; }

	public WordFillInfo FillInfo { get; private set; }

	public void SetMyInfo(CoupletsScrollType _1, WordFillInfo _1)
	{
		ScrollType = _1;
		FillInfo = _1;
	}

	public void PlayLightAni(Action _1)
	{
		m_panelState.SetToUIStateExtra("Light", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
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
