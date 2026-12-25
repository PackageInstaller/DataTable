using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		SwitchMode,
		ResetScrollView
	}

	private List<GuildBattleDefFormationSimpleInfo> m_formationInfoList;

	private GuildBattleDefendSettingUIController m_setPanelCtrl;

	private GuildBattleDefendSettingManageUIController m_managePanelCtrl;

	private const string m_defendSettingMode = "m_defendSettingMode";

	private const string m_manageDefendSettingMode = "m_manageDefendSettingMode";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleDefendSettingUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleDefendSettingPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "GuildBattleDefendSettingManageUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleOfficerDefendSettingPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleDefendSettingUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleDefendSettingUIController"),
			m_ctrlName = "GuildBattleDefendSettingUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleDefendSettingManageUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleDefendSettingManageUIController"),
			m_ctrlName = "GuildBattleDefendSettingManageUIController"
		}
	};

	public static string TaskName = "GuildBattleDefendSettingUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		if (!GuildBattleUtil.IsGuildBattleOpen())
		{
			Debug.LogError("GuildBattleDefendSettingUITask.StartUITask UnionBattle is not running");
			return;
		}
		UIIntentReturnable p4 = new UIIntentReturnable(p1, TaskName);
		UIManager.Instance.StartUITaskWithPrepare(p4, p2, p3: true, p3);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom && p2 != null)
		{
			SendGetInfoReq(p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterNetWorkEvents();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterNetWorkEvents();
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		UnregisterNetWorkEvents();
	}

	protected override void OnStop()
	{
		UnregisterNetWorkEvents();
		if (m_setPanelCtrl != null)
		{
			m_setPanelCtrl.SetButtonClickListener("m_backButton", null);
			m_setPanelCtrl.SetButtonClickListener("m_backBGButton", null);
			m_setPanelCtrl.EventOnEditButtonClick -= OnEditButtonClick;
			m_setPanelCtrl.EventOnCancelButtonClick -= OnCancelButtonClick;
			m_setPanelCtrl.EventOnDeployButtonClick -= OnDeployButtonClick;
			m_setPanelCtrl.EventOnSimulationButtonClick -= OnSimulationButtonClick;
			m_setPanelCtrl.EventOnReplayButtonClick -= OnReplayButtonClick;
		}
		if (m_managePanelCtrl != null)
		{
			m_managePanelCtrl.SetButtonClickListener("m_backButton", null);
			m_managePanelCtrl.SetButtonClickListener("m_backBGButton", null);
			m_managePanelCtrl.SetButtonClickListener("m_orderButton", null);
			m_managePanelCtrl.EventOnCancelButtonClick -= OnCancelButtonClick;
			m_managePanelCtrl.EventOnSwapButtonClick -= OnSwapButtonClick;
			m_managePanelCtrl.EventOnExchangeAniEndClick -= OnExchangeItemAniEnd;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_setPanelCtrl = m_uiCtrlArray[0] as GuildBattleDefendSettingUIController;
		}
		if (m_uiCtrlArray.Length != 0)
		{
			m_managePanelCtrl = m_uiCtrlArray[1] as GuildBattleDefendSettingManageUIController;
		}
		if (m_setPanelCtrl != null)
		{
			m_setPanelCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_setPanelCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_setPanelCtrl.SetButtonClickListener("m_manageButton", OnManageDefendSettingButtonClick);
			m_setPanelCtrl.EventOnEditButtonClick += OnEditButtonClick;
			m_setPanelCtrl.EventOnCancelButtonClick += OnCancelButtonClick;
			m_setPanelCtrl.EventOnDeployButtonClick += OnDeployButtonClick;
			m_setPanelCtrl.EventOnSimulationButtonClick += OnSimulationButtonClick;
			m_setPanelCtrl.EventOnReplayButtonClick += OnReplayButtonClick;
		}
		if (m_managePanelCtrl != null)
		{
			m_managePanelCtrl.SetButtonClickListener("m_backButton", OnSetDefendSettingButtonClick);
			m_managePanelCtrl.SetButtonClickListener("m_backBGButton", OnSetDefendSettingButtonClick);
			m_managePanelCtrl.SetButtonClickListener("m_orderButton", OnOrderButtonClick);
			m_managePanelCtrl.EventOnCancelButtonClick += OnCancelButtonClick;
			m_managePanelCtrl.EventOnSwapButtonClick += OnSwapButtonClick;
			m_managePanelCtrl.EventOnExchangeAniEndClick += OnExchangeItemAniEnd;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_formationInfoList = GuildBattleUtil.GetDefFormationInfo(0uL);
		GuildBattleDefendSettingItemUIController.CanDeployFormation = !GuildBattleUtil.HasSelfFormation();
	}

	protected override void UpdateView()
	{
		switch (m_currMode)
		{
		case "m_defendSettingMode":
			m_setPanelCtrl.UpdatePanel(m_formationInfoList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ResetScrollView));
			break;
		case "m_manageDefendSettingMode":
			m_managePanelCtrl.UpdatePanel(m_formationInfoList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ResetScrollView));
			break;
		}
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode))
		{
			return;
		}
		UIProcess setPanelProcess = m_setPanelCtrl.GetShowOrCloseUIProcess(m_currMode == "m_defendSettingMode");
		UIProcess managePanelProcess = m_managePanelCtrl.GetShowOrCloseUIProcess(m_currMode == "m_manageDefendSettingMode");
		UIProcess p = ((m_currMode == "m_defendSettingMode") ? managePanelProcess : setPanelProcess);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			p = ((m_currMode == "m_defendSettingMode") ? setPanelProcess : managePanelProcess);
			PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
			{
				OnSwitchHalf(null, null);
			});
		}
		else
		{
			PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
			{
				OnSwitchHalf((m_currMode == "m_defendSettingMode") ? setPanelProcess : managePanelProcess, null);
			});
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnBackButtonClick");
		PlayUIProcess(m_setPanelCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEditButtonClick(int p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnEditButtonClick");
		GuildFormationUITask.StartGuildDefendFormation(GuildBattleUtil.GetDeployBattleSceneId(), p1, p3: true, this);
	}

	private void OnCancelButtonClick(int p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnCancelButtonClick");
		MessageBox.Show((m_currMode == "m_manageDefendSettingMode") ? StringTableId.StringTableId_GuildBattleChairmanDelDefFormTip : StringTableId.StringTableId_GuildBattleCanelDefendSettingTip, () =>
		{
			GuildBattleResetDefFormationInfoNetTask guildBattleResetDefFormationInfoNetTask = new GuildBattleResetDefFormationInfoNetTask(p1, m_currMode == "m_manageDefendSettingMode");
			guildBattleResetDefFormationInfoNetTask.EventOnStop += (Task task) =>
			{
				if (task is GuildBattleResetDefFormationInfoNetTask guildBattleResetDefFormationInfoNetTask2)
				{
					if (guildBattleResetDefFormationInfoNetTask2.Result != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(guildBattleResetDefFormationInfoNetTask2.Result);
					}
					else
					{
						StartUpdatePipeLine();
					}
				}
			};
			guildBattleResetDefFormationInfoNetTask.Start();
		}, null);
	}

	private void OnDeployButtonClick(int p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnDeployButtonClick");
		if (GuildBattleUtil.HasSelfFormation())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildBattleHaveSetDefendTip);
			return;
		}
		Action action = () =>
		{
			GuildFormationUITask.StartGuildDefendFormation(GuildBattleUtil.GetDeployBattleSceneId(), p1, p3: false, this);
		};
		GuildBattleSetDefFormationInfo lastFormationInfo = m_playerContext.GamePlayer._0024yBe();
		if (lastFormationInfo != null)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleQuickFormationSetTip), () =>
			{
				GuildSetDefensiveTeamReqNetTask guildSetDefensiveTeamReqNetTask = new GuildSetDefensiveTeamReqNetTask(p1, lastFormationInfo);
				guildSetDefensiveTeamReqNetTask.EventOnStop += (Task task) =>
				{
					if (!(task is GuildSetDefensiveTeamReqNetTask guildSetDefensiveTeamReqNetTask2))
					{
						Debug.LogError("SetDefensiveTeamReqNetTask == null");
					}
					else if (guildSetDefensiveTeamReqNetTask2.IsNetworkError)
					{
						Debug.LogError("SetDefensiveTeamReqNetTask.IsNetworkError");
					}
					else if (guildSetDefensiveTeamReqNetTask2.Result == 0)
					{
						Debug.LogError(" TODO SetDefensiveTeam Success");
						StartUpdatePipeLine();
					}
				};
				guildSetDefensiveTeamReqNetTask.Start();
			}, action);
		}
		else
		{
			action();
		}
	}

	private void OnSimulationButtonClick(int p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnSimulationButtonClick");
		GuildBattleSimulationStartNetTask guildBattleSimulationStartNetTask = new GuildBattleSimulationStartNetTask(p1);
		guildBattleSimulationStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is GuildBattleSimulationStartNetTask guildBattleSimulationStartNetTask2)
			{
				if (guildBattleSimulationStartNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(guildBattleSimulationStartNetTask2.Result);
				}
				else
				{
					Singleton<BattleManager>.Instance.StartBattle(GuildBattleUtil.GetDeployBattleSceneId());
				}
			}
		};
		guildBattleSimulationStartNetTask.Start();
	}

	private void OnReplayButtonClick(int p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnReplayButtonClick");
		ulong lastBattleReportId = GuildBattleUtil.GetLastBattleReportId(0uL);
		if (lastBattleReportId == 0L)
		{
			Debug.Log("GuildBattleAttackUITask.OnReplayButtonClick invalid report id");
		}
		else
		{
			GuildBattleUtil.ReplayGuildBattleReportForGuildBattleAttack(lastBattleReportId);
		}
	}

	private void OnManageDefendSettingButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnManageDefendSettingButtonClick");
		if (GuildBattleUtil.CanManageDefendSetting())
		{
			SwitchMode("m_manageDefendSettingMode");
		}
	}

	private void OnSetDefendSettingButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnSetDefendSettingButtonClick");
		SwitchMode("m_defendSettingMode");
	}

	private void OnSwapButtonClick(bool p1, int p2)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnSwapButtonClick");
		if (m_currMode != "m_manageDefendSettingMode")
		{
			return;
		}
		int fromIndex = p2;
		int toIndex = 0;
		if (p1)
		{
			toIndex = p2 - 1;
		}
		else
		{
			toIndex = p2 + 1;
		}
		if (toIndex < 0 || toIndex >= m_formationInfoList.Count)
		{
			return;
		}
		GuildBattleSwapDefFormationIndexNetTask guildBattleSwapDefFormationIndexNetTask = new GuildBattleSwapDefFormationIndexNetTask(fromIndex, toIndex);
		guildBattleSwapDefFormationIndexNetTask.EventOnStop += (Task task) =>
		{
			if (task is GuildBattleSwapDefFormationIndexNetTask guildBattleSwapDefFormationIndexNetTask2)
			{
				if (guildBattleSwapDefFormationIndexNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(guildBattleSwapDefFormationIndexNetTask2.Result);
				}
				else
				{
					m_managePanelCtrl.ExchangeItem((fromIndex < toIndex) ? fromIndex : toIndex);
				}
			}
		};
		guildBattleSwapDefFormationIndexNetTask.Start();
	}

	private void OnExchangeItemAniEnd()
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnExchangeItemAniEnd");
		StartUpdatePipeLine();
	}

	private void OnOrderButtonClick(UIControllerBase p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnOrderButtonClick");
		if (m_currMode != "m_manageDefendSettingMode")
		{
			return;
		}
		GuildBattleOrderDefFormationNetTask guildBattleOrderDefFormationNetTask = new GuildBattleOrderDefFormationNetTask();
		guildBattleOrderDefFormationNetTask.EventOnStop += (Task task) =>
		{
			if (task is GuildBattleOrderDefFormationNetTask guildBattleOrderDefFormationNetTask2)
			{
				if (guildBattleOrderDefFormationNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(guildBattleOrderDefFormationNetTask2.Result);
				}
				else
				{
					StartUpdatePipeLine();
				}
			}
		};
		guildBattleOrderDefFormationNetTask.Start();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_currPipeLineCtx.m_isRuning && !GuildBattleMainUIUtil.IsInGuild())
		{
			OnBackButtonClick(null);
		}
	}

	private void OnSwitchHalf(UIProcess p1, Action p2)
	{
		if (m_currMode == "m_defendSettingMode" && m_layerArray.Length != 0 && m_layerArray[0].State == SceneLayerBase.LayerState.Unused)
		{
			SceneManager.Instance.PushLayer(m_layerArray[0]);
		}
		if (m_currMode == "m_manageDefendSettingMode" && m_layerArray.Length > 1 && m_layerArray[1].State == SceneLayerBase.LayerState.Unused)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		if (p1 == null)
		{
			return;
		}
		PlayUIProcess(p1, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private void SendGetInfoReq(Action<bool> p1 = null)
	{
		bool result = true;
		GuildBattleGetSelfDefFormationInfoNetTask guildBattleGetSelfDefFormationInfoNetTask = new GuildBattleGetSelfDefFormationInfoNetTask();
		guildBattleGetSelfDefFormationInfoNetTask.EventOnStop += (Task task) =>
		{
			if ((task as GuildBattleGetSelfDefFormationInfoNetTask).Result != 0)
			{
				result = false;
				Debug.LogError("GuildBattleDefendSettingUITask.SendGetInfoReq fail");
			}
			if (p1 != null)
			{
				p1(result);
			}
		};
		guildBattleGetSelfDefFormationInfoNetTask.Start();
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_currMode = "m_defendSettingMode";
			EnablePipelineStateMask(PipeLineStateMaskType.ResetScrollView);
		}
	}

	private void SwitchMode(string p1)
	{
		if (!(m_currMode == p1))
		{
			m_currMode = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			EnablePipelineStateMask(PipeLineStateMaskType.ResetScrollView);
			StartUpdatePipeLine();
		}
	}

	protected void RegisterNetWorkEvents()
	{
		m_playerContext.EventOnGuildBattleInfoGetAck += OnGuildBattleInfoGetAck;
	}

	protected void UnregisterNetWorkEvents()
	{
		m_playerContext.EventOnGuildBattleInfoGetAck -= OnGuildBattleInfoGetAck;
	}

	private void OnGuildBattleInfoGetAck(int p1)
	{
		Debug.Log("GuildBattleDefendSettingUITask.OnGuildBattleInfoGetAck");
		OnBackButtonClick(null);
	}
}
