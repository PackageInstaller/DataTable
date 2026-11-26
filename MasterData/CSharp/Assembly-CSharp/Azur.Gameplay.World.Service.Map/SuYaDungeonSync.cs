using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public class SuYaDungeonSync : SyncData
{
	public bool entryOpen { get; set; }

	public long boxStartTime { get; set; }

	public int boxId { get; set; }

	public override void ParseExpand(WorldObj.ExpandData expandData)
	{
		WorldObj.BattleCampaignEntry battleEntry = expandData.battleEntry;
		entryOpen = battleEntry.open;
		if (battleEntry.box != null)
		{
			WorldObj.BattleCampaignEntry.Box box = battleEntry.box;
			boxId = (int)box.boxId;
			boxStartTime = box.startTime;
		}
	}
}
