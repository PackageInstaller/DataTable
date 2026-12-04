namespace IQIGame.Onigao.GamePlay;

public class EntityShowConditionData
{
	[ListViewField(true, "任务")]
	[CfgIdSelector("Quest", null)]
	public int questCid;

	[ListViewField(true, "任务状态")]
	public EntityShowCondQuestState questState;
}
