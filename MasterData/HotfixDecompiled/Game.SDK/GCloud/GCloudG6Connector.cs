namespace GCloud
{
	internal class GCloudG6Connector : ApolloObject, IG6Connector
	{
		private bool manualUpdate;

		private bool nativeCreated;

		public bool Connected { get; private set; }

		public event ResultEventHandler ConnectEvent;

		public event ResultEventHandler DisconnectEvent;

		public event ResultEventHandler RelayConnectEvent;

		public event RecvedDataEventHandler RecvedDataEvent;

		public event StateChangedEventHandler StateChangedEvent;

		public GCloudG6Connector(bool manualUpdate)
		{
			this.manualUpdate = manualUpdate;
			Connected = false;
			nativeCreated = false;
		}

		public ConnectorResult Initialize(G6ConnectorInitInfo initInfo)
		{
			if (!nativeCreated && gcloud_g6connector_create(ObjectId, manualUpdate) == ConnectorErrorCode.Success)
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
			return new ConnectorResult(gcloud_g6connector_initialize(ObjectId, buffer, buffer.Length));
		}

		public ConnectorResult Connect(string url, bool clearBuffer = true)
		{
			return new ConnectorResult(gcloud_g6connector_connect(ObjectId, url, clearBuffer));
		}

		public ConnectorResult RelayConnect(bool force = false, bool clearBuffer = true)
		{
			return new ConnectorResult(gcloud_g6connector_relayconnect(ObjectId, force, clearBuffer));
		}

		public ConnectorResult Disconnect()
		{
			return new ConnectorResult(gcloud_g6connector_disconnect(ObjectId));
		}

		public bool CanRelayConnect()
		{
			return gcloud_g6connector_canRelayconnect(ObjectId);
		}

		public bool Write(G6ConnMessage msg)
		{
			if (msg == null)
			{
				return false;
			}
			if (!Connected)
			{
				return false;
			}
			if (msg.Len > msg.Msg.Length || msg.Len < 0)
			{
				msg.Len = msg.Msg.Length;
			}
			msg.Encode(out var buffer);
			if (buffer == null)
			{
				return false;
			}
			return gcloud_g6connector_writeData(ObjectId, msg.Msg, buffer, buffer.Length);
		}

		public bool Read(ref G6ConnMessage msg)
		{
			if (msg == null)
			{
				return false;
			}
			byte[] array = new byte[4096];
			int type = msg.Msg.Length;
			int infoSize = 4096;
			bool flag = gcloud_g6connector_readData(ObjectId, msg.Msg, ref type, array, ref infoSize);
			if (flag && !msg.Decode(array))
			{
				return false;
			}
			return flag;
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

		private void OnStateChangedProc(int state, byte[] data)
		{
			ConnectorResult connectorResult = convertConnectorResult(data);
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

		public override void PerformVoidMethodWithId(int methodId)
		{
			if (methodId == 1001 && RecvedDataEvent != null)
			{
				try
				{
					RecvedDataEvent();
				}
				catch (Exception)
				{
				}
			}
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_g6connector_create(ulong objId, bool manualUpdate);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_g6connector_initialize(ulong objId, byte[] initInfo, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_g6connector_connect(ulong objId, string url, bool clear);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_g6connector_relayconnect(ulong objId, bool force, bool clear);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern ConnectorErrorCode gcloud_g6connector_disconnect(ulong objId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_g6connector_canRelayconnect(ulong objId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_g6connector_writeData(ulong objId, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, [MarshalAs(UnmanagedType.LPArray)] byte[] info, int infoSize);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_g6connector_readData(ulong objId, byte[] buff, ref int type, byte[] info, ref int infoSize);
	}
}
