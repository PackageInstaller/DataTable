using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupDifficultySelectionUITask(string _1) : UITask("WuDaoCupDifficultySelectionUITask")
{
	private const string ParamKey_EntryId = "EntryId";

	private const string ParamKey_OnConfirm = "OnConfirm";

	private int m_entryId;

	private int m_currentDifficulty;

	private int m_selectDifficulty;

	private Action m_onConfirm;

	private readonly List<int> m_difficultyList = new List<int>();

	private WuDaoCupDifficultySelectionUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WuDaoCupDifficultySelectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiDifficultySelectionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WuDaoCupDifficultySelectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WuDaoCupDifficultySelectionUIController"),
			m_ctrlName = "WuDaoCupDifficultySelectionUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WuDaoCupDifficultySelectionUITask StartUITask(int _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WuDaoCupDifficultySelectionUITask");
		uIIntentCustom.SetParam("EntryId", _1);
		uIIntentCustom.SetParam("OnConfirm", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as WuDaoCupDifficultySelectionUITask;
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
			m_mainCtrl.SetButtonClickListener("m_cancelButton", null);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.EventOnDifficultyClick -= OnDifficultyClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WuDaoCupDifficultySelectionUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
			m_mainCtrl.EventOnDifficultyClick += OnDifficultyClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_difficultyList.Clear();
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(m_entryId);
		if (configDataWuDaoCupEntryInfo != null && configDataWuDaoCupEntryInfo.Difficulties != null)
		{
			m_difficultyList.AddRange(configDataWuDaoCupEntryInfo.Difficulties);
		}
		m_currentDifficulty = WuDaoCupUtility.GetCurrentDifficulty(m_entryId);
		if (m_selectDifficulty <= 0)
		{
			m_selectDifficulty = ((m_currentDifficulty > 0) ? m_currentDifficulty : WuDaoCupUtility.GetDefaultDifficulty(configDataWuDaoCupEntryInfo));
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdatePanel(m_currentDifficulty, m_selectDifficulty, m_difficultyList);
			PlayShowProcessIfNeeded();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_onConfirm = uIIntentCustom.GetClassParam<Action>("OnConfirm");
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayCloseProcess();
	}

	private void OnDifficultyClick(int _1)
	{
		if (m_selectDifficulty != _1)
		{
			m_selectDifficulty = _1;
			StartUpdatePipeLine();
		}
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		if (m_selectDifficulty <= 0 || m_selectDifficulty == m_currentDifficulty)
		{
			PlayCloseProcess();
		}
		else if (m_currentDifficulty > 0 && m_selectDifficulty > m_currentDifficulty && WuDaoCupUtility.HasAnyProgress(m_entryId))
		{
			MessageBox.Show(StringTableId.StringTableId_WuDaoCupTip0, () =>
			{
				SendSelectDifficultyReq(_1: true);
			}, null);
		}
		else
		{
			SendSelectDifficultyReq(_1: false);
		}
	}

	private void SendSelectDifficultyReq(bool _1)
	{
		new WuDaoCupSelectDifficultyNetTask(m_entryId, m_selectDifficulty, _1).Send((WuDaoCupSelectDifficultyNetTask wuDaoCupSelectDifficultyNetTask) =>
		{
			if (wuDaoCupSelectDifficultyNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(wuDaoCupSelectDifficultyNetTask.Result);
			}
			else
			{
				if (m_onConfirm != null)
				{
					m_onConfirm();
				}
				PlayCloseProcess();
			}
		});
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
