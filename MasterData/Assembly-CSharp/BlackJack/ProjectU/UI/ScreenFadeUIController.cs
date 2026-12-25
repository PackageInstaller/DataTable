using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScreenFadeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Main/White/BG", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_whitBG;

	public void FadeIn(int p1, Action p2 = null)
	{
		string p3 = State(p1, p2: true);
		bool p4 = p1 == 3;
		m_mainUIState.SetToUIStateExtra(p3, p4, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public void FadeOut(int p1, Action p2 = null)
	{
		string p3 = State(p1, p2: false);
		m_mainUIState.SetToUIStateExtra(p3, p2: false, p3: true, (bool flag) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private string State(int p1, bool p2)
	{
		switch (p1)
		{
		case 0:
			if (!p2)
			{
				return "BlackClose";
			}
			return "BlackShow";
		case 1:
			m_whitBG.color = Color.white;
			if (!p2)
			{
				return "WhiteClose";
			}
			return "WhiteShow";
		case 2:
		case 3:
			m_whitBG.color = Color.black;
			if (!p2)
			{
				return "WhiteClose";
			}
			return "WhiteShow";
		default:
			return string.Empty;
		}
	}
}
