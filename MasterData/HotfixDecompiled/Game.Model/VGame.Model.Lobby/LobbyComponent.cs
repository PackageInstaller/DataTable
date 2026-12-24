namespace VGame.Model.Lobby
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Lobby)]
	public class LobbyComponent : Entity, IAwake, IReset
	{
		public const string Module = "Lobby";

		public List<int> LastUsedCharacters = new List<int>();

		public ETTask FirstDisplayTask;

		public HashSet<int> FirstDisplayStoryIDs = new HashSet<int>();

		public Dictionary<int, BitArray> ActivityPerformanceFlags = new Dictionary<int, BitArray>();

		public List<CBannerConfig> Banners = new List<CBannerConfig>();

		public List<CBannerConfig> VisibleBanners = new List<CBannerConfig>();

		public bool BannerRequested;
	}
}
