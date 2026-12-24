namespace VGame.Model
{
	[ComponentOf(typeof(Scene))]
	public class PlayerComponent : Entity, IAwake
	{
		public int AccountLevel;

		public cfg.ip_character.IPCharacterEnum AccountOwner;

		public int CurLevelExp;

		public int CurLevelMaxExp;

		public EnumZoneLoginType LoginType;

		public List<CActivityInfo> VtuberChallengeBatchList = new List<CActivityInfo>();

		public bool bFromLogin { get; set; }

		public long MyId { get; set; }

		public string Name { get; set; }

		public string OpenID { get; set; }

		public ulong GID { get; set; }

		public string QQPayToken { get; set; }

		public EnumGenderType Gender { get; set; }

		public PlayerPhysicalInfo PlayerPhysicalInfo { get; set; }

		public int RegistDatetime { get; set; }

		public bool HasDailyClearCfg { get; set; }

		public int DailyClearHour { get; set; }

		public int DailyClearMin { get; set; }
	}
}
