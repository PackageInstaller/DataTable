using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("战斗胜利怪物组timeline")]
[Name("战斗胜利怪物组timeline", 0)]
public class BattleEndTimelinePlay : ActionTask
{
	private EntityHandle m_battleFieldEntity;

	private List<string> m_groupTimelines = new List<string>(8);

	private int m_timeCount;

	protected override string info => "战斗胜利怪物组timeline";

	protected override void OnExecute()
	{
		m_timeCount = 0;
		m_battleFieldEntity = ownerSystem.entity;
		LoadTimeline();
	}

	private void LoadTimeline()
	{
		m_groupTimelines.Clear();
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		for (int i = 0; i < nowBattleInfoList.Count; i++)
		{
			EnemyGroupUnit enemyGroup = nowBattleInfoList.get_Item(i).enemyGroup;
			if (AzurWorld.EnemyGroupMgr.GetBattleEndTimeline(enemyGroup, out var battleEndTimeline))
			{
				m_groupTimelines.Add(battleEndTimeline);
			}
		}
		m_timeCount = m_groupTimelines.Count;
		(m_battleFieldEntity.entity as BattleFieldEntity).performance.TmpPauseInput(pause: true);
		(m_battleFieldEntity.entity as BattleFieldEntity).GetObjectPreload().ExtendLoadTimeline(m_groupTimelines, OnTimelineLoadCallBack);
	}

	private void OnTimelineLoadCallBack()
	{
		(m_battleFieldEntity.entity as BattleFieldEntity).performance.TmpPauseInput(pause: false);
		if (m_timeCount == 0)
		{
			EndAction();
			return;
		}
		for (int i = 0; i < m_groupTimelines.Count; i++)
		{
			(m_battleFieldEntity.entity as BattleFieldEntity).performance.PlayTimeline(m_groupTimelines.get_Item(i), m_battleFieldEntity.entity.data as BattleFieldData, OnPerformanceStartCallBack);
		}
	}

	private void OnPerformanceStartCallBack()
	{
		m_timeCount--;
		if (m_timeCount <= 0)
		{
			EndAction();
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
