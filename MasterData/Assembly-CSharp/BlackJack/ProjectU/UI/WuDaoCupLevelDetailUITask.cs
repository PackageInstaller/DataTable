using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupLevelDetailUITask : UITask
{
	private const string ParamKey_EntryId = "EntryId";

	private const string ParamKey_SectId = "SectId";

	private int m_entryId;

	private int m_sectId;

	private WuDaoCupSectItemData m_itemData;

	private WuDaoCupLevelDetailUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = DetailLayerName,
			m_layerResPath = DetailLayerPath,
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = DetailLayerName,
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WuDaoCupLevelDetailUIController"),
			m_ctrlName = "WuDaoCupLevelDetailUIController"
		}
	};

	protected virtual string DetailLayerName => "WuDaoCupLevelDetailUILayer";

	protected virtual string DetailLayerPath => "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiFightUIPrefab.prefab";

	public WuDaoCupLevelDetailUITask(string _1)
		: base(_1)
	{
	}

	public static WuDaoCupLevelDetailUITask StartUITask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupLevelDetailUITask");
		uIIntentCustom.SetParam("EntryId", _1);
		uIIntentCustom.SetParam("SectId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupLevelDetailUITask;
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
			m_mainCtrl.SetButtonClickListener("m_fightButton", null);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", null);
			m_mainCtrl.SetButtonClickListener("m_championButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WuDaoCupLevelDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnFightButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnSweepButtonClick);
			m_mainCtrl.SetButtonClickListener("m_championButton", OnChampionButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(m_entryId);
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(m_sectId);
		m_itemData = ((configDataWuDaoCupSectInfo != null) ? WuDaoCupUtility.BuildSectItemData(m_entryId, configDataWuDaoCupEntryInfo, configDataWuDaoCupSectInfo) : null);
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdatePanel(m_itemData);
			PlayShowProcessIfNeeded();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_sectId = uIIntentCustom.GetStructParam<int>("SectId");
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayCloseProcess();
	}

	private void OnFightButtonClick(UIControllerBase _1)
	{
		if (m_itemData == null || m_itemData.LevelConfig == null)
		{
			return;
		}
		if (m_itemData.IsLocked)
		{
			TipWindowUITask.ShowTipWindow("WuDaoCup challenge is locked.");
		}
		else
		{
			if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
			{
				return;
			}
			if (!gamePlayer._0024iWB(m_entryId, m_itemData.LevelConfig.ID, out var _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			new WuDaoCupBattleStartNetTask(m_entryId, m_itemData.LevelConfig.ID).Send((WuDaoCupBattleStartNetTask wuDaoCupBattleStartNetTask) =>
			{
				if (wuDaoCupBattleStartNetTask.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(wuDaoCupBattleStartNetTask.Result);
				}
				else
				{
					UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName("WuDaoCupMainUITask");
					if (uITaskBase != null)
					{
						BattleStaticVar.PreIntent = uITaskBase.CurrentIntent;
					}
					Singleton<BattleManager>.Instance.StartBattle(m_itemData.LevelConfig.BattleSceneId);
				}
			});
		}
	}

	private void OnSweepButtonClick(UIControllerBase _1)
	{
		if (m_itemData == null || m_itemData.LevelConfig == null || !(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return;
		}
		if (!gamePlayer._0024IWB(m_entryId, m_itemData.LevelConfig.ID, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		int oldProsperity = WuDaoCupUtility.GetProsperityLevel(m_entryId);
		new WuDaoCupSweepNetTask(m_entryId, m_itemData.LevelConfig.ID).Send((WuDaoCupSweepNetTask wuDaoCupSweepNetTask) =>
		{
			if (wuDaoCupSweepNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(wuDaoCupSweepNetTask.Result);
			}
			else
			{
				if (wuDaoCupSweepNetTask.Rewards != null && wuDaoCupSweepNetTask.Rewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(wuDaoCupSweepNetTask.Rewards);
				}
				int prosperityLevel = WuDaoCupUtility.GetProsperityLevel(m_entryId);
				if (prosperityLevel > oldProsperity)
				{
					WuDaoCupProsperityLevelUpUITask.StartUITask(oldProsperity, prosperityLevel);
				}
				Stop();
			}
		});
	}

	private void OnChampionButtonClick(UIControllerBase _1)
	{
		if (m_itemData != null)
		{
			WuDaoCupChampionSetUITask.StartUITask(m_entryId, m_itemData.SectId, () =>
			{
				StartUpdatePipeLine();
			});
		}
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
