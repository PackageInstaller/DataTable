namespace VGame.Model
{
	public class PVPCharacterSelectComponent : Entity, IAwake
	{
		public List<PVPCharacterSelectSlotData> SelectedSlots { get; set; }

		public int CurrentSlotIndex { get; set; }

		public int TotalSlots { get; set; }

		public int PendingIpId { get; set; }

		public int PendingVtypeId { get; set; }

		public int PendingStyleId { get; set; }

		public List<int> PendingInitialCardIds { get; set; }

		public bool IsWaitingServerResponse { get; set; }

		public long SelectStartTime { get; set; }

		public int SelectTimeout { get; set; }
	}
}
