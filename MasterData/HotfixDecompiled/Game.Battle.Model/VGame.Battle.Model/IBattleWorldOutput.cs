namespace VGame.Battle.Model
{
	public interface IBattleWorldOutput : IBattleScenePresentationOutput
	{
		Scene Scene { get; }

		void BlockPresentation(IBattlePresentationBlock block);

		void RequestForceExit(Action<Scene> notify);

		void Commit();

		void CommitOutsideLogic();

		void CommitAndPresent();

		void MarkTeamDataChanged(int teamId);
	}
}
