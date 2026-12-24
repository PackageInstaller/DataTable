namespace FrameSync.Network.FSP.Client
{
	public class FSPManager : ILogTag
	{
		private FSPGameState m_GameState;

		private FSPClient m_Client;

		private FSPFrameController m_FrameCtrl;

		private DictionarySafe<int, SyncFrame> m_FrameBuffer;

		private bool m_IsRunning = false;

		private bool m_NextFrameGameEnd = false;

		private float m_LastPingTime = 0f;

		private int m_CurrentFrameIndex = 0;

		private int m_ClientLockedFrame = 0;

		private FSPFrameListener m_FrameListener;

		private FSPLocalPerformFrameListener m_LocalPerformFrameListener;

		private FSPLocalPerformInputListener m_LocalPerformInputListener;

		private FSPClient.UDPCustomListener m_UDPCustomListener;

		private int m_MinePlayerId = 0;

		private SyncFrame m_NextLocalFrame;

		private int m_LocalSimuDelayMax = 0;

		private int m_LocalSimuDelayCount = 0;

		private int m_PingValueAvg;

		private int m_PingValueNow;

		private List<int> m_ListPingValues = new List<int>();

		private SyncFrame m_FirstHashErrorFrame = null;

		public Signal<int, int> onLoadStart = new Signal<int, int>();

		public Signal<float, int> onLoadProgress = new Signal<float, int>();

		public Signal<int> onControlStart = new Signal<int>();

		public Signal<int, int, int> onPing = new Signal<int, int, int>();

		public Signal<int> onFirstHashError = new Signal<int>();

		public Signal<int> onRoundBegin = new Signal<int>();

		public Signal<int> onRoundEnd = new Signal<int>();

		public Signal<int> onGameEnd = new Signal<int>();

		public Signal<int, int> onGameBreak = new Signal<int, int>();

		public string LOG_TAG { get; private set; }

		public FSPGameState GameState => m_GameState;

		public FSPParam param { get; private set; }

		public int CurrentFrameIndex => m_CurrentFrameIndex;

		public bool HasHashError => m_FirstHashErrorFrame != null;

		public FSPFrameController FrameController => m_FrameCtrl;

		public bool UseLocalSimu => param.useLocalSimu;

		public void Start(FSPParam param, int playerId)
		{
			this.Log();
			this.param = param;
			m_MinePlayerId = playerId;
			LOG_TAG = "FSPManager[" + playerId + "]";
			if (!this.param.useLocalSimu)
			{
				m_ClientLockedFrame = this.param.clientFrameRateMultiple - 1;
				m_Client = new FSPClient();
				m_Client.SetSessionId((ushort)param.sid);
				m_Client.SetFSPAuthInfo((short)param.authId);
				m_Client.Connect(param.host, param.port);
				m_Client.SetUDPCustomListener(m_UDPCustomListener);
			}
			else
			{
				m_ClientLockedFrame = param.maxFrameId;
			}
			m_FrameCtrl = new FSPFrameController();
			m_FrameCtrl.Start(param);
			m_FrameBuffer = new DictionarySafe<int, SyncFrame>();
			m_IsRunning = true;
			m_CurrentFrameIndex = 0;
			m_GameState = FSPGameState.Create;
			m_NextFrameGameEnd = false;
			m_FirstHashErrorFrame = null;
		}

		public void Stop()
		{
			this.Log();
			m_GameState = FSPGameState.None;
			if (m_Client != null)
			{
				m_Client.Close();
				m_Client = null;
			}
			if (m_FrameCtrl != null)
			{
				m_FrameCtrl.Close();
				m_FrameCtrl = null;
			}
			m_FrameListener = null;
			m_FrameBuffer.Clear();
			m_IsRunning = false;
			m_NextFrameGameEnd = false;
			m_UDPCustomListener = null;
			onLoadStart.RemoveAllListeners();
			onLoadProgress.RemoveAllListeners();
			onControlStart.RemoveAllListeners();
			onRoundBegin.RemoveAllListeners();
			onRoundEnd.RemoveAllListeners();
			onGameEnd.RemoveAllListeners();
			onPing.RemoveAllListeners();
			onFirstHashError.RemoveAllListeners();
		}

		public void SetFrameListener(FSPFrameListener listener)
		{
			m_FrameListener = listener;
		}

		public void SetCustomListener(FSPClient.UDPCustomListener listener)
		{
			m_UDPCustomListener = listener;
			if (m_Client != null)
			{
				m_Client.SetUDPCustomListener(listener);
			}
		}

		public void SetLocalPerformListener(FSPLocalPerformFrameListener frameListener, FSPLocalPerformInputListener inputListener)
		{
			m_LocalPerformFrameListener = frameListener;
			m_LocalPerformInputListener = inputListener;
		}

		public void EnterFrame()
		{
			if (!m_IsRunning)
			{
				return;
			}
			if (m_NextFrameGameEnd)
			{
				m_NextFrameGameEnd = false;
				onGameEnd.Invoke(0);
				return;
			}
			if (!param.useLocalSimu)
			{
				m_Client.Tick();
				int num = m_Client.ReceiveFSP(out var listFrames);
				if (num > 0)
				{
					for (int i = 0; i < listFrames.Count; i++)
					{
						SyncFrame frame = listFrames[i];
						AddServerFrame(frame);
					}
				}
				for (int num2 = m_FrameCtrl.GetFrameSpeed(m_CurrentFrameIndex); num2 > 0; num2--)
				{
					if (m_CurrentFrameIndex < m_ClientLockedFrame)
					{
						m_CurrentFrameIndex++;
						SyncFrame frame2 = m_FrameBuffer[m_CurrentFrameIndex];
						ExecuteFrame(m_CurrentFrameIndex, frame2);
					}
				}
			}
			else
			{
				if (m_LocalSimuDelayCount <= 0)
				{
					m_LocalSimuDelayCount = m_LocalSimuDelayMax;
					if (m_ClientLockedFrame == 0 || m_CurrentFrameIndex < m_ClientLockedFrame)
					{
						m_CurrentFrameIndex++;
						SyncFrame frame3 = m_FrameBuffer[m_CurrentFrameIndex];
						ExecuteFrame(m_CurrentFrameIndex, frame3);
					}
				}
				m_LocalSimuDelayCount--;
			}
			if (m_LocalPerformFrameListener != null)
			{
				m_LocalPerformFrameListener();
			}
			if (FrameSyncTime.GetTimeSinceStartup() - m_LastPingTime > 2f)
			{
				SendPing();
			}
		}

		private void ExecuteFrame(int frameId, SyncFrame frame)
		{
			if (NetDebuger.EnableProfiler)
			{
			}
			if (frame != null && frame.cmdList != null)
			{
				for (int i = 0; i < frame.cmdList.Count; i++)
				{
					SyncCmd syncCmd = frame.cmdList[i];
					switch (syncCmd.vkey)
					{
					case 400:
						OnLoadStart(syncCmd);
						break;
					case 401:
						OnLoadProgress(syncCmd);
						break;
					case 402:
						OnRoundBegin(syncCmd);
						break;
					case 407:
						OnControlStart(syncCmd);
						break;
					case 403:
						OnRoundEnd(syncCmd);
						break;
					case 404:
						OnGameEnd(syncCmd);
						break;
					case 420:
						OnGameBreak(syncCmd);
						break;
					case 499:
						OnPing(syncCmd);
						break;
					}
				}
			}
			if (m_FrameListener != null)
			{
				m_FrameListener(frameId, frame);
			}
		}

		public bool IsFlowControlVKey(int vkey)
		{
			switch (vkey)
			{
			case 400:
			case 401:
			case 402:
			case 403:
			case 404:
			case 407:
			case 420:
			case 497:
			case 499:
				return true;
			default:
				return false;
			}
		}

		public void SendPing()
		{
			m_LastPingTime = FrameSyncTime.GetTimeSinceStartup();
			int count = m_ListPingValues.Count;
			int item = (int)(FrameSyncTime.GetTimeSinceStartup() * 1000f);
			m_ListPingValues.Add(item);
			SendFSP(499, (short)count, (short)((m_Client != null) ? m_Client.Ping : 0));
		}

		private void OnPing(SyncCmd cmd)
		{
			if (cmd.playerId == m_MinePlayerId)
			{
				int num = cmd.args[0];
				if (num >= 0 && num < m_ListPingValues.Count)
				{
					int num2 = 0;
					num2 = m_ListPingValues[num];
					int num3 = (int)(FrameSyncTime.GetTimeSinceStartup() * 1000f);
					int num4 = num3 - num2;
					m_ListPingValues[num] = num4;
					m_PingValueNow = num4;
					onPing.Invoke(cmd.playerId, (m_Client != null) ? m_Client.Ping : 0, m_PingValueNow);
				}
				else
				{
					this.LogError("pingIndex:{0}, totalCnt:{1}", num, m_ListPingValues.Count);
				}
			}
			else if (cmd.args.Length > 1)
			{
				onPing.Invoke(cmd.playerId, cmd.args[1], 0);
			}
			else
			{
				this.LogError("不可能出现的错误: cmd.args.Count = {0}", cmd.args.Length);
			}
		}

		public void SendGameBegin()
		{
			this.Log();
			if (!param.useLocalSimu)
			{
				m_Client.VerifyAuth();
			}
			m_GameState = FSPGameState.GameBegin;
		}

		public void SendGameBreak()
		{
			this.Log();
			SendFSP(420, new int[1]);
		}

		private void OnGameBreak(SyncCmd cmd)
		{
			this.Log();
			onGameBreak.Invoke(cmd.arg, cmd.playerId);
		}

		public void SendLoadStart()
		{
			this.Log();
			SendFSP(400, new int[1]);
		}

		private void OnLoadStart(SyncCmd cmd)
		{
			if (m_GameState == FSPGameState.GameBegin)
			{
				this.Log("playerId:{0}", cmd.playerId);
				onLoadStart.Invoke(cmd.arg, cmd.playerId);
			}
			else
			{
				this.LogWarning("该状态下，不应该收到OnLoadStart！m_GameState:{0}, playerId:{1}", m_GameState, cmd.playerId);
			}
		}

		public void SendLoadProgress(float progress)
		{
			SendFSP(401, (short)(progress * 1000f));
		}

		private void OnLoadProgress(SyncCmd cmd)
		{
			onLoadProgress.Invoke((float)cmd.arg / 1000f, cmd.playerId);
		}

		public void SendRoundBegin(int roundIndex)
		{
			this.Log();
			SendFSP(402, (short)roundIndex);
		}

		private void OnRoundBegin(SyncCmd cmd)
		{
			if (m_GameState == FSPGameState.RoundBegin || m_GameState == FSPGameState.ControlStart)
			{
				this.LogWarning("重复收到OnRoundBegin，m_GameState:{0}, m_CurrentFrameIndex:{1}", m_GameState, m_CurrentFrameIndex);
				return;
			}
			this.Log("cmd.arg:{0}", cmd.arg);
			m_GameState = FSPGameState.RoundBegin;
			m_CurrentFrameIndex = 0;
			if (!param.useLocalSimu)
			{
				m_ClientLockedFrame = param.clientFrameRateMultiple - 1;
			}
			else
			{
				m_ClientLockedFrame = param.maxFrameId;
			}
			m_FrameBuffer.Clear();
			onRoundBegin.Invoke(cmd.arg);
		}

		public void SendControlStart()
		{
			this.Log();
			SendFSP(407, new int[1]);
		}

		private void OnControlStart(SyncCmd cmd)
		{
			if (m_GameState == FSPGameState.ControlStart)
			{
				this.LogWarning("重复收到OnControlStart， m_GameState:{0}, m_CurrentFrameIndex:{1}", m_GameState, m_CurrentFrameIndex);
			}
			else
			{
				this.Log("cmd.arg:{0}", cmd.arg);
				m_GameState = FSPGameState.ControlStart;
				onControlStart.Invoke(cmd.arg);
			}
		}

		public void SendRoundEnd(int winnerGroupId)
		{
			this.Log("winnerGroupId:{0}", winnerGroupId);
			SendFSP(403, (short)winnerGroupId);
		}

		private void OnRoundEnd(SyncCmd cmd)
		{
			if (m_GameState == FSPGameState.RoundEnd)
			{
				this.LogWarning("重复收到OnRoundEnd， m_GameState:{0}, m_CurrentFrameIndex:{1}", m_GameState, m_CurrentFrameIndex);
			}
			else
			{
				this.Log("cmd.arg:{0}", cmd.arg);
				m_GameState = FSPGameState.RoundEnd;
				onRoundEnd.Invoke(cmd.arg);
			}
		}

		public void SendGameEnd()
		{
			this.Log();
			SendFSP(404, new int[1]);
		}

		private void OnGameEnd(SyncCmd cmd)
		{
			if (m_GameState == FSPGameState.GameEnd)
			{
				this.LogWarning("重复收到OnGameEnd， m_GameState:{0}, m_CurrentFrameIndex:{1}", m_GameState, m_CurrentFrameIndex);
			}
			else
			{
				this.Log("cmd.arg:{0}", cmd.arg);
				m_GameState = FSPGameState.GameEnd;
				m_NextFrameGameEnd = true;
			}
		}

		private void AddServerFrame(SyncFrame frame)
		{
			if (NetDebuger.EnableProfiler)
			{
				Debuger.Log(LOG_TAG, "AddServerFrame() " + frame.frameId);
			}
			if (frame.frameId <= 0)
			{
				ExecuteFrame(frame.frameId, frame);
				return;
			}
			frame.frameId *= param.clientFrameRateMultiple;
			m_ClientLockedFrame = frame.frameId + param.clientFrameRateMultiple - 1;
			if (frame.frameId == 65535)
			{
				this.LogError("FrameId已经达到UShort的最大值了:{0}", frame.frameId);
			}
			m_FrameBuffer.Add(frame.frameId, frame);
			m_FrameCtrl.AddFrameId(frame.frameId);
		}

		public void SendFSP(int vkey, params int[] args)
		{
			if (m_IsRunning)
			{
				if (m_LocalPerformInputListener != null)
				{
					m_LocalPerformInputListener(vkey, args);
				}
				if (!param.useLocalSimu)
				{
					m_Client.SendFSP((short)m_CurrentFrameIndex, (short)vkey, args);
				}
				else
				{
					SendFSPLocal(vkey, args);
				}
			}
		}

		public void SendCustom(byte[] bytes, int len)
		{
			if (m_IsRunning)
			{
				m_Client.SendCustom(bytes, len);
			}
		}

		private void SendFSPLocal(int vkey, int[] args)
		{
			int num = m_CurrentFrameIndex + 1;
			if (m_NextLocalFrame == null || m_NextLocalFrame.frameId != num)
			{
				m_NextLocalFrame = new SyncFrame();
				m_NextLocalFrame.frameId = num;
				m_NextLocalFrame.cmdList = new List<SyncCmd>();
				m_FrameBuffer.Add(m_NextLocalFrame.frameId, m_NextLocalFrame);
			}
			SyncCmd syncCmd = new SyncCmd();
			syncCmd.playerId = m_MinePlayerId;
			syncCmd.vkey = vkey;
			syncCmd.args = args;
			m_NextLocalFrame.cmdList.Add(syncCmd);
		}

		public string ToDebugString()
		{
			string text = "";
			if (m_FrameCtrl != null)
			{
				text = text + "NewestFrameId:" + m_FrameCtrl.NewestFrameId + "; ";
				text = text + "PlayedFrameId:" + m_CurrentFrameIndex + "; ";
				text = text + "IsInBuffing:" + m_FrameCtrl.IsInBuffing + "; ";
				text = text + "IsInSpeedUp:" + m_FrameCtrl.IsInSpeedUp + "; ";
			}
			return text;
		}
	}
}
