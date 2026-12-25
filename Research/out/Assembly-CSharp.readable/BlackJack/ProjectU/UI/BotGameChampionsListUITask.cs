using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameChampionsListUITask(string p1) : UITask(typeof(BotGameChampionsListUITask).Name)
{
	private BotGameChampionsListUIController m_mainCtrl;

	private List<BotGameChampionRedisInfo> m_championList;

	private readonly List<int> m_consecutiveWinCounts = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameChampionsListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuLiDaiKuiXingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameChampionsListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameChampionsListUIController"),
			m_ctrlName = "BotGameChampionsListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(BotGameChampionsListUITask).Name);
		UIManager.Instance.StartUITaskWithPrepare(p4, p2, p3: true, p3);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (!(p1 is UIIntentCustom))
		{
			return;
		}
		int p3 = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (botGameGSEntryInfo != null)
		{
			p3 = (int)(botGameGSEntryInfo.Conf?.GameModeType ?? BotGameGameModeType.BotGameGameModeType_Normal);
		}
		BotGameGetChampionsReqNetTask botGameGetChampionsReqNetTask = new BotGameGetChampionsReqNetTask(p3);
		botGameGetChampionsReqNetTask.EventOnStop += (Task task) =>
		{
			BotGameGetChampionsReqNetTask botGameGetChampionsReqNetTask2 = task as BotGameGetChampionsReqNetTask;
			if (botGameGetChampionsReqNetTask2.Result == 0)
			{
				m_championList = botGameGetChampionsReqNetTask2.ChampionList ?? new List<BotGameChampionRedisInfo>();
				m_championList.Sort(CompareChampionData);
				UpdateConsecutiveWinCount();
				p2(obj: true);
			}
			else
			{
				Debug.LogError("BotGameChampionsListUITask Erroe");
				p2(obj: false);
			}
		};
		botGameGetChampionsReqNetTask.Start();
	}

	private int CompareChampionData(BotGameChampionRedisInfo p1, BotGameChampionRedisInfo p2)
	{
		return p2.EntryId.CompareTo(p1.EntryId);
	}

	private void UpdateConsecutiveWinCount()
	{
		m_consecutiveWinCounts.Clear();
		if (m_championList == null)
		{
			return;
		}
		for (int i = 0; i < m_championList.Count; i++)
		{
			m_consecutiveWinCounts.Add(0);
		}
		string text = null;
		int num = 0;
		int num2 = 0;
		for (int num3 = m_championList.Count - 1; num3 >= 0; num3--)
		{
			BotGameChampionRedisInfo botGameChampionRedisInfo = m_championList.get_Item(num3);
			if (!CanJoinConsecutiveWin(botGameChampionRedisInfo))
			{
				text = null;
				num = 0;
				num2 = 0;
			}
			else
			{
				string userId = botGameChampionRedisInfo.UserId;
				num2 = ((!(text == userId) || botGameChampionRedisInfo.EntryId != num + 1) ? 1 : (num2 + 1));
				m_consecutiveWinCounts.set_Item(num3, (num2 >= 2) ? num2 : 0);
				text = userId;
				num = botGameChampionRedisInfo.EntryId;
			}
		}
	}

	private bool CanJoinConsecutiveWin(BotGameChampionRedisInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(p1.UserId))
		{
			return p1.UserId != "0";
		}
		return false;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnPlayerCharBtnClick -= OnPlayerCharBtnClick;
			m_mainCtrl.EventOnFormationBtnClick -= OnFormationBtnClick;
		}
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
		base.UpdateDataCache();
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
		m_mainCtrl = m_uiCtrlArray[0] as BotGameChampionsListUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseClick);
			m_mainCtrl.EventOnPlayerCharBtnClick += OnPlayerCharBtnClick;
			m_mainCtrl.EventOnFormationBtnClick += OnFormationBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_championList, m_consecutiveWinCounts);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnPlayerCharBtnClick(int p1)
	{
		CharacterSkinUITask.StartTaskForKillEffectPreview(p1, CurrentIntent);
		Pause();
	}

	private void OnFormationBtnClick(BotGameChampionRedisInfo p1)
	{
		if (p1 == null || p1.FormationPosInfos.IsNullOrEmpty())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BotGameNotRankingListInfo);
			return;
		}
		BotGameRecordFormationUITask.StartUITask(CurrentIntent, null, null, null, null, BotGameRecordFormationUITask.UIMode.History, p1);
		Pause();
	}
}
