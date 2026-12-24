namespace FrameSync.Network.General.Client
{
	public class NetManager : ILogTag
	{
		private class ListenerHelper
		{
			public uint cmd;

			public uint index;

			public Type TMsg;

			public Delegate onMsg0;

			public Delegate onMsg1;

			public Delegate onErr;

			public float timeout;

			public float timestamp;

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

		private static class MessageIndexGenerator
		{
			private static uint m_lastIndex;

			public static uint NewIndex()
			{
				return ++m_lastIndex;
			}
		}

		public Signal onDisconnected;

		private IConnection m_conn;

		private uint m_token;

		private DictionarySafe<uint, ListenerHelper> m_listNtfListener = new DictionarySafe<uint, ListenerHelper>();

		private MapList<uint, ListenerHelper> m_listRspListener = new MapList<uint, ListenerHelper>();

		private float m_lastCheckTimeoutStamp = 0f;

		public string LOG_TAG { get; private set; }

		public bool IsConnected => m_conn.IsActived;

		public void Init(ConnectionType connType, int localPort = 0)
		{
			LOG_TAG = "Client.NetManager<" + connType.ToString() + ">";
			this.Log("connType:{0}, localPort:{1}", connType, localPort);
			switch (connType)
			{
			case ConnectionType.TCP:
				((TcpConnection)(m_conn = new TcpConnection(localPort, null, 3))).onDisconnected.AddListener(OnDisconnected);
				break;
			case ConnectionType.UDP:
				m_conn = new UdpConnection(localPort, null);
				break;
			default:
				throw new ArgumentException("未实现该连接类型：" + connType);
			}
			onDisconnected = new Signal();
		}

		public void Clean()
		{
			this.Log();
			if (m_conn != null)
			{
				m_conn.Clean();
				m_conn = null;
			}
			m_listNtfListener.Clear();
			m_listRspListener.Clear();
		}

		private void OnDisconnected(IConnection conn)
		{
			onDisconnected.Invoke();
		}

		public void Dump()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<uint, ListenerHelper> item in m_listNtfListener)
			{
				ListenerHelper value = item.Value;
				stringBuilder.AppendFormat("\t<cmd:{0}, msg:{1}, \tlistener:{2}.{3}>\n", item.Key, value.TMsg.Name, value.onMsgMethod.DeclaringType.Name, value.onMsgMethod.Name);
			}
			this.LogWarning("\nNotify Listeners ({0}):\n{1}", m_listNtfListener.Count, stringBuilder);
			stringBuilder.Length = 0;
			Dictionary<uint, ListenerHelper> dictionary = m_listRspListener.AsDictionary();
			foreach (KeyValuePair<uint, ListenerHelper> item2 in dictionary)
			{
				ListenerHelper value2 = item2.Value;
				stringBuilder.AppendFormat("\t<index:{0}, msg:{1}, \tlistener:{2}.{3}>\n", item2.Key, value2.TMsg.Name, value2.onMsgMethod.DeclaringType.Name, value2.onMsgMethod.Name);
			}
			this.LogWarning("\nRespond Listeners ({0}):\n{1}", m_listRspListener.Count, stringBuilder);
		}

		public void SetToken(uint token)
		{
			this.Log("Token:{0}", token);
			m_token = token;
		}

		public void Connect(string ip, int port)
		{
			this.Log("ip:{0}, port:{1}", ip, port);
			if (m_conn.IsActived)
			{
				this.Log("旧的连接还在，先关闭旧的连接");
				m_conn.Close();
			}
			m_conn.Connect(ip, port);
			m_conn.onReceive.AddListener(OnReceive);
		}

		public void Connect(IPEndPoint[] listEndPoints)
		{
			if (m_conn.IsActived)
			{
				this.Log("旧的连接还在，先关闭旧的连接");
				m_conn.Close();
			}
			m_conn.Connect(listEndPoints);
			m_conn.onReceive.AddListener(OnReceive);
		}

		public void Close()
		{
			this.Log();
			m_conn.Close();
		}

		public void Tick()
		{
			m_conn.Tick();
			CheckTimeout();
		}

		private void OnReceive(NetMessage msg)
		{
			HandlePBMessage(msg);
		}

		public uint Send<TRsp>(uint cmd, object req, Action<uint, TRsp> onRsp, float timeout = 30f, Action<NetErrorCode> onErr = null)
		{
			this.LogVerbose("cmd:{0}, timeout:{1}", cmd, timeout);
			uint num = MessageIndexGenerator.NewIndex();
			ListenerHelper listenerHelper = new ListenerHelper();
			listenerHelper.cmd = cmd;
			listenerHelper.index = num;
			listenerHelper.TMsg = typeof(TRsp);
			listenerHelper.onErr = onErr;
			listenerHelper.onMsg0 = onRsp;
			listenerHelper.timeout = timeout;
			listenerHelper.timestamp = FrameSyncTime.GetTimeSinceStartup();
			ListenerHelper value = listenerHelper;
			m_listRspListener.Add(num, value);
			NetMessage netMessage = new NetMessage();
			netMessage.head.index = num;
			netMessage.head.cmd = cmd;
			netMessage.head.token = m_token;
			netMessage.content = PBSerializer.NSerialize(req);
			netMessage.head.dataSize = (uint)netMessage.content.Length;
			m_conn.Send(netMessage);
			return num;
		}

		public void Send<TReq>(uint cmd, TReq req)
		{
			this.LogVerbose("cmd:{0}", cmd);
			NetMessage netMessage = new NetMessage();
			netMessage.head.index = 0u;
			netMessage.head.cmd = cmd;
			netMessage.head.token = m_token;
			netMessage.content = PBSerializer.NSerialize(req);
			netMessage.head.dataSize = (uint)netMessage.content.Length;
			m_conn.Send(netMessage);
		}

		public void Send<TMsg>(ProtocolHead head, uint cmd, TMsg msg)
		{
			this.LogVerbose("cmd:{0}", cmd);
			NetMessage netMessage = new NetMessage();
			netMessage.head = head;
			netMessage.head.cmd = cmd;
			netMessage.head.token = m_token;
			netMessage.content = PBSerializer.NSerialize(msg);
			netMessage.head.dataSize = (uint)netMessage.content.Length;
			m_conn.Send(netMessage);
		}

		public void AddListener<TNtf>(uint cmd, Action<ProtocolHead, TNtf> onNtf)
		{
			this.Log("cmd:{0}, listener:{1}.{2}", cmd, onNtf.Method.DeclaringType.Name, onNtf.Method.Name);
			ListenerHelper listenerHelper = new ListenerHelper();
			listenerHelper.TMsg = typeof(TNtf);
			listenerHelper.onMsg1 = onNtf;
			ListenerHelper value = listenerHelper;
			m_listNtfListener.Add(cmd, value);
		}

		public void RemoveListener(uint cmd)
		{
			this.Log("cmd:{0}", cmd);
			m_listNtfListener.Remove(cmd);
		}

		private void HandlePBMessage(NetMessage msg)
		{
			this.LogVerbose("msg.head:{0}", msg.head);
			if (msg.head.index == 0)
			{
				ListenerHelper listenerHelper = m_listNtfListener[msg.head.cmd];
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
					if (obj != null)
					{
						try
						{
							listenerHelper.onMsg1.DynamicInvoke(msg.head, obj);
							return;
						}
						catch (Exception ex2)
						{
							this.LogError("MsgName:{0}, msg.head:{0}", listenerHelper.TMsg.Name, msg.head);
							this.LogError("BusinessError:" + ex2.Message + "\n" + ex2.StackTrace);
							return;
						}
					}
					this.LogError("协议格式错误！ cmd:{0}", msg.head.cmd);
				}
				else
				{
					this.LogError("未找到对应的监听者! cmd:{0}", msg.head.cmd);
				}
				return;
			}
			ListenerHelper listenerHelper2 = m_listRspListener[msg.head.index];
			if (listenerHelper2 != null)
			{
				m_listRspListener.Remove(msg.head.index);
				object obj2 = PBSerializer.NDeserialize(msg.content, listenerHelper2.TMsg);
				if (obj2 != null)
				{
					listenerHelper2.onMsg0.DynamicInvoke(msg.head.index, obj2);
				}
				else
				{
					this.LogError("协议格式错误！ cmd:{0}, index:{0}", msg.head.cmd, msg.head.index);
				}
			}
			else
			{
				this.LogError("未找到对应的监听者! cmd:{0}, index:{0}", msg.head.cmd, msg.head.index);
			}
		}

		private void CheckTimeout()
		{
			float timeSinceStartup = FrameSyncTime.GetTimeSinceStartup();
			if (!(timeSinceStartup - m_lastCheckTimeoutStamp >= 5f))
			{
				return;
			}
			m_lastCheckTimeoutStamp = timeSinceStartup;
			ListenerHelper[] array = m_listRspListener.ToArray();
			foreach (ListenerHelper listenerHelper in array)
			{
				float num = timeSinceStartup - listenerHelper.timestamp;
				if (num >= listenerHelper.timeout)
				{
					m_listRspListener.Remove(listenerHelper.index);
					if ((object)listenerHelper.onErr != null)
					{
						listenerHelper.onErr.DynamicInvoke(NetErrorCode.Timeout);
					}
					this.LogWarning("cmd:{0} Is Timeout!", listenerHelper.cmd);
				}
			}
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
