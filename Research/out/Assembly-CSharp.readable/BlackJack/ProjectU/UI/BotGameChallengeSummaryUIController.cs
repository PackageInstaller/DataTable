using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameChallengeSummaryUIController : UIControllerBase
{
	private GameObjectPool<BotGameChallengeSummaryRankItemUICtrl> m_rankItemPool = new GameObjectPool<BotGameChallengeSummaryRankItemUICtrl>();

	private BotGameFormationNameGroupUIController m_nameGroupCtrl;

	[AutoBind("/", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("/Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/PanelTitle/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameRoot;

	[AutoBind("./Root/LowerGroup/HeroHead/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selfHeadImg;

	[AutoBind("./Root/LowerGroup/HeroHead/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_selfFrameDummy;

	[AutoBind("./Root/LowerGroup/HeroHead/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfLevel;

	[AutoBind("./Root/LowerGroup/HeroHead/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfName;

	[AutoBind("./Root/LowerGroup/HeroHead/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selfNameTag;

	[AutoBind("/Root/LowerGroup/HeroHead/ShangHaiText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfScoreText;

	[AutoBind("/Root/LowerGroup/PaiMing/NumState/NumSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfRankText;

	[AutoBind("/Root/LowerGroup/PaiMing/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("/Root/LowerGroup/ItemGroup/ItemGroup1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rankItemProto;

	[AutoBind("/Root/LowerGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemParent;

	[AutoBind("./Root/GuanKanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recorderBtn;

	[AutoBind("./Root/HuiGuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reBattleBtn;

	public Action ActionOnCloseUI { get; set; }

	public Action ActionOnReBattleClick { get; set; }

	public Action<string> ActionOnRecorderBtnClick { get; set; }

	public Action<UserSummary> ActionOnRankItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(() =>
		{
			ActionOnCloseUI?.Invoke();
		});
		m_rankItemPool.Setup(m_rankItemProto, m_rankItemParent);
		m_recorderBtn.AddClickListener(() =>
		{
			OnRecorderItemClick(GameStaticVar.gamePlayer._0024qkD());
		});
		m_explainBtn.AddClickListener(OnExplainBtnClick);
		m_reBattleBtn.AddClickListener(() =>
		{
			ActionOnReBattleClick?.Invoke();
		});
		m_nameGroupCtrl = BotGameFormationNameGroupUIController.CreatePrefab(m_nameRoot.transform);
	}

	public void ShowUI(BotGameCompeteInfo p1, List<int> p2)
	{
		m_mainState.SetToUIStateExtra("Show");
		FillInfo(p1, p2);
	}

	public void FillInfo(BotGameCompeteInfo p1, List<int> p2)
	{
		if (p1 == null)
		{
			return;
		}
		UserSummary userSummary = GameStaticVar.gamePlayer._0024izD();
		UIUtility.SetPlayerHead(userSummary, m_selfHeadImg, null, m_selfFrameDummy, p5: false);
		m_selfLevel.SetTextSafely(userSummary.Level);
		UIUtility.SetPlayerNameplate(m_selfNameTag.transform, userSummary.EquipTitleId);
		m_selfName.SetTextSafely(userSummary.Name);
		p1.UserRanks.TryGetValue(userSummary.UserId, out var value);
		m_selfRankText.SetTextSafely(value);
		m_rankState.SetToUIStateExtra(value switch
		{
			0 => "selfnothing", 
			3 => "three", 
			2 => "two", 
			1 => "one", 
			_ => "NumSelf", 
		});
		p1.UserScores.TryGetValue(userSummary.UserId, out var value2);
		m_selfScoreText.SetTextSafely(SoulAbyssUtility.FormatDamage(value2));
		m_rankItemPool.Deactive();
		foreach (KeyValuePair<string, UserSummary> userSummary2 in p1.UserSummaries)
		{
			p1.UserRanks.TryGetValue(userSummary2.Key, out var value3);
			p1.UserScores.TryGetValue(userSummary2.Key, out var value4);
			BotGameChallengeSummaryRankItemUICtrl botGameChallengeSummaryRankItemUICtrl = m_rankItemPool.Allocate();
			botGameChallengeSummaryRankItemUICtrl.FillInfo(value3, value4, userSummary2.Value);
			botGameChallengeSummaryRankItemUICtrl.ActionOnItemClick = OnRankItemClick;
			botGameChallengeSummaryRankItemUICtrl.ActionOnRecorderClick = OnRecorderItemClick;
		}
		m_nameGroupCtrl.UpdatePanel(p2);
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
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.SeasonEndTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(botGameGSEntryInfo.SeasonEndTime - currServerTime));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleStageEndTip));
		}
	}

	private void OnRankItemClick(UserSummary p1)
	{
		ActionOnRankItemClick?.Invoke(p1);
	}

	private void OnRecorderItemClick(string p1)
	{
		ActionOnRecorderBtnClick?.Invoke(p1);
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_LevelChallengeSummary);
	}
}
