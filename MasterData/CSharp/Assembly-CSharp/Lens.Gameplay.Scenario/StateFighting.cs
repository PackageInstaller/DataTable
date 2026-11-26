using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Scenario;

public class StateFighting : StateBase
{
	private bool _isFightSuccess;

	private AliveEntity _waitingSkillEndEntity;

	private bool _isWaitingSkillEnd;

	private List<int> storyPending = new List<int>();

	public override void OnEnter()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.FightSettlement, OnFightSettlement);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.FightQuit, OnFightQuit);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
	}

	public override void OnExit()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.FightSettlement, OnFightSettlement);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.FightQuit, OnFightQuit);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		RemoveSkillStopHandler();
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.CulDungeon);
		_isFightSuccess = false;
	}

	private void OnFightQuit(EScenarioEvent id, VarList args)
	{
		AzurWorld.scenarioManager.OnEscExitCulTrial();
	}

	private void OnFightSettlement(EScenarioEvent id, VarList args)
	{
		TryGoSettlement();
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.proxyCenter.curWorldType != EWorldType.CulTrial)
		{
			return;
		}
		storyPending.Clear();
		TDGameEventsCulTrial data = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(AzurWorld.scenarioManager.RuntimeData.GetCurTrialID());
		if (data != null && data.battleStartStory.Count > 0)
		{
			foreach (int item in data.battleStartStory)
			{
				storyPending.Add(item);
			}
		}
		PlayNextStory();
	}

	private void PlayNextStory()
	{
		if (storyPending.Count == 0)
		{
			UIManager.Open<PageScenarioFightMain>();
			return;
		}
		int storyID = storyPending.get_Item(0);
		storyPending.RemoveAt(0);
		AzurWorld.scenarioManager.ScenarioStory.PlayStory(storyID, PlayNextStory, storyPending.Count > 0);
	}

	private void TryGoSettlement()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
		{
			AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
			if (entity != null && entity.data.skillSyncInfo.curSkillSlot == 4 && !AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
			{
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.CulDungeon);
				RegisterSkillStopHandler(entity);
				return;
			}
		}
		GoSettlement();
	}

	private void RegisterSkillStopHandler(AliveEntity aliveEntity)
	{
		if (!_isWaitingSkillEnd)
		{
			_isWaitingSkillEnd = true;
			_waitingSkillEndEntity = aliveEntity;
			_waitingSkillEndEntity.handler.skillEventHandler.RegisterSkillStopHandler(OnEntitySkillEnd);
		}
	}

	private void RemoveSkillStopHandler()
	{
		if (_isWaitingSkillEnd)
		{
			if (_waitingSkillEndEntity != null)
			{
				_waitingSkillEndEntity.handler.skillEventHandler.RemoveSkillStopHandler(OnEntitySkillEnd);
			}
			_waitingSkillEndEntity = null;
			_isWaitingSkillEnd = false;
		}
	}

	private void OnEntitySkillEnd(SkillStopInfo obj)
	{
		RemoveSkillStopHandler();
		TryGoSettlement();
	}

	private void GoSettlement()
	{
		RemoveSkillStopHandler();
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.CulDungeon);
		int settlementStar = AzurWorld.culTrialMgr.GetSettlementStar();
		_isFightSuccess = settlementStar != 0;
		machine.ChangeState(EStateType.StateDungeonSettlement, VarList.Get() < _isFightSuccess < value: false);
	}
}
