namespace VGame.Battle.Model
{
	public interface IBattleLockstepAdapter
	{
		bool IsFinished { get; }

		int WinnerRoleId { get; }

		void ApplyFrame(SyncFrame frame);

		void Step();
	}
}
