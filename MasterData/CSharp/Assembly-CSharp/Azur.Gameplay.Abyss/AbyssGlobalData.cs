using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.Abyss;

public struct AbyssGlobalData
{
	public int sceneId;

	public int currentDungeonId;

	public uint totalBattleTime;

	public int levelId;

	public ChallengeTaskStatus task1Status;

	public ChallengeTaskStatus task2Status;

	public ChallengeTaskStatus task3Status;

	public CampaignStatusType settleType;

	public void PopulateGlobalServerData(SCAbyssDungeonInfoSync info)
	{
		sceneId = AzurWorld.Instance.CurWorldId;
		currentDungeonId = (int)info.dungeonId;
		if (info.ShouldSerializeTotalBattleTime())
		{
			totalBattleTime = info.totalBattleTime;
		}
		if (info.ShouldSerializeAbyssLevel())
		{
			levelId = (int)info.abyssLevel;
		}
		if (info.taskTagsLists != null && info.taskTagsLists.Count == 3)
		{
			if (info.taskTagsLists.get_Item(0) != null)
			{
				task1Status = info.taskTagsLists.get_Item(0).status;
			}
			if (info.taskTagsLists.get_Item(1) != null)
			{
				task2Status = info.taskTagsLists.get_Item(1).status;
			}
			if (info.taskTagsLists.get_Item(2) != null)
			{
				task3Status = info.taskTagsLists.get_Item(2).status;
			}
		}
	}
}
