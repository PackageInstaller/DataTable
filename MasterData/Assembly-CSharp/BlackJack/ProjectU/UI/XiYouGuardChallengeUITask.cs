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

public sealed class XiYouGuardChallengeUITask(string _1) : UITask(typeof(XiYouGuardChallengeUITask).Name)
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

	public static bool IsOpen(bool _1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_XiYouBossChallenge, out var _2))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024JFe())
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiYouGuardChallengeUnlockTip);
			}
			return false;
		}
		return true;
	}

	[ConsoleMethod("xiyouchallenge", "打开西游首领挑战UITask", new string[] { })]
	public static XiYouGuardChallengeUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouGuardChallengeUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is XiYouGuardChallengeUITask result))
		{
			Debug.LogError("start XiYouGuardChallengeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_bassBattleInfos = GameStaticVar.gamePlayer._0024KFe().ToList();
		m_recordInfos = GameStaticVar.gamePlayer._0024IFe().ToList();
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
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainUICtrl.ShowUI(m_bassBattleInfos, m_recordInfos, flag);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseUI()
	{
		m_mainUICtrl.CloseUI(() =>
		{
			ReturnPrevUITask((bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
			});
		});
	}

	[ConsoleMethod("xiyoustartbossbattle", "西游首领挑战开始战斗", new string[] { })]
	public static void OnStartChallenge(int _1, int _1)
	{
		XiYouBossChallengeStartBattleNetTask xiYouBossChallengeStartBattleNetTask = new XiYouBossChallengeStartBattleNetTask(_1, _1);
		xiYouBossChallengeStartBattleNetTask.EventOnStop += (Task task) =>
		{
			XiYouBossChallengeStartBattleNetTask xiYouBossChallengeStartBattleNetTask2 = task as XiYouBossChallengeStartBattleNetTask;
			if (xiYouBossChallengeStartBattleNetTask2 == null || xiYouBossChallengeStartBattleNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(xiYouBossChallengeStartBattleNetTask2?.Result ?? (-99), TipWindowUITask.TipType.Normal);
			}
			else
			{
				ConfigDataXiyouBossChallengeInfo configDataXiyouBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(_1);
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
		XiyouBossBattleInfo xiyouBossBattleInfo = GameStaticVar.gamePlayer._0024KFe().FirstOrDefault((XiyouBossBattleInfo xiyouBossBattleInfo2) => GameStaticVar.gamePlayer._0024kFe(xiyouBossBattleInfo2.Id));
		if (xiyouBossBattleInfo == null)
		{
			Debug.LogError("No Unlock BossBattleInfo");
			return;
		}
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		m_rankCtrl.gameObject.SetActive(value: false);
		UpdateRankingList(xiyouBossBattleInfo.Id);
	}

	private void OnRankTabChange(int _1)
	{
		UpdateRankingList(_1, _1: false);
	}

	private void UpdateRankingList(int _1, bool _1 = true)
	{
		string key = RankingListHelper._0024Ykb(m_rankingListType, _1);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(key);
		List<int> unlockBossBattleIDs = (from xiyouBossBattleInfo in GameStaticVar.gamePlayer._0024KFe()
			where GameStaticVar.gamePlayer._0024kFe(xiyouBossBattleInfo.Id)
			select xiyouBossBattleInfo.Id).ToList();
		if (m_rankingListInfo != null)
		{
			m_rankCtrl.ShowRankingList(m_rankingListInfo, _1, unlockBossBattleIDs, m_rankingListType, _1);
			return;
		}
		RankingListNetTask rankingListNetTask = new RankingListNetTask(m_rankingListType, _1);
		rankingListNetTask.EventOnStop += (Task task) =>
		{
			RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
			if (rankingListNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(rankingListNetTask2.Result);
			}
			else
			{
				m_rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(key);
				m_rankCtrl.ShowRankingList(m_rankingListInfo, _1, unlockBossBattleIDs, m_rankingListType, _1);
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
