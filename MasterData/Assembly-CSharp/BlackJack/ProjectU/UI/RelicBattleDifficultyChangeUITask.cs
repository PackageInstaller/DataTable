using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class RelicBattleDifficultyChangeUITask(string p1) : UITask(typeof(RelicBattleDifficultyChangeUITask).Name)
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

	public static RelicBattleDifficultyChangeUITask StartUITask(int p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(RelicBattleDifficultyChangeUITask).Name);
		uIIntentCustom.SetParam(ParamKey_ActionOnConfirm, p2);
		uIIntentCustom.SetParam(ParamKey_EntryId, p1);
		RelicBattleDifficultyChangeUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as RelicBattleDifficultyChangeUITask;
		if (obj == null)
		{
			Debug.LogError("start RelicBattleDifficultyChangeUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("RelicBattleDifficultyChangeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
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

	private void OnDifficultyItemClick(int p1)
	{
		Debug.Log("RelicBattleDifficultyChangeUITask.OnDifficultyItemClick");
		if (m_selectDifficulty != p1)
		{
			m_selectDifficulty = p1;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
