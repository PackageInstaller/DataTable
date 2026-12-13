using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	private static readonly RankingListType m_rankType = RankingListType.RankingListType_SixXueXuScore;

	private readonly List<ConfigDataSixXuanXuEntryInfo> m_entryConfigs = new List<ConfigDataSixXuanXuEntryInfo>();

	private SixXuanXuRankUIController m_mainCtrl;

	private RankingListInfo m_rankingListInfo;

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanXuRankUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuRankUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuRankUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuRankUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1 = 0, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SixXuanXuRankUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public SixXuanXuRankUITask(string _1)
		: base(_1)
	{
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RefreshEntryConfigs();
		if (!EnsureValidEntryId())
		{
			_1?.Invoke(obj: false);
		}
		else
		{
			CommonActivityRankUITask.SendRankingListReq(m_rankType, m_entryId, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuRankUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEntryToggleClick += OnEntryToggleClick;
			m_mainCtrl.EventOnPlayerItemClick += OnRankingListItemClick;
			m_mainCtrl.EventOnDetailBtnClick += OnDetailBtnClick;
			m_mainCtrl.EventOnHeroItemClick += OnHeroItemClick;
			m_mainCtrl.SetButtonClickListener("CloseBtn", OnBackButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEntryToggleClick -= OnEntryToggleClick;
			m_mainCtrl.EventOnPlayerItemClick -= OnRankingListItemClick;
			m_mainCtrl.EventOnDetailBtnClick -= OnDetailBtnClick;
			m_mainCtrl.EventOnHeroItemClick -= OnHeroItemClick;
			m_mainCtrl.SetButtonClickListener("CloseBtn", null);
		}
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		string text = RankingListHelper._0024vkb(m_rankType, m_entryId);
		m_rankingListInfo = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024BUd(text) : null);
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				m_mainCtrl.BuildEntryToggles(m_entryConfigs, m_entryId);
			}
			m_mainCtrl.UpdateRank(m_rankType, m_entryId, m_rankingListInfo);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private void RefreshEntryConfigs()
	{
		m_entryConfigs.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		if (GameStaticVar.gamePlayer != null)
		{
			IEnumerable<SixXuanXuEntryInfo> enumerable = GameStaticVar.gamePlayer._0024Rwd();
			if (enumerable != null)
			{
				foreach (SixXuanXuEntryInfo item in enumerable)
				{
					if (item != null && item.EntryId > 0)
					{
						hashSet.Add(item.EntryId);
					}
				}
			}
		}
		foreach (int item2 in hashSet)
		{
			ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(item2);
			if (configDataSixXuanXuEntryInfo != null)
			{
				m_entryConfigs.Add(configDataSixXuanXuEntryInfo);
			}
		}
		if (m_entryConfigs.Count == 0)
		{
			Dictionary<int, ConfigDataSixXuanXuEntryInfo> allConfigDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuEntryInfo();
			if (allConfigDataSixXuanXuEntryInfo != null)
			{
				foreach (KeyValuePair<int, ConfigDataSixXuanXuEntryInfo> item3 in allConfigDataSixXuanXuEntryInfo)
				{
					if (item3.Value != null && (item3.Value.IsResident || SixXuanXuUtil.IsOperationalEntryOpen(item3.Value)))
					{
						m_entryConfigs.Add(item3.Value);
					}
				}
			}
		}
		m_entryConfigs.Sort((ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo2, ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo3) => configDataSixXuanXuEntryInfo2.ID.CompareTo(configDataSixXuanXuEntryInfo3.ID));
	}

	private bool EnsureValidEntryId()
	{
		if (m_entryConfigs.Count <= 0)
		{
			return false;
		}
		if (m_entryConfigs.All((ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo) => configDataSixXuanXuEntryInfo.ID != m_entryId))
		{
			m_entryId = m_entryConfigs.get_Item(m_entryConfigs.Count - 1).ID;
		}
		return m_entryId > 0;
	}

	private void OnEntryToggleClick(int _1)
	{
		if (m_entryId == _1)
		{
			return;
		}
		m_entryId = _1;
		CommonActivityRankUITask.SendRankingListReq(m_rankType, m_entryId, (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnDetailBtnClick(RankingListPlayerInfo _1)
	{
		if (_1 == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
			return;
		}
		UserSummary userSummary = _1.UserSummary;
		if (userSummary == null || string.IsNullOrEmpty(userSummary.UserId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
			return;
		}
		SixXuanXuRankDetailQueryNetTask sixXuanXuRankDetailQueryNetTask = new SixXuanXuRankDetailQueryNetTask(m_entryId, userSummary.UserId);
		sixXuanXuRankDetailQueryNetTask.EventOnStop += (Task task) =>
		{
			if (task is SixXuanXuRankDetailQueryNetTask sixXuanXuRankDetailQueryNetTask2)
			{
				if (sixXuanXuRankDetailQueryNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(sixXuanXuRankDetailQueryNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					SixXuanXuRankDetailInfo detailInfo = sixXuanXuRankDetailQueryNetTask2.DetailInfo;
					if (detailInfo == null || detailInfo.ChallengeRecords == null || detailInfo.ChallengeRecords.Count <= 0)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
					}
					else
					{
						ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(m_entryId);
						m_mainCtrl.ShowTeamDamage(detailInfo, configDataSixXuanXuEntryInfo);
					}
				}
			}
		};
		sixXuanXuRankDetailQueryNetTask.Start();
	}

	private void OnRankingListItemClick(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankType, _1, m_entryId);
		if (playerSummaryInfo != null && GameStaticVar.gamePlayer != null && !(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024PeD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(playerSummaryInfo, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void OnHeroItemClick(CharSimpleInfo _1)
	{
		if (_1 != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(_1, null, false);
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}
}
