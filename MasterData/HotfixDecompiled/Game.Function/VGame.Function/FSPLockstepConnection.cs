namespace VGame.Function
{
	public sealed class FSPLockstepConnection : IBattleLockstepConnection
	{
		private readonly FSPComponent fsp;

		public bool IsTimeout => ((FSPComponent)(fsp)).IsTimeout;

		public FSPLockstepConnection(FSPComponent fsp)
		{
			this.fsp = fsp;
		}

		public void Update()
		{
			((FSPComponent)(fsp)).EnterFrame();
		}

		public unsafe int Receive(out List<SyncFrame> frames)
		{
			return ((FSPComponent)(fsp)).ReceiveFSP(out frames);
		}

		public void Send(short vkey, int clientFrameId, int[] args)
		{
			((FSPComponent)(fsp)).SendFSP(((vkey)), (clientFrameId), (args));
		}

		public void Send(short vkey, int clientFrameId, int arg)
		{
			((FSPComponent)(fsp)).SendFSP(((vkey)), (clientFrameId), (arg));
		}

		public void Ping(int frame)
		{
			((FSPComponent)(fsp)).SendFSP((((short)ExprUtility.Multiply((1448188685), (850186495)))), (((FSPComponent)(fsp)).PingData), (frame));
		}

		public void CheckReconnecting()
		{
			((FSPComponent)(fsp)).CheckReconnecting();
		}

		public void RoundBegin()
		{
			((FSPComponent)(fsp)).RoundBegin();
		}

		public void Close()
		{
			((FSPComponent)(fsp)).Close();
		}
	}
}
