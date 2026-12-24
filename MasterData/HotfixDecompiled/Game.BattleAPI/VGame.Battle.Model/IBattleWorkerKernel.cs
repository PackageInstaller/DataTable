namespace VGame.Battle.Model
{
	public interface IBattleWorkerKernel : IDisposable
	{
		void Initialize(BattleWorkerRuntimeContext context);

		BattleWorkerStep Execute(in BattleWorkerCommand command);

		void RequestStop();

		void Shutdown();
	}
}
