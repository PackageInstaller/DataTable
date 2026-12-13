using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupRewardDetailUITask(string _1) : UITask("WuDaoCupRewardDetailUITask")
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

	public static WuDaoCupRewardDetailUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupRewardDetailUITask");
		uIIntentCustom.SetParam("EntryId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupRewardDetailUITask;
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

	private List<WuDaoCupRewardSlotData> BuildRewardSlotData(int _1)
	{
		List<WuDaoCupRewardSlotData> list = new List<WuDaoCupRewardSlotData>();
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			return list;
		}
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return list;
		}
		int currentDifficulty = WuDaoCupUtility.GetCurrentDifficulty(_1);
		foreach (int prosperityId in configDataWuDaoCupEntryInfo.ProsperityIds)
		{
			ConfigDataWuDaoCupProsperityInfo configDataWuDaoCupProsperityInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(prosperityId);
			if (configDataWuDaoCupProsperityInfo == null)
			{
				continue;
			}
			HashSet<int> hashSet = gamePlayer._0024dJB(_1, prosperityId);
			foreach (int difficulty in configDataWuDaoCupEntryInfo.Difficulties)
			{
				WuDaoCupRewardSlotData wuDaoCupRewardSlotData = new WuDaoCupRewardSlotData();
				wuDaoCupRewardSlotData.EntryId = _1;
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

	private int GetDropIdByDifficulty(ConfigDataWuDaoCupProsperityInfo _1, int _1)
	{
		if (_1 == null || _1.Rewards == null)
		{
			return 0;
		}
		foreach (WDCPropRewardInfo reward in _1.Rewards)
		{
			if (reward != null && reward.DifficultyId == _1)
			{
				return reward.DropId;
			}
		}
		return 0;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayCloseProcess();
	}

	private void PlayShowProcessIfNeeded()
	{
		if (!(m_mainCtrl == null) && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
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
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: false);
		if (uIProcess == null)
		{
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
