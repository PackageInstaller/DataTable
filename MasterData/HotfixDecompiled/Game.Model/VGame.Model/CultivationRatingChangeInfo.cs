namespace VGame.Model
{
	public struct CultivationRatingChangeInfo : ICultivationTeamPropertyChangeInfo
	{
		public int PrevRatingGradeName;

		public int NextRatingGradeName;

		public int PrevRatingGradeLevel;

		public int NextRatingGradeLevel;

		public int PrevRatingScore;

		public int NextRatingScore;
	}
}
