public class BattleCompleteEventParam : BattleStateEventParam
{
	public bool IsVictory;

	public bool IsForceDestroy;

	public bool IsQuit;

	public bool IsClearClient;

	public float Delay;

	public string StoryTableName = "1";

	public string WinStoryId = "-1";

	public string TargetSceneCmd = string.Empty;

	public string WinTip = string.Empty;

	public bool IsQuitCardGroup;

	public string MapId = string.Empty;
}
