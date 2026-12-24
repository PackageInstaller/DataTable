namespace VGame.YIUI.DungeonPrep
{
	public sealed class RaidChallengeViewOpenArgs
	{
		public int ScriptID;

		public int InitialDifficulty;

		public int TotalRating;

		public bool Editable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public Action<int> OnDifficultyChanged;
	}
}
