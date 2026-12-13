using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupMainUITask(string _1) : UITask("WuDaoCupMainUITask")
{
	private const string ParamKey_EntryId = "EntryId";

	private const string ParamKey_Prosperity = "Prosperity";

	private bool m_proserityUp;

	private int m_entryId;

	private WuDaoCupMainViewData m_viewData;

	private WuDaoCupMainUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WuDaoCupMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WuDaoCupMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WuDaoCupMainUIController"),
			m_ctrlName = "WuDaoCupMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WuDaoCupMainUITask StartUITask(UIIntent _1, int _1 = 0, Action<bool> _1 = null, bool _1 = false)
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			Debug.LogError($"WuDaoCupMainUITask.StartUITask: entry config not found, entryId={_1}");
			_1?.Invoke(obj: false);
			return null;
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(configDataWuDaoCupEntryInfo.ActivityId);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "WuDaoCupMainUITask");
		uIIntentReturnable.SetParam("EntryId", _1);
		uIIntentReturnable.SetParam("Prosperity", _1);
		WuDaoCupMainUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as WuDaoCupMainUITask;
		if (obj == null)
		{
			Debug.LogError("start WuDaoCupMainUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterNetEvent();
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_helpButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_resetButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_difficultyButton", null);
			m_mainCtrl.SetButtonClickListener("m_challengeButton", null);
			m_mainCtrl.EventOnSectItemClick -= OnSectItemClick;
			Singleton<EventManager>.Instance._0024SNb(EventID.WuDaoCupLevelUpEnd, ProsperityLevelUpEnd);
		}
		UnregisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WuDaoCupMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_helpButton", OnHelpButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", OnRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_resetButton", OnResetButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorButtonClick);
			m_mainCtrl.SetButtonClickListener("m_difficultyButton", OnDifficultyButtonClick);
			m_mainCtrl.SetButtonClickListener("m_challengeButton", OnChallengeButtonClick);
			m_mainCtrl.EventOnSectItemClick += OnSectItemClick;
			Singleton<EventManager>.Instance._0024qNb(EventID.WuDaoCupLevelUpEnd, ProsperityLevelUpEnd);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_viewData = BuildMainViewData(m_entryId);
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdatePanel(m_viewData);
			PlayShowProcessIfNeeded();
		}
	}

	private WuDaoCupMainViewData BuildMainViewData(int _1)
	{
		WuDaoCupMainViewData wuDaoCupMainViewData = new WuDaoCupMainViewData();
		wuDaoCupMainViewData.EntryConfig = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (wuDaoCupMainViewData.EntryConfig == null)
		{
			return wuDaoCupMainViewData;
		}
		wuDaoCupMainViewData.EntryId = _1;
		wuDaoCupMainViewData.CurrentDifficulty = WuDaoCupUtility.GetCurrentDifficulty(_1);
		wuDaoCupMainViewData.ProsperityLevel = WuDaoCupUtility.GetProsperityLevel(_1);
		wuDaoCupMainViewData.ActivityTimeText = GetActivityTimeText(wuDaoCupMainViewData.EntryConfig.ActivityId);
		wuDaoCupMainViewData.HasAnyFinishedLevel = WuDaoCupUtility.HasAnyProgress(_1);
		foreach (int sectId in wuDaoCupMainViewData.EntryConfig.SectIds)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
			if (configDataWuDaoCupSectInfo != null)
			{
				WuDaoCupSectItemData wuDaoCupSectItemData = WuDaoCupUtility.BuildSectItemData(_1, wuDaoCupMainViewData.EntryConfig, configDataWuDaoCupSectInfo);
				if (configDataWuDaoCupSectInfo.IsChallenge)
				{
					wuDaoCupMainViewData.ChallengeItem = wuDaoCupSectItemData;
				}
				else
				{
					wuDaoCupMainViewData.SectItems.Add(wuDaoCupSectItemData);
				}
			}
		}
		return wuDaoCupMainViewData;
	}

	private string GetActivityTimeText(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return string.Empty;
		}
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityTime);
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
		return string.Format(format, iLBOperationalActivityBase._0024RIe().ToString(text), iLBOperationalActivityBase._0024sIe().ToString(text));
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_proserityUp = uIIntentCustom.GetStructParam<bool>("Prosperity");
			uIIntentCustom.RemoveParam("Prosperity");
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnWuDaoCupSelectDifficultyAck += OnSelectDifficultyAck;
		m_playerContext.EventOnWuDaoCupResetAck += OnResetAck;
		m_playerContext.EventOnWuDaoCupSetChampionAck += OnSetChampionAck;
		m_playerContext.EventOnWuDaoCupSweepAck += OnSweepAck;
	}

	private void UnregisterNetEvent()
	{
		m_playerContext.EventOnWuDaoCupSelectDifficultyAck -= OnSelectDifficultyAck;
		m_playerContext.EventOnWuDaoCupResetAck -= OnResetAck;
		m_playerContext.EventOnWuDaoCupSetChampionAck -= OnSetChampionAck;
		m_playerContext.EventOnWuDaoCupSweepAck -= OnSweepAck;
	}

	private void OnSelectDifficultyAck(int _1, int _1)
	{
		if (_1 == 0)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnResetAck(int _1)
	{
		if (_1 == 0)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnSetChampionAck(int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnSweepAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 == 0)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: false);
		if (uIProcess == null)
		{
			Pause();
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_WuDaoCup);
	}

	private void OnRewardButtonClick(UIControllerBase _1)
	{
		WuDaoCupRewardDetailUITask.StartUITask(m_entryId);
	}

	private void OnResetButtonClick(UIControllerBase _1)
	{
		if (GameStaticVar.gamePlayer is GamePlayer gamePlayer)
		{
			if (!gamePlayer._0024jXB(m_entryId, out var _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else
			{
				MessageBox.Show(StringTableId.StringTableId_WuDaoCupTip1, SendResetReq, null);
			}
		}
	}

	private void SendResetReq()
	{
		new WuDaoCupResetNetTask(m_entryId).Send((WuDaoCupResetNetTask wuDaoCupResetNetTask) =>
		{
			if (wuDaoCupResetNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(wuDaoCupResetNetTask.Result);
			}
			else
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnEquipSeparatorButtonClick(UIControllerBase _1)
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(m_entryId);
		if (configDataWuDaoCupEntryInfo == null)
		{
			Debug.LogError($"WuDaoCupMainUITask.OnEquipSeparatorButtonClick: entry config not found, entryId={m_entryId}");
		}
		else
		{
			EquipSeparatorMainUITask.StartUITask(configDataWuDaoCupEntryInfo.ActivityId, CurrentIntent, null);
		}
	}

	private void OnDifficultyButtonClick(UIControllerBase _1)
	{
		WuDaoCupDifficultySelectionUITask.StartUITask(m_entryId, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnChallengeButtonClick(UIControllerBase _1)
	{
		if (m_viewData == null || m_viewData.ChallengeItem == null || m_viewData.ChallengeItem.IsLocked)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WuDaoCupTip2);
		}
		else
		{
			WuDaoCupChallengeDetailUITask.StartUITask(m_entryId, m_viewData.ChallengeItem.SectId);
		}
	}

	private void OnSectItemClick(WuDaoCupSectItemData _1)
	{
		if (!_1.CanSweep && _1.IsFinished)
		{
			WuDaoCupChampionSetUITask.StartUITask(m_entryId, _1.SectId, () =>
			{
				StartUpdatePipeLine();
			});
		}
		else
		{
			WuDaoCupLevelDetailUITask.StartUITask(m_entryId, _1.SectId);
		}
	}

	private void PlayShowProcessIfNeeded()
	{
		if (m_mainCtrl == null || (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume))
		{
			return;
		}
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
		if (uIProcess == null)
		{
			return;
		}
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag && m_proserityUp)
			{
				int prosperityLevel = WuDaoCupUtility.GetProsperityLevel(m_entryId);
				int num = ((prosperityLevel <= 1) ? 1 : (prosperityLevel - 1));
				if (prosperityLevel > num)
				{
					WuDaoCupProsperityLevelUpUITask.StartUITask(num, prosperityLevel);
				}
			}
		});
	}

	private void ProsperityLevelUpEnd()
	{
		m_mainCtrl.PlayLevelUpEffect();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_PuDi_YuanChuangQu");
		PostDelayTimeExecuteAction(() =>
		{
			AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		}, 2f);
	}
}
