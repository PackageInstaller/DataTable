using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public abstract class BattleResultSecret : BattleResultLocal
{
	protected int m_sectionId;

	protected int m_entrustId;

	protected int m_battleSceneId;

	protected abstract SecretsCopyType secretsType { get; }

	protected override int sectionId => m_sectionId;

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024AzD(secretsType, m_sectionId);
	}

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024KKd(0);
		m_battleSceneId = GameStaticVar.gamePlayer._0024KKd(1);
		m_entrustId = GameStaticVar.gamePlayer._0024KKd(2);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new FinishSecretsDailyCopyNetTask(secretsType, m_sectionId, m_entrustId, m_record);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("battleSceneId", m_battleSceneId);
		m_battleEndStepParamMap.Add("SecretsCopyType", secretsType);
	}

	protected override bool SendStartBattleNetTask()
	{
		StartSecretsDailyCopyNetTask startSecretsDailyCopyNetTask = new StartSecretsDailyCopyNetTask(secretsType, m_sectionId, m_entrustId);
		startSecretsDailyCopyNetTask.EventOnStop += OnNetTaskEnd;
		startSecretsDailyCopyNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		StartSecretsDailyCopyNetTask startSecretsDailyCopyNetTask = p1 as StartSecretsDailyCopyNetTask;
		HandleRestartBattleNetTask(startSecretsDailyCopyNetTask.IsNetworkError, startSecretsDailyCopyNetTask.Result);
	}
}
