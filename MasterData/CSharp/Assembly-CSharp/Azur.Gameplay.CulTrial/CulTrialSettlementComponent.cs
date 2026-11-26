using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.CulTrial;

public class CulTrialSettlementComponent : AzurUnitComponent
{
	private List<ScenarioBattleSuccessAttrData> m_AttrList = new List<ScenarioBattleSuccessAttrData>(4);

	private PageEntrustDungeonSettlementParams m_UIParams;

	private bool m_HasCameraBehavior;

	private bool m_CameraBehaviorApplied;

	private bool m_HasStateLocked;

	private CulTrialManager m_culTrialMgr => AzurWorld.culTrialMgr;

	protected override void OnCreate()
	{
		m_culTrialMgr.RegisterEvent(ECulTrialEvent.CulTrialSettle, OnStartSettlement);
	}

	protected override void OnDispose()
	{
		m_culTrialMgr.UnregisterEvent(ECulTrialEvent.CulTrialSettle, OnStartSettlement);
		m_HasCameraBehavior = false;
		m_CameraBehaviorApplied = false;
		m_HasStateLocked = false;
	}

	private void OnStartSettlement(ECulTrialEvent ev, VarList args)
	{
		if (ev == ECulTrialEvent.CulTrialSettle && args != null && args.count >= 1)
		{
			CampaignStatusType status = (CampaignStatusType)args.GetInt(0);
			StartSettlement(status);
		}
	}

	private void StartSettlement(CampaignStatusType status)
	{
		AzurWorld.culTrialMgr.GetSettlementStar();
		AzurWorld.culTrialMgr.GetSettlementScore();
		_ = AzurWorld.culTrialMgr.dungeonId;
		switch (status)
		{
		case CampaignStatusType.CstWin:
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.FightSettlement);
			break;
		case CampaignStatusType.CstLose:
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.FightSettlement);
			break;
		}
	}

	private void ShowWinSettlement()
	{
		UIManager.ShowOrHide("pageMainCity", showOrHide: false);
		if (m_UIParams == null)
		{
			m_UIParams = ClassManager.Get<PageEntrustDungeonSettlementParams>();
		}
		m_UIParams.OnReset();
		m_UIParams.OnPageClosed = ResetSettlementCloseUp;
		DungeonRewardStore store = StoreManager.GetStore<DungeonRewardStore>();
		if (store != null)
		{
			m_UIParams.Populate(store);
		}
		SettlementCompletedData settlementCompletedData = ClassManager.Get<SettlementCompletedData>();
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.OpenChest, EInputMapType.MainInputMap);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		settlementCompletedData.OnClose = () =>
		{
			UIManager.Open("pageEntrustDungeonSettlement", m_UIParams);
		};
		UIManager.Open("PageSettlementCompleted", settlementCompletedData);
	}

	private void ResetSettlementCloseUp()
	{
		if (m_HasStateLocked)
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && controllingHeroEntity.entity != null && controllingHeroEntity.entity is HeroEntity { state: var state } heroEntity)
			{
				if (state != null)
				{
					state.lockState = false;
				}
				heroEntity.Play("Idle");
			}
			m_HasStateLocked = false;
		}
		if (!m_HasCameraBehavior)
		{
			return;
		}
		m_HasCameraBehavior = false;
		CameraManager.SetControlCameraWithMouse(value: true);
		if (m_CameraBehaviorApplied)
		{
			m_CameraBehaviorApplied = false;
			if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
			{
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, MyCurve.liner, 0f, unscaleTime: false);
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, MyCurve.liner, 0f, unscaleTime: false);
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, MyCurve.liner, 0f, unscaleTime: false);
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, MyCurve.liner, 0f, unscaleTime: false);
			}
		}
	}
}
