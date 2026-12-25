using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultTearlessGate : BattleResultLocal
{
	private int m_sectionId;

	private int m_posX;

	private int m_posY;

	private int m_index;

	private List<int> itemIdList = new List<int>();

	protected override int sectionId => m_sectionId;

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override void OnInit()
	{
		m_posX = GameStaticVar.gamePlayer._0024KKd(1);
		m_posY = GameStaticVar.gamePlayer._0024KKd(2);
		m_index = GameStaticVar.gamePlayer._0024KKd(3);
		IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024YDD();
		if (enumerable != null)
		{
			itemIdList.AddRange(enumerable);
		}
		TearlessGateGridInfo tearlessGateGridInfo = GameStaticVar.gamePlayer._0024Bde(new Grid2D(m_posX, m_posY));
		if (tearlessGateGridInfo == null)
		{
			return;
		}
		m_sectionId = tearlessGateGridInfo.EventId;
		if (tearlessGateGridInfo is TearlessGateChooseGridInfo)
		{
			TearlessGateChooseGridInfo tearlessGateChooseGridInfo = tearlessGateGridInfo as TearlessGateChooseGridInfo;
			ConfigDataTearlessGateEventInfo chooseEventConf = FlopGameUtils.GetChooseEventConf(tearlessGateChooseGridInfo.EventId, tearlessGateChooseGridInfo.ChosenIdx);
			if (chooseEventConf != null && chooseEventConf.EventType == TearlessGateEventType.TearlessGateEventType_Battle)
			{
				m_sectionId = chooseEventConf.ID;
			}
		}
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new TearlessGateBattleFinishNetTask(new Grid2D(m_posX, m_posY), m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		TearlessGateBattleStartNetTask tearlessGateBattleStartNetTask = new TearlessGateBattleStartNetTask(new Grid2D(m_posX, m_posY), itemIdList, m_index);
		tearlessGateBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		tearlessGateBattleStartNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		TearlessGateBattleStartNetTask tearlessGateBattleStartNetTask = p1 as TearlessGateBattleStartNetTask;
		HandleRestartBattleNetTask(tearlessGateBattleStartNetTask.IsNetworkError, tearlessGateBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_sectionId);
	}
}
