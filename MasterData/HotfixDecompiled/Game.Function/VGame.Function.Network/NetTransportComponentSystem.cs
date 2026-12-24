namespace VGame.Function.Network
{
	[FriendOf(typeof(NetTransportComponent))]
	public static class NetTransportComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendAsync>d__28<T> : IAsyncStateMachine where T : class, IMsg
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<T>> <>t__builder;

			public NetTransportComponent self;

			public uint cmdId;

			public IMsg message;

			public int connID;

			public NetworkErrorHandle errorCallback;

			public bool displayTip;

			public double timeout;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				NetworkResult<T> result;
				try
				{
					ETTask<IMsg> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<IMsg>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_017a;
					}
					uint num2 = ((MessageRouter)(self._router)).NextSerial((cmdId));
					bool flag = ((NetTransportComponent)(self)).Write((cmdId), (message), (num2), (connID));
					if (NetTransportComponent.LogNetHandler != null)
					{
						NetTransportComponent.LogNetHandler(message, cmdId, (byte)(1) != 0);
					}
					if (!flag)
					{
						if (errorCallback != null)
						{
							errorCallback((NET_ERROR_TYPE)2);
						}
						result = new NetworkResult<T>(null, 2);
					}
					else
					{
						SendMessageArgument sendMessageArgument = ((MessageRouter)(self._router)).AddUnicastCallback((cmdId), (IMsg)(message), (num2), ((displayTip ? ((byte)1) : ((byte)0))) != 0, (NetworkErrorHandle)(errorCallback), (timeout), (connID));
						if (sendMessageArgument != null)
						{
							awaiter = ((ETTask<IMsg>)(((SendMessageArgument)(sendMessageArgument)).Wait())).GetAwaiter();
							if (!((ETTask<IMsg>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_017a;
						}
						result = new NetworkResult<T>(null, 1);
					}
					goto end_IL_0007;
					IL_017a:
					IMsg msg = ((ETTask<IMsg>)(awaiter)).GetResult();
					result = ((msg != null) ? new NetworkResult<T>(msg as T, 0) : new NetworkResult<T>(null, NetTransportComponentSystem.IsConnAlive((NetTransportComponent)(self), (connID)) ? 3 : (4)));
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static uint GetConnOffset(this NetTransportComponent self, uint msgID)
		{
			int num = 4;
			int index = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					index = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0055;
				case 0:
					if (self._listConnOffsets[num2] <= msgID)
					{
						num = 6;
						break;
					}
					goto IL_0093;
				case 2:
					return (uint)ExprUtility.Multiply((-1691519837), (0));
				default:
					num = ((self._listConnOffsets.Count == 0) ? 2 : 1);
					break;
				case 6:
					index = num2;
					num2 += 1;
					goto IL_0055;
				case 3:
					if (num2 < self._listConnOffsets.Count)
					{
						num = 0;
						break;
					}
					goto IL_0093;
				case 5:
					{
						return self._listConnOffsets[index];
					}
					IL_0055:
					num = 3;
					break;
					IL_0093:
					num = 5;
					break;
				}
			}
		}

		private static void OnConnectedInitMsg(this NetTransportComponent self, uint connOffset)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					self._dictConnMsgID[connOffset] = connOffset;
					return;
				default:
					num = (self._dictConnMsgID.ContainsKey(connOffset) ? 1 : 0);
					break;
				case 0:
					self._dictConnMsgID.Add(connOffset, connOffset);
					self._listConnOffsets.Add(connOffset);
					self._listConnOffsets.Sort();
					return;
				}
			}
		}

		private static uint GetMsgIDByLastID(this NetTransportComponent self, uint lastID)
		{
			return ((NetTransportComponent)(self)).GetMsgID((NetTransportComponentSystem.GetConnOffset((NetTransportComponent)(self), (lastID))));
		}

		public static uint GetMsgID(this NetTransportComponent self, uint offset)
		{
			uint value = (uint)ExprUtility.Multiply((-1691519837), (0));
			self._dictConnMsgID.TryGetValue(offset, out value);
			return value;
		}

		public static void SetMsgID(this NetTransportComponent self, uint msgID, uint offset)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					self._dictConnMsgID[offset] = msgID;
					return;
				}
				if (self._dictConnMsgID.ContainsKey(offset))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void SetMsgID(this NetTransportComponent self, uint msgID)
		{
			((NetTransportComponent)(self)).SetMsgID((msgID), (NetTransportComponentSystem.GetConnOffset((NetTransportComponent)(self), (msgID))));
		}

		public static MessageRouter GetRouter(this NetTransportComponent self)
		{
			return self._router;
		}

		public static void _OnConnConnected(this NetTransportComponent self, GCloudConnection connection)
		{
						goto __obf_state_208_default;
			__obf_state_208_1:
				self._connectionsArr.Add(connection);
				goto IL_001a;
			__obf_state_208_default:
				if (!self._connectionsArr.Contains(connection))
				{
					goto __obf_state_208_1;
				}
				goto IL_001a;
			__obf_state_208_2:
				{
					NetTransportComponentSystem.OnConnectedInitMsg((NetTransportComponent)(self), (((GCloudConnection)(connection)).SERIAL_OFFSET));
					return;
				}
			IL_001a:
				goto __obf_state_208_2;


		}

		public static void _OnConnDisconnected(this NetTransportComponent self, GCloudConnection connection)
		{
						goto __obf_state_209_default;
			__obf_state_209_default:
				if (self._connectionsArr.Contains(connection))
				{
					goto __obf_state_209_2;
				}
				goto IL_0039;
			__obf_state_209_2:
				self._connectionsArr.Remove(connection);
				goto IL_0039;
			__obf_state_209_1:
				{
					((MessageRouter)(self._router)).ClearUnicastCallbacks((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((GCloudConnection)(connection)).ID), (NET_ERROR_TYPE)(4));
					return;
				}
			IL_0039:
				goto __obf_state_209_1;


		}

		public unsafe static void OnConnRead(this NetTransportComponent self, MemoryStream receiveStream)
		{
			int num = 2;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!NetTransportComponentSystem.DealServerSeq((NetTransportComponent)(self)))
					{
						goto IL_002e;
					}
					goto IL_008b;
				case 4:
					((MessageQueue)(self._messageQueue)).AddMessage((self._recentHead.cmdId), (self._recentHead.serial), (obj));
					goto IL_002e;
				case 1:
					if (NetTransportComponentSystem.Read((NetTransportComponent)(self), (MemoryStream)(receiveStream), out *(object*)((UIntPtr)(&obj))))
					{
						if (!NetTransportComponent.isOldNet)
						{
							num = 3;
							continue;
						}
						goto IL_008b;
					}
					return;
				case 0:
					self._recentHead = null;
					break;
				default:
					{
						obj = null;
						break;
					}
					IL_008b:
					num = 4;
					continue;
					IL_002e:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		private static bool DealServerSeq(this NetTransportComponent self)
		{
			int num;
			if (NetTransportComponent.HasLoginCmd)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_01b5;
			IL_01b5:
			num = 3;
			goto IL_000b;
			IL_000b:
			uint num2 = default;
			uint num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 1:
					((NetTransportComponent)(self)).SetMsgID((self._recentHead.MessageId), (num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					if (self._recentHead.serial != 0)
					{
						num = 11;
						continue;
					}
					goto IL_015b;
				case 2:
					((NetTransportComponent)(self)).SetMsgID((self._recentHead.MessageId), (num2));
					return (byte)(1) != 0;
				case 10:
					((NetTransportComponent)(self)).ReSetMsgID(((uint)ExprUtility.Multiply((-1691519837), (0))));
					break;
				case 13:
					num2 = NetTransportComponentSystem.GetConnOffset((NetTransportComponent)(self), (self._recentHead.MessageId));
					num3 = ((NetTransportComponent)(self)).GetMsgID((num2));
					num = ((num3 != 0) ? 7 : 2);
					continue;
				case 7:
					num = ((ExprUtility.Add(((int)num3), (1)) == (int)self._recentHead.MessageId) ? 1 : 12);
					continue;
				case 6:
					if (((MessageRouter)(self._router)).IsPopNetError())
					{
						num = 8;
						continue;
					}
					goto IL_015b;
				default:
					if (self._recentHead.cmdId == NetTransportComponent.LoginCmdId)
					{
						num = 10;
						continue;
					}
					break;
				case 4:
					num = ((self._recentHead.MessageId == 0) ? 0 : 13);
					continue;
				case 0:
					return (byte)(1) != 0;
				case 11:
					if (!((MessageRouter)(self._router)).HasExsitSerial((self._recentHead.serial)))
					{
						num = 5;
						continue;
					}
					goto IL_015b;
				case 3:
					Log.Info((string)(ZString.Concat((string)("Network:recieve: msgID:"), (self._recentHead.MessageId), (string)("  cmd:"), (self._recentHead.cmdId))));
					if (((MessageRouter)(self._router)).IsPopNetError != null)
					{
						num = 6;
						continue;
					}
					goto IL_015b;
				case 12:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_015b:
					num = 4;
					continue;
				}
				break;
			}
			goto IL_01b5;
		}

		public static GCloudConnection GetConnection(this NetTransportComponent self, int connID)
		{
			GCloudConnection value = null;
			self._connectionDict.TryGetValue(connID, out value);
			return value;
		}

		public static void setDefaultConnection(this NetTransportComponent self, GCloudConnection conn)
		{
			int num = 3;
			MessageRouter messageRouter3 = default;
			MessageRouter messageRouter = default;
			int num2 = default;
			while (true)
			{
				MessageRouter messageRouter2;
				int num3;
				switch (num)
				{
				case 1:
					messageRouter2 = messageRouter3;
					num3 = -1;
					goto IL_006a;
				case 2:
					messageRouter2 = messageRouter3;
					num3 = ((GCloudConnection)(self._defaultConn)).ID;
					goto IL_006a;
				case 0:
					{
						((MessageRouter)(messageRouter)).DefaultConnID = (num2);
						return;
					}
					IL_006a:
					num2 = num3;
					messageRouter = messageRouter2;
					num = 0;
					continue;
				}
				self._defaultConn = conn;
				MessageRouter router = self._router;
				if (self._defaultConn != null)
				{
					messageRouter3 = router;
					num = 2;
				}
				else
				{
					messageRouter3 = router;
					num = 1;
				}
			}
		}

		public static void RegisterCmdType(this NetTransportComponent self, uint cmdId, System.Type classtype)
		{
			((MessageTypeProvider)(self._typeProvider)).RegisterCmdType((cmdId), (System.Type)(classtype));
		}

		public static void RemoveCmdType(this NetTransportComponent self, uint cmdId)
		{
			((MessageTypeProvider)(self._typeProvider)).RemoveCmdType((cmdId));
		}

		public static System.Type GetCmdType(this NetTransportComponent self, uint cmdId)
		{
			System.Type value = null;
			self._typeProvider.TryGetValue(cmdId, out value);
			return value;
		}

		public static void AddMessageCallback(this NetTransportComponent self, uint cmdId, NetworkMessageHandle handle)
		{
			((MessageRouter)(self._router)).AddMessageCallback((cmdId), (NetworkMessageHandle)(handle));
		}

		public static void RemoveMessageCallback(this NetTransportComponent self, uint cmdId, NetworkMessageHandle handle)
		{
			((MessageRouter)(self._router)).RemoveMessageCallback((cmdId), (NetworkMessageHandle)(handle));
		}

		public static void ReSetMsgID(this NetTransportComponent self, uint connOffset)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._dictConnMsgID.ContainsKey(connOffset))
					{
						break;
					}
					return;
				case 0:
					self._dictConnMsgID[connOffset] = (uint)(0);
					return;
				}
				num = 0;
			}
		}

		private unsafe static bool Read(this NetTransportComponent self, MemoryStream stream, out object message)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					message = null;
					num = ((stream.Length <= stream.Position) ? 3 : 2);
					break;
				case 2:
					if (self._recentHead == null)
					{
						num = 0;
						break;
					}
					goto IL_0053;
				case 1:
					return ((NetTransportComponent)(self)).TryReadBody((ClientHead)(self._recentHead), (MemoryStream)(stream), out message);
				case 4:
					return (byte)(0) != 0;
				case 0:
					if (!NetTransportComponentSystem.TryReadHead((NetTransportComponent)(self), (MemoryStream)(stream), out self._recentHead))
					{
						num = 4;
						break;
					}
					goto IL_0053;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0053:
					num = 1;
					break;
				}
			}
		}

		private static bool TryReadHead(this NetTransportComponent self, MemoryStream stream, out ClientHead head)
		{
			int num = 6;
			int num2 = default;
			long position = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 >= ExprUtility.Xor((-188772189), (-188771165)))
					{
						goto IL_0058;
					}
					num = 1;
					break;
				case 0:
					stream.Position = position + ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0031;
				case 2:
					position = stream.Position;
					if ((int)(stream.Length - position) >= ClientHead.HeadLength)
					{
						num = 5;
						break;
					}
					goto IL_0058;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num2 = 0;
					head = null;
					goto IL_00d4;
				case 1:
					stream.Read(self.HeadBuffer, 0, ClientHead.HeadLength);
					num = ((!ClientHead.CheckMagicCode((self.HeadBuffer))) ? 0 : 4);
					break;
				case 4:
					flag = (byte)(0) != 0;
					goto IL_0031;
				case 7:
					{
						head = ClientHead.ConvertFromByte((self.HeadBuffer));
						return (byte)(1) != 0;
					}
					IL_0058:
					num = 3;
					break;
					IL_00d4:
					num = 2;
					break;
					IL_0031:
					if (!flag)
					{
						num = 7;
						break;
					}
					goto IL_00d4;
				}
			}
		}

		public static bool TryReadBody(this NetTransportComponent self, ClientHead head, MemoryStream stream, out object message)
		{
			int num = 1;
			int num3 = default;
			byte[] buffer = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					self.ReceiveMessageStream.SetLength(0);
					Log.Warning((string)(ZString.Concat((string)("返回cmdID消息类型未注册。请在NetworkManager.registerTypes()方法中添加cmdID到返回消息类型的映射。\n    CmdId = "), (string)(self._recentHead.cmdId.ToString("X2")))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num3 = 0;
					goto IL_0089;
				case 6:
				{
					self.ReceiveMessageStream.Write(buffer, num2, num3);
					self.ReceiveMessageStream.Position = 0;
					self._typeProvider.TryGetValue(head.cmdId, out var value);
					if (value == null)
					{
						num = 5;
						break;
					}
					try
					{
						switch (0)
						{
						default:
							message = Activator.CreateInstance(value);
							((IMessage)((IMessage)message)).MergeFrom((Stream)(self.ReceiveMessageStream));
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex));
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
					}
					if (NetTransportComponent.LogNetHandler != null)
					{
						num = 1;
						goto IL_022c;
					}
					goto IL_0260;
				}
				case 3:
					buffer = stream.GetBuffer();
					stream.Position = num2 + num3;
					if (head.format == ClientHeadFormatType.Protobuf)
					{
						num = 6;
						break;
					}
					goto IL_02a0;
				default:
					message = null;
					num2 = (int)stream.Position;
					num3 = (int)head.bodyLen;
					if (num3 < 0)
					{
						num = 0;
						break;
					}
					goto IL_0089;
				case 2:
					{
						num = (((int)(stream.Length - num2) < num3) ? 4 : 3);
						break;
					}
					IL_0260:
					num = 2;
					goto IL_022c;
					IL_022c:
					switch (num)
					{
					case 2:
						goto IL_0269;
					case 0:
						return (byte)(1) != 0;
					}
					NetTransportComponent.LogNetHandler(message, head.cmdId, (byte)(0) != 0);
					goto IL_0260;
					IL_0269:
					self.ReceiveMessageStream.SetLength(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_02a0;
					IL_02a0:
					num = 0;
					goto IL_022c;
					IL_0089:
					num = 2;
					break;
				}
			}
		}

		public static void clearStreams(this NetTransportComponent self)
		{
			self.sendMessageBodyStream.Position = ExprUtility.Multiply((-1691519837), (0));
			self.sendMessageBodyStream.SetLength(0);
		}

		public static void Update(this NetTransportComponent self)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GCloudConnection)(self._connectionsArr[num2])).DoReceive();
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0065;
				default:
					num2 = 0;
					goto IL_0065;
				case 0:
					num = ((num2 >= self._connectionsArr.Count) ? 2 : 1);
					break;
				case 2:
					{
						((MessageQueue)(self._messageQueue)).Distribute();
						((MessageRouter)(self._router)).OnNetworkRequestLoadingCheck();
						((MessageRouter)(self._router)).OnTimeoutCheck();
						return;
					}
					IL_0065:
					num = 0;
					break;
				}
			}
		}

		public static GCloudConnection Disconnect(this NetTransportComponent self, int connID = -1)
		{
			GCloudConnection gCloudConnection = ((NetTransportComponent)(self)).GetConnection((connID));
			return ((NetTransportComponent)(self)).Disconnect((GCloudConnection)(gCloudConnection));
		}

		public static GCloudConnection Disconnect(this NetTransportComponent self, GCloudConnection conn)
		{
			if (conn != null)
			{
				switch (0)
				{
				}
				((GCloudConnection)(conn)).Disconnect();
			}
			return conn;
		}

		public static bool Send(this NetTransportComponent self, uint cmdId, IMessage message, int v, int connID)
		{
			uint num = ((MessageRouter)(self._router)).NextSerial((cmdId));
			return ((NetTransportComponent)(self)).Write((cmdId), (message), (num), (connID));
		}

		public static SendMessageArgument Send(this NetTransportComponent self, uint cmdId, IMsg message, bool displayTip, NetworkErrorHandle errorCallback, double timeout, int connID)
		{
			int num = 4;
			uint num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					errorCallback((NET_ERROR_TYPE)2);
					break;
				default:
					num2 = ((MessageRouter)(self._router)).NextSerial((cmdId));
					num3 = (((NetTransportComponent)(self)).Write((cmdId), (message), (num2), (connID)) ? 1 : 0);
					if (NetTransportComponent.LogNetHandler != null)
					{
						num4 = num3;
						num = 3;
						continue;
					}
					goto IL_00cb;
				case 0:
					if (num4 == 0)
					{
						if (errorCallback != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					num = 1;
					continue;
				case 3:
					num3 = num4;
					NetTransportComponent.LogNetHandler(message, cmdId, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					goto IL_00cb;
				case 1:
					{
						return ((MessageRouter)(self._router)).AddUnicastCallback((cmdId), (IMsg)(message), (num2), ((displayTip ? ((byte)1) : ((byte)0))) != 0, (NetworkErrorHandle)(errorCallback), (timeout), (connID));
					}
					IL_00cb:
					num4 = num3;
					num = 0;
					continue;
				}
				break;
			}
			return null;
		}

		[AsyncStateMachine(typeof(<SendAsync>d__28<>))]
		public static ETTask<NetworkResult<T>> SendAsync<T>(this NetTransportComponent self, uint cmdId, IMsg message, bool displayTip, NetworkErrorHandle errorCallback, double timeout, int connID) where T : class, IMsg
		{
			<SendAsync>d__28<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<T>>.Create();
			stateMachine.self = self;
			stateMachine.cmdId = cmdId;
			stateMachine.message = message;
			stateMachine.displayTip = displayTip;
			stateMachine.errorCallback = errorCallback;
			stateMachine.timeout = timeout;
			stateMachine.connID = connID;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static bool IsConnAlive(this NetTransportComponent self, int connID)
		{
			int num = 3;
			GCloudConnection value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((GCloudConnection)(value)).IsConnected;
				default:
					value = self._defaultConn;
					if (connID != -1)
					{
						num = 2;
						break;
					}
					goto IL_003a;
				case 2:
					self._connectionDict.TryGetValue(connID, out value);
					goto IL_003a;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_003a:
					num = ((value == null) ? 1 : 0);
					break;
				}
			}
		}

		public static bool Write(this NetTransportComponent self, uint cmdId, object message, uint serialNumber = 0u, int connID = -1)
		{
			int num = 5;
			byte[] array = default;
			uint num2 = default;
			GCloudConnection value = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((NetTransportComponent)(self)).SetMsgID((self._send_head.MessageId - (uint)(1)));
					break;
				case 3:
					array = message as byte[];
					if (array != null)
					{
						num = 4;
						continue;
					}
					goto IL_0108;
				case 0:
					((IMessage)((IMessage)message)).WriteTo((Stream)(self.sendMessageBodyStream));
					goto IL_0108;
				case 7:
					((NetTransportComponent)(self)).clearStreams();
					self._send_head.cmdId = cmdId;
					self._send_head.zoneId = ((NetTransportComponent)(self)).ZoneId;
					num2 = ((GCloudConnection)(value)).SERIAL_OFFSET;
					num = ((!NetTransportComponent.isOldNet) ? 9 : 10);
					continue;
				case 10:
					self._send_head.MessageId = (uint)ExprUtility.Add(((int)((NetTransportComponent)(self)).GetMsgID((num2))), (ExprUtility.Xor((-2097817526), (-2097817525))));
					((NetTransportComponent)(self)).SetMsgID((self._send_head.MessageId));
					goto IL_0208;
				case 4:
					self.sendMessageBodyStream.Write(array, 0, array.Length);
					goto IL_0108;
				case 11:
					num = ((message is byte[]) ? 3 : 0);
					continue;
				case 8:
					self._connectionDict.TryGetValue(connID, out value);
					goto IL_00f1;
				case 9:
					self._send_head.MessageId = ((NetTransportComponent)(self)).GetMsgID((num2));
					goto IL_0208;
				default:
					flag = (byte)(0) != 0;
					value = self._defaultConn;
					if (connID != -1)
					{
						num = 8;
						continue;
					}
					goto IL_00f1;
				case 2:
					self._send_head.bodyLen = (uint)self.sendMessageBodyStream.Length;
					self._send_head.serial = serialNumber;
					flag = ((GCloudConnection)(value)).DoSend((ClientHead)(self._send_head), (message), (MemoryStream)(self.sendMessageBodyStream));
					if (NetTransportComponent.isOldNet && !flag)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					{
						if (((GCloudConnection)(value)).TryDoSend((cmdId)))
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_0208:
					num = 11;
					continue;
					IL_00f1:
					if (value != null)
					{
						num = 6;
						continue;
					}
					break;
					IL_0108:
					num = 2;
					continue;
				}
				break;
			}
			return flag;
		}

		public static GCloudConnection CreateConnection(this NetTransportComponent self, int connID = -1, string url = "", bool isDefault = true, int classType = 0, bool autoDis = true)
		{
			int num = 2;
			GCloudConnection gCloudConnection = default;
			GCloudConnection gCloudConnection3 = default;
			GCloudConnection gCloudConnection5 = default;
			object obj = default;
			while (true)
			{
				GCloudConnection gCloudConnection4;
				string text;
				switch (num)
				{
				default:
					gCloudConnection = null;
					if (connID != -1)
					{
						num = 5;
						continue;
					}
					goto IL_0032;
				case 5:
					gCloudConnection = ((NetTransportComponent)(self)).GetConnection((connID));
					goto IL_0032;
				case 8:
					gCloudConnection4 = gCloudConnection3;
					text = NetTransportComponent.EPConfig.Url;
					goto IL_0216;
				case 7:
				{
					System.Type value = null;
					self.CONNECTION_CLS_TYPES.TryGetValue(classType, out value);
					System.Type type2 = value;
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((534392742));
					Entity entity = ((Entity)(self)).AddChild((System.Type)(type2), (((byte)num2)) != 0);
					TraceRt.ViewExit();
					gCloudConnection = entity as GCloudConnection;
					GCloudConnection gCloudConnection6 = gCloudConnection;
					((GCloudConnection)(gCloudConnection6)).OnConnectedCallback = (OnConnectedDelegate)((OnConnectedDelegate)Delegate.Combine(((GCloudConnection)(gCloudConnection6)).OnConnectedCallback, new OnConnectedDelegate(self._OnConnConnected)));
					GCloudConnection gCloudConnection7 = gCloudConnection;
					((GCloudConnection)(gCloudConnection7)).OnDisconnectedCallback = (OnDisconnectedDelegate)((OnDisconnectedDelegate)Delegate.Combine(((GCloudConnection)(gCloudConnection7)).OnDisconnectedCallback, new OnDisconnectedDelegate(self._OnConnDisconnected)));
					GCloudConnection gCloudConnection8 = gCloudConnection;
					((GCloudConnection)(gCloudConnection8)).OnDatagramArrive = (OnDatagramArriveDelegate)((OnDatagramArriveDelegate)Delegate.Combine(((GCloudConnection)(gCloudConnection8)).OnDatagramArrive, new OnDatagramArriveDelegate(self.OnConnRead)));
					((GCloudConnection)(gCloudConnection)).ID = (connID);
					self._connectionDict.Add(connID, gCloudConnection);
					goto IL_01cb;
				}
				case 1:
					((GCloudConnection)(gCloudConnection5)).URL = (string)(obj);
					if (isDefault)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					((GCloudConnection)(gCloudConnection)).DisconnectError = (0);
					((NetTransportComponent)(self)).Disconnect((GCloudConnection)(gCloudConnection));
					goto IL_01cb;
				case 6:
					gCloudConnection4 = gCloudConnection3;
					text = url;
					goto IL_0216;
				case 4:
				{
					GCloudConnection gCloudConnection2 = gCloudConnection;
					if (!string.IsNullOrEmpty(url))
					{
						gCloudConnection3 = gCloudConnection2;
						num = 6;
					}
					else
					{
						gCloudConnection3 = gCloudConnection2;
						num = 8;
					}
					continue;
				}
				case 3:
					{
						((NetTransportComponent)(self)).setDefaultConnection((GCloudConnection)(gCloudConnection));
						break;
					}
					IL_01cb:
					num = 4;
					continue;
					IL_0032:
					if (gCloudConnection != null)
					{
						if (autoDis)
						{
							num = 0;
							continue;
						}
						goto IL_01cb;
					}
					num = 7;
					continue;
					IL_0216:
					obj = text;
					gCloudConnection5 = gCloudConnection4;
					num = 1;
					continue;
				}
				break;
			}
			return gCloudConnection;
		}
	}
}
