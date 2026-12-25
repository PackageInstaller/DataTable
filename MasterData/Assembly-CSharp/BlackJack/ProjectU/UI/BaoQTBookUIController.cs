using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BaoQTBookUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Juanzong", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_juanzong;

	[AutoBind("./ShouJi", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shouJi;

	[AutoBind("./Waichu", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_waichu;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./RightButtonGroup/BossChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossBattleButton;

	[AutoBind("./RightButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeButton;

	[AutoBind("./RightButtonGroup/StoreButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_exchangeStoreRedMark;

	[AutoBind("./RightButtonGroup/LinkSelectCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_linkSelectCardButton;

	[AutoBind("./ShouJi/Title/TextGroup/New", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shouJiNew;

	[AutoBind("./ShouJi/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_shouJiRedMark;

	[AutoBind("./Juanzong/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_juanZhongRedMark;

	[AutoBind("./Waichu/Title/TextGroup/New", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_worldNew;

	public event Action EventOnClose;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		m_shouJi.SetActiveSafely(BaoQTUtilty.GetCurCase() > 0);
		m_juanzong.SetActiveSafely(BaoQTUtilty.GetCurCase() > 0);
		UpdateRedPoint();
		int activityId = BaoQTUtilty.GetActivityId();
		if (OperateActivityUIUtil.IsPastActivity(activityId))
		{
			m_bossBattleButton.SetActiveSafely(p2: false);
		}
		else
		{
			m_bossBattleButton.SetActiveSafely(p2: true);
			CommonUIStateController component = m_bossBattleButton.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra(XianJianChallengeUtils.CheckXianJianChallenge(p1: false) ? "Unlock" : "Lock");
			}
		}
		OperateActivityUIUtil.SetSelectCardButtonState(activityId, m_linkSelectCardButton.GetComponent<CommonUIStateController>());
	}

	public void UpdateRedPoint()
	{
		XianJianChallengeUtils.UpdateChallengeRedPoint();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_BaoQingTian);
		if (activityInfo != null)
		{
			m_exchangeStoreRedMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(activityInfo._0024eke()));
		}
		else
		{
			m_exchangeStoreRedMark.SetActiveSafely(p2: false);
		}
		m_juanZhongRedMark.SetActiveSafely(BaoQTUtilty.HasNoteUITaskRedPoint());
		if (BaoQTUtilty.HasCaseCanOpenBattle())
		{
			m_shouJiNew.SetToUIStateExtra("Ascension");
		}
		else if (BaoQTUtilty.HasCaseCanJudge())
		{
			m_shouJiNew.SetToUIStateExtra("CanIllation");
		}
		else if (BaoQTUtilty.HasNewClueRedPoint())
		{
			m_shouJiNew.SetToUIStateExtra("NewCases");
		}
		else
		{
			m_shouJiNew.SetActiveSafely(p2: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
