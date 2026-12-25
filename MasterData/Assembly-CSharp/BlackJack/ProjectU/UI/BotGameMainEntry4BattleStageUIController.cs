using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameMainEntry4BattleStageUIController : UIControllerBase
{
	public Action ActionOnBackBtnClick;

	public Action ActionOnJoinBattleBtnClick;

	public Action ActionOnBattleRecordBtnClick;

	public Action ActionOnPrizeDetailBtnClick;

	public Action ActionOnStageEnd;

	private int m_switchState = -1;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./CanZhanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_joinBattleBtn;

	[AutoBind("./RecordButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleRecordBtn;

	[AutoBind("./PanelTitle/Bg1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	[AutoBind("./GameModeTag", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_gameModeTagObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(() =>
		{
			ActionOnBackBtnClick?.Invoke();
		});
		m_joinBattleBtn.AddClickListener(() =>
		{
			ActionOnJoinBattleBtnClick?.Invoke();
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
		RefreshGameModeTag(p1);
	}

	private void RefreshGameModeTag(int p1)
	{
		bool p2 = BotGameUtility.IsOldWorldMode(p1);
		m_gameModeTagObj.SetActiveSafely(p2);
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
		DateTime dateTime = GameStaticVar.gamePlayer._0024WlD()._0024agb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (dateTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(dateTime - currServerTime));
			m_switchState = -1;
			return;
		}
		m_timeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleStageEndTip));
		if (m_switchState < 0)
		{
			m_switchState++;
			ActionOnStageEnd?.Invoke();
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_BattleStage);
	}
}
