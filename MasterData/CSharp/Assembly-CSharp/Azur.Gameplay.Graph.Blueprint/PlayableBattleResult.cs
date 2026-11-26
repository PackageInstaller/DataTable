using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FFFF11")]
[Name("通用玩法 等待怪物组战斗结束", 0)]
[Category("世界/玩法")]
[Description("玩法内产生的怪物组，等待战斗结束后触发")]
public class PlayableBattleResult : WorldFlowNode
{
	private FlowOutput m_WaveEnterBattle;

	private FlowOutput m_WaveLeaveBattle;

	private FlowOutput m_WaveDieStart;

	private FlowOutput m_WaveDieEnd;

	private ValueInput<int> m_Index;

	private ValueInput<bool> m_WaveMode;

	private ValueInput<bool> m_ForbidLeaveBattle;

	private bool m_NewWaveDieStartTriggered;

	private bool m_NewWaveDieEndTriggered;

	private EBattlerServerFinishType m_FinishType;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Index = AddValueInput<int>("Index");
		m_WaveMode = AddValueInput<bool>("多波模式").SetDefaultAndSerializedValue(v: false);
		m_ForbidLeaveBattle = AddValueInput<bool>("禁止脱战").SetDefaultAndSerializedValue(v: false);
		AddValueOutput("FinishType", () => m_FinishType);
		m_WaveEnterBattle = AddFlowOutput("WaveEnterBattle");
		m_WaveLeaveBattle = AddFlowOutput("WaveLeaveBattle");
		m_WaveDieStart = AddFlowOutput("WaveDieStart");
		m_WaveDieEnd = AddFlowOutput("WaveDieEnd");
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.useNewPlayableFramework)
		{
			OnNewFrameworkFlowInput(playableUnit);
			return;
		}
		GetPlayableObject(out var playableUnit2, out var playableObject2);
		if (playableUnit2 != null && playableObject2 != null)
		{
			playableObject2.OnEnemyGroupStatusChange -= OnEnemyGroupStatusChange;
			playableObject2.OnEnemyGroupStatusChange += OnEnemyGroupStatusChange;
			if (playableObject2.enemyGroupStatus == PlayableObject.EnemyGroupStatus.EnterBattle)
			{
				playableUnit2.node?.SetBattleWaveMode(m_WaveMode.value);
			}
			playableObject2.enemyGroup?.PropertyVariable.SetRuntimeData("ForbidLeaveBattle", m_ForbidLeaveBattle.value);
		}
	}

	private void OnEnemyGroupStatusChange(PlayableObject _, PlayableObject.EnemyGroupStatus status)
	{
		GetPlayableObject(out var playableUnit, out var playableObject);
		if (playableUnit == null || playableObject == null)
		{
			return;
		}
		m_FinishType = playableObject.enemyGroupFinishType;
		switch (status)
		{
		case PlayableObject.EnemyGroupStatus.EnterBattle:
			playableUnit.node?.SetBattleWaveMode(m_WaveMode.value);
			m_WaveEnterBattle.Call(Flow.New);
			break;
		case PlayableObject.EnemyGroupStatus.LeaveBattle:
			if (playableObject.enemyGroupLastLeaveBattleReason != ELeaveBattleReason.MonsterAllDie)
			{
				m_WaveLeaveBattle.Call(Flow.New);
			}
			break;
		case PlayableObject.EnemyGroupStatus.AllEnemyDying:
			m_WaveDieStart.Call(Flow.New);
			break;
		case PlayableObject.EnemyGroupStatus.AllEnemyRemoved:
			m_WaveDieEnd.Call(Flow.New);
			break;
		}
	}

	private void GetPlayableObject(out PlayableUnit playableUnit, out PlayableObject playableObject)
	{
		playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		playableObject = null;
		if (playableUnit != null)
		{
			playableObject = playableUnit.FindPlayableObject(m_Index.value);
		}
	}

	private void OnNewFrameworkFlowInput(PlayableUnit playableUnit)
	{
		UnregisterNewFrameworkEvents(playableUnit);
		m_FinishType = EBattlerServerFinishType.None;
		m_NewWaveDieStartTriggered = false;
		m_NewWaveDieEndTriggered = false;
		RegisterNewFrameworkEvents(playableUnit);
	}

	private void RegisterNewFrameworkEvents(PlayableUnit playableUnit)
	{
		if (playableUnit.TryGetPlayableObject(m_Index.value, out var target) && target is PlayableObjectSpawner playableObjectSpawner)
		{
			playableObjectSpawner.RegisterInstanceCreateCallback(OnNewMonsterGroupCreated, invokeCallbackIfCreated: true);
			EnemyGroupInstanceComponent enemyGroupInstanceComponent = playableObjectSpawner.sealedUnit?.GetComponent<EnemyGroupInstanceComponent>();
			if (enemyGroupInstanceComponent != null && enemyGroupInstanceComponent.enemyGroupState == EPlayableEnemyGroupState.AllEnemyRemoved)
			{
				OnNewMonsterGroupCreated(enemyGroupInstanceComponent);
			}
		}
	}

	private void OnNewMonsterGroupCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		instanceComponentBase.EventOnInstanceCreated -= OnNewMonsterGroupCreated;
		if (instanceComponentBase is EnemyGroupInstanceComponent enemyGroupInstanceComponent)
		{
			UnregisterNewFrameworkComponents(enemyGroupInstanceComponent);
			enemyGroupInstanceComponent.OnLastEnemyDying -= OnNewMonsterLastEnemyDying;
			enemyGroupInstanceComponent.OnLastEnemyDying += OnNewMonsterLastEnemyDying;
			enemyGroupInstanceComponent.OnEnemyGroupStatusChange -= OnNewEnemyGroupStatusChange;
			enemyGroupInstanceComponent.OnEnemyGroupStatusChange += OnNewEnemyGroupStatusChange;
			EnemyGroupBattleComponent enemyGroupBattleComponent = enemyGroupInstanceComponent.belongObject?.sealedUnit?.GetComponent<EnemyGroupBattleComponent>();
			if (enemyGroupBattleComponent != null)
			{
				enemyGroupBattleComponent.OnEnemyGroupEnterBattle -= OnNewEnemyGroupEnterBattle;
				enemyGroupBattleComponent.OnEnemyGroupEnterBattle += OnNewEnemyGroupEnterBattle;
				enemyGroupBattleComponent.OnEnemyGroupLeaveBattle -= OnNewEnemyGroupLeaveBattle;
				enemyGroupBattleComponent.OnEnemyGroupLeaveBattle += OnNewEnemyGroupLeaveBattle;
			}
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (enemyGroupBattleComponent != null && enemyGroupBattleComponent.hasEnterBattle)
			{
				playableUnit?.node?.SetBattleWaveMode(m_WaveMode.value);
			}
			enemyGroupInstanceComponent.enemyGroup?.PropertyVariable.SetRuntimeData("ForbidLeaveBattle", m_ForbidLeaveBattle.value);
			if (enemyGroupInstanceComponent.enemyGroupState == EPlayableEnemyGroupState.AllEnemyDying)
			{
				OnNewMonsterLastEnemyDying(enemyGroupInstanceComponent);
			}
			else if (enemyGroupInstanceComponent.enemyGroupState == EPlayableEnemyGroupState.AllEnemyRemoved)
			{
				CallNewWaveDieEnd();
			}
		}
	}

	private void OnNewEnemyGroupEnterBattle(EnemyGroupBattleComponent battleComponent)
	{
		PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.node?.SetBattleWaveMode(m_WaveMode.value);
		m_WaveEnterBattle.Call(Flow.New);
	}

	private void OnNewEnemyGroupLeaveBattle(EnemyGroupBattleComponent battleComponent)
	{
		if (battleComponent.enemyGroupLastDeadMonsterId == 0)
		{
			m_WaveLeaveBattle.Call(Flow.New);
		}
	}

	private void OnNewMonsterLastEnemyDying(EnemyGroupInstanceComponent _)
	{
		if (!m_NewWaveDieStartTriggered)
		{
			m_NewWaveDieStartTriggered = true;
			m_WaveDieStart.Call(Flow.New);
		}
	}

	private void OnNewEnemyGroupStatusChange(EnemyGroupInstanceComponent _, EPlayableEnemyGroupState status)
	{
		if (status == EPlayableEnemyGroupState.AllEnemyRemoved)
		{
			CallNewWaveDieEnd();
		}
	}

	private void CallNewWaveDieEnd()
	{
		if (!m_NewWaveDieEndTriggered)
		{
			m_NewWaveDieEndTriggered = true;
			m_WaveDieEnd.Call(Flow.New);
		}
	}

	private void UnregisterNewFrameworkComponents(EnemyGroupInstanceComponent enemyInstanceComponent)
	{
		if (enemyInstanceComponent != null)
		{
			enemyInstanceComponent.OnLastEnemyDying -= OnNewMonsterLastEnemyDying;
			enemyInstanceComponent.OnEnemyGroupStatusChange -= OnNewEnemyGroupStatusChange;
			EnemyGroupBattleComponent enemyGroupBattleComponent = enemyInstanceComponent.belongObject?.sealedUnit?.GetComponent<EnemyGroupBattleComponent>();
			if (enemyGroupBattleComponent != null)
			{
				enemyGroupBattleComponent.OnEnemyGroupEnterBattle -= OnNewEnemyGroupEnterBattle;
				enemyGroupBattleComponent.OnEnemyGroupLeaveBattle -= OnNewEnemyGroupLeaveBattle;
			}
		}
	}

	private void UnregisterNewFrameworkEvents(PlayableUnit playableUnit)
	{
		if (playableUnit != null && playableUnit.TryGetPlayableObject(m_Index.value, out var target) && target is PlayableObjectSpawner playableObjectSpawner)
		{
			playableObjectSpawner.UnregisterInstanceCreateCallback(OnNewMonsterGroupCreated);
			UnregisterNewFrameworkComponents(playableObjectSpawner.sealedUnit?.GetComponent<EnemyGroupInstanceComponent>());
		}
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.useNewPlayableFramework)
		{
			UnregisterNewFrameworkEvents(playableUnit);
			return;
		}
		GetPlayableObject(out var _, out var playableObject2);
		if (playableObject2 != null)
		{
			playableObject2.OnEnemyGroupStatusChange -= OnEnemyGroupStatusChange;
		}
	}
}
