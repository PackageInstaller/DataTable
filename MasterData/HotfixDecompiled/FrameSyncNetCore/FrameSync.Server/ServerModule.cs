namespace FrameSync.Server
{
	public class ServerModule : ILogTag
	{
		private ServerModuleInfo m_info;

		private object m_msgHandler;

		public int id => m_info.id;

		public int port => m_info.port;

		public string LOG_TAG { get; private set; }

		internal void Create(ServerModuleInfo info)
		{
			m_info = info;
			m_msgHandler = this;
			LOG_TAG = GetType().Name + "[" + info.id + "," + info.port + "]";
			this.Log();
		}

		internal void Release()
		{
			this.Log();
		}

		public virtual void Start()
		{
			this.Log();
		}

		public virtual void Stop()
		{
			this.Log();
		}

		public virtual void Tick()
		{
		}

		public void BindModuleMessageHandler(object handler)
		{
			m_msgHandler = ((handler == null) ? this : handler);
		}

		internal void HandleMessage(string msg, object[] args)
		{
			this.Log("msg:{0}, args:{1}", msg, args);
			MethodInfo method = m_msgHandler.GetType().GetMethod(msg, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(m_msgHandler, BindingFlags.NonPublic, null, args, null);
			}
			else
			{
				OnModuleMessage(msg, args);
			}
		}

		protected virtual void OnModuleMessage(string msg, object[] args)
		{
			this.Log("msg:{0}, args{1}", msg, args);
		}
	}
}
