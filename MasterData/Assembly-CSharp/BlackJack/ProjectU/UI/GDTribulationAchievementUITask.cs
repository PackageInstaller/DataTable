using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class GDTribulationAchievementUITask(string p1) : UITask(typeof(GDTribulationAchievementUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SwitchMode
	}

	private static string ParamKey_EntryId = "EntryId";

	private int m_entryId;

	private List<int> m_rewardIdList = new List<int>();

	private GDTribulationAchievementUIController m_mainCtrl;

	private GDTribulationBossChallengeMissionPanelUIController m_missionPanelCtrl;

	private GDTribulationBossChallengeRewardPanelUIController m_rewardPanelCtrl;

	private const string m_rewardModeName = "PointReward";

	private const string m_missionModeName = "Mission";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationAchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationAchievementUIController"),
			m_ctrlName = "GDTribulationAchievementUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationAchievementUILayer",
			m_attachPath = "./Detail/Panels/MissionPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationBossChallengeMissionPanelUIController"),
			m_ctrlName = "GDTribulationBossChallengeMissionPanelUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationAchievementUILayer",
			m_attachPath = "./Detail/Panels/PointRewardPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationBossChallengeRewardPanelUIController"),
			m_ctrlName = "GDTribulationBossChallengeRewardPanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationAchievementUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationAchievementUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		GDTribulationAchievementUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as GDTribulationAchievementUITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationAchievementUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_missionTabButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardTabButton", null);
		}
		_ = m_missionPanelCtrl != null;
		if (m_rewardPanelCtrl != null)
		{
			m_rewardPanelCtrl.EventOnRewardItemGetButtonClick -= OnRewardItemGetButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationAchievementUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_missionPanelCtrl = m_uiCtrlArray[1] as GDTribulationBossChallengeMissionPanelUIController;
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_rewardPanelCtrl = m_uiCtrlArray[2] as GDTribulationBossChallengeRewardPanelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_missionTabButton", OnMissionTabButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardTabButton", OnRewardTabButtonClick);
		}
		_ = m_missionPanelCtrl != null;
		if (m_rewardPanelCtrl != null)
		{
			m_rewardPanelCtrl.EventOnRewardItemGetButtonClick += OnRewardItemGetButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		m_rewardIdList.Clear();
		foreach (ConfigDataGDTribulationCreditRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationCreditRewardInfo().Values)
		{
			if (value.GroupId == configDataGDTribulationEntryInfo.BossCreditGroupId)
			{
				m_rewardIdList.Add(value.ID);
			}
		}
		m_rewardIdList.Sort((int p1, int p2) =>
		{
			ConfigDataGDTribulationCreditRewardInfo configDataGDTribulationCreditRewardInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationCreditRewardInfo(p1);
			ConfigDataGDTribulationCreditRewardInfo configDataGDTribulationCreditRewardInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationCreditRewardInfo(p2);
			return configDataGDTribulationCreditRewardInfo.StageIndex - configDataGDTribulationCreditRewardInfo2.StageIndex;
		});
	}

	protected override void UpdateView()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode))
		{
			m_mainCtrl.UpdatePanel(m_currMode);
		}
		switch (m_currMode)
		{
		case "PointReward":
			UpdateRewardPanel();
			break;
		case "Mission":
			UpdateMissionPanel();
			break;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationAchievementUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnRewardTabButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationAchievementUITask.OnRewardTabButtonClick");
		SwitchMode("PointReward");
	}

	private void OnMissionTabButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationAchievementUITask.OnMissionTabButtonClick");
	}

	private void OnRewardItemGetButtonClick(int p1)
	{
		Debug.Log("GDTribulationAchievementUITask.OnRewardItemGetButtonClick");
		ConfigDataGDTribulationCreditRewardInfo configDataGDTribulationCreditRewardInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationCreditRewardInfo(p1);
		new GDTCreditBossBattleCreditGetNetTask(m_entryId, configDataGDTribulationCreditRewardInfo.StageIndex).Send((GDTCreditBossBattleCreditGetNetTask gDTCreditBossBattleCreditGetNetTask) =>
		{
			if (gDTCreditBossBattleCreditGetNetTask.Result == 0)
			{
				if (gDTCreditBossBattleCreditGetNetTask.Reward != null && gDTCreditBossBattleCreditGetNetTask.Reward.Count > 0)
				{
					ShowRewardUITask.StartUITask(gDTCreditBossBattleCreditGetNetTask.Reward);
				}
				GDTribulationMainUtil.UpdateRedPoint(m_entryId);
				StartUpdatePipeLine();
			}
			else
			{
				TipWindowUITask.ShowTipWindow(gDTCreditBossBattleCreditGetNetTask.Result, TipWindowUITask.TipType.Normal);
			}
		});
	}

	public void UpdateMissionPanel()
	{
	}

	public void UpdateRewardPanel()
	{
		m_rewardPanelCtrl.UpdatePanel(m_entryId, m_rewardIdList, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
	}

	private void SwitchMode(string p1)
	{
		if (!(m_currMode == p1))
		{
			m_currMode = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
		m_currMode = "PointReward";
		EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
