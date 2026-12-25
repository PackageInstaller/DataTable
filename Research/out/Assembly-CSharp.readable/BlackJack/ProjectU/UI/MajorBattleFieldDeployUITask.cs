using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDeployUITask(string p1) : UITask(p1)
{
	private int m_entryId;

	private int m_teamId;

	private readonly List<int> m_deputies = new List<int>();

	private readonly Dictionary<int, List<int>> m_drafts = new Dictionary<int, List<int>>();

	private readonly List<StaticActor> m_actors = new List<StaticActor>();

	private MajorBattleFieldRunInfo m_run;

	private ConfigDataMajorBattleFieldEntryInfo m_conf;

	private MajorBattleFieldDeployUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldDeploy",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoAppearanceUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldDeploy",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldDeployUIController"),
			m_ctrlName = "MajorBattleFieldDeployUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void Open(int p1, UIIntent p2)
	{
		MajorBattleFieldLogUtil.LogRelease("[大战场] MajorBattleFieldDeployUITask.Open EntryId:" + p1);
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1);
		if (configDataMajorBattleFieldEntryInfo == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] P05 缺入口配置:" + p1, LogType.Error);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024AtD(configDataMajorBattleFieldEntryInfo.EquipSeparatorType, out var p3))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p3);
			return;
		}
		new EquipSeparatorEnterReqNetTask(configDataMajorBattleFieldEntryInfo.EquipSeparatorType).Send((EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (equipSeparatorEnterReqNetTask.Result == 0)
			{
				UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, "MajorBattleFieldDeployUITask");
				uIIntentReturnable.SetParam("EntryId", p1);
				UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, (bool flag) =>
				{
					if (flag)
					{
						UIManager.Instance.FindUITaskWithName("MajorBattleFieldMapUITask", p2: false)?.Pause();
					}
				});
			}
		});
	}

	public void SelectTeam(int p1, int p2)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = m_playerContext.GamePlayer._0024PDe(p1, p2);
		if (majorBattleFieldTeamInfo == null)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(16207);
			return;
		}
		m_entryId = p1;
		m_teamId = p2;
		m_deputies.Clear();
		m_deputies.AddRange(m_drafts.ContainsKey(p2) ? m_drafts.get_Item(p2) : majorBattleFieldTeamInfo.DeputyCharIds);
	}

	public void SetDeputies(IList<int> p1)
	{
		m_deputies.Clear();
		foreach (int item in p1)
		{
			m_deputies.Add(item);
		}
	}

	public void Deploy(Action<bool> p1)
	{
		DeployTeam(m_teamId, m_deputies, p1);
	}

	private void DeployTeam(int p1, List<int> p2, Action<bool> p3)
	{
		if (!m_playerContext.GamePlayer._0024GDe(m_entryId, p1, p2, out var p4))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p4);
			if (p3 != null)
			{
				p3(obj: false);
			}
			return;
		}
		new MajorBattleFieldTeamDeployReqNetTask(m_entryId, p1, p2).Send((MajorBattleFieldTeamDeployReqNetTask majorBattleFieldTeamDeployReqNetTask) =>
		{
			if (p3 != null)
			{
				p3(majorBattleFieldTeamDeployReqNetTask.Result == 0);
			}
		});
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldDeployUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_back", OnClose);
		m_ctrl.SetButtonClickListener("m_help", OnHelp);
		m_ctrl.SetButtonClickListener("m_effect", OnEffect);
		m_ctrl.EventOnSlot += OnSlot;
		m_ctrl.EventOnCharacter += OnCharacter;
		m_ctrl.EventOnGo += OnGo;
		m_ctrl.EventOnBack += OnReturn;
		m_ctrl.EventOnBackground += OnBackground;
		m_ctrl.EventOnDetail += OnDetail;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		int structParam = ((UIIntentCustom)m_currIntent).GetStructParam<int>("EntryId");
		if (m_entryId != structParam)
		{
			m_drafts.Clear();
			m_teamId = 0;
		}
		m_entryId = structParam;
		m_run = m_playerContext.GamePlayer._0024pDe(structParam);
		m_actors.Clear();
		if (m_run == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] P05 当前局不存在:" + structParam, LogType.Error);
			return;
		}
		m_conf = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(structParam);
		EquipSeparatorWrapper.EnterEquipSeparator(Name, m_conf.EquipSeparatorType, p3: true);
		foreach (int deputyCharId in m_run.DeputyCharIds)
		{
			if (Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().TryGetValue(deputyCharId, out var value))
			{
				m_actors.Add(value);
			}
		}
		foreach (MajorBattleFieldTeamInfo value2 in m_run.Teams.Values)
		{
			if (!m_drafts.ContainsKey(value2.TeamId) || value2.IsDeployed || value2.LastReturnDay == m_run.Day)
			{
				m_drafts.set_Item(value2.TeamId, new List<int>(value2.DeputyCharIds));
			}
		}
		if (m_teamId == 0 && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			SelectNextIncompleteTeam(m_run);
		}
	}

	private void SelectNextIncompleteTeam(MajorBattleFieldRunInfo p1, int p2 = 0)
	{
		if (p1 == null || p1.IsFinish)
		{
			return;
		}
		int num = p1.CommanderCharIds.IndexOf((p2 == 0) ? m_teamId : p2);
		for (int i = 1; i <= p1.CommanderCharIds.Count; i++)
		{
			int num2 = p1.CommanderCharIds.get_Item((num + i) % p1.CommanderCharIds.Count);
			if (p1.Teams.TryGetValue(num2, out var value) && !value.IsDeployed && value.LastReturnDay != p1.Day && m_drafts.TryGetValue(num2, out var value2) && value2.Count < m_conf.MaxTeamDeputyCount)
			{
				m_teamId = num2;
				break;
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_run != null)
		{
			m_ctrl.Refresh(m_run, m_drafts, m_actors, m_teamId, m_conf.MaxTeamDeputyCount);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
			}
		}
	}

	protected override void OnReconnectInitEnd()
	{
		m_drafts.Clear();
		m_teamId = 0;
		StartUpdatePipeLine();
	}

	private bool CanEdit(int p1)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = m_playerContext.GamePlayer._0024pDe(m_entryId);
		if (majorBattleFieldRunInfo == null || !majorBattleFieldRunInfo.Teams.TryGetValue(p1, out var value))
		{
			return false;
		}
		if (majorBattleFieldRunInfo.IsFinish || value.IsDeployed || value.LastReturnDay == majorBattleFieldRunInfo.Day)
		{
			return false;
		}
		return true;
	}

	private void OnSlot(int p1, int p2)
	{
		if (CanEdit(p1))
		{
			if (m_teamId == p1 && p2 != 0)
			{
				m_drafts.get_Item(p1).Remove(p2);
			}
			m_teamId = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnDetail(int p1)
	{
		EquipSeparatorMainUITask.StartUITask(m_conf.EquipSeparatorType, m_currIntent, (bool flag) =>
		{
			if (flag && State == TaskState.Running)
			{
				Pause();
			}
		}, CharacterSortType.Power, p1);
	}

	private void OnCharacter(int p1)
	{
		if (m_teamId == 0)
		{
			if (Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().TryGetValue(p1, out var value))
			{
				CharacterSinlgeDetailUITask.StartUITask(value._0024pMD(), null, p3: false);
			}
		}
		else
		{
			if (!CanEdit(m_teamId))
			{
				return;
			}
			MajorBattleFieldRunInfo majorBattleFieldRunInfo = m_playerContext.GamePlayer._0024pDe(m_entryId);
			if (majorBattleFieldRunInfo == null || !majorBattleFieldRunInfo.DeputyCharIds.Contains(p1))
			{
				return;
			}
			foreach (MajorBattleFieldTeamInfo value2 in majorBattleFieldRunInfo.Teams.Values)
			{
				if (value2.IsDeployed && value2.DeputyCharIds.Contains(p1))
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(16208);
					return;
				}
			}
			foreach (KeyValuePair<int, List<int>> draft in m_drafts)
			{
				if (draft.Key != m_teamId && draft.Value.Contains(p1))
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(16208);
					return;
				}
			}
			if (m_drafts.get_Item(m_teamId).Contains(p1))
			{
				m_drafts.get_Item(m_teamId).Remove(p1);
			}
			else
			{
				if (m_drafts.get_Item(m_teamId).Count >= m_conf.MaxTeamDeputyCount)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(16206);
					return;
				}
				m_drafts.get_Item(m_teamId).Add(p1);
				if (m_drafts.get_Item(m_teamId).Count >= m_conf.MaxTeamDeputyCount)
				{
					SelectNextIncompleteTeam(majorBattleFieldRunInfo);
				}
			}
			StartUpdatePipeLine();
		}
	}

	private void OnGo(int p1)
	{
		if (!m_drafts.TryGetValue(p1, out var value))
		{
			return;
		}
		if (!m_playerContext.GamePlayer._0024GDe(m_entryId, p1, value, out var p2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
		}
		else if (value.Count < m_conf.MaxTeamDeputyCount)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldDeployNotFullConfirm), value.Count, m_conf.MaxTeamDeputyCount), () =>
			{
				SubmitDeploy(p1);
			}, null);
		}
		else
		{
			SubmitDeploy(p1);
		}
	}

	private void SubmitDeploy(int p1)
	{
		if (State != TaskState.Running || !m_drafts.TryGetValue(p1, out var value))
		{
			return;
		}
		DeployTeam(p1, new List<int>(value), (bool flag) =>
		{
			if (flag && State == TaskState.Running)
			{
				m_drafts.Remove(p1);
				if (m_teamId == p1 || m_teamId == 0)
				{
					m_teamId = 0;
					SelectNextIncompleteTeam(m_playerContext.GamePlayer._0024pDe(m_entryId), p1);
				}
				StartUpdatePipeLine();
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
				if (configDataCharacterInfo != null)
				{
					MajorBattleFieldNotificationUITask.Open(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldTeamDeploySuccess), ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)), null);
				}
			}
		});
	}

	private void OnReturn(int p1)
	{
		if (!m_playerContext.GamePlayer._0024hDe(m_entryId, p1, out var p2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldTeamReturnConfirm), () =>
		{
			SelectTeam(m_entryId, p1);
			new MajorBattleFieldTeamReturnReqNetTask(m_entryId, p1).Send((MajorBattleFieldTeamReturnReqNetTask majorBattleFieldTeamReturnReqNetTask) =>
			{
				if (majorBattleFieldTeamReturnReqNetTask.Result == 0 && State == TaskState.Running)
				{
					m_drafts.Remove(p1);
					m_teamId = 0;
					StartUpdatePipeLine();
				}
			});
		}, null);
	}

	private void OnBackground()
	{
		m_teamId = 0;
		StartUpdatePipeLine();
	}

	private void OnHelp(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_MajorBattleField);
	}

	private void OnEffect(UIControllerBase p1)
	{
		MajorBattleFieldCommanderEffectUITask.StartUITask(m_entryId);
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Stop();
			}
		});
	}

	protected override void OnStop()
	{
		if (m_ctrl != null)
		{
			m_ctrl.EventOnSlot -= OnSlot;
			m_ctrl.EventOnCharacter -= OnCharacter;
			m_ctrl.EventOnGo -= OnGo;
			m_ctrl.EventOnBack -= OnReturn;
			m_ctrl.EventOnBackground -= OnBackground;
			m_ctrl.EventOnDetail -= OnDetail;
		}
		m_drafts.Clear();
		m_actors.Clear();
		m_teamId = 0;
		base.OnStop();
		m_ctrl = null;
		UIManager.Instance.StopUITask("MajorBattleFieldNotificationUITask");
	}
}
