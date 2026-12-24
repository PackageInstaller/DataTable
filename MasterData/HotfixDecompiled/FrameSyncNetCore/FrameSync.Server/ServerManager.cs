namespace FrameSync.Server
{
	public class ServerManager : Singleton<ServerManager>
	{
		private class MessageObject
		{
			public int target;

			public string msg;

			public object[] args;
		}

		private MapList<int, ServerModule> m_mapModule = new MapList<int, ServerModule>();

		private Dictionary<int, List<MessageObject>> m_mapCacheMessage = new Dictionary<int, List<MessageObject>>();

		private Queue<MessageObject> m_queueMessage = new Queue<MessageObject>();

		public void Init(string _namespace)
		{
			ServerConfig.Namespace = _namespace;
		}

		public void StartAutoServer()
		{
			ServerConfig.Load();
			ServerModuleInfo[] serverModuleInfoList = ServerConfig.GetServerModuleInfoList();
			for (int i = 0; i < serverModuleInfoList.Length; i++)
			{
				if (serverModuleInfoList[i].auto)
				{
					StartServer(serverModuleInfoList[i]);
				}
			}
		}

		public void StartServer(int id)
		{
			Debuger.Log(id);
			ServerModuleInfo serverModuleInfo = ServerConfig.GetServerModuleInfo(id);
			StartServer(serverModuleInfo);
		}

		public bool StartServer(ServerModuleInfo info)
		{
			string text = ServerConfig.Namespace + "." + info.name + "." + info.name;
			Debuger.Log(text);
			try
			{
				Type type = Type.GetType(text + "," + info.assembly);
				if (Activator.CreateInstance(type) is ServerModule serverModule)
				{
					serverModule.Create(info);
					m_mapModule.Add(info.id, serverModule);
					serverModule.Start();
					ServerConfig.SetServerModuleInfo(info);
					if (m_mapCacheMessage.ContainsKey(info.id))
					{
						List<MessageObject> list = m_mapCacheMessage[info.id];
						for (int i = 0; i < list.Count; i++)
						{
							MessageObject messageObject = list[i];
							serverModule.HandleMessage(messageObject.msg, messageObject.args);
						}
						m_mapCacheMessage.Remove(info.id);
					}
					return true;
				}
			}
			catch (Exception ex)
			{
				m_mapModule.Remove(info.id);
				Debuger.LogError("ServerModule[{0}] Create Or Start Error:{1}", info.name, ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public void StopServer(int id)
		{
			Debuger.Log(id);
			ServerModule serverModule = m_mapModule[id];
			if (serverModule != null)
			{
				serverModule.Stop();
				serverModule.Release();
				m_mapModule.Remove(id);
			}
		}

		public void StopAllServer()
		{
			Debuger.Log();
			List<ServerModule> list = m_mapModule.AsList();
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				list[i].Stop();
				list[i].Release();
			}
			m_mapModule.Clear();
		}

		public void Tick()
		{
			lock (m_queueMessage)
			{
				while (m_queueMessage.Count > 0)
				{
					MessageObject messageObject = m_queueMessage.Dequeue();
					ServerModule module = GetModule(messageObject.target);
					if (module != null)
					{
						module.HandleMessage(messageObject.msg, messageObject.args);
						continue;
					}
					Debuger.LogWarning("消息被丢弃! target:{0}, msg:{1}", messageObject.target, messageObject.msg);
				}
			}
			List<ServerModule> list = m_mapModule.AsList();
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				list[i].Tick();
			}
		}

		public bool HasModule(int id)
		{
			return m_mapModule.ContainsKey(id);
		}

		public ServerModule GetModule(int id)
		{
			return m_mapModule[id];
		}

		public void SendMessage(int target, string msg, params object[] args)
		{
			ServerModule module = GetModule(target);
			if (module != null)
			{
				module.HandleMessage(msg, args);
				return;
			}
			List<MessageObject> cacheMessageList = GetCacheMessageList(target);
			MessageObject messageObject = new MessageObject();
			messageObject.msg = msg;
			messageObject.args = args;
			messageObject.target = target;
			cacheMessageList.Add(messageObject);
		}

		public void PostMessage(int target, string msg, params object[] args)
		{
			ThreadPool.QueueUserWorkItem((object _) =>
			{
				PostMessageInternal(target, msg, args);
			});
		}

		private void PostMessageInternal(int target, string msg, object[] args)
		{
			MessageObject messageObject = new MessageObject();
			messageObject.msg = msg;
			messageObject.args = args;
			messageObject.target = target;
			lock (m_queueMessage)
			{
				m_queueMessage.Enqueue(messageObject);
			}
		}

		private List<MessageObject> GetCacheMessageList(int target)
		{
			List<MessageObject> value = null;
			if (!m_mapCacheMessage.TryGetValue(target, out value))
			{
				value = new List<MessageObject>();
				m_mapCacheMessage.Add(target, value);
			}
			return value;
		}
	}
}
