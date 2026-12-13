using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameChampionsListUITask(string _1) : UITask(typeof(BotGameChampionsListUITask).Name)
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

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BotGameChampionsListUITask).Name);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (!(_1 is UIIntentCustom))
		{
			return;
		}
		int num = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
		if (botGameGSEntryInfo != null)
		{
			num = (int)(botGameGSEntryInfo.Conf?.GameModeType ?? BotGameGameModeType.BotGameGameModeType_Normal);
		}
		BotGameGetChampionsReqNetTask botGameGetChampionsReqNetTask = new BotGameGetChampionsReqNetTask(num);
		botGameGetChampionsReqNetTask.EventOnStop += (Task task) =>
		{
			BotGameGetChampionsReqNetTask botGameGetChampionsReqNetTask2 = task as BotGameGetChampionsReqNetTask;
			if (botGameGetChampionsReqNetTask2.Result == 0)
			{
				m_championList = botGameGetChampionsReqNetTask2.ChampionList ?? new List<BotGameChampionRedisInfo>();
				m_championList.Sort(CompareChampionData);
				UpdateConsecutiveWinCount();
				_1(obj: true);
			}
			else
			{
				Debug.LogError("BotGameChampionsListUITask Erroe");
				_1(obj: false);
			}
		};
		botGameGetChampionsReqNetTask.Start();
	}

	private int CompareChampionData(BotGameChampionRedisInfo _1, BotGameChampionRedisInfo _1)
	{
		return _1.EntryId.CompareTo(_1.EntryId);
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

	private bool CanJoinConsecutiveWin(BotGameChampionRedisInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(_1.UserId))
		{
			return _1.UserId != "0";
		}
		return false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_championList, m_consecutiveWinCounts);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnPlayerCharBtnClick(int _1)
	{
		CharacterSkinUITask.StartTaskForKillEffectPreview(_1, CurrentIntent);
		Pause();
	}

	private void OnFormationBtnClick(BotGameChampionRedisInfo _1)
	{
		if (_1 == null || _1.FormationPosInfos.IsNullOrEmpty())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BotGameNotRankingListInfo);
			return;
		}
		BotGameRecordFormationUITask.StartUITask(CurrentIntent, null, null, null, null, BotGameRecordFormationUITask.UIMode.History, _1);
		Pause();
	}
}
