namespace VGame.YIUI.DungeonPrep
{
	public sealed class GrandSlamStageResult
	{
		public EGrandSlamStageType Type;

		public cfg.ip_character.IPCharacterEnum SoloIP;

		public List<cfg.ip_character.IPCharacterEnum> TeamMembers;

		public int TeamNameID;

		public bool CardsSameLeader;

		public cfg.ip_character.IPCharacterEnum CardLeader;

		public bool TeamLeaderMatches;

		public cfg.ip_character.IPCharacterEnum TeamLeader;

		public bool TeamLeaderHasStage;
	}
}
