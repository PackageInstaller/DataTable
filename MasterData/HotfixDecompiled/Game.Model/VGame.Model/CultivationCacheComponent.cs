namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationCacheComponent : Entity, IAwake, IReset
	{
		public const string CultivationMatchTypeChange = "CultivationMatchTypeChange";

		public const string ScheduleDontShowAgainLeaderTip = "dongaili_tempkey";

		public const string ScriptDontShowAgainLeaderTip = "dongaili_key";

		public const string CultivationSkipTwoPopupShown = "CultivationSkipTwoPopupShown";

		public const string SkipUnlockMsgBox = "SkipUnlockMsgBox";

		public const string SkipCleanMsgBox = "SkipCleanMsgBox";

		public HashSet<IStoryTipsData> NotifiedStoryTips;

		public Dictionary<int, List<System.Action>> StashedStoryTips;
	}
}
