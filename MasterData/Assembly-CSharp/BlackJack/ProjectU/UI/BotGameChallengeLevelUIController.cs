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
	public static void RankChangeTest(int _1, int _1)
	{
		BotGameChallengeLevelUIController botGameChallengeLevelUIController = UnityEngine.Object.FindObjectsOfType<BotGameChallengeLevelUIController>(includeInactive: false).FirstOrDefault();
		if (!(botGameChallengeLevelUIController == null))
		{
			BotGameChallengeRankItemUICtrl[] componentsInChildren = botGameChallengeLevelUIController.transform.GetComponentsInChildren<BotGameChallengeRankItemUICtrl>();
			if (componentsInChildren.Length > _1)
			{
				componentsInChildren[_1].UpdateRank(_1);
			}
		}
	}

	public void ShowUI(BotGameCompeteInfo _1, List<int> _1)
	{
		m_mainState.SetToUIStateExtra("Show");
		FillInfo(_1, _1);
	}

	public void FillInfo(BotGameCompeteInfo _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		string key = GameStaticVar.gamePlayer._0024PeD();
		_1.UserRanks.TryGetValue(key, out var value);
		m_selfRankText.SetTextSafely(value);
		m_rankState.SetToUIStateExtra(value switch
		{
			0 => "selfnothing", 
			3 => "three", 
			2 => "two", 
			1 => "one", 
			_ => "NumSelf", 
		});
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
		m_selfScoreText.SetTextSafely(SoulAbyssUtility.FormatDamage(botGameGSEntryInfo.HisBattleScore));
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_BotGame_LevelChallenge, botGameGSEntryInfo.EntryId, out var _2);
		m_rankItemPool.Deactive();
		for (int i = 0; i < _1.UserSummaries.Count; i++)
		{
			int index = i;
			string text = null;
			KeyValuePair<string, UserSummary> keyValuePair = _1.UserSummaries.ElementAt(i);
			_1.UserRanks.TryGetValue(keyValuePair.Key, out var value2);
			_1.UserScores.TryGetValue(keyValuePair.Key, out var value3);
			BotGameChallengeRankItemUICtrl rankItemCtrl = m_rankItemPool.Allocate();
			if ((_2 == null || !_2.Contains(index)) && index < m_completeTags.Count)
			{
				text = m_completeTags.get_Item(index);
			}
			rankItemCtrl.FillInfo(value2, value3, keyValuePair.Value, text);
			rankItemCtrl.ActionOnItemClick = OnRankItemClick;
			rankItemCtrl.ActionOnNameGroupClick = () =>
			{
				OnNameGroupClick(index, rankItemCtrl);
			};
		}
		m_lowerGroupState.SetToUIStateExtra((_1.UserSummaries.Count == 0) ? "Empty" : "Normal");
		m_nameGroupCtrl.UpdatePanel(_1);
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	public void UpdateTime()
	{
		DateTime dateTime = GameStaticVar.gamePlayer._0024wfD()._0024Sfb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (dateTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(dateTime - currServerTime));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleStageEndTip));
		}
	}

	private void OnRankItemClick(UserSummary _1)
	{
		ActionOnRankItemClick?.Invoke(_1);
	}

	private void OnNameGroupClick(int _1, BotGameChallengeRankItemUICtrl _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_BotGame_LevelChallenge, botGameGSEntryInfo.EntryId, out var _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		_2.AddUnique(_1);
		GameStaticVar.gamePlayer._0024QUd(GameFunctionType.GameFunctionType_BotGame_LevelChallenge, botGameGSEntryInfo.EntryId, _2);
		_1.ResetNameGroup(null, _1: true);
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_LevelChallenge);
	}
}
