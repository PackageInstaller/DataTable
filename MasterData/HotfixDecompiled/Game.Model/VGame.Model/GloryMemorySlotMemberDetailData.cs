namespace VGame.Model
{
	public class GloryMemorySlotMemberDetailData
	{
		public int IpId;

		public int Pressure;

		public int OverPressureTimes;

		public int StarLevel;

		public int ShowPos;

		public bool IsLeader;

		public bool IsChampionColor;

		public int FormInTeam;

		public int LikeToOwner;

		public int FavorLevel;

		public int Vtype;

		public int BattleSkillId;

		public int BattleSkillType;

		public int DancePerformance;

		public Dictionary<int, int> AttrList;

		public Dictionary<int, int> SpecialList;

		public List<GloryMemoryCharacterLikeData> LikeToCharacterList;
	}
}
