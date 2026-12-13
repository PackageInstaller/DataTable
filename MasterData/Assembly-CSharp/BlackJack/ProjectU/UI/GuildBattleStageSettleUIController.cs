using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleStageSettleUIController : UIControllerBase
{
	private const float m_totalTime = 1f;

	private int m_distanceScore;

	private bool m_isPlayingDistanceChange;

	[AutoBind("./Detail/FontGroup/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stageNumText;

	[AutoBind("./Detail/BGImage/RankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./Detail/DetailGroup/CenterGroup/TerminalRankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_finalRankText;

	[AutoBind("./Detail/DetailGroup/CenterGroup/RankGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_distanceAddText;

	[AutoBind("./Detail/DetailGroup/CenterGroup/CarGroup/DefenseCalculateNumText ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_defendAddText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnButton;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnButton2;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./Detail/DetailGroup/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentStateCtrl;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_showEndButton;

	public void SetShowEndButtonShowOrHide(bool _1)
	{
		m_showEndButton.SetActiveSafely(_1);
	}

	public UIProcess GetShowOrHideUIProcess(bool _1, bool _1)
	{
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : (_1 ? "Close" : "Close1")));
		if (_1)
		{
			commonUIStateEffectProcess.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_titleStateCtrl, _1 ? "TermianlText" : "RankText")));
		}
		return commonUIStateEffectProcess;
	}

	public UIProcess GetShowEndUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, "ShowEnd"));
	}

	public void SetMainState(bool _1, bool _1, Action _1)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string text;
		if (_1)
		{
			text = "Show";
		}
		else
		{
			text = (_1 ? "Close" : "Close1");
		}
		mainStateCtrl.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			_1();
		});
		if (_1)
		{
			m_titleStateCtrl.SetToUIStateExtra(_1 ? "TermianlText" : "RankText");
			UIStateDesc uIStateDescByName = m_mainStateCtrl.GetUIStateDescByName("Show");
			if (uIStateDescByName != null && uIStateDescByName.TweenAnimationList.Count > 0)
			{
				StartCoroutine(PlayDistanceChange(1f));
			}
		}
	}

	public void SetShowEndState(Action _1, bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: true, _1: false, delegate
		{
			_1();
		});
		m_titleStateCtrl.SetToUIStateExtra(_1 ? "TermianlText" : "RankText", true, false);
		m_isPlayingDistanceChange = false;
	}

	public void UpdatePanel(int _1, GuildBattleStage _1, int _1, int _1, bool _1)
	{
		m_contentStateCtrl.SetToUIStateExtra(_1 ? "Termianl" : "Normal");
		int num = (int)(_1 - 4);
		m_stageNumText.text = UIUtility.GetSingleChineseNumber(num);
		if (!_1)
		{
			m_rankText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ArenaRankNum), UIUtility.GetSingleChineseNumber(_1));
			m_distanceScore = _1;
			m_defendAddText.text = $"+{_1}";
		}
		else
		{
			m_finalRankText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ArenaRankNum), UIUtility.GetSingleChineseNumber(_1));
		}
	}

	private IEnumerator PlayDistanceChange(float _1)
	{
		m_isPlayingDistanceChange = true;
		float processTime = 0f;
		while (m_isPlayingDistanceChange && processTime < _1)
		{
			int num = (int)(Mathf.Clamp01(processTime / _1) * (float)m_distanceScore);
			m_distanceAddText.text = $"+{num}";
			processTime += Time.deltaTime;
			yield return null;
		}
		m_distanceAddText.text = $"+{m_distanceScore}";
	}
}
