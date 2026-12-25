using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupRewardDetailUITask(string p1) : UITask("WuDaoCupRewardDetailUITask")
{
	private const string ParamKey_EntryId = "EntryId";

	private int m_entryId;

	private List<WuDaoCupRewardSlotData> m_rewardSlots = new List<WuDaoCupRewardSlotData>();

	private WuDaoCupRewardDetailUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WuDaoCupRewardDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiShengShiRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WuDaoCupRewardDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WuDaoCupRewardDetailUIController"),
			m_ctrlName = "WuDaoCupRewardDetailUIController"
		}
	};

	private const string LayerName = "WuDaoCupRewardDetailUILayer";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WuDaoCupRewardDetailUITask StartUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupRewardDetailUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupRewardDetailUITask;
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

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WuDaoCupRewardDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_rewardSlots = BuildRewardSlotData(m_entryId);
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdatePanel(m_rewardSlots);
			PlayShowProcessIfNeeded();
		}
	}

	private List<WuDaoCupRewardSlotData> BuildRewardSlotData(int p1)
	{
		List<WuDaoCupRewardSlotData> list = new List<WuDaoCupRewardSlotData>();
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			return list;
		}
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return list;
		}
		int currentDifficulty = WuDaoCupUtility.GetCurrentDifficulty(p1);
		foreach (int prosperityId in configDataWuDaoCupEntryInfo.ProsperityIds)
		{
			ConfigDataWuDaoCupProsperityInfo configDataWuDaoCupProsperityInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(prosperityId);
			if (configDataWuDaoCupProsperityInfo == null)
			{
				continue;
			}
			HashSet<int> hashSet = gamePlayer._0024KlB(p1, prosperityId);
			foreach (int difficulty in configDataWuDaoCupEntryInfo.Difficulties)
			{
				WuDaoCupRewardSlotData wuDaoCupRewardSlotData = new WuDaoCupRewardSlotData();
				wuDaoCupRewardSlotData.EntryId = p1;
				wuDaoCupRewardSlotData.ProsperityConfig = configDataWuDaoCupProsperityInfo;
				wuDaoCupRewardSlotData.Difficulty = difficulty;
				wuDaoCupRewardSlotData.DropId = GetDropIdByDifficulty(configDataWuDaoCupProsperityInfo, difficulty);
				wuDaoCupRewardSlotData.State = ((hashSet != null && hashSet.Contains(difficulty)) ? WuDaoCupRewardState.Received : ((currentDifficulty >= difficulty) ? WuDaoCupRewardState.Reachable : WuDaoCupRewardState.Locked));
				list.Add(wuDaoCupRewardSlotData);
			}
		}
		return (from wuDaoCupRewardSlotData2 in list
			orderby wuDaoCupRewardSlotData2.ProsperityConfig.Level, wuDaoCupRewardSlotData2.Difficulty
			select wuDaoCupRewardSlotData2).ToList();
	}

	private int GetDropIdByDifficulty(ConfigDataWuDaoCupProsperityInfo p1, int p2)
	{
		if (p1 == null || p1.Rewards == null)
		{
			return 0;
		}
		foreach (WDCPropRewardInfo reward in p1.Rewards)
		{
			if (reward != null && reward.DifficultyId == p2)
			{
				return reward.DropId;
			}
		}
		return 0;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayCloseProcess();
	}

	private void PlayShowProcessIfNeeded()
	{
		if (!(m_mainCtrl == null) && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(p1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}

	private void PlayCloseProcess()
	{
		if (m_mainCtrl == null)
		{
			Pause();
			return;
		}
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(p1: false);
		if (uIProcess == null)
		{
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, p2: true, (UIProcess p1, bool p2) =>
		{
			if (p2)
			{
				Pause();
			}
		});
	}
}
