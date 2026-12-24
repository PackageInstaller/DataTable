namespace FrameSync.Network.FSP.Server
{
	public class FSPGame : ILogTag
	{
		private bool m_IsRunning = false;

		private FSPGateway m_gateway;

		private FSPGameLogic m_logic;

		private FSPParam m_param;

		public string LOG_TAG { get; private set; }

		public bool IsRunning => m_IsRunning;

		public uint Id { get; private set; }

		public FSPGame(SocketAsyncEventArgsPool pool, int port = 0)
		{
			LOG_TAG = "FSPGame<?>";
			m_gateway = new FSPGateway(pool, port);
			m_logic = new FSPGameLogic();
		}

		public void Clean()
		{
			this.Log();
			Stop();
		}

		public bool Start(FSPParam param, uint id, int maxPlayerNum, int maxRoundNum, int heroNumPerPlayer)
		{
			if (m_IsRunning)
			{
				this.LogWarning("不能重复创建启动Server！");
				return false;
			}
			Id = id;
			LOG_TAG = "FSPGame<" + id + ">";
			this.Log();
			m_logic.Start(id, maxPlayerNum, maxRoundNum, heroNumPerPlayer);
			m_gateway.Start();
			m_param = param.Clone();
			m_param.host = m_gateway.LocalEndPoint.Address.ToString();
			m_param.port = m_gateway.LocalEndPoint.Port;
			m_param.randSeed = (int)DateTime.Now.Ticks;
			m_param.authId = (int)DateTime.Now.Ticks;
			m_IsRunning = true;
			return true;
		}

		public void Stop()
		{
			this.Log();
			m_IsRunning = false;
			m_logic.Stop();
			m_gateway.Stop();
		}

		public uint AddPlayer(uint playerId, uint sid = 0u)
		{
			FSPSession fSPSession = m_gateway.AddSession(sid);
			if (fSPSession != null)
			{
				m_logic.AddPlayer(playerId, fSPSession);
				return fSPSession.Id;
			}
			return 0u;
		}

		public FSPParam GetFSPParam()
		{
			return m_param;
		}

		public void EnterFrame()
		{
			if (m_IsRunning)
			{
				m_gateway.Tick();
				m_logic.EnterFrame();
			}
		}

		public bool IsGameEnd()
		{
			int reason = 0;
			return m_logic.IsGameEnd(out reason);
		}
	}
}
