namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationStoryComponent : Entity, IAwake, IReset, IDestroy
	{
		public Dictionary<Type, ICultivationStoryPlayer> StoryPlayers;

		public IndexedList<CultivationStageLogicStoryData> StageLogics;

		public IndexedList<CultivationNightInviteLogicStoryData> NightInviteLogics;

		public IndexedList<CultivationBubbleLogicStoryData> BubbleLogics;

		public IndexedList<CultivationOptionalLogicStoryData> OptionalLogics;

		public CultivationStoryPlaybackGate PlaybackGate;

		public bool ForceNextStage;
	}
}
