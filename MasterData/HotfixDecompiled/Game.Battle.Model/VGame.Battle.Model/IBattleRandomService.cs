namespace VGame.Battle.Model
{
	public interface IBattleRandomService
	{
		int Range(int minimum, int maximum);

		FP Range(FP minimum, FP maximum);

		FP NextFP();

		FP RandBetween(FP minimum, FP maximum);

		int Choose(int maximum);

		void ResetSeed(int seed);
	}
}
