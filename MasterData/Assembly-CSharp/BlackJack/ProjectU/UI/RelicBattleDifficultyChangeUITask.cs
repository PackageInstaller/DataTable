using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class RelicBattleDifficultyChangeUITask(string _1) : UITask(typeof(RelicBattleDifficultyChangeUITask).Name)
{
	private static string ParamKey_ActionOnConfirm = "ActionOnConfirm";

	private static string ParamKey_EntryId = "EntryId";

	private int m_entryId;

	private List<int> m_difficultyList = new List<int>();

	private int m_curDifficulty;

	private int m_selectDifficulty;

	private RelicBattleDifficultyChangeUIController m_mainCtrl;

	private Action ActionOnConfirm;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RelicBattleDifficultyChangeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LingQiZhanPrefab_ABS/LingQiZhanDifficultySelectionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleDifficultyChangeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleDifficultyChangeUIController"),
			m_ctrlName = "RelicBattleDifficultyChangeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RelicBattleDifficultyChangeUITask StartUITask(int _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(RelicBattleDifficultyChangeUITask).Name);
		uIIntentCustom.SetParam(ParamKey_ActionOnConfirm, _1);
		uIIntentCustom.SetParam(ParamKey_EntryId, _1);
		RelicBattleDifficultyChangeUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as RelicBattleDifficultyChangeUITask;
		if (obj == null)
		{
			Debug.LogError("start RelicBattleDifficultyChangeUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", null);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.EventOnDifficultyButtonClick -= OnDifficultyItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as RelicBattleDifficultyChangeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
			m_mainCtrl.EventOnDifficultyButtonClick += OnDifficultyItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(m_entryId);
		m_difficultyList.Clear();
		m_difficultyList.AddRange(configDataRelicBattleEntryInfo.Difficuties);
		m_curDifficulty = RelicBattleMainUtil.GetDifficulty();
		m_selectDifficulty = m_curDifficulty;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_curDifficulty, m_selectDifficulty, m_difficultyList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleDifficultyChangeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleDifficultyChangeUITask.OnConfirmButtonClick");
		RelicBattleMainUtil.SetDifficulty(m_selectDifficulty);
		OnBackButtonClick(m_mainCtrl);
		if (ActionOnConfirm != null)
		{
			ActionOnConfirm();
			ActionOnConfirm = null;
		}
	}

	private void OnDifficultyItemClick(int _1)
	{
		Debug.Log("RelicBattleDifficultyChangeUITask.OnDifficultyItemClick");
		if (m_selectDifficulty != _1)
		{
			m_selectDifficulty = _1;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			ActionOnConfirm = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnConfirm);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
