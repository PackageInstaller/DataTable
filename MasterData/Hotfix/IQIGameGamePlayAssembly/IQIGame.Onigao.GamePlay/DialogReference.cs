namespace IQIGame.Onigao.GamePlay;

public class DialogReference
{
	[ListViewField(true, "条件")]
	[CfgIdSelector("Condition", null)]
	public int activeCondition;

	[ListViewField(true, "剧情")]
	[CfgIdSelector("StoryDialog", null)]
	public int dialog;
}
