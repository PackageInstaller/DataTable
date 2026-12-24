namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationScriptComponent : Entity, IAwake, IReset
	{
		public int StartCount;

		public int ScheduleRegionID;

		public EBattleIntelType PreviousEnemyInfoUnlockStatus;

		public Dictionary<int, int> CharacterIPIndexMap;

		public Dictionary<int, int> CharacterPositionIndexMap;

		public Dictionary<int, int> CharacterStoryIDIndexMap;

		public List<CultivationCharacterData> Characters;

		public CultivationInquiryInfo InquiryInfo;

		public int WinningPoints;

		public int WinningPointsThreshold;

		public CultivationDungeonBoardData DungeonBoard;
	}
}
