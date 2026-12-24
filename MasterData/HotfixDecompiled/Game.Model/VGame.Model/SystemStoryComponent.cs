namespace VGame.Model
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class SystemStoryComponent : Entity, IAwake, IReset
	{
		public const string Module = "SystemStory";

		public List<SystemStoryItem> SystemStoryImmediatelyList = new List<SystemStoryItem>();

		public List<SystemStoryItem> SystemStoryLobbyBeforeList = new List<SystemStoryItem>();

		public List<SystemStoryItem> SystemStoryLobbyAfterList = new List<SystemStoryItem>();

		public List<SystemStoryItem> SystemStoryLoginLobbyBeforeList = new List<SystemStoryItem>();

		public List<SystemStoryItem> SystemStoryLoginLobbyAfterList = new List<SystemStoryItem>();

		public int PlayingLogicId;
	}
}
