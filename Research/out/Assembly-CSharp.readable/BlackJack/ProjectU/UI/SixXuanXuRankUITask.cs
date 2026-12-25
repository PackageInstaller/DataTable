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

	public static void StartUITask(UIIntent p1, int p2 = 0, Action<bool> p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SixXuanXuRankUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p2);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p3, p3: true, p4);
	}

	public SixXuanXuRankUITask(string p1)
		: base(p1)
	{
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RefreshEntryConfigs();
		if (!EnsureValidEntryId())
		{
			p2?.Invoke(obj: false);
		}
		else
		{
			CommonActivityRankUITask.SendRankingListReq(m_rankType, m_entryId, p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
		string p = RankingListHelper._0024Elb(m_rankType, m_entryId);
		m_rankingListInfo = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024NaD(p) : null);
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
			IEnumerable<SixXuanXuEntryInfo> enumerable = GameStaticVar.gamePlayer._0024DcD();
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
		m_entryConfigs.Sort((ConfigDataSixXuanXuEntryInfo p1, ConfigDataSixXuanXuEntryInfo p2) => p1.ID.CompareTo(p2.ID));
	}

	private bool EnsureValidEntryId()
	{
		if (m_entryConfigs.Count <= 0)
		{
			return false;
		}
		if (m_entryConfigs.All((ConfigDataSixXuanXuEntryInfo p1) => p1.ID != m_entryId))
		{
			m_entryId = m_entryConfigs.get_Item(m_entryConfigs.Count - 1).ID;
		}
		return m_entryId > 0;
	}

	private void OnEntryToggleClick(int p1)
	{
		if (m_entryId == p1)
		{
			return;
		}
		m_entryId = p1;
		CommonActivityRankUITask.SendRankingListReq(m_rankType, m_entryId, (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnDetailBtnClick(RankingListPlayerInfo p1)
	{
		if (p1 == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
			return;
		}
		UserSummary userSummary = p1.UserSummary;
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

	private void OnRankingListItemClick(int p1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankType, p1, m_entryId);
		if (playerSummaryInfo != null && GameStaticVar.gamePlayer != null && !(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(playerSummaryInfo, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void OnHeroItemClick(CharSimpleInfo p1)
	{
		if (p1 != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(p1, null, p3: false);
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null)
		{
			p1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			p1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}
}
