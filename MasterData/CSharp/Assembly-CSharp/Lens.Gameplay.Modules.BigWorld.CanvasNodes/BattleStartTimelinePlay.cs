using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("播放进战怪物组timeline[timeline已修改为战斗前 并且使用story播放]")]
[Name("进入战斗播放怪物组timeline", 0)]
public class BattleStartTimelinePlay : ActionTask
{
	[Name("是否存在进战timeline", 0)]
	[BlackboardOnly]
	public BBParameter<bool> existEnterTimeline;

	private EntityHandle m_battleFieldEntity;

	private List<string> m_groupTimelines = new List<string>(8);

	private int m_timeCount;

	protected override string info => "进入战斗播放怪物组timeline";

	protected override void OnExecute()
	{
		m_timeCount = 0;
		m_battleFieldEntity = ownerSystem.entity;
		if (!existEnterTimeline.value)
		{
			EndAction();
		}
		else
		{
			LoadTimeline();
		}
	}

	private void LoadTimeline()
	{
		m_groupTimelines.Clear();
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		for (int i = 0; i < nowBattleInfoList.Count; i++)
		{
			TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(nowBattleInfoList.get_Item(i).enemyGroup.GroupID);
		}
		m_timeCount = m_groupTimelines.Count;
		m_battleFieldEntity.GetEntity<BattleFieldEntity>().data.EnterTimelinePlaying(timelinePlaying: true);
		m_battleFieldEntity.GetEntity<BattleFieldEntity>().GetObjectPreload().ExtendLoadTimeline(m_groupTimelines, OnTimelineLoadCallBack);
	}

	private void OnTimelineLoadCallBack()
	{
		for (int i = 0; i < m_groupTimelines.Count; i++)
		{
			m_battleFieldEntity.GetEntity<BattleFieldEntity>().performance.PlayTimeline(m_groupTimelines.get_Item(i), m_battleFieldEntity.GetEntity<BattleFieldEntity>().data, OnPerformanceStartCallBack);
		}
	}

	private void OnPerformanceStartCallBack()
	{
		m_timeCount--;
		if (m_timeCount <= 0)
		{
			m_battleFieldEntity.GetEntity<BattleFieldEntity>().data.EnterTimelinePlaying(timelinePlaying: false);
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
