using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameMainEntry4ReviewStageUIController : UIControllerBase
{
	public Action ActionOnBackBtnClick;

	public Action ActionOnSummaryBtnClick;

	public Action ActionOnBattleRecordBtnClick;

	public Action ActionOnPrizeDetailBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./CanZhanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_summaryBtn;

	[AutoBind("./RecordButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleRecordBtn;

	[AutoBind("./PanelTitle/Bg1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(() =>
		{
			ActionOnBackBtnClick?.Invoke();
		});
		m_summaryBtn.AddClickListener(() =>
		{
			ActionOnSummaryBtnClick?.Invoke();
		});
		m_battleRecordBtn.AddClickListener(() =>
		{
			ActionOnBattleRecordBtnClick?.Invoke();
		});
		m_rewardBtn.AddClickListener(() =>
		{
			ActionOnPrizeDetailBtnClick?.Invoke();
		});
		m_explainBtn.AddClickListener(OnExplainBtnClick);
	}

	public void ShowUI(int p1)
	{
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	public void UpdateTime()
	{
		DateTime seasonEndTime = GameStaticVar.gamePlayer._0024WlD().SeasonEndTime;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (seasonEndTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(seasonEndTime - currServerTime));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleStageEndTip));
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_ReviewStage);
	}
}
