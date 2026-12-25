using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainUITest : MonoBehaviour
{
	[Header("公会战GM方式")]
	public GMGuildBattleStageMode m_mode = GMGuildBattleStageMode.ServerTimeGM;

	[Header("公会战阶段")]
	public GuildBattleStage m_stage;

	[Header("最大分数")]
	public int m_maxScore = 1000;

	[Header("各个公会分数")]
	public int[] m_guildScores = new int[5];

	[Header("同一列时战车之间上下距离")]
	public int m_guildYSpace = 170;

	[Header("战车向右可移动距离")]
	public int m_maxBoundWidth = 3200;

	[Header("战车随机浮动距离")]
	public int m_randomHalf = 15;

	[Header("0分时位置x值")]
	public int m_leftPosx = 445;

	[Header("重叠分数阈值")]
	public int m_overlapDistance = 500;

	[Header("输入百分比测试scroll位置")]
	public float m_normalPos;

	public bool m_isApply;

	public bool m_isChairman = true;

	public void Refresh()
	{
		if (UIManager.Instance.FindUITaskWithName(GuildBattleMainUITask.m_taskName) is GuildBattleMainUITask guildBattleMainUITask)
		{
			guildBattleMainUITask.UpdateUIFromPipelineStart();
		}
	}

	public void TestNormalPos()
	{
		if (UIManager.Instance.FindUITaskWithName(GuildBattleMainUITask.m_taskName) is GuildBattleMainUITask guildBattleMainUITask)
		{
			guildBattleMainUITask.m_mainCtrl.m_battleGroupCtrl.m_scroll.horizontalNormalizedPosition = m_normalPos;
		}
	}

	public void ChangeStage(GuildBattleStage p1)
	{
		m_stage = p1;
		Refresh();
	}

	public void ChangeApply(bool p1)
	{
		m_isApply = p1;
	}
}
