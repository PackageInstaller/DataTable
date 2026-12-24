namespace FrameSync.Network.FSP.Server
{
	public class FSPGameLogic : ILogTag
	{
		public enum EGameResult
		{
			EGR_WIN,
			EGR_DEUCE,
			EGR_LOSE,
			EGR_WIN_PERFECT
		}

		public enum EGameState
		{
			EGS_None,
			EGS_Create,
			EGS_GameBegin,
			EGS_RoundBegin,
			EGS_ControlStart,
			EGS_RoundEnd,
			EGS_GameEnd
		}

		public enum EGameResultReason
		{
			EGRR_Normal,
			EGRR_OneLose,
			EGRR_AllLost,
			EGRR_AbnormalExit,
			EGRR_OneFlagTimeout,
			EGRR_AbnormalLoad,
			EGRR_AbnormalData,
			EGRR_AbnormalEndlessLoop
		}

		private int m_MaxPlayerNum = 2;

		private int m_MaxRoundNum = 5;

		private int m_HeroNumPerPlayer = 3;

		private EGameState m_State;

		private int m_StateParam1;

		private int m_StateParam2;

		private int m_CurRoundId = 0;

		private int[] m_ListRoundWinnerGroupId = new int[5];

		private Dictionary<int, int> m_mapFrameHash = new Dictionary<int, int>();

		private int m_AuthFlag = 0;

		private int m_RoundBeginFlag = 0;

		private int m_ControlStartFlag = 0;

		private int m_RoundEndFlag = 0;

		private int m_GameEndFlag = 0;

		private int m_CurFrameId = 0;

		private SyncFrame m_LockFrame = new SyncFrame();

		private List<FSPPlayer> m_ListPlayer = new List<FSPPlayer>();

		private int m_WinnerGroupId = -1;

		private bool m_IsWinPerfect = false;

		private bool m_IsFrameHashError = false;

		private bool m_HasNotifyHashError = false;

		private int m_FirstClientFrameWithHashError = 0;

		public static bool UseDelayGC = true;

		private List<object> m_ListObjectsForDelayGC = new List<object>();

		public string LOG_TAG { get; protected set; }

		public EGameState State => m_State;

		public int StateParam1 => m_StateParam1;

		public int StateParam2 => m_StateParam2;

		public void Start(uint id, int maxPlayerNum, int maxRoundNum, int heroNumPerPlayer)
		{
			LOG_TAG = "FSPGameLogic<" + id + ">";
			this.Log("maxPlayerNum={0}, maxRoundNum={1}, heroNumPerPlayer={2}", maxPlayerNum, maxRoundNum, heroNumPerPlayer);
			m_MaxPlayerNum = maxPlayerNum;
			m_MaxRoundNum = maxRoundNum;
			m_HeroNumPerPlayer = heroNumPerPlayer;
			m_CurFrameId = 0;
			m_CurRoundId = 0;
			m_ListRoundWinnerGroupId = new int[m_MaxRoundNum];
			m_WinnerGroupId = -1;
			ClearRound();
			SetGameState(EGameState.EGS_Create);
			m_ListPlayer.Capacity = maxPlayerNum;
		}

		public void Stop()
		{
			SetGameState(EGameState.EGS_None);
			for (int i = 0; i < m_ListPlayer.Count; i++)
			{
				FSPPlayer fSPPlayer = m_ListPlayer[i];
				fSPPlayer.Dispose();
			}
			m_ListPlayer.Clear();
			m_ListObjectsForDelayGC.Clear();
			GC.Collect();
			this.Log("Dispose()");
		}

		internal int AddPlayer(uint playerId, FSPSession session)
		{
			this.Log("playerId={0}, sid={1}", playerId, session.Id);
			if (m_State != EGameState.EGS_Create)
			{
				this.LogError(" 当前状态下无法AddPlayer! State = {0}", m_State);
				return -1;
			}
			FSPPlayer fSPPlayer = null;
			for (int i = 0; i < m_ListPlayer.Count; i++)
			{
				fSPPlayer = m_ListPlayer[i];
				if (fSPPlayer.Id == playerId)
				{
					this.LogWarning("PlayerId已经存在！ PlayerId = {0}", playerId);
					m_ListPlayer.RemoveAt(i);
					fSPPlayer.Dispose();
					break;
				}
			}
			fSPPlayer = new FSPPlayer(playerId, session);
			m_ListPlayer.Add(fSPPlayer);
			return m_ListPlayer.Count;
		}

		private void HandleClientCmd()
		{
			for (int i = 0; i < m_ListPlayer.Count; i++)
			{
				FSPPlayer fSPPlayer = m_ListPlayer[i];
				if (fSPPlayer == null)
				{
					continue;
				}
				List<ClientOperation> list = fSPPlayer.Receive();
				if (list != null)
				{
					if (NetDebuger.EnableLog)
					{
					}
					for (int j = 0; j < list.Count; j++)
					{
						ClientOperation clientOperation = list[j];
						List<SyncCmd> cmdList = clientOperation.cmdList;
						if (UseDelayGC)
						{
							m_ListObjectsForDelayGC.Add(clientOperation);
						}
						if (cmdList.Count == 0)
						{
						}
						for (int k = 0; k < cmdList.Count; k++)
						{
							HandleClientCmd(fSPPlayer, cmdList[k]);
						}
					}
				}
				else if (!NetDebuger.EnableLog)
				{
				}
			}
		}

		public void EnterFrame()
		{
			HandleClientCmd();
			HandleGameState();
		}

		private void HandleClientCmd(FSPPlayer player, SyncCmd cmd)
		{
			int num = (cmd.playerId = (int)player.Id);
			if (NetDebuger.EnableLog)
			{
				StringBuilder stringBuilder = new StringBuilder($"HandleClientCmd() vkey={cmd.vkey}, playerId={num}, arg=");
				int num2 = ((cmd.args != null) ? cmd.args.Length : 0);
				for (int i = 0; i != num2; i++)
				{
					stringBuilder.AppendFormat(" {0}-{1}", i, cmd.args[i]);
				}
				stringBuilder.AppendFormat(" ,clientFrame:{0} }}", cmd.clientFrameId);
				this.Log(stringBuilder.ToString());
			}
			switch (cmd.vkey)
			{
			case 405:
				this.Log("PVP_AUTH, playerId={0}", num);
				SetWaitFlag(num, ref m_AuthFlag, "m_AuthFlag");
				break;
			case 402:
				this.Log(" PVP_ROUND_BEGIN, playerId={0}", num);
				SetWaitFlag(num, ref m_RoundBeginFlag, "m_RoundBeginFlag");
				break;
			case 407:
				this.Log(" PVP_CONTROL_START, playerId={0}", num);
				SetWaitFlag(num, ref m_ControlStartFlag, "m_ControlStartFlag");
				break;
			case 403:
			{
				this.Log(" PVP_ROUND_END, playerId={0}", num);
				int num3 = (short)cmd.arg;
				if (!IsRoundEndValid(num, num3))
				{
					this.LogWarning(" PVP_ROUND_END, 回合结算出错!");
					SetGameState(EGameState.EGS_GameEnd, 4, num);
					break;
				}
				SetWaitFlag(num, ref m_RoundEndFlag, "m_RoundEndFlag");
				if (num3 != -1 && m_CurRoundId >= 1 && m_CurRoundId <= m_MaxRoundNum)
				{
					if (m_ListRoundWinnerGroupId[m_CurRoundId - 1] != 0 && m_ListRoundWinnerGroupId[m_CurRoundId - 1] != num3)
					{
						this.LogWarning(" PVP_ROUND_END, 双方上报的结果不一致！");
						SetGameState(EGameState.EGS_GameEnd, 6);
					}
					else
					{
						m_ListRoundWinnerGroupId[m_CurRoundId - 1] = num3;
					}
				}
				break;
			}
			case 404:
				this.Log(" PVP_GAME_END, playerId={0}", num);
				SetWaitFlag(num, ref m_GameEndFlag, "m_GameEndFlag");
				break;
			default:
				AddCmdToCurrentFrame(cmd);
				break;
			}
		}

		private bool IsRoundEndValid(int playerId, int winGroupId)
		{
			this.Log("playerId = {0}, winGroupId = {1}, m_MaxPlayerNum = {2}", playerId, winGroupId, m_MaxPlayerNum);
			if (playerId <= 0 || playerId > m_MaxPlayerNum || winGroupId < 1 || winGroupId > 2)
			{
				return false;
			}
			return true;
		}

		private void AddCmdToCurrentFrame(SyncCmd cmd)
		{
			if (m_LockFrame.cmdList == null)
			{
				m_LockFrame.cmdList = new List<SyncCmd>();
			}
			m_LockFrame.cmdList.Add(cmd);
		}

		private void AddCmdToCurrentFrame(int vkey, int arg, int playerId)
		{
			SyncCmd syncCmd = new SyncCmd();
			syncCmd.vkey = vkey;
			syncCmd.args[0] = arg;
			syncCmd.playerId = playerId;
			AddCmdToCurrentFrame(syncCmd);
		}

		private void SetGameState(EGameState state, int param1 = 0, int param2 = 0)
		{
			this.Log(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
			this.Log(" {0} -> {1}, param1 = {2}, param2 = {3}", m_State, state, param1, param2);
			this.Log("<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<");
			m_State = state;
			m_StateParam1 = param1;
			m_StateParam2 = param2;
		}

		private void HandleGameState()
		{
			switch (m_State)
			{
			case EGameState.EGS_Create:
				OnState_Create();
				break;
			case EGameState.EGS_GameBegin:
				OnState_GameBegin();
				break;
			case EGameState.EGS_RoundBegin:
				OnState_RoundBegin();
				break;
			case EGameState.EGS_ControlStart:
				OnState_ControlStart();
				break;
			case EGameState.EGS_RoundEnd:
				OnState_RoundEnd();
				break;
			case EGameState.EGS_GameEnd:
				OnState_GameEnd();
				break;
			}
			if (m_State == EGameState.EGS_None)
			{
				return;
			}
			if (m_LockFrame.frameId != 0 || !m_LockFrame.IsEmpty())
			{
				for (int i = 0; i < m_ListPlayer.Count; i++)
				{
					FSPPlayer fSPPlayer = m_ListPlayer[i];
					fSPPlayer.Send(m_LockFrame);
				}
			}
			if (m_LockFrame.frameId == 0)
			{
				m_LockFrame = new SyncFrame();
				if (UseDelayGC)
				{
					m_ListObjectsForDelayGC.Add(m_LockFrame);
				}
			}
			if (m_State == EGameState.EGS_RoundBegin || m_State == EGameState.EGS_ControlStart)
			{
				m_CurFrameId++;
				m_LockFrame = new SyncFrame();
				m_LockFrame.frameId = m_CurFrameId;
				if (UseDelayGC)
				{
					m_ListObjectsForDelayGC.Add(m_LockFrame);
				}
			}
		}

		private int OnState_Create()
		{
			if (IsAllLose())
			{
			}
			if (IsAnyFlagSet(m_AuthFlag))
			{
				ResetRoundFlag();
				SetGameState(EGameState.EGS_GameBegin);
				return 0;
			}
			return 0;
		}

		private int OnState_GameBegin()
		{
			if (IsAnyoneLose())
			{
				SetGameState(EGameState.EGS_GameEnd, 1);
				return -1;
			}
			if (IsFlagFull(m_GameEndFlag))
			{
				SetGameState(EGameState.EGS_GameEnd);
				bool isPerfect = false;
				int gameWinnerGroupId = GetGameWinnerGroupId(ref isPerfect);
				AddCmdToCurrentFrame(404, gameWinnerGroupId, 0);
				return 0;
			}
			if (IsFlagRealFull(m_RoundBeginFlag))
			{
				SetGameState(EGameState.EGS_RoundBegin);
				IncRoundId();
				AddCmdToCurrentFrame(402, 0, 0);
				return 0;
			}
			if (IsAnyFlagSet(m_RoundBeginFlag))
			{
			}
			return 0;
		}

		private int OnState_RoundBegin()
		{
			if (IsAnyoneLose())
			{
				SetGameState(EGameState.EGS_GameEnd, 1);
				return -1;
			}
			if (IsFlagRealFull(m_ControlStartFlag))
			{
				SetGameState(EGameState.EGS_ControlStart);
				AddCmdToCurrentFrame(407, 0, 0);
				return 0;
			}
			if (IsAnyFlagSet(m_ControlStartFlag))
			{
			}
			return 0;
		}

		private int OnState_ControlStart()
		{
			if (IsAnyoneLose())
			{
				SetGameState(EGameState.EGS_GameEnd, 1);
				return -1;
			}
			if (IsFlagRealFull(m_RoundEndFlag))
			{
				SetGameState(EGameState.EGS_RoundEnd);
				int arg = m_ListRoundWinnerGroupId[m_CurRoundId - 1];
				ClearRound();
				AddCmdToCurrentFrame(403, arg, 0);
				return 0;
			}
			if (IsAnyFlagSet(m_ControlStartFlag))
			{
			}
			return 0;
		}

		private int OnState_RoundEnd()
		{
			if (IsAnyoneLose())
			{
				SetGameState(EGameState.EGS_GameEnd, 1);
				return -1;
			}
			if (IsFlagRealFull(m_GameEndFlag))
			{
				SetGameState(EGameState.EGS_GameEnd);
				bool isPerfect = false;
				int gameWinnerGroupId = GetGameWinnerGroupId(ref isPerfect);
				AddCmdToCurrentFrame(404, gameWinnerGroupId, 0);
				return 0;
			}
			if (IsAnyFlagSet(m_ControlStartFlag))
			{
			}
			if (!IsAllRoundEnd())
			{
				SetGameState(EGameState.EGS_GameBegin);
			}
			return 0;
		}

		private int OnState_GameEnd()
		{
			m_IsWinPerfect = false;
			m_WinnerGroupId = GetGameWinnerGroupId(ref m_IsWinPerfect);
			return 0;
		}

		public bool IsGameEnd(out int reason)
		{
			reason = 0;
			if (m_WinnerGroupId == -1)
			{
				return false;
			}
			if (m_State == EGameState.EGS_GameEnd)
			{
				reason = m_StateParam1;
			}
			return m_State == EGameState.EGS_GameEnd;
		}

		public int GetWinnerGroupId(out bool isPerfect)
		{
			isPerfect = m_IsWinPerfect;
			return m_WinnerGroupId;
		}

		public bool IsFrameHashError(out int firstErrorClientFrame)
		{
			firstErrorClientFrame = m_FirstClientFrameWithHashError;
			return m_IsFrameHashError;
		}

		private int ClearRound()
		{
			m_LockFrame = new SyncFrame();
			m_CurFrameId = 0;
			ResetRoundFlag();
			for (int i = 0; i < m_ListPlayer.Count; i++)
			{
				if (m_ListPlayer[i] != null)
				{
					m_ListPlayer[i].ClearRound();
				}
			}
			return 0;
		}

		private void ResetRoundFlag()
		{
			m_RoundBeginFlag = 0;
			m_ControlStartFlag = 0;
			m_RoundEndFlag = 0;
			m_GameEndFlag = 0;
		}

		private void IncRoundId()
		{
			m_CurRoundId++;
			if (m_CurRoundId > m_MaxRoundNum)
			{
				m_CurRoundId = m_MaxRoundNum;
			}
		}

		private bool IsAllRoundEnd()
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < m_CurRoundId; i++)
			{
				int key = m_ListRoundWinnerGroupId[i];
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, 1);
				}
				else
				{
					dictionary[key]++;
				}
			}
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				if (item.Value == m_HeroNumPerPlayer)
				{
					return true;
				}
			}
			return m_CurRoundId >= m_MaxRoundNum;
		}

		private int GetGameWinnerGroupId(ref bool isPerfect)
		{
			isPerfect = false;
			if (m_StateParam1 == 0)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				for (int i = 0; i < m_CurRoundId; i++)
				{
					int key = m_ListRoundWinnerGroupId[i];
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, 1);
					}
					else
					{
						dictionary[key]++;
					}
				}
				int result = 0;
				int num = 0;
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					if (item.Value > num)
					{
						num = item.Value;
						result = item.Key;
					}
				}
				isPerfect = dictionary.Count == 1;
				return result;
			}
			return 1;
		}

		public void SetWaitFlag(int playerId, ref int flag, string flagname)
		{
			flag |= 1 << playerId - 1;
			if (Debuger.EnableLog)
			{
				string text = FrameSyncEncoding.Number2BinString(flag, m_MaxPlayerNum);
				this.Log(" player = {0}, flagName = {1}, flagValue:{2}", playerId, flagname, text);
			}
		}

		public bool IsFlagRealFull(int flag)
		{
			return (double)flag == Math.Pow(2.0, m_MaxPlayerNum) - 1.0;
		}

		public bool IsAnyFlagSet(int flag)
		{
			return flag != 0;
		}

		public bool IsFlagFull(int flag)
		{
			if (m_ListPlayer.Count < m_MaxPlayerNum)
			{
				return false;
			}
			for (int i = 0; i < m_ListPlayer.Count; i++)
			{
				FSPPlayer fSPPlayer = m_ListPlayer[i];
				int id = (int)fSPPlayer.Id;
				if (!fSPPlayer.IsLose() && (flag & (1 << id - 1)) == 0)
				{
					return false;
				}
			}
			return true;
		}

		private bool IsAllLose()
		{
			int offlinePlayerNum = GetOfflinePlayerNum();
			int count = m_ListPlayer.Count;
			return offlinePlayerNum == count;
		}

		private bool IsAnyoneLose()
		{
			int offlinePlayerNum = GetOfflinePlayerNum();
			return offlinePlayerNum > 0;
		}

		private int GetOfflinePlayerNum()
		{
			int num = 0;
			for (int i = 0; i < m_ListPlayer.Count; i++)
			{
				FSPPlayer fSPPlayer = m_ListPlayer[i];
				if (fSPPlayer.IsLose())
				{
					num++;
				}
			}
			return num;
		}
	}
}
