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

	public void FadeIn(int _1, Action _1 = null)
	{
		string text = State(_1, _1: true);
		bool flag = _1 == 3;
		m_mainUIState.SetToUIStateExtra(text, flag, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void FadeOut(int _1, Action _1 = null)
	{
		string text = State(_1, _1: false);
		m_mainUIState.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			m_mainUIState.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private string State(int _1, bool _1)
	{
		switch (_1)
		{
		case 0:
			if (!_1)
			{
				return "BlackClose";
			}
			return "BlackShow";
		case 1:
			m_whitBG.color = Color.white;
			if (!_1)
			{
				return "WhiteClose";
			}
			return "WhiteShow";
		case 2:
		case 3:
			m_whitBG.color = Color.black;
			if (!_1)
			{
				return "WhiteClose";
			}
			return "WhiteShow";
		default:
			return string.Empty;
		}
	}
}
