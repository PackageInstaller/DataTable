namespace FrameSync.Network.General.Server
{
	public class NetManager : ISessionListener, ILogTag
	{
		private class ListenerHelper
		{
			public Type TMsg;

			public Delegate onMsg0;

			public Delegate onMsg1;

			public MethodInfo onMsgMethod
			{
				get
				{
					Delegate obj;
					if ((object)onMsg0 != null)
					{
						obj = onMsg0;
					}
					else
					{
						obj = (((object)onMsg1 != null) ? onMsg1 : null);
					}
					return obj.Method;
				}
			}
		}

		public Signal<ISession> onDisconnected;

		private IGateway m_gateway;

		private uint m_authCmd = 0u;

		private DictionarySafe<uint, ListenerHelper> m_listMsgListener = new DictionarySafe<uint, ListenerHelper>();

		public string LOG_TAG { get; private set; }

		public void Init(ConnectionType connType, int port)
		{
			LOG_TAG = "Server.NetManager<" + connType.ToString() + ">";
			this.Log("connType:{0}, port:{1}", connType, port);
			switch (connType)
			{
			case ConnectionType.TCP:
				m_gateway = new TcpGateway(port, this);
				break;
			case ConnectionType.UDP:
				m_gateway = new UdpGateway(port, this);
				break;
			default:
				throw new ArgumentException("未实现该连接类型：" + connType);
			}
			onDisconnected = new Signal<ISession>();
		}

		public void Clean()
		{
			this.Log();
			if (m_gateway != null)
			{
				m_gateway.Clean();
				m_gateway = null;
			}
			m_listMsgListener.Clear();
			onDisconnected.RemoveAllListeners();
		}

		public void Dump()
		{
			m_gateway.Dump();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<uint, ListenerHelper> item in m_listMsgListener)
			{
				ListenerHelper value = item.Value;
				stringBuilder.AppendFormat("\t<cmd:{0}, msg:{1}, \tlistener:{2}.{3}>\n", item.Key, value.TMsg.Name, value.onMsgMethod.DeclaringType.Name, value.onMsgMethod.Name);
			}
			this.LogWarning("\nNet Listeners ({0}):\n{1}", m_listMsgListener.Count, stringBuilder);
		}

		public void SetAuthCmd(uint cmd)
		{
			m_authCmd = cmd;
		}

		public void Tick()
		{
			m_gateway.Tick();
		}

		public void OnReceive(ISession session, NetMessage msg)
		{
			if (session.AuthToken != 0)
			{
				if (session.AuthToken == msg.head.token)
				{
					HandlePBMessage(session, msg);
					return;
				}
				this.LogWarning("收到消息的Token与Session的Token不一致！session.token:{0}, msg.token:{1}", session.AuthToken, msg.head.token);
			}
			else if (m_authCmd == 0 || msg.head.cmd == m_authCmd)
			{
				HandlePBMessage(session, msg);
			}
			else
			{
				this.LogWarning("收到未鉴权的消息! cmd:{0}", msg.head.cmd);
			}
		}

		public void OnDisconnected(ISession session)
		{
			onDisconnected.Invoke(session);
		}

		private void HandlePBMessage(ISession session, NetMessage msg)
		{
			this.LogVerbose("msg.head:{0}", msg.head);
			ListenerHelper listenerHelper = m_listMsgListener[msg.head.cmd];
			if (listenerHelper != null)
			{
				object obj = null;
				try
				{
					obj = PBSerializer.NDeserialize(msg.content, listenerHelper.TMsg);
				}
				catch (Exception ex)
				{
					this.LogError("MsgName:{0}, msg.head:{0}", listenerHelper.TMsg.Name, msg.head);
					this.LogError("DeserializeError:" + ex.Message);
					DumpMessage(msg);
				}
				if (obj == null)
				{
					return;
				}
				try
				{
					if ((object)listenerHelper.onMsg0 != null)
					{
						listenerHelper.onMsg0.DynamicInvoke(session, msg.head.index, obj);
					}
					else if ((object)listenerHelper.onMsg1 != null)
					{
						listenerHelper.onMsg1.DynamicInvoke(session, msg.head, obj);
					}
					return;
				}
				catch (Exception ex2)
				{
					this.LogError("MsgName:{0}, msg.head:{0}", listenerHelper.TMsg.Name, msg.head);
					this.LogError("BusinessError:" + ex2.Message + "\n" + ex2.StackTrace);
					return;
				}
			}
			this.LogWarning("未找到对应的监听者! cmd:{0}", msg.head.cmd);
		}

		public void Send<TMsg>(ISession session, ProtocolHead head, uint cmd, TMsg msg)
		{
			this.LogVerbose("index:{0}, cmd:{1}", head.index, cmd);
			NetMessage netMessage = new NetMessage();
			netMessage.head = head;
			netMessage.head.cmd = cmd;
			netMessage.head.token = session.AuthToken;
			netMessage.content = PBSerializer.NSerialize(msg);
			netMessage.head.dataSize = (uint)netMessage.content.Length;
			session.Send(netMessage);
		}

		public void AddListener<TMsg>(uint cmd, Action<ISession, uint, TMsg> onMsg)
		{
			this.Log("cmd:{0}, listener:{1}.{2}", cmd, onMsg.Method.DeclaringType.Name, onMsg.Method.Name);
			ListenerHelper listenerHelper = new ListenerHelper();
			listenerHelper.TMsg = typeof(TMsg);
			listenerHelper.onMsg0 = onMsg;
			ListenerHelper value = listenerHelper;
			m_listMsgListener.Add(cmd, value);
		}

		public void AddListener<TMsg>(uint cmd, Action<ISession, ProtocolHead, TMsg> onMsg)
		{
			this.Log("cmd:{0}, listener:{1}.{2}", cmd, onMsg.Method.DeclaringType.Name, onMsg.Method.Name);
			ListenerHelper listenerHelper = new ListenerHelper();
			listenerHelper.TMsg = typeof(TMsg);
			listenerHelper.onMsg1 = onMsg;
			ListenerHelper value = listenerHelper;
			m_listMsgListener.Add(cmd, value);
		}

		private string DumpMessage(NetMessage msg)
		{
			byte[] array = new byte[msg.Length];
			NetBuffer buffer = new NetBuffer(array);
			msg.Serialize(buffer);
			string text = GenLogFileName();
			if (!Directory.Exists("./Dump/"))
			{
				Directory.CreateDirectory("./Dump/");
			}
			string text2 = "./Dump/" + text;
			this.LogWarning(text2);
			FileUtils.SaveFile(text2, array);
			return text;
		}

		private string GenLogFileName()
		{
			string text = DateTime.Now.GetDateTimeFormats('s')[0].ToString();
			text = text.Replace("-", "_");
			text = text.Replace(":", "_");
			text = text.Replace(" ", "");
			return text + ".valid";
		}
	}
}
