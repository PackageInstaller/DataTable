using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using IngameDebugConsole;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameChallengeLevelUIController : UIControllerBase
{
	private List<string> m_completeTags;

	private GameObjectPool<BotGameChallengeRankItemUICtrl> m_rankItemPool = new GameObjectPool<BotGameChallengeRankItemUICtrl>();

	private BotGameFormationNameGroupUIController m_nameGroupCtrl;

	[AutoBind("/", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("/Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("/Root/LowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lowerGroupState;

	[AutoBind("/Root/LowerGroup/Zhan/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleBtn;

	[AutoBind("/Root/LowerGroup/ItemGroup/ItemGroup1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rankItemProto;

	[AutoBind("/Root/LowerGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemParent;

	[AutoBind("/Root/GuanKanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peiZhuangBtn;

	[AutoBind("/Root/LowerGroup/PaiMing/ShangHaiText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfScoreText;

	[AutoBind("/Root/LowerGroup/PaiMing/NumState/NumSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfRankText;

	[AutoBind("/Root/LowerGroup/PaiMing/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("./Root/PanelTitle/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameRoot;

	public Action ActionOnCloseUI { get; set; }

	public Action ActionOnEnterBattle { get; set; }

	public Action ActionOnPeiZhuangBtnClick { get; set; }

	public Action<UserSummary> ActionOnRankItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_completeTags = new List<string>
		{
			StringTableId.StringTableId_BotGameCompleteName1.GetString(),
			StringTableId.StringTableId_BotGameCompleteName2.GetString(),
			StringTableId.StringTableId_BotGameCompleteName3.GetString(),
			StringTableId.StringTableId_BotGameCompleteName4.GetString()
		};
		m_backBtn.AddClickListener(() =>
		{
			ActionOnCloseUI?.Invoke();
		});
		m_battleBtn.AddClickListener(() =>
		{
			ActionOnEnterBattle?.Invoke();
		});
		m_rankItemPool.Setup(m_rankItemProto, m_rankItemParent);
		m_peiZhuangBtn.AddClickListener(() =>
		{
			ActionOnPeiZhuangBtnClick?.Invoke();
		});
		m_explainBtn.AddClickListener(OnExplainBtnClick);
		m_nameGroupCtrl = BotGameFormationNameGroupUIController.CreatePrefab(m_nameRoot.transform);
	}

	[ConsoleMethod("botgamerank", "下注玩法挑战关卡排行", new string[] { "idx", "rank" })]
	public static void RankChangeTest(int p1, int p2)
	{
		BotGameChallengeLevelUIController botGameChallengeLevelUIController = UnityEngine.Object.FindObjectsOfType<BotGameChallengeLevelUIController>(includeInactive: false).FirstOrDefault();
		if (!(botGameChallengeLevelUIController == null))
		{
			BotGameChallengeRankItemUICtrl[] componentsInChildren = botGameChallengeLevelUIController.transform.GetComponentsInChildren<BotGameChallengeRankItemUICtrl>();
			if (componentsInChildren.Length > p1)
			{
				componentsInChildren[p1].UpdateRank(p2);
			}
		}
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
		string key = GameStaticVar.gamePlayer._0024qkD();
		p1.UserRanks.TryGetValue(key, out var value);
		m_selfRankText.SetTextSafely(value);
		m_rankState.SetToUIStateExtra(value switch
		{
			0 => "selfnothing", 
			3 => "three", 
			2 => "two", 
			1 => "one", 
			_ => "NumSelf", 
		});
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		m_selfScoreText.SetTextSafely(SoulAbyssUtility.FormatDamage(botGameGSEntryInfo.HisBattleScore));
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_BotGame_LevelChallenge, botGameGSEntryInfo.EntryId, out var p3);
		m_rankItemPool.Deactive();
		for (int i = 0; i < p1.UserSummaries.Count; i++)
		{
			int index = i;
			string p4 = null;
			KeyValuePair<string, UserSummary> keyValuePair = p1.UserSummaries.ElementAt(i);
			p1.UserRanks.TryGetValue(keyValuePair.Key, out var value2);
			p1.UserScores.TryGetValue(keyValuePair.Key, out var value3);
			BotGameChallengeRankItemUICtrl rankItemCtrl = m_rankItemPool.Allocate();
			if ((p3 == null || !p3.Contains(index)) && index < m_completeTags.Count)
			{
				p4 = m_completeTags.get_Item(index);
			}
			rankItemCtrl.FillInfo(value2, value3, keyValuePair.Value, p4);
			rankItemCtrl.ActionOnItemClick = OnRankItemClick;
			rankItemCtrl.ActionOnNameGroupClick = () =>
			{
				OnNameGroupClick(index, rankItemCtrl);
			};
		}
		m_lowerGroupState.SetToUIStateExtra((p1.UserSummaries.Count == 0) ? "Empty" : "Normal");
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
		DateTime dateTime = GameStaticVar.gamePlayer._0024WlD()._0024agb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (dateTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(dateTime - currServerTime));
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

	private void OnNameGroupClick(int p1, BotGameChallengeRankItemUICtrl p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_BotGame_LevelChallenge, botGameGSEntryInfo.EntryId, out var p3);
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		p3.AddUnique(p1);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_BotGame_LevelChallenge, botGameGSEntryInfo.EntryId, p3);
		p2.ResetNameGroup(null, p2: true);
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_LevelChallenge);
	}
}
