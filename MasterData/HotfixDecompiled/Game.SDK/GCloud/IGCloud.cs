namespace GCloud
{
	public abstract class IGCloud
	{
		private static IGCloud instance;

		public static IGCloud Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new GCloud();
				}
				return instance;
			}
		}

		public abstract void SetLogger(LogPriority pri, LogHandler callback);

		public abstract Result Initialize(InitializeInfo initInfo);

		public abstract bool SwitchPlugin(string pluginName);

		[Obsolete("Connector not support autoLogin, please use overloaded interfaces!")]
		public abstract IConnector CreateConnector(ConnectorType type, bool manualUpdate, bool autoReconnect, bool autoLogin);

		public abstract IConnector CreateConnector(ConnectorType type, bool manualUpdate, bool autoReconnect, int msgMask);

		public abstract IConnector CreateConnector(ConnectorType type, int threadMode, bool autoReconnect, int msgMask);

		public abstract void DestroyConnector(IConnector Connector);

		public abstract IG6Connector CreateG6Connector(bool manualUpdate);

		public abstract void DestroyG6Connector(IG6Connector Connector);

		public abstract void SetUserInfo(UserInfo userInfo);

		public abstract void SetPropertyInfo(GCloudPropertyInfo propertyInfo);

		public abstract string GetInstanceId();
	}
}
