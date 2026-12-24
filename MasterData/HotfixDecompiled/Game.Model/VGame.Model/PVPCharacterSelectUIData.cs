namespace VGame.Model
{
	public class PVPCharacterSelectUIData
	{
		public List<PVPIPCharacterData> AvailableCharacters;

		public List<PVPCharacterSelectSlotData> CompletedSlots;

		public int CurrentSlotIndex;

		public int TotalSlots;

		public int RemainRefreshCnt;

		public bool IsWaitingServerResponse;

		public int PendingIpId;

		public int PendingVtypeId;

		public int PendingStyleId;
	}
}
