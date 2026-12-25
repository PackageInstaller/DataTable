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

	public void SetShowEndButtonShowOrHide(bool p1)
	{
		m_showEndButton.SetActiveSafely(p1);
	}

	public UIProcess GetShowOrHideUIProcess(bool p1, bool p2)
	{
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : (p2 ? "Close" : "Close1")));
		if (p1)
		{
			commonUIStateEffectProcess.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_titleStateCtrl, p2 ? "TermianlText" : "RankText")));
		}
		return commonUIStateEffectProcess;
	}

	public UIProcess GetShowEndUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, "ShowEnd"));
	}

	public void SetMainState(bool p1, bool p2, Action p3)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p4;
		if (p1)
		{
			p4 = "Show";
		}
		else
		{
			p4 = (p2 ? "Close" : "Close1");
		}
		mainStateCtrl.SetToUIStateExtra(p4, p2: false, p3: true, (bool flag) =>
		{
			p3();
		});
		if (p1)
		{
			m_titleStateCtrl.SetToUIStateExtra(p2 ? "TermianlText" : "RankText");
			UIStateDesc uIStateDescByName = m_mainStateCtrl.GetUIStateDescByName("Show");
			if (uIStateDescByName != null && uIStateDescByName.TweenAnimationList.Count > 0)
			{
				StartCoroutine(PlayDistanceChange(1f));
			}
		}
	}

	public void SetShowEndState(Action p1, bool p2)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: true, p3: false, (bool flag) =>
		{
			p1();
		});
		m_titleStateCtrl.SetToUIStateExtra(p2 ? "TermianlText" : "RankText", p2: true, p3: false);
		m_isPlayingDistanceChange = false;
	}

	public void UpdatePanel(int p1, GuildBattleStage p2, int p3, int p4, bool p5)
	{
		m_contentStateCtrl.SetToUIStateExtra(p5 ? "Termianl" : "Normal");
		int p6 = (int)(p2 - 4);
		m_stageNumText.text = UIUtility.GetSingleChineseNumber(p6);
		if (!p5)
		{
			m_rankText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaRankNum), UIUtility.GetSingleChineseNumber(p1));
			m_distanceScore = p3;
			m_defendAddText.text = $"+{p4}";
		}
		else
		{
			m_finalRankText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaRankNum), UIUtility.GetSingleChineseNumber(p1));
		}
	}

	private IEnumerator PlayDistanceChange(float p1)
	{
		m_isPlayingDistanceChange = true;
		float processTime = 0f;
		while (m_isPlayingDistanceChange && processTime < p1)
		{
			int num = (int)(Mathf.Clamp01(processTime / p1) * (float)m_distanceScore);
			m_distanceAddText.text = $"+{num}";
			processTime += Time.deltaTime;
			yield return null;
		}
		m_distanceAddText.text = $"+{m_distanceScore}";
	}
}
