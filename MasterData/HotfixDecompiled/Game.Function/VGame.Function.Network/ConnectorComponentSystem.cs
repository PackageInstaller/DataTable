namespace VGame.Function.Network
{
	[FriendOf(typeof(ConnectorComponent))]
	public static class ConnectorComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_Network_ConnectorComponent_AwakeSystem : AwakeSystem<ConnectorComponent>
		{
			protected override void Awake(ConnectorComponent self)
			{
				ConnectorComponentSystem.Awake((ConnectorComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this ConnectorComponent self)
		{
		}

		public static void Connect(this ConnectorComponent self, int connId, ChannelType platform, System.Action succFn, Action<int, string> errFn, bool ignore_disconn = true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					self.conn = ((ZoneSession)(((Entity)(((Entity)(self)).Root())).GetComponent<ZoneSession>())).CreateZoneConnection((string)(((ConnectorComponent)(self)).Url));
					goto IL_00d7;
				case 6:
					self.conn = ((DirSession)(((Entity)(((Entity)(self)).Root())).GetComponent<DirSession>())).CreateConnection((string)(((ConnectorComponent)(self)).Url));
					goto IL_00d7;
				case 0:
					num = ((connId != (1)) ? 4 : 6);
					break;
				case 1:
					num = ((self.conn == null) ? 7 : 5);
					break;
				case 7:
					errFn(-1, "conn is Null");
					return;
				case 5:
					self.succFn = succFn;
					self.errFn = errFn;
					num = (((GCloudConnection)(self.conn)).IsConnected ? 3 : 9);
					break;
				case 3:
					succFn();
					return;
				default:
					self.connectedID = connId;
					self.ignore_disconnected = ignore_disconn;
					if (self.conn != null)
					{
						num = 8;
						break;
					}
					goto IL_011b;
				case 8:
					ConnectorComponentSystem.unregiest_callback((ConnectorComponent)(self));
					goto IL_011b;
				case 9:
					{
						ConnectorComponentSystem.initConfig((ConnectorComponent)(self), (ChannelType)((int)platform));
						ConnectorComponentSystem.regiest_callback((ConnectorComponent)(self));
						LoadingTipStack.Show((string)("网络连接中"));
						Log.Info((string)(ZString.Concat((string)("连接建立中: "), (string)(((ConnectorComponent)(self)).Url))));
						((GCloudConnection)(self.conn)).Connect((((byte)(0))) != 0);
						return;
					}
					IL_011b:
					num = 0;
					break;
					IL_00d7:
					num = 1;
					break;
				}
			}
		}

		private static void initConfig(this ConnectorComponent self, ChannelType platform)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					NetTransportComponent.EPConfig.Platform = platform;
					NetTransportComponent.EPConfig.Url = ((ConnectorComponent)(self)).Url;
					NetTransportComponent.EPConfig.VersionServerUrl = self.VersionServerUrl;
					NetTransportComponent.EPConfig.VersionTestAppId = self.VersionTestAppId;
					if (Define.autoTestDirectLogin)
					{
						break;
					}
					return;
				case 1:
					NetTransportComponent.EPConfig.EditorOpenID = Define.editorOpenId;
					return;
				}
				num = 1;
			}
		}

		private static void regiest_callback(this ConnectorComponent self)
		{
			GCloudConnection conn = self.conn;
			((GCloudConnection)(conn)).OnConnectedCallback = (OnConnectedDelegate)((OnConnectedDelegate)Delegate.Combine(((GCloudConnection)(conn)).OnConnectedCallback, new OnConnectedDelegate(self.onConnected)));
			GCloudConnection conn2 = self.conn;
			((GCloudConnection)(conn2)).OnErrorCallback = (OnConnectErrorDelegate)((OnConnectErrorDelegate)Delegate.Combine(((GCloudConnection)(conn2)).OnErrorCallback, new OnConnectErrorDelegate(self.onConnectError)));
			GCloudConnection conn3 = self.conn;
			((GCloudConnection)(conn3)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Combine(((GCloudConnection)(conn3)).OnDisconnectedCallback, new OnDisconnectedDelegate(self.onDisconnected)));
			((GCloudConnection)(self.conn)).OnConnectTimeout = (OnConnectTimeout)(new OnConnectTimeout(self.onConnectTimeout));
		}

		private static void unregiest_callback(this ConnectorComponent self)
		{
			GCloudConnection conn = self.conn;
			((GCloudConnection)(conn)).OnConnectedCallback = (OnConnectedDelegate)((OnConnectedDelegate)Delegate.Remove(((GCloudConnection)(conn)).OnConnectedCallback, new OnConnectedDelegate(self.onConnected)));
			GCloudConnection conn2 = self.conn;
			((GCloudConnection)(conn2)).OnErrorCallback = (OnConnectErrorDelegate)((OnConnectErrorDelegate)Delegate.Remove(((GCloudConnection)(conn2)).OnErrorCallback, new OnConnectErrorDelegate(self.onConnectError)));
			GCloudConnection conn3 = self.conn;
			((GCloudConnection)(conn3)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Remove(((GCloudConnection)(conn3)).OnDisconnectedCallback, new OnDisconnectedDelegate(self.onDisconnected)));
			((GCloudConnection)(self.conn)).OnConnectTimeout = (OnConnectTimeout)(null);
		}

		private static void onConnected(this ConnectorComponent self, GCloudConnection connection)
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = 0;
					break;
				case 5:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((432717957));
					UIHelper.ShowTips((string)("已授权"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					goto IL_00e1;
				}
				default:
					Log.Info((string)(ZString.Format((string)("[Login] Connector connected, ID:{0}"), (string)(self.connectedID.ToString()))));
					LoadingTipStack.Hide();
					if (self.connectedID == (1))
					{
						num = 5;
						break;
					}
					goto IL_00e1;
				case 2:
					action();
					goto case 4;
				case 3:
				{
					System.Action succFn = self.succFn;
					if (succFn == null)
					{
						action = succFn;
						num = 4;
					}
					else
					{
						action = succFn;
						num = 2;
					}
					break;
				}
				case 0:
					{
						self.errFn = null;
						return;
					}
					IL_00e1:
					num = 3;
					break;
				}
			}
		}

		private static void onConnectError(this ConnectorComponent self, GCloudConnection connection, int errorNum, NET_ERROR_TYPE type, OperationType operation)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					LoadingTipStack.Hide();
					ConnectorComponentSystem.unregiest_callback((ConnectorComponent)(self));
					Log.Info((string)(ZString.Concat((string)("connector err:"), (errorNum), (string)(" "), (NET_ERROR_TYPE)((int)type), (string)(" "), (OperationType)((int)operation))));
					if (self.errFn != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
				{
					string arg = ConnectorComponentSystem.GetGCloudMSDKErrTips((errorNum));
					self.errFn(errorNum, arg);
					return;
				}
				case 3:
				{
					string text = "授权失败";
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((49061432));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					self.errFn(errorNum, text);
					return;
				}
				case 4:
					if (errorNum != 106)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (errorNum != 107)
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		private static void onDisconnected(this ConnectorComponent self, GCloudConnection connection)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.errFn(((GCloudConnection)(connection)).DisconnectError, "链接断开！");
					return;
				case 2:
					if (!self.ignore_disconnected)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (self.errFn != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				LoadingTipStack.Hide();
				ConnectorComponentSystem.unregiest_callback((ConnectorComponent)(self));
				Log.Info((string)(ZString.Concat((string)("connector disconnected:"), (((GCloudConnection)(connection)).DisconnectError))));
				if (connection == self.conn)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private static void onConnectTimeout(this ConnectorComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					ConnectorComponentSystem.unregiest_callback((ConnectorComponent)(self));
					LoadingTipStack.Hide();
					Log.Info((string)("connector timeout"));
					if (self.errFn != null)
					{
						break;
					}
					return;
				case 0:
					self.errFn(3, "连接超时！");
					return;
				}
				num = 0;
			}
		}

		public static void CloseConnection(this ConnectorComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ZoneSession)(((Entity)(((Entity)(self)).Root())).GetComponent<ZoneSession>())).ZoneLogout();
					((GCloudConnection)(self.conn)).Disconnect();
					self.conn = null;
					return;
				}
				Log.Info((string)("close connection"));
				if (self.conn != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static string GetGCloudMSDKErrTips(int errCode)
		{
						goto __obf_state_190_default;
			__obf_state_190_3:
				if (errCode != 3)
				{
					goto __obf_state_190_4;
				}
				return "连接超时";
			__obf_state_190_0:
				if (errCode == (9999))
				{
					return "网络繁忙，请稍后再试";
				}
				goto __obf_state_190_7;
			__obf_state_190_8:
				if (errCode != 107)
				{
					goto __obf_state_190_2;
				}
				goto IL_00d2;
			__obf_state_190_5:
				if (errCode == ExprUtility.Xor((1568782519), (1568782435)))
				{
					return "鉴权失败";
				}
				goto __obf_state_190_0;
			__obf_state_190_2:
				if (errCode != 2)
				{
					goto __obf_state_190_6;
				}
				goto IL_00d2;
			__obf_state_190_default:
				if (errCode != 106)
				{
					goto __obf_state_190_8;
				}
				goto IL_00d2;
			__obf_state_190_4:
				if (errCode == 4)
				{
					return "网络错误，请检查连接是否正常";
				}
				goto __obf_state_190_5;
			__obf_state_190_6:
				if (errCode != ExprUtility.Add((2138361805), (-2138361779)))
				{
					goto __obf_state_190_3;
				}
				goto IL_00d2;
			__obf_state_190_7:
				{
					return ZString.Concat((string)("网络异常:"), (errCode));
				}
			IL_00d2:
				return "授权失败";


		}

		public static bool IsConnected(this ConnectorComponent self)
		{
			int num = 2;
			GCloudConnection conn = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((GCloudConnection)(conn)).IsConnected;
				case 1:
					return (byte)(0) != 0;
				}
				conn = self.conn;
				num = ((conn == null) ? 1 : 0);
			}
		}
	}
}
