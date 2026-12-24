namespace VGame.Model
{
	public class GloryMemoryTeamBriefData
	{
		public int TeamId;

		public string TeamName;

		public int SlotCount;

		public bool HasTempSlot;

		public int UnlockedSlotCount;

		public List<int> BadgeDisplayList;

		public List<int> BadgeOwnedList;

		public List<GloryMemorySlotBriefData> SlotList;
	}
}
