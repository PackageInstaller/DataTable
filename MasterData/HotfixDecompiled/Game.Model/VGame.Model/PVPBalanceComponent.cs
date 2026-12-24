namespace VGame.Model
{
	[ComponentOf(typeof(PVPArenaComponent))]
	public class PVPBalanceComponent : Entity, IAwake, IDestroy
	{
		public EBalancePhase CurrentPhase;

		public List<PVPIPCharacterData> IPCharacters;

		public List<PVPIPCharacterData> RandomCharacters;

		public List<PVPRandomCoreBoxOption> RandomCoreBoxOptions;

		public int SelectedCharacterId;

		public int SelectedStyleId;

		public List<int> InitialCardIds;

		public List<PVPCharacterSelectSlotData> SelectedSlots;

		public int CurrentSelectSlotIndex;

		public long Points;

		public long AddPoints;

		public long Fans;

		public long AddFans;

		public bool NeedSelectCard;

		public bool IsSelecting;

		public bool NeedNewHero;

		public int TicketItemId { get; set; }

		public int TicketConsumeCount { get; set; }

		public PVPArenaRewardData EnterReward { get; set; }

		public PVPArenaRewardData SettleReward { get; set; }
	}
}
