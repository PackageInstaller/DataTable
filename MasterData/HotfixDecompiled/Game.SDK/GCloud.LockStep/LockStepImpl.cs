namespace GCloud.LockStep
{
	public class LockStepImpl : LockSteper, ILockStep
	{
		private LockStepInitializeInfo initInfo;

		private IBufferStrategy bufferStrategy;

		private byte[] recvBuffer;

		private ApolloBufferReader reader;

		private bool hasReady;

		private LoginEventHandler loginEventHandler;

		private LogoutEventHandler logoutEventHandler;

		private ReadyEventHandler readyEventHandler;

		public override uint PlayerID => gcloud_lockstep_get_playerID();

		public override bool HasLogined => gcloud_lockstep_has_logined();

		public override bool HasStarted => gcloud_lockstep_has_started();

		public override event StateChangedEventHandler StateChangedEvent;

		public override event BroadcastEventHandler BroadcastEvent;

		public override LockStepStatus GetStatus()
		{
			return gcloud_lockstep_get_status();
		}

		public override bool Initialize(LockStepInitializeInfo initInfo)
		{
			Initialize(reflectible: false, acceptMonoBehaviour: true);
			return Initialize(initInfo, null);
		}

		public bool Initialize(LockStepInitializeInfo initInfo, IBufferStrategy bufferStrategy)
		{
			_ = IGCloud.Instance;
			if (initInfo != null)
			{
				this.initInfo = initInfo;
				if (initInfo.Encode(out var buffer) && buffer != null)
				{
					if (!gcloud_lockstep_init(buffer, buffer.Length))
					{
						return false;
					}
					if (bufferStrategy != null)
					{
						this.bufferStrategy = bufferStrategy;
					}
					else
					{
						this.bufferStrategy = new DefaultBufferStrategy();
					}
					if (this.bufferStrategy != null)
					{
						this.bufferStrategy.Steper = this;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public override void Login(byte[] accessInfo, LoginEventHandler callback)
		{
			loginEventHandler = callback;
			gcloud_lockstep_login(accessInfo, accessInfo?.Length ?? 0);
		}

		public override void Logout(LogoutEventHandler callback)
		{
			logoutEventHandler = callback;
			gcloud_lockstep_logout();
		}

		public override bool SendBroadcast(byte[] data, int len = -1, bool rawUdp = true, LockStepBroadcastFlag flag = LockStepBroadcastFlag.None)
		{
			if (len == -1)
			{
				len = data?.Length ?? 0;
			}
			return gcloud_lockstep_send_broadcast(data, len, rawUdp, (int)flag);
		}

		public bool SendToServer(byte[] data, int len = -1, bool rawUdp = true)
		{
			if (len == -1)
			{
				len = data?.Length ?? 0;
			}
			return gcloud_lockstep_send_to_server(data, len, rawUdp);
		}

		public override bool Input(byte[] data, bool rawUdp = true, LockStepInputFlag flag = LockStepInputFlag.None)
		{
			return Input(data, -1, rawUdp, flag);
		}

		public override bool Input(byte[] data, int len, bool rawUdp = true, LockStepInputFlag flag = LockStepInputFlag.None)
		{
			if (bufferStrategy != null)
			{
				return bufferStrategy.OnInput(data, len, rawUdp, flag);
			}
			return false;
		}

		public bool Write(byte[] data, int len, bool rawUdp = true, LockStepInputFlag flag = LockStepInputFlag.None)
		{
			if (data != null)
			{
				if (len == -1 || len > data.Length)
				{
					len = data.Length;
				}
				return gcloud_lockstep_input(data, len, rawUdp, (int)flag);
			}
			return false;
		}

		public override FrameInfo PopFrame()
		{
			if (!hasReady)
			{
				return null;
			}
			if (bufferStrategy != null)
			{
				return bufferStrategy.OnPopFrame();
			}
			return null;
		}

		public override bool ReadFrame(FrameInfo frame)
		{
			if (frame == null)
			{
				return false;
			}
			if (recvBuffer == null)
			{
				recvBuffer = new byte[initInfo.MaxBufferSize];
				reader = new ApolloBufferReader(recvBuffer);
			}
			int size = recvBuffer.Length;
			if (gcloud_lockstep_popframe(recvBuffer, ref size))
			{
				reader.ResetPosition();
				if (!frame.Decode(reader))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public override void Ready(ReadyEventHandler callback)
		{
			readyEventHandler = callback;
			hasReady = false;
			gcloud_lockstep_ready();
		}

		public override bool ReconnectManually()
		{
			return gcloud_lockstep_reconnect_manually();
		}

		public void Seek(int start, int count, int frameIntervalMs)
		{
			gcloud_lockstep_seek(start, count, frameIntervalMs);
		}

		protected override void OnUpdate(float deltaTime)
		{
			gcloud_lockstep_update((int)(deltaTime * 10000f));
			if (bufferStrategy != null)
			{
				bufferStrategy.Update();
			}
		}

		public override int GetCurrentMaxFrameId()
		{
			return gcloud_lockstep_get_current_max_frameId();
		}

		public override uint GetLastInputSeqId()
		{
			return gcloud_lockstep_get_last_input_seq_id();
		}

		public override void SetStartFrame(int frameId)
		{
			gcloud_lockstep_set_start_point(frameId);
		}

		public override void GetSpeed(ref int udp, ref int tcp)
		{
			gcloud_lockstep_get_speed(ref udp, ref tcp);
		}

		public override bool SetUserData(string key, string value)
		{
			return gcloud_set_user_data(key, value);
		}

		public override void NotifyLoadingBegin()
		{
			gcloud_notify_loading_begin();
		}

		public override void NotifyLoadingEnd()
		{
			gcloud_notify_loading_end();
		}

		public override void GetFlowStat(ref uint incomingBytes, ref uint outgoingBytes)
		{
			gcloud_lockstep_get_flow_stat(ref incomingBytes, ref outgoingBytes);
		}

		public override void EnableMesh(bool enabled)
		{
			gcloud_lockstep_enable_mesh(enabled);
		}

		public override void SetCommonConfig(string config)
		{
			if (!string.IsNullOrEmpty(config))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(config);
				gcloud_lockstep_setcommonconfig(bytes, bytes?.Length ?? 0);
			}
		}

		public override int GetNetworkStat(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return -1;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(key);
			return gcloud_lockstep_get_network_stat(bytes, bytes?.Length ?? 0);
		}

		private void OnLoginProc(byte[] data)
		{
			if (data != null)
			{
				LockStepResult lockStepResult = new LockStepResult();
				if (lockStepResult.Decode(data) && loginEventHandler != null)
				{
					loginEventHandler(lockStepResult);
				}
			}
		}

		private void OnLogoutProc(byte[] data)
		{
			if (data != null)
			{
				LockStepResult lockStepResult = new LockStepResult();
				if (lockStepResult.Decode(data) && logoutEventHandler != null)
				{
					logoutEventHandler(lockStepResult);
				}
			}
		}

		private void OnReadyProc(byte[] data)
		{
			if (data == null)
			{
				return;
			}
			LockStepResult lockStepResult = new LockStepResult();
			if (lockStepResult.Decode(data))
			{
				if (readyEventHandler != null)
				{
					readyEventHandler(lockStepResult);
				}
				if (lockStepResult.IsSuccess())
				{
					hasReady = true;
				}
			}
		}

		private void OnBroadcastProc(byte[] data)
		{
			if (data != null)
			{
				FrameCollection frameCollection = new FrameCollection();
				if (frameCollection.Decode(data) && BroadcastEvent != null)
				{
					BroadcastEvent(frameCollection);
				}
			}
		}

		private void OnRecvedFrameProc(int numberOfReceivedFrames)
		{
		}

		private void OnStateChangedProc(int state, byte[] data)
		{
			if (data != null)
			{
				LockStepResult lockStepResult = new LockStepResult();
				if (lockStepResult.Decode(data) && StateChangedEvent != null)
				{
					StateChangedEvent((LockStepState)state, lockStepResult);
				}
			}
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_init(byte[] data, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_lockstep_update(int fps);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_lockstep_ready();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_reconnect_manually();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_lockstep_set_start_point(int startPoint);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_lockstep_seek(int start, int count, int frameIntervalMs);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern LockStepStatus gcloud_lockstep_get_status();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_has_started();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_has_logined();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_lockstep_get_current_max_frameId();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern uint gcloud_lockstep_get_last_input_seq_id();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern uint gcloud_lockstep_get_playerID();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_lockstep_getresult(byte[] buf, ref int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_login(byte[] receipt, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_lockstep_logout();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_input(byte[] data, int len, bool rawUdp, int flag);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_send_broadcast(byte[] data, int len, bool rawUdp, int flag);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_send_to_server(byte[] data, int len, bool rawUdp);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool gcloud_lockstep_popframe(byte[] buf, ref int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_lockstep_get_speed(ref int udp, ref int tcp);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool gcloud_set_user_data(string key, string value);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_notify_loading_begin();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_notify_loading_end();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_lockstep_get_flow_stat(ref uint incomingBytes, ref uint outgoingBytes);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void gcloud_lockstep_enable_mesh(bool enabled);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_lockstep_setcommonconfig(byte[] data, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern int gcloud_lockstep_get_network_stat(byte[] data, int size);
	}
}
