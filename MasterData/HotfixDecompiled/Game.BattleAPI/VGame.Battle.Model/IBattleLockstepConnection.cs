namespace VGame.Battle.Model
{
	public interface IBattleLockstepConnection
	{
		bool IsTimeout { get; }

		void Update();

		int Receive(out List<SyncFrame> frames);

		void Send(short vkey, int clientFrameId, int[] args);

		void Send(short vkey, int clientFrameId, int arg);

		void Ping(int frame);

		void CheckReconnecting();

		void RoundBegin();

		void Close();
	}
}
