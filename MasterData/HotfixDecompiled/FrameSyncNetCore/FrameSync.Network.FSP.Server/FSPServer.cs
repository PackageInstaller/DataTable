namespace FrameSync.Network.FSP.Server
{
	public class FSPServer
	{
		private long FRAME_TICK_INTERVAL = 666666L;

		private long m_LogicLastTicks = 0L;

		private MapList<uint, FSPGame> m_mapGame = new MapList<uint, FSPGame>();

		private bool m_IsRunning = false;

		private SocketAsyncEventArgsPool m_pool;

		private FSPParam m_param;

		private int m_lastClearEmptyGameTime = 0;

		public bool IsRunning => m_IsRunning;

		public FSPServer()
		{
			m_pool = new SocketAsyncEventArgsPool(NetDefine.PacketBufferSize, 10000);
			m_param = new FSPParam();
		}

		public void SetFrameInterval(int value)
		{
			FRAME_TICK_INTERVAL = value * 333333 * 30 / 1000;
			FRAME_TICK_INTERVAL = value * 10000;
			m_param.serverFrameInterval = value;
		}

		public int GetFrameInterval()
		{
			return (int)(FRAME_TICK_INTERVAL / 10000);
		}

		public void Dump()
		{
		}

		public void Start()
		{
			m_LogicLastTicks = DateTime.Now.Ticks;
			m_IsRunning = true;
		}

		public void Stop()
		{
			m_IsRunning = false;
			List<FSPGame> list = m_mapGame.AsList();
			for (int i = 0; i < list.Count; i++)
			{
				list[i].Clean();
			}
			m_mapGame.Clear();
		}

		public FSPGame StartGame(uint id, int port, int maxPlayerNum, int maxRoundNum, int heroNumPerPlayer)
		{
			FSPGame fSPGame = m_mapGame[id];
			if (fSPGame != null)
			{
				Debuger.LogError("游戏已经存在了");
				return null;
			}
			fSPGame = new FSPGame(m_pool, port);
			m_mapGame.Add(id, fSPGame);
			fSPGame.Start(m_param, id, maxPlayerNum, maxRoundNum, heroNumPerPlayer);
			return fSPGame;
		}

		public void StopGame(uint id)
		{
			FSPGame fSPGame = m_mapGame[id];
			if (fSPGame != null)
			{
				fSPGame.Stop();
				m_mapGame.Remove(id);
			}
		}

		public void Tick()
		{
			long ticks = DateTime.Now.Ticks;
			long num = ticks - m_LogicLastTicks;
			if (num > FRAME_TICK_INTERVAL)
			{
				m_LogicLastTicks = ticks - ticks % FRAME_TICK_INTERVAL;
				FSPGame fSPGame = null;
				List<FSPGame> list = m_mapGame.AsList();
				for (int i = 0; i < list.Count; i++)
				{
					fSPGame = list[i];
					fSPGame.EnterFrame();
					if (fSPGame.IsGameEnd())
					{
						fSPGame.Stop();
					}
				}
			}
			int num2 = (int)TimeUtils.GetTotalMillisecondsSince1970();
			if (num2 - m_lastClearEmptyGameTime > 2500)
			{
				m_lastClearEmptyGameTime = num2;
				ClearEmptyGame();
			}
		}

		private void ClearEmptyGame()
		{
			List<FSPGame> list = m_mapGame.AsList();
			Dictionary<uint, FSPGame> dictionary = m_mapGame.AsDictionary();
			int count = list.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				FSPGame fSPGame = list[num];
				if (!fSPGame.IsGameEnd())
				{
					list.RemoveAt(num);
					dictionary.Remove(fSPGame.Id);
					fSPGame.Clean();
				}
			}
		}
	}
}
