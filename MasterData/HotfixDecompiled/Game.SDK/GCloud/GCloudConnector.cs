namespace GCloud
{
	internal class GCloudConnector : ApolloObject, IConnector
	{
		private ConnectorType connectorType;

		private int threadMode;

		private bool autoReconnect;

		private int msgMask;

		private bool nativeCreated;

		private PingResult pingResult;

		private byte[] pingBuffer;

		public bool Connected { get; private set; }

		public event ResultEventHandler ConnectEvent;

		public event ResultEventHandler DisconnectEvent;

		public event ResultEventHandler RelayConnectEvent;

		public event RecvedDataEventHandler RecvedDataEvent;

		public event RecvedUDPDataEventHandler RecvedUDPDataEvent;

		public event RouteChangedEventHandler RouteChangedEvent;

		public event StateChangedEventHandler StateChangedEvent;

		public event PingEventHandler PingEvent;

		public GCloudConnector(ConnectorType type, int threadMode, bool autoReconnect, int msgMask)
		{
			this.threadMode = threadMode;
			this.autoReconnect = autoReconnect;
			connectorType = type;
			this.msgMask = msgMask;
			pingResult = new PingResult();
			Connected = false;
			nativeCreated = false;
		}

		public ConnectorResult Initialize(ConnectorInitInfo initInfo)
		{
			if (!nativeCreated && gcloud_connector_create(ObjectId, connectorType, threadMode, autoReconnect, msgMask) == ConnectorErrorCode.Success)
			{
				nativeCreated = true;
			}
			if (!nativeCreated)
			{
				return new ConnectorResult(ConnectorErrorCode.Unknown);
			}
			if (!initInfo.Encode(out var buffer))
			{
				return new ConnectorResult(ConnectorErrorCode.InvalidArgument);
			}
			return new ConnectorResult(gcloud_connector_initialize(ObjectId, connectorType, buffer, buffer.Length));
		}

		public ConnectorResult Connect(int channel, string url, bool clearBuffer = true)
		{
			return new ConnectorResult(gcloud_connector_connect(ObjectId, channel, url, clearBuffer));
		}

		public ConnectorResult Connect(int channel, List<string> srvUrls, bool clearBuffer = true)
		{
			if (srvUrls == null || srvUrls.Count == 0)
			{
				return new ConnectorResult(ConnectorErrorCode.InvalidArgument);
			}
			if (!new StringList(srvUrls).Encode(out var buffer))
			{
				return new ConnectorResult(ConnectorErrorCode.InvalidArgument);
			}
			return new ConnectorResult(gcloud_connector_connectIPs(ObjectId, channel, buffer, buffer.Length, clearBuffer));
		}

		public ConnectorResult RelayConnect()
		{
			return new ConnectorResult(gcloud_connector_relayconnect(ObjectId));
		}

		public ConnectorResult Disconnect()
		{
			return new ConnectorResult(gcloud_connector_disconnect(ObjectId));
		}

		public bool Write(byte[] data, int len)
		{
			if (data == null)
			{
				return false;
			}
			if (!Connected)
			{
				return false;
			}
			if (len > data.Length || len < 0)
			{
				len = data.Length;
			}
			return gcloud_connector_writeData(ObjectId, data, len, rawUdp: false, 0u);
		}

		public bool WriteRoute(byte[] data, int dataLen, RouteInfoBase routeInfo)
		{
			if (data == null)
			{
				return false;
			}
			if (!Connected)
			{
				return false;
			}
			if (dataLen > data.Length || dataLen < 0)
			{
				dataLen = data.Length;
			}
			routeInfo.Encode(out var buffer);
			if (buffer == null)
			{
				return false;
			}
			return gcloud_connector_writeRoute(ObjectId, data, dataLen, routeInfo.RouteType, buffer, buffer.Length);
		}

		public bool WriteUDP(byte[] data, int len = -1, uint flags = 0u)
		{
			if (data == null)
			{
				return false;
			}
			if (!Connected)
			{
				return false;
			}
			if (len == -1)
			{
				len = data.Length;
			}
			return gcloud_connector_writeData(ObjectId, data, len, rawUdp: true, flags);
		}

		public bool Read(ref byte[] buffer, ref int realLength)
		{
			if (buffer == null)
			{
				return false;
			}
			int size = buffer.Length;
			bool flag = gcloud_connector_readData(ObjectId, buffer, ref size, rawUdp: false);
			if (flag)
			{
				if (size == 0)
				{
					return false;
				}
				realLength = size;
			}
			return flag;
		}

		public bool ReadUDP(ref byte[] buffer, ref int realLength)
		{
			if (buffer == null)
			{
				return false;
			}
			int size = buffer.Length;
			bool flag = gcloud_connector_readData(ObjectId, buffer, ref size, rawUdp: true);
			if (flag)
			{
				if (size == 0)
				{
					return false;
				}
				realLength = size;
			}
			return flag;
		}

		public int SendPing()
		{
			return gcloud_connector_sendPing(ObjectId);
		}

		public void SetProtocolVersion(int headVersion, int bodyVersion)
		{
			gcloud_connector_set_protocol_version(ObjectId, headVersion, bodyVersion);
		}

		public void SetAuthInfo(AuthType type, int channel, string appid, string openid, string token, string extInfo = "")
		{
			gcloud_connector_set_authInfo(ObjectId, type, appid, channel, openid, token, extInfo);
		}

		public void SetClientType(ClientType type)
		{
			gcloud_connector_set_clientType(ObjectId, type);
		}

		public void SetSockLinger(int linger)
		{
			gcloud_connector_set_sockLinger(ObjectId, linger);
		}

		public void SetRouteInfo(RouteInfoBase routeInfo)
		{
			routeInfo.Encode(out var buffer);
			if (buffer != null)
			{
				gcloud_connector_setRouteInfo(ObjectId, routeInfo.RouteType, buffer, buffer.Length);
			}
		}

		public void SetSyncInfo(uint reserve, byte[] data, int len)
		{
			gcloud_connector_set_syncInfo(ObjectId, reserve, data, len);
		}

		public bool GetConnectedInfo(ref ConnectedInfo info)
		{
			byte[] array = new byte[256];
			if (gcloud_connector_get_connectedInfo(ObjectId, array, 256))
			{
				return info.Decode(array);
			}
			return false;
		}

		public override void Destroy()
		{
			gcloud_connector_clear_observer(ObjectId);
			base.Destroy();
		}

		private ConnectorResult convertConnectorResult(byte[] data)
		{
			if (data == null)
			{
				return new ConnectorResult(ConnectorErrorCode.InvalidArgument);
			}
			ConnectorResult connectorResult = new ConnectorResult();
			connectorResult.Decode(data);
			return connectorResult;
		}

		private void OnConnected(byte[] data)
		{
			ConnectorResult connectorResult = convertConnectorResult(data);
			if (connectorResult == ConnectorErrorCode.Success)
			{
				Connected = true;
			}
			else
			{
				Connected = false;
			}
			if (ConnectEvent != null)
			{
				try
				{
					ConnectEvent(connectorResult);
				}
				catch (Exception)
				{
				}
			}
		}

		private void OnRelayConnectedProc(byte[] data)
		{
			ConnectorResult connectorResult = convertConnectorResult(data);
			if (connectorResult == ConnectorErrorCode.Success)
			{
				Connected = true;
			}
			else
			{
				Connected = false;
			}
			if (RelayConnectEvent != null)
			{
				try
				{
					RelayConnectEvent(connectorResult);
				}
				catch (Exception)
				{
				}
			}
		}

		private void OnDisconnectProc(byte[] data)
		{
			ConnectorResult connectorResult = convertConnectorResult(data);
			if (connectorResult.IsSuccess())
			{
				Connected = false;
			}
			if (DisconnectEvent != null)
			{
				try
				{
					DisconnectEvent(connectorResult);
				}
				catch (Exception)
				{
				}
			}
		}

		private void OnStateChangedProc(int state, byte[] resultdata)
		{
			ConnectorResult connectorResult = convertConnectorResult(resultdata);
			if (state == 2 && connectorResult.IsSuccess())
			{
				Connected = true;
			}
			else
			{
				Connected = false;
			}
			if (StateChangedEvent != null)
			{
				try
				{
					StateChangedEvent((ConnectorState)state, connectorResult);
				}
				catch (Exception)
				{
				}
			}
		}

		private void OnRouteChangedProc(string msg)
		{
			ulong serverId = ulong.Parse(msg);
			if (RouteChangedEvent != null)
			{
				try
				{
					RouteChangedEvent(serverId);
				}
				catch (Exception)
				{
				}
			}
		}

		public override void PerformVoidMethodWithId(int methodId)
		{
			switch (methodId)
			{
			case 1001:
				if (RecvedDataEvent != null)
				{
					try
					{
						RecvedDataEvent();
						break;
					}
					catch (Exception)
					{
						break;
					}
				}
				break;
			case 1002:
				if (RecvedUDPDataEvent != null)
				{
					try
					{
						RecvedUDPDataEvent();
						break;
					}
					catch (Exception)
					{
						break;
					}
				}
				break;
			}
		}

		public override void PerformVoidMethodWithBuffer(int methodId, IntPtr buffer, int len)
		{
			if (methodId != 1003 || !(buffer != IntPtr.Zero) || len <= 0 || len > 32)
			{
				return;
			}
			if (pingBuffer == null)
			{
				pingBuffer = new byte[32];
			}
			Marshal.Copy(buffer, pingBuffer, 0, len);
			pingResult.Decode(pingBuffer);
			if (PingEvent == null)
			{
				return;
			}
			try
			{
				PingEvent((int)pingResult.Sequence, pingResult.RTT);
			}
			catch (Exception)
			{
			}
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_connector_create(ulong objId, ConnectorType type, int threadMode, bool autoReconnect, int msgMask);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_connector_initialize(ulong objId, ConnectorType type, byte[] initInfo, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_connector_connect(ulong objId, int channel, string url, bool clear);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_connector_connectIPs(ulong objId, int channel, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, int size, bool clear);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_connector_relayconnect(ulong objId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_connector_disconnect(ulong objId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_connector_writeData(ulong objId, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, int size, bool rawUdp, uint flags);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_connector_readData(ulong objId, byte[] buff, ref int size, bool rawUdp);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_connector_writeRoute(ulong objId, [MarshalAs(UnmanagedType.LPArray)] byte[] dataBuff, int dataSize, RouteType type, [MarshalAs(UnmanagedType.LPArray)] byte[] routeInfo, int infoSize);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_connector_sendPing(ulong objId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_connector_set_authInfo(ulong objId, AuthType type, string appid, int channel, string openid, string token, string extInfo);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_connector_set_protocol_version(ulong objId, int headVersion, int bodyVersion);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_connector_set_clientType(ulong objId, ClientType type);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_connector_set_sockLinger(ulong objId, int linger);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_connector_setRouteInfo(ulong objId, RouteType type, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_connector_set_syncInfo(ulong objId, uint extInt, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_connector_get_connectedInfo(ulong objId, byte[] buff, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_connector_clear_observer(ulong objId);
	}
}
