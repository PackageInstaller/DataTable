namespace VGame.Model.Biz.Character
{
	public class IPCharacterData
	{
		public cfg.ip_character.IPCharacterEnum IP;

		public bool Unlocked;

		public int Level;

		public int FavorExp;

		public int FavorExpMax;

		public int FavorLevel;

		public int StoryCharacterID;

		public int BattleCharacterID;

		public bool PendantUnlocked;

		public bool RedPoint;

		public int LeaderStatusID;

		public int InitStatusId;

		public Dictionary<int, int> Attributes;

		public Dictionary<int, int> Specialities;

		public List<StoryCharacterData> StoryCharacters;

		public List<BattleCharacterData> BattleCharacters;

		public long UnlockTime;

		public Dictionary<int, EnumComRewardStatus> FavorRewardStatuses;

		public Dictionary<int, FavorRewardShowData> FavorRewardShows;

		public List<PersonalStoryItemData> PersonalStoryList;

		public bool RPUnlocked;
	}
}
