namespace VGame.Battle.API
{
	public interface IBattleLockstepLink
	{
		bool Running { get; }

		bool StopRecv { get; }

		bool RoundEnd { get; }

		bool BlankFrameTick { get; }

		bool IsOver { get; }

		void SendSyncHash(int frame, int low, int high);

		void SendBufferingReport(int buffered, int frame);

		void OnRoundBegin(int checkNum);

		void OnBattleEnd();
	}
}
