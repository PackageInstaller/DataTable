using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class FengShenLoopBattleUITask(string p1) : UITask(p1)
{
	private FengShenLoopBattleUIController m_mainCtrl;

	private FengShenLoopBattleFabaoUIController m_fabaoCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FengShenLoopBattleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenCityDefenseWarUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FengShenLoopBattleFabaoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenMagicWeaponPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenLoopBattleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenLoopBattleUIController"),
			m_ctrlName = "FengShenLoopBattleUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenLoopBattleFabaoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenLoopBattleFabaoUIController"),
			m_ctrlName = "FengShenLoopBattleFabaoUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FengShenLoopBattleUITask).Name);
			UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FengShenLoopBattleUIController;
		}
		m_fabaoCtrl = m_uiCtrlArray[1] as FengShenLoopBattleFabaoUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_changeButton", OnChangeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fabao1Button", OnFabaoItem1ButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fabao2Button", OnFabaoItem2ButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
		}
		if (m_fabaoCtrl != null)
		{
			m_fabaoCtrl.SetButtonClickListener("m_backButton", OnCloseFabaoSelect);
			m_fabaoCtrl.SetButtonClickListener("m_closeButton", OnCloseFabaoSelect);
			m_fabaoCtrl.EventOnChangeEquipButtonClick += OnChangeEquipButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FengShenBattlePreview);
	}

	private void OnChangeButtonClick(UIControllerBase p1)
	{
		OpenFabaoSelect(0);
	}

	private void OnFabaoItem1ButtonClick(UIControllerBase p1)
	{
		OpenFabaoSelect(0);
	}

	private void OnFabaoItem2ButtonClick(UIControllerBase p1)
	{
		OpenFabaoSelect(0);
	}

	private void OpenFabaoSelect(int p1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
			if (roundInfo == null || roundInfo.GainedFaBao.Count <= 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FengShenTip8);
				return;
			}
			SceneManager.Instance.PushLayer(m_layerArray[1]);
			PlayUIProcess(m_fabaoCtrl.GetShowOrCloseUIProcess(p1: true));
			m_fabaoCtrl.UpdatePanel(roundInfo.SelectedFaBao, roundInfo.GainedFaBao.ToList());
		}
	}

	private void OnCloseFabaoSelect(UIControllerBase p1)
	{
		PlayUIProcess(m_fabaoCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
		StartUpdatePipeLine();
	}

	private void OnChangeEquipButtonClick(int p1, bool p2)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		List<int> list = new List<int>(roundInfo.SelectedFaBao);
		if (p2)
		{
			list.Add(p1);
		}
		else
		{
			list.Remove(p1);
		}
		if (GameStaticVar.gamePlayer._0024OuD(list, out var p3))
		{
			FengShenSelectFaBaoNetTask fengShenSelectFaBaoNetTask = new FengShenSelectFaBaoNetTask(list);
			fengShenSelectFaBaoNetTask.EventOnStop += (Task task) =>
			{
				FengShenSelectFaBaoNetTask fengShenSelectFaBaoNetTask2 = task as FengShenSelectFaBaoNetTask;
				if (fengShenSelectFaBaoNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(fengShenSelectFaBaoNetTask2.Result);
				}
				else
				{
					m_fabaoCtrl.UpdatePanel(roundInfo.SelectedFaBao, roundInfo.GainedFaBao.ToList());
				}
			};
			fengShenSelectFaBaoNetTask.Start();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			int battleSceneId = FengShenGameUtil.GetBattleSceneId();
			int num = ConfigDataLoader.Instance.GetConfigDataFengShenBattleSceneInfo(battleSceneId)?.DialogId ?? 0;
			ConfigDataDialogueInfo p2 = ((num > 0) ? ConfigDataLoader.Instance.GetConfigDataDialogueInfo(num) : null);
			Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_FengShen, battleSceneId, p2);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
