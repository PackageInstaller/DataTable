using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGamePrizePoolUICtrl : UIControllerBase
{
	private float m_deltaTime;

	private DateTime m_seasonStartTime;

	private DateTime m_seasonEndTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./ZhangBenButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_zhangBenButton;

	[AutoBind("./TongGuanButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_tongGuanButton;

	[AutoBind("./ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_shopButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	[AutoBind("./PanelTitle/Bg1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./DownGroup/BGGroup/JiangJinButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_myBonusButton;

	[AutoBind("./DownGroup/BGGroup/JiangJinButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bonusText;

	[AutoBind("./DownGroup/BGGroup/JiangJinButton/Tag", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bonusState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1)
	{
		m_bonusText.SetTextSafely(_1);
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
		m_seasonStartTime = botGameGSEntryInfo._0024Sfb();
		m_seasonEndTime = botGameGSEntryInfo.SeasonEndTime;
		m_timeText.SetTextSafely(string.Empty);
		UpdateTimeInfo(_1: true);
		string text = ((GameStaticVar.gamePlayer._0024Jpd() > m_seasonStartTime) ? "HeFa" : "YuGu");
		m_bonusState.SetToUIStateExtra(text, true);
	}

	public void OnTick(bool _1 = false)
	{
		m_deltaTime += Time.deltaTime;
		if (!(m_deltaTime < 1f))
		{
			UpdateTimeInfo();
			m_deltaTime = 0f;
		}
	}

	private void UpdateTimeInfo(bool _1 = false)
	{
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		DateTime dateTime2;
		if (dateTime < m_seasonStartTime)
		{
			dateTime2 = m_seasonStartTime;
		}
		else
		{
			if (!(dateTime < m_seasonEndTime))
			{
				return;
			}
			dateTime2 = m_seasonEndTime;
		}
		TimeSpan timeSpan = dateTime - dateTime2;
		if (timeSpan.Hours <= 0 || _1)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString4(timeSpan));
		}
	}
}
