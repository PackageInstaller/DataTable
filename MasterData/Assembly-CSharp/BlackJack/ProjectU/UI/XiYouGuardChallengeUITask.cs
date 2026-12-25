using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class XiYouGuardChallengeUITask(string p1) : UITask(typeof(XiYouGuardChallengeUITask).Name)
{
	private List<XiyouBossBattleInfo> m_bassBattleInfos;

	private List<XiyouGameRecordInfo> m_recordInfos;

	private readonly RankingListType m_rankingListType = RankingListType.RankingListType_XiyouBossChallenge;

	private RankingListInfo m_rankingListInfo;

	private XiYouGuardChallengeUIController m_mainUICtrl;

	private XiYouChallengeRankUIController m_rankCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "XiYouGuardChallengeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouBossChallengesPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "XiYouGuardChallengeRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssOfSoulRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouGuardChallengeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouGuardChallengeUIController"),
			m_ctrlName = "XiYouGuardChallengeUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouGuardChallengeRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouChallengeRankUIController"),
			m_ctrlName = "XiYouChallengeRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsOpen(bool p1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_XiYouBossChallenge, out var p2))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024uGe())
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiYouGuardChallengeUnlockTip);
			}
			return false;
		}
		return true;
	}

	[ConsoleMethod("xiyouchallenge", "打开西游首领挑战UITask", new string[] { })]
	public static XiYouGuardChallengeUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(XiYouGuardChallengeUITask).Name);
		if (!(UIManager.Instance.StartUITask(p2, p2: true) is XiYouGuardChallengeUITask result))
		{
			Debug.LogError("start XiYouGuardChallengeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_bassBattleInfos = GameStaticVar.gamePlayer._0024vGe().ToList();
		m_recordInfos = GameStaticVar.gamePlayer._0024tGe().ToList();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainUICtrl = m_uiCtrlArray[0] as XiYouGuardChallengeUIController;
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.ActionOnCloseBtnClick = OnCloseUI;
			m_mainUICtrl.ActionOnRankBtnClick = OnRankBtnClick;
			m_mainUICtrl.ActionOnChallengeStartBattle = OnStartChallenge;
		}
		m_rankCtrl = m_uiCtrlArray[1] as XiYouChallengeRankUIController;
		if (m_rankCtrl != null)
		{
			m_rankCtrl.ActionOnRankLevelChange = OnRankTabChange;
			m_rankCtrl.ActionOnBackBtnClick = OnRankUIClose;
		}
	}

	protected override void UpdateView()
	{
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainUICtrl.ShowUI(m_bassBattleInfos, m_recordInfos, p);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseUI()
	{
		m_mainUICtrl.CloseUI(() =>
		{
			ReturnPrevUITask((bool p1) =>
			{
				if (p1)
				{
					Pause();
				}
			});
		});
	}

	[ConsoleMethod("xiyoustartbossbattle", "西游首领挑战开始战斗", new string[] { })]
	public static void OnStartChallenge(int p1, int p2)
	{
		XiYouBossChallengeStartBattleNetTask xiYouBossChallengeStartBattleNetTask = new XiYouBossChallengeStartBattleNetTask(p1, p2);
		xiYouBossChallengeStartBattleNetTask.EventOnStop += (Task task) =>
		{
			XiYouBossChallengeStartBattleNetTask xiYouBossChallengeStartBattleNetTask2 = task as XiYouBossChallengeStartBattleNetTask;
			if (xiYouBossChallengeStartBattleNetTask2 == null || xiYouBossChallengeStartBattleNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(xiYouBossChallengeStartBattleNetTask2?.Result ?? (-99), TipWindowUITask.TipType.Normal);
			}
			else
			{
				ConfigDataXiyouBossChallengeInfo configDataXiyouBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(p2);
				if (configDataXiyouBossChallengeInfo != null)
				{
					Singleton<BattleManager>.Instance.StartBattle(configDataXiyouBossChallengeInfo.BattleSceneId);
				}
			}
		};
		xiYouBossChallengeStartBattleNetTask.Start();
	}

	private void OnRankBtnClick()
	{
		XiyouBossBattleInfo xiyouBossBattleInfo = GameStaticVar.gamePlayer._0024vGe().FirstOrDefault((XiyouBossBattleInfo p1) => GameStaticVar.gamePlayer._0024UGe(p1.Id));
		if (xiyouBossBattleInfo == null)
		{
			Debug.LogError("No Unlock BossBattleInfo");
			return;
		}
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		m_rankCtrl.gameObject.SetActive(value: false);
		UpdateRankingList(xiyouBossBattleInfo.Id);
	}

	private void OnRankTabChange(int p1)
	{
		UpdateRankingList(p1, p2: false);
	}

	private void UpdateRankingList(int p1, bool p2 = true)
	{
		string key = RankingListHelper._0024Elb(m_rankingListType, p1);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(key);
		List<int> unlockBossBattleIDs = (from xiyouBossBattleInfo in GameStaticVar.gamePlayer._0024vGe()
			where GameStaticVar.gamePlayer._0024UGe(xiyouBossBattleInfo.Id)
			select xiyouBossBattleInfo.Id).ToList();
		if (m_rankingListInfo != null)
		{
			m_rankCtrl.ShowRankingList(m_rankingListInfo, p1, unlockBossBattleIDs, m_rankingListType, p2);
			return;
		}
		RankingListNetTask rankingListNetTask = new RankingListNetTask(m_rankingListType, p1);
		rankingListNetTask.EventOnStop += (Task task) =>
		{
			RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
			if (rankingListNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(rankingListNetTask2.Result);
			}
			else
			{
				m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(key);
				m_rankCtrl.ShowRankingList(m_rankingListInfo, p1, unlockBossBattleIDs, m_rankingListType, p2);
			}
		};
		rankingListNetTask.Start();
	}

	private void OnRankUIClose()
	{
		m_rankCtrl.Close(() =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}
}
