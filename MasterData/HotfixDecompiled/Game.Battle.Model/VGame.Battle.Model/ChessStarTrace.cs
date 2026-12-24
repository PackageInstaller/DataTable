namespace VGame.Battle.Model
{
	public sealed class ChessStarTrace
	{
		public int ChessID;

		public Vector2_Int Position;

		public int BaseStar;

		public int FinalStar;

		public int MaxStar;

		public List<StarSourceContribution> Sources = new List<StarSourceContribution>();
	}
}
