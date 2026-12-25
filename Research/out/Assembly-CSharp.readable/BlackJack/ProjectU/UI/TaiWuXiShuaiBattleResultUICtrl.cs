using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBattleResultUICtrl : UIControllerBase
{
	private sealed class MatchView
	{
		private const float CricketSpineScale = 0.2f;

		private readonly GameObject m_root;

		private readonly Image m_selfIcon;

		private readonly Text m_selfName;

		private readonly GameObject m_selfWin;

		private readonly Image m_enemyIcon;

		private readonly Text m_enemyName;

		private readonly GameObject m_enemyWin;

		private TaiWuXiShuaiCricketSpine m_selfSpine;

		private TaiWuXiShuaiCricketSpine m_enemySpine;

		public MatchView(GameObject p1, Image p2, Text p3, GameObject p4, Image p5, Text p6, GameObject p7)
		{
			m_root = p1;
			m_selfIcon = p2;
			m_selfName = p3;
			m_selfWin = p4;
			m_enemyIcon = p5;
			m_enemyName = p6;
			m_enemyWin = p7;
			m_selfIcon.enabled = false;
			m_enemyIcon.enabled = false;
		}

		public void Show(TaiWuXiShuaiBattleCricketSnapshot p1, TaiWuXiShuaiBattleCricketSnapshot p2, bool p3)
		{
			m_root.SetActiveSafely(p2: true);
			m_selfName.text = TaiWuXiShuaiUIUtility.GetCricketName(p1);
			m_enemyName.text = TaiWuXiShuaiUIUtility.GetCricketName(p2);
			m_selfSpine = RefreshSpine(m_selfSpine, m_selfIcon.transform, p1);
			m_enemySpine = RefreshSpine(m_enemySpine, m_enemyIcon.transform, p2);
			m_selfWin.SetActiveSafely(p3);
			m_enemyWin.SetActiveSafely(!p3);
		}

		public void Hide()
		{
			m_root.SetActiveSafely(p2: false);
		}

		public void Clear()
		{
			DeSpawnSpine(ref m_selfSpine);
			DeSpawnSpine(ref m_enemySpine);
		}

		private static TaiWuXiShuaiCricketSpine RefreshSpine(TaiWuXiShuaiCricketSpine p1, Transform p2, TaiWuXiShuaiBattleCricketSnapshot p3)
		{
			if (p3 == null)
			{
				DeSpawnSpine(ref p1);
				return null;
			}
			if (p1 == null)
			{
				p1 = TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(p2);
			}
			if (p1 == null)
			{
				return null;
			}
			p1.transform.localScale = Vector3.one * 0.2f;
			if (!p1.SetData(p3))
			{
				p1.SetActiveSafely(p2: false);
				return p1;
			}
			p1.SetActiveSafely(p2: true);
			p1.PlayIdle();
			return p1;
		}

		private static void DeSpawnSpine(ref TaiWuXiShuaiCricketSpine p1)
		{
			if (!(p1 == null))
			{
				TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(null, p1.transform);
				p1 = null;
			}
		}
	}

	public Action ActionOnClose;

	private const string StateWinShow = "WinShow";

	private const string StateWinClose = "WinClose";

	private const string StateLoseShow = "LoseShow";

	private const string StateLoseClose = "LoseClose";

	private bool m_isWin;

	private bool m_canClose;

	private bool m_isClosing;

	private readonly List<MatchView> m_matchViews = new List<MatchView>(3);

	private readonly CommonItemIconUIController[] m_rewardItemCtrls = new CommonItemIconUIController[3];

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateController;

	[AutoBind("./Root/Reward", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardRoot;

	[AutoBind("./Root/NoReward", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_noRewardRoot;

	[AutoBind("./Root/Reward/IconDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardDummy1;

	[AutoBind("./Root/Reward/IconDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardDummy2;

	[AutoBind("./Root/Reward/IconDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardDummy3;

	[AutoBind("./Root/VSGroup/Item_01", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_matchRoot1;

	[AutoBind("./Root/VSGroup/Item_01/Left/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selfIcon1;

	[AutoBind("./Root/VSGroup/Item_01/Left/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_selfName1;

	[AutoBind("./Root/VSGroup/Item_01/Left/WinText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selfWin1;

	[AutoBind("./Root/VSGroup/Item_01/Right/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_enemyIcon1;

	[AutoBind("./Root/VSGroup/Item_01/Right/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_enemyName1;

	[AutoBind("./Root/VSGroup/Item_01/Right/WinText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enemyWin1;

	[AutoBind("./Root/VSGroup/Item_02", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_matchRoot2;

	[AutoBind("./Root/VSGroup/Item_02/Left/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selfIcon2;

	[AutoBind("./Root/VSGroup/Item_02/Left/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_selfName2;

	[AutoBind("./Root/VSGroup/Item_02/Left/WinText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selfWin2;

	[AutoBind("./Root/VSGroup/Item_02/Right/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_enemyIcon2;

	[AutoBind("./Root/VSGroup/Item_02/Right/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_enemyName2;

	[AutoBind("./Root/VSGroup/Item_02/Right/WinText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enemyWin2;

	[AutoBind("./Root/VSGroup/Item_03", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_matchRoot3;

	[AutoBind("./Root/VSGroup/Item_03/Left/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_selfIcon3;

	[AutoBind("./Root/VSGroup/Item_03/Left/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_selfName3;

	[AutoBind("./Root/VSGroup/Item_03/Left/WinText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selfWin3;

	[AutoBind("./Root/VSGroup/Item_03/Right/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_enemyIcon3;

	[AutoBind("./Root/VSGroup/Item_03/Right/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_enemyName3;

	[AutoBind("./Root/VSGroup/Item_03/Right/WinText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enemyWin3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.onClick.AddListener(OnCloseButtonClick);
		SetInputEnabled(p1: false);
		m_matchViews.Clear();
		m_matchViews.Add(new MatchView(m_matchRoot1, m_selfIcon1, m_selfName1, m_selfWin1, m_enemyIcon1, m_enemyName1, m_enemyWin1));
		m_matchViews.Add(new MatchView(m_matchRoot2, m_selfIcon2, m_selfName2, m_selfWin2, m_enemyIcon2, m_enemyName2, m_enemyWin2));
		m_matchViews.Add(new MatchView(m_matchRoot3, m_selfIcon3, m_selfName3, m_selfWin3, m_enemyIcon3, m_enemyName3, m_enemyWin3));
		m_rewardItemCtrls[0] = UIUtility.AttachCommonItemIconCtrl(m_rewardDummy1.transform, p2: true, p3: true);
		m_rewardItemCtrls[1] = UIUtility.AttachCommonItemIconCtrl(m_rewardDummy2.transform, p2: true, p3: true);
		m_rewardItemCtrls[2] = UIUtility.AttachCommonItemIconCtrl(m_rewardDummy3.transform, p2: true, p3: true);
	}

	public override void Clear()
	{
		foreach (MatchView matchView in m_matchViews)
		{
			matchView.Clear();
		}
		m_closeButton.onClick.RemoveListener(OnCloseButtonClick);
		ActionOnClose = null;
		m_isClosing = false;
		SetInputEnabled(p1: false);
		base.Clear();
	}

	public void Show(TaiWuXiShuaiDuelFlowContext p1)
	{
		m_isWin = (p1?.BattleCalcResult?.SettlementResult)?.IsWin ?? false;
		m_isClosing = false;
		SetInputEnabled(p1: false);
		string text = (m_isWin ? "WinShow" : "LoseShow");
		if (m_stateController != null && m_stateController.GetUIStateDescByName(text) != null)
		{
			UIUtility.SetUIStateOpen(m_stateController, text, null, SetInputEnabled);
		}
		else
		{
			SetInputEnabled(p1: true);
		}
		RefreshMatches(p1?.BattleCalcResult);
		bool flag = RefreshRewards(p1, m_isWin);
		m_rewardRoot.SetActiveSafely(flag);
		m_noRewardRoot.SetActiveSafely(!flag);
	}

	public void PlayClose(Action p1)
	{
		if (!m_isClosing)
		{
			m_isClosing = true;
			SetInputEnabled(p1: false);
			string text = (m_isWin ? "WinClose" : "LoseClose");
			if (m_stateController != null && m_stateController.GetUIStateDescByName(text) != null)
			{
				UIUtility.SetUIStateClose(m_stateController, text, p1, SetInputEnabled);
			}
			else
			{
				p1?.Invoke();
			}
		}
	}

	private void OnCloseButtonClick()
	{
		if (m_canClose && !m_isClosing)
		{
			SetInputEnabled(p1: false);
			ActionOnClose?.Invoke();
		}
	}

	private void RefreshMatches(TaiWuXiShuaiBattleCalcResult p1)
	{
		TaiWuXiShuaiBattleReplayResult taiWuXiShuaiBattleReplayResult = p1?.ReplayResult;
		TaiWuXiShuaiBattleSettlementResult taiWuXiShuaiBattleSettlementResult = p1?.SettlementResult;
		int num = ((taiWuXiShuaiBattleSettlementResult != null) ? Math.Min(m_matchViews.Count, taiWuXiShuaiBattleSettlementResult.CompletedMatchCount) : 0);
		for (int i = 0; i < m_matchViews.Count; i++)
		{
			if (i >= num)
			{
				m_matchViews.get_Item(i).Hide();
				continue;
			}
			int matchIndex = i + 1;
			TaiWuXiShuaiBattleReplayMatchResult taiWuXiShuaiBattleReplayMatchResult = taiWuXiShuaiBattleReplayResult?.MatchResults?.Find((TaiWuXiShuaiBattleReplayMatchResult taiWuXiShuaiBattleReplayMatchResult2) => taiWuXiShuaiBattleReplayMatchResult2.MatchIndex == matchIndex);
			TaiWuXiShuaiBattleSettlementMatchInfo taiWuXiShuaiBattleSettlementMatchInfo = taiWuXiShuaiBattleSettlementResult.MatchInfos?.Find((TaiWuXiShuaiBattleSettlementMatchInfo taiWuXiShuaiBattleSettlementMatchInfo2) => taiWuXiShuaiBattleSettlementMatchInfo2.MatchIndex == matchIndex);
			TaiWuXiShuaiBattleCricketSnapshot p2 = FindCricket(taiWuXiShuaiBattleReplayResult?.SelfCrickets, taiWuXiShuaiBattleReplayMatchResult?.SelfRuntimeId ?? 0, taiWuXiShuaiBattleSettlementMatchInfo?.SelfCricketUid ?? 0, 0);
			TaiWuXiShuaiBattleCricketSnapshot p3 = FindCricket(taiWuXiShuaiBattleReplayResult?.EnemyCrickets, taiWuXiShuaiBattleReplayMatchResult?.EnemyRuntimeId ?? 0, 0L, taiWuXiShuaiBattleSettlementMatchInfo?.EnemyCricketIndex ?? 0);
			bool p4 = taiWuXiShuaiBattleSettlementMatchInfo?.IsSelfWin ?? taiWuXiShuaiBattleReplayMatchResult?.IsSelfWin ?? false;
			m_matchViews.get_Item(i).Show(p2, p3, p4);
		}
	}

	private bool RefreshRewards(TaiWuXiShuaiDuelFlowContext p1, bool p2)
	{
		List<BagItem> list = p1?.Rewards;
		bool flag = p2 && p1 != null && p1.IsFirstPass && list != null && list.Count > 0;
		for (int i = 0; i < m_rewardItemCtrls.Length; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_rewardItemCtrls[i];
			if (!(commonItemIconUIController == null))
			{
				bool flag2 = flag && i < list.Count && list.get_Item(i) != null;
				commonItemIconUIController.gameObject.SetActiveSafely(flag2);
				if (flag2)
				{
					commonItemIconUIController.SetItemInfo(list.get_Item(i));
				}
			}
		}
		return flag;
	}

	private static TaiWuXiShuaiBattleCricketSnapshot FindCricket(List<TaiWuXiShuaiBattleCricketSnapshot> p1, long p2, long p3, int p4)
	{
		if (p1 == null)
		{
			return null;
		}
		TaiWuXiShuaiBattleCricketSnapshot taiWuXiShuaiBattleCricketSnapshot = null;
		if (p2 != 0L)
		{
			taiWuXiShuaiBattleCricketSnapshot = p1.Find((TaiWuXiShuaiBattleCricketSnapshot taiWuXiShuaiBattleCricketSnapshot2) => taiWuXiShuaiBattleCricketSnapshot2.RuntimeId == p2);
		}
		if (taiWuXiShuaiBattleCricketSnapshot == null && p3 != 0L)
		{
			taiWuXiShuaiBattleCricketSnapshot = p1.Find((TaiWuXiShuaiBattleCricketSnapshot taiWuXiShuaiBattleCricketSnapshot2) => taiWuXiShuaiBattleCricketSnapshot2.CricketUid == p3);
		}
		if (taiWuXiShuaiBattleCricketSnapshot == null && p4 > 0 && p4 <= p1.Count)
		{
			taiWuXiShuaiBattleCricketSnapshot = p1.get_Item(p4 - 1);
		}
		return taiWuXiShuaiBattleCricketSnapshot;
	}

	private void SetInputEnabled(bool p1)
	{
		m_canClose = p1 && !m_isClosing;
		if (m_closeButton != null)
		{
			m_closeButton.interactable = m_canClose;
		}
	}
}
