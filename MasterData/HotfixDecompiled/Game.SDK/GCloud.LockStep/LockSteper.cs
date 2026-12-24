namespace GCloud.LockStep
{
	public abstract class LockSteper : ApolloObject
	{
		private static LockSteper instance;

		public abstract uint PlayerID { get; }

		public abstract bool HasLogined { get; }

		public abstract bool HasStarted { get; }

		public static LockSteper Instance
		{
			get
			{
				if (instance == null)
				{
					instance = Assembly.GetExecutingAssembly().CreateInstance("GCloud.LockStep.LockStepImpl") as LockSteper;
					_ = instance;
				}
				return instance;
			}
		}

		public abstract event StateChangedEventHandler StateChangedEvent;

		public abstract event BroadcastEventHandler BroadcastEvent;

		public abstract LockStepStatus GetStatus();

		public abstract bool Initialize(LockStepInitializeInfo initInfo);

		public abstract void Login(byte[] accessInfo, LoginEventHandler callback);

		public abstract void Logout(LogoutEventHandler callback);

		public abstract void Ready(ReadyEventHandler callback);

		public abstract bool ReconnectManually();

		public abstract bool Input(byte[] data, bool rawUdp = true, LockStepInputFlag flag = LockStepInputFlag.None);

		public abstract bool Input(byte[] data, int len, bool rawUdp = true, LockStepInputFlag flag = LockStepInputFlag.None);

		public abstract FrameInfo PopFrame();

		public abstract bool ReadFrame(FrameInfo frame);

		public abstract bool SendBroadcast(byte[] data, int len = -1, bool rawUdp = true, LockStepBroadcastFlag flag = LockStepBroadcastFlag.None);

		public abstract int GetCurrentMaxFrameId();

		public abstract uint GetLastInputSeqId();

		public abstract void SetStartFrame(int frameId);

		public abstract void GetSpeed(ref int udp, ref int tcp);

		public abstract bool SetUserData(string key, string value);

		public abstract void NotifyLoadingBegin();

		public abstract void NotifyLoadingEnd();

		public abstract void GetFlowStat(ref uint incomingBytes, ref uint outgoingBytes);

		public abstract void EnableMesh(bool enabled);

		public abstract void SetCommonConfig(string config);

		public abstract int GetNetworkStat(string key);
	}
}
