namespace VGame.Function.Network
{
	[FriendOf(typeof(MessageRouter))]
	public static class MessageRouterSystem
	{
		[EntitySystem]
		public class VGame_Model_Network_MessageRouter_AwakeSystem : AwakeSystem<MessageRouter>
		{
			protected override void Awake(MessageRouter self)
			{
				MessageRouterSystem.Awake((MessageRouter)(self));
			}
		}

		private const float NetworkRequestLoadingDelaySeconds = 1f;

		private static readonly int NetworkRequestLoadingCode = "NetworkRequestLoading".GetHashCode();

		[EntitySystem]
		private static void Awake(this MessageRouter self)
		{
		}

		private static bool HasDisplayTipRequestWaiting(this MessageRouter self)
		{
			switch (0)
			{
			default:
			{
				Dictionary<uint, SendMessageArgument>.ValueCollection.Enumerator enumerator = self.argDicts.Values.GetEnumerator();
				try
				{
					while (true)
					{
						IL_004f:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 2;
								continue;
							case 1:
								return (byte)(1) != 0;
							}
							if (enumerator.Current.displayTip)
							{
								num = 1;
								continue;
							}
							goto IL_004f;
							continue;
							end_IL_0033:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		private static bool TryGetOldestDisplayTipStartTime(this MessageRouter self, out float oldestStartTime)
		{
			switch (0)
			{
			default:
			{
				oldestStartTime = 1913848805;
				bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Dictionary<uint, SendMessageArgument>.ValueCollection.Enumerator enumerator = self.argDicts.Values.GetEnumerator();
				try
				{
					SendMessageArgument current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								oldestStartTime = current.starttime;
								flag = (byte)(1) != 0;
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return flag;
							case 3:
								if (!(current.starttime < oldestStartTime))
								{
									break;
								}
								goto IL_00ab;
							default:
								{
									current = enumerator.Current;
									if (!current.displayTip)
									{
										break;
									}
									if (flag)
									{
										num = 3;
										continue;
									}
									goto IL_00ab;
								}
								IL_00ab:
								num = 2;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe static void OnNetworkRequestLoadingCheck(this MessageRouter self)
		{
			int num = 11;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.networkRequestLoadingCode == -1)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					((MessageRouter)(self)).HideNetworkRequestLoading();
					return;
				default:
					if (((MessageRouter)(self)).IsPopNetError != null)
					{
						num = 10;
						break;
					}
					goto IL_0066;
				case 5:
					if (self.networkRequestLoadingCode != -1)
					{
						num = 2;
						break;
					}
					return;
				case 8:
					if (((MessageRouter)(self)).IsReconnecting != null)
					{
						num = 7;
						break;
					}
					goto IL_0100;
				case 9:
					MessageRouterSystem.ShowNetworkRequestLoading((MessageRouter)(self));
					return;
				case 7:
					if (((MessageRouter)(self)).IsReconnecting())
					{
						num = 5;
						break;
					}
					goto IL_0100;
				case 1:
					if (ET.Game.realtimeSinceStartup - num2 >= 1908845755)
					{
						num = 9;
						break;
					}
					return;
				case 3:
					((MessageRouter)(self)).HideNetworkRequestLoading();
					return;
				case 6:
					num = (MessageRouterSystem.TryGetOldestDisplayTipStartTime((MessageRouter)(self), out *(float*)((UIntPtr)(&num2))) ? 4 : 0);
					break;
				case 4:
					if (self.networkRequestLoadingCode == -1)
					{
						num = 1;
						break;
					}
					return;
				case 10:
					{
						if (((MessageRouter)(self)).IsPopNetError())
						{
							return;
						}
						goto IL_0066;
					}
					IL_0100:
					num = 6;
					break;
					IL_0066:
					num = 8;
					break;
				}
			}
		}

		private static void ShowNetworkRequestLoading(this MessageRouter self)
		{
			int num = 2;
			Action<int> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action2(self.networkRequestLoadingCode);
					return;
				default:
					if (self.networkRequestLoadingCode == -1)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					return;
				case 0:
				{
					self.networkRequestLoadingCode = NetworkRequestLoadingCode;
					Action<int> action = ((MessageRouter)(self)).ShowRequestLoading;
					if (action == null)
					{
						action2 = action;
						num = 3;
					}
					else
					{
						action2 = action;
						num = 1;
					}
					break;
				}
				}
			}
		}

		public static void HideNetworkRequestLoading(this MessageRouter self)
		{
			int num = 0;
			Action<int> action2 = default;
			int networkRequestLoadingCode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (self.networkRequestLoadingCode != -1)
					{
						num = 2;
						break;
					}
					return;
				case 3:
					action2(networkRequestLoadingCode);
					return;
				case 2:
				{
					networkRequestLoadingCode = self.networkRequestLoadingCode;
					self.networkRequestLoadingCode = -1;
					Action<int> action = ((MessageRouter)(self)).HideRequestLoading;
					if (action == null)
					{
						action2 = action;
						num = 1;
					}
					else
					{
						action2 = action;
						num = 3;
					}
					break;
				}
				}
			}
		}

		public static uint NextSerial(this MessageRouter self, uint cmdID)
		{
			CmdCacheInfo value = default;
						goto __obf_state_205_default;
			__obf_state_205_0:
				return value.serial;
			__obf_state_205_default:
				value = null;
				self.cmdSerialCache.TryGetValue(cmdID, out value);
				if (value != null)
				{
					goto __obf_state_205_2;
				}
				goto IL_004d;
			__obf_state_205_2:
				if (value.serial != 0)
				{
					goto __obf_state_205_0;
				}
				goto IL_004d;
			__obf_state_205_3:
				{
					self.currentSerial -= (uint)(1);
					return self.currentSerial;
				}
			IL_004d:
				goto __obf_state_205_3;


		}

		public static void Route(this MessageRouter self, uint cmdId, uint serial, object message)
		{
			if (message != null)
			{
				switch ((serial != 0) ? 1 : 0)
				{
				default:
					((MessageRouter)(self)).DispatchBroadcastMessage((message));
					break;
				case 1:
					MessageRouterSystem.DispatchUnicast((MessageRouter)(self), (cmdId), (serial), (message));
					break;
				}
			}
		}

		public static SendMessageArgument AddUnicastCallback(this MessageRouter self, uint cmdId, IMsg message, uint serial, bool displayTip = true, NetworkErrorHandle errorCallback = null, double timeout = 10.0, int connID = -1)
		{
			int num = 6;
			SendMessageArgument sendMessageArgument = default;
			SendMessageArgument sendMessageArgument4 = default;
			bool flag = default;
			CmdCacheInfo value = default;
			SendMessageArgument sendMessageArgument2 = default;
			int connID2 = default;
			while (true)
			{
				SendMessageArgument sendMessageArgument5;
				int num2;
				switch (num)
				{
				case 3:
					if (!self.argDicts.ContainsKey(serial))
					{
						num = 2;
						break;
					}
					return null;
				case 2:
				{
					sendMessageArgument = SendMessageArgument.BorrowArg();
					((SendMessageArgument)(sendMessageArgument)).OverrideArg((cmdId), (IMsg)(message), (serial), ((displayTip ? ((byte)1) : ((byte)0))) != 0, (NetworkErrorHandle)(errorCallback), (timeout));
					SendMessageArgument sendMessageArgument3 = sendMessageArgument;
					if (connID != -1)
					{
						sendMessageArgument4 = sendMessageArgument3;
						num = 9;
					}
					else
					{
						sendMessageArgument4 = sendMessageArgument3;
						num = 7;
					}
					break;
				}
				case 10:
					if (ExprUtility.Add((self.argDicts[serial].starttime), (self.argDicts[serial].timeout)) > (double)ET.Game.realtimeSinceStartup)
					{
						num = 4;
						break;
					}
					goto IL_019f;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (self.argDicts.ContainsKey(serial))
					{
						num = 10;
						break;
					}
					goto IL_019f;
				case 7:
					sendMessageArgument5 = sendMessageArgument4;
					num2 = self.defaultConnID;
					goto IL_01d5;
				case 9:
					sendMessageArgument5 = sendMessageArgument4;
					num2 = connID;
					goto IL_01d5;
				case 4:
					flag = (byte)(1) != 0;
					goto IL_019f;
				case 8:
					value = new CmdCacheInfo();
					value.cmdID = cmdId;
					self.cmdSerialCache.Add(cmdId, value);
					goto IL_0194;
				case 1:
					sendMessageArgument2.connID = connID2;
					value = null;
					self.cmdSerialCache.TryGetValue(cmdId, out value);
					if (value == null)
					{
						num = 8;
						break;
					}
					goto IL_0194;
				case 5:
					LoadingTipStack.Show((string)("数据请求中"));
					goto IL_0144;
				case 0:
					{
						value.serial = serial;
						value.sendtime = ET.Game.realtimeSinceStartup;
						self.argDicts.Add(serial, sendMessageArgument);
						return sendMessageArgument;
					}
					IL_0194:
					num = 0;
					break;
					IL_01d5:
					connID2 = num2;
					sendMessageArgument2 = sendMessageArgument5;
					num = 1;
					break;
					IL_0144:
					num = 3;
					break;
					IL_019f:
					if (displayTip && !flag)
					{
						num = 5;
						break;
					}
					goto IL_0144;
				}
			}
		}

		private static bool DispatchUnicast(this MessageRouter self, uint cmdId, uint serial, object message)
		{
			int num = 6;
			SendMessageArgument value = default;
			uint cmdId2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (value.displayTip)
					{
						LoadingTipStack.Hide();
					}
					num = 2;
					break;
				case 9:
					((MessageRouter)(self)).HideNetworkRequestLoading();
					goto IL_0181;
				case 3:
					self.dispatchSerial = (uint)(0);
					return (byte)(1) != 0;
				case 2:
					cmdId2 = value.cmdId;
					if (self.cmdSerialCache.ContainsKey(cmdId2))
					{
						num = 0;
						break;
					}
					goto IL_004a;
				default:
					self.dispatchSerial = serial;
					value = null;
					self.argDicts.TryGetValue(serial, out value);
					if (value != null)
					{
						num = 5;
						break;
					}
					goto IL_01e4;
				case 1:
					Log.Warning((string)(ZString.Format((string)("[MessageRouter] 回包命令不匹配，按广播处理。serial:{0}, expectedCmd:{1}, actualCmd:{2}, messageType:{3}"), (serial), (value.cmdId), (cmdId), (string)(message.GetType().Name))));
					self.dispatchSerial = (uint)(0);
					((MessageRouter)(self)).DispatchBroadcastMessage((message));
					return (byte)(0) != 0;
				case 0:
					self.cmdSerialCache.Remove(cmdId2);
					goto IL_004a;
				case 5:
					if (value.cmdId != cmdId)
					{
						num = 1;
						break;
					}
					goto IL_01e4;
				case 10:
					if (!MessageRouterSystem.HasDisplayTipRequestWaiting((MessageRouter)(self)))
					{
						num = 9;
						break;
					}
					goto IL_0181;
				case 7:
					self.argDicts.Remove(serial);
					((SendMessageArgument)(value)).SetResult((IMsg)(message as IMsg));
					SendMessageArgument.ReturnArg((SendMessageArgument)(value));
					if (value.displayTip)
					{
						num = 10;
						break;
					}
					goto IL_0181;
				case 4:
					{
						self.dispatchSerial = (uint)(0);
						return (byte)(0) != 0;
					}
					IL_004a:
					num = 7;
					break;
					IL_01e4:
					num = ((value == null) ? 4 : 8);
					break;
					IL_0181:
					num = 3;
					break;
				}
			}
		}

		public static void ClearUnicastCallbacks(this MessageRouter self, bool callTO = true, int connID = -1, NET_ERROR_TYPE errortype = NET_ERROR_TYPE.NET_DISCONNECTED)
		{
			int num = 0;
			int count = default;
			SendMessageArgument current = default;
			bool flag = default;
			int num2 = default;
			uint serial = default;
			SendMessageArgument sendMessageArgument = default;
			NetworkErrorHandle errorCallback = default;
			while (true)
			{
				switch (num)
				{
				default:
					count = self.argDicts.Count;
					self.cmdSerialCache.Clear();
					if (count > ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					goto IL_01d0;
				case 1:
					{
						self.deleteArgs.Clear();
						Dictionary<uint, SendMessageArgument>.ValueCollection.Enumerator enumerator = self.argDicts.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d1:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (current.connID != connID)
										{
											break;
										}
										goto IL_009b;
									case 1:
										self.deleteArgs.Add(current);
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0082;
									default:
										{
											current = enumerator.Current;
											if (connID != -1)
											{
												num = 3;
												continue;
											}
											goto IL_009b;
										}
										IL_009b:
										num = 1;
										continue;
									}
									goto IL_00d1;
									continue;
									end_IL_0082:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 7;
						goto IL_012e;
					}
					IL_012e:
					while (true)
					{
						switch (num)
						{
						case 1:
							self.currentSerial = (uint)(-2);
							return;
						case 9:
							flag = (byte)(1) != 0;
							count = self.deleteArgs.Count;
							num2 = 0;
							goto IL_01dc;
						case 15:
							flag = (byte)(0) != 0;
							LoadingTipStack.Hide();
							goto IL_026c;
						case 10:
							self.argDicts.Remove(serial);
							goto IL_01e8;
						case 14:
							if (count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 6;
								continue;
							}
							break;
						case 18:
							if (!((ETTask<IMsg>)(sendMessageArgument.tcs)).IsCompleted)
							{
								num = 2;
								continue;
							}
							goto IL_02ea;
						case 4:
							num = ((num2 < count) ? 17 : 14);
							continue;
						case 2:
							((SendMessageArgument)(sendMessageArgument)).SetResult((IMsg)(null));
							goto IL_02ea;
						case 13:
							UnityEngine.Debug.Log((ZString.Concat((string)("ClearUnicastCallbacks:"), (sendMessageArgument.cmdId))));
							errorCallback = sendMessageArgument.errorCallback;
							serial = sendMessageArgument.serial;
							if (connID != -1)
							{
								num = 10;
								continue;
							}
							goto IL_01e8;
						case 17:
							sendMessageArgument = self.deleteArgs[num2];
							if (connID == -1)
							{
								if (flag)
								{
									num = 8;
									continue;
								}
								goto IL_026c;
							}
							num = 5;
							continue;
						case 8:
							if (sendMessageArgument.displayTip)
							{
								num = 15;
								continue;
							}
							goto IL_026c;
						case 16:
							SendMessageArgument.ReturnArg((SendMessageArgument)(sendMessageArgument));
							if (callTO && errorCallback != null)
							{
								num = 11;
								continue;
							}
							goto IL_0366;
						case 3:
							if (sendMessageArgument.tcs != null)
							{
								num = 18;
								continue;
							}
							goto IL_02ea;
						case 19:
							num2 = ExprUtility.Add((num2), (1));
							goto IL_01dc;
						case 11:
							errorCallback(errortype);
							goto IL_0366;
						default:
							if (connID == -1)
							{
								num = 0;
								continue;
							}
							goto IL_03a7;
						case 6:
							((MessageRouter)(self)).HideNetworkRequestLoading();
							break;
						case 12:
							if (self.currentSerial <= (uint)(1000000))
							{
								num = 1;
								continue;
							}
							return;
						case 0:
							self.argDicts.Clear();
							goto IL_03a7;
						case 5:
							{
								if (sendMessageArgument.displayTip)
								{
									LoadingTipStack.Hide();
								}
								goto IL_026c;
							}
							IL_026c:
							num = 13;
							continue;
							IL_03a7:
							num = 9;
							continue;
							IL_01dc:
							num = 4;
							continue;
							IL_02ea:
							num = 16;
							continue;
							IL_0366:
							num = 19;
							continue;
							IL_01e8:
							num = 3;
							continue;
						}
						break;
					}
					goto IL_01d0;
					IL_01d0:
					num = 12;
					goto IL_012e;
				}
				num = 1;
			}
		}

		public static void AddMessageCallback(this MessageRouter self, uint cmdId, NetworkMessageHandle handle)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Dictionary<uint, NetworkMessageHandle> normalCallbacks = self.normalCallbacks;
					uint key = cmdId;
					normalCallbacks[key] = (NetworkMessageHandle)Delegate.Combine(normalCallbacks[key], handle);
					return;
				}
				default:
					num = ((!self.normalCallbacks.ContainsKey(cmdId)) ? 4 : 3);
					break;
				case 3:
					num = ((self.normalCallbacks[cmdId] != null) ? 1 : 0);
					break;
				case 4:
					self.normalCallbacks.Add(cmdId, handle.Clone() as NetworkMessageHandle);
					return;
				case 1:
				{
					Dictionary<uint, NetworkMessageHandle> normalCallbacks = self.normalCallbacks;
					uint key = cmdId;
					normalCallbacks[key] = (NetworkMessageHandle)Delegate.Remove(normalCallbacks[key], handle);
					normalCallbacks = self.normalCallbacks;
					key = cmdId;
					normalCallbacks[key] = (NetworkMessageHandle)Delegate.Combine(normalCallbacks[key], handle);
					return;
				}
				}
			}
		}

		public static void RemoveMessageCallback(this MessageRouter self, uint cmdId, NetworkMessageHandle handle)
		{
						goto __obf_state_206_default;
			__obf_state_206_default:
				if (self.normalCallbacks.ContainsKey(cmdId))
				{
					goto __obf_state_206_1;
				}
				return;
			__obf_state_206_2:
				self.normalCallbacks.Remove(cmdId);
				return;
			__obf_state_206_1:
				{
					Dictionary<uint, NetworkMessageHandle> normalCallbacks = self.normalCallbacks;
					normalCallbacks[cmdId] = (NetworkMessageHandle)Delegate.Remove(normalCallbacks[cmdId], handle);
					if (self.normalCallbacks[cmdId] == null)
					{
						goto __obf_state_206_2;
					}
					return;
				}


		}

		public static void DispatchBroadcastMessage(this MessageRouter self, object message)
		{
			((ETTask)(((MessageDispatcher)(Singleton<MessageDispatcher>.Instance)).Handle((Entity)(((Entity)(self)).ClientScene()), (IMsg)(message as IMsg)))).Coroutine();
		}

		public static void OnTimeoutCheck(this MessageRouter self)
		{
			float realtimeSinceStartup = default;
			SendMessageArgument current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					realtimeSinceStartup = ET.Game.realtimeSinceStartup;
					if (ExprUtility.Subtract((realtimeSinceStartup), (self.currentTime)) >= 1908845755)
					{
						num = 0;
						continue;
					}
					num = 15;
					break;
				default:
					if (self.argDicts.Count == 0)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
				{
					self.currentTime = realtimeSinceStartup;
					self.deleteArgs.Clear();
					Dictionary<uint, SendMessageArgument>.ValueCollection.Enumerator enumerator = self.argDicts.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c4:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									self.deleteArgs.Add(current);
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0096;
									}
									num = 2;
									continue;
								default:
									current = enumerator.Current;
									if ((double)ExprUtility.Subtract((self.currentTime), (current.starttime)) >= current.timeout)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00c4;
								continue;
								end_IL_0096:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 11;
					break;
				}
				}
				break;
			}
			List<uint> list = default;
			bool flag = default;
			int num2 = default;
			SendMessageArgument sendMessageArgument = default;
			int count = default;
						goto __obf_state_207_1;
			__obf_state_207_8:
				list = new List<uint>();
				flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0268;
			__obf_state_207_3:
				sendMessageArgument = self.deleteArgs[num2];
				if (sendMessageArgument.displayTip)
				{
					goto __obf_state_207_6;
				}
				goto IL_0243;
			__obf_state_207_5:
				SendMessageArgument.ReturnArg((SendMessageArgument)(sendMessageArgument));
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0268;
			__obf_state_207_12:
				((MessageRouter)(self)).HideNetworkRequestLoading();
				goto IL_03bd;
			__obf_state_207_6:
				LoadingTipStack.Hide();
				flag = (byte)(1) != 0;
				goto IL_0243;
			__obf_state_207_7:
				{
					_ = sendMessageArgument.errorCallback;
					uint serial = sendMessageArgument.serial;
					self.argDicts.Remove(serial);
					list.Add(sendMessageArgument.cmdId);
					((SendMessageArgument)(sendMessageArgument)).Cancel();
					if (sendMessageArgument.tcs != null)
					{
						goto __obf_state_207_0;
					}
					goto IL_02c7;
				}
			__obf_state_207_default:
				count = self.deleteArgs.Count;
				if (count > 0)
				{
					goto __obf_state_207_8;
				}
				return;
			__obf_state_207_14:
				if (!((MessageRouter)(self)).IsPopNetError())
				{
					goto IL_02d3;
				}
				goto IL_03bd;
			__obf_state_207_13:
				if (!MessageRouterSystem.HasDisplayTipRequestWaiting((MessageRouter)(self)))
				{
					goto __obf_state_207_1;
				}
				goto IL_03bd;
			__obf_state_207_1:
				if (((MessageRouter)(self)).IsPopNetError != null)
				{
					goto __obf_state_207_14;
				}
				goto IL_02d3;
			__obf_state_207_0:
				if (!((ETTask<IMsg>)(sendMessageArgument.tcs)).IsCompleted)
				{
					goto __obf_state_207_4;
				}
				goto IL_02c7;
			__obf_state_207_10:
				if (num2 >= count)
				{
					if (flag)
					{
						goto __obf_state_207_13;
					}
					goto IL_03bd;
				}
				goto __obf_state_207_3;
			__obf_state_207_15:
				if (self.currentTime > realtimeSinceStartup)
				{
					goto __obf_state_207_2;
				}
				return;
			__obf_state_207_4:
				((SendMessageArgument)(sendMessageArgument)).SetResult((IMsg)(null));
				goto IL_02c7;
			__obf_state_207_9:
				self.deleteArgs.Clear();
				return;
			__obf_state_207_2:
				{
					self.currentTime = realtimeSinceStartup;
					return;
				}
			IL_02c7:
				goto __obf_state_207_5;
			IL_03bd:
				goto __obf_state_207_9;
			IL_0268:
				goto __obf_state_207_10;
			IL_02d3:
				goto __obf_state_207_12;
			IL_0243:
				goto __obf_state_207_7;


		}

		public static void ShiftWaitingStartTime(this MessageRouter self, float seconds)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (self.argDicts.Count != 0)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (seconds <= 1913848805)
					{
						return;
					}
					num = 2;
					break;
				case 0:
				{
					Dictionary<uint, SendMessageArgument>.ValueCollection.Enumerator enumerator = self.argDicts.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0075:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0065;
									}
									num = 0;
									continue;
								}
								enumerator.Current.starttime += seconds;
								goto IL_0075;
								continue;
								end_IL_0065:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					Log.Info((string)(ZString.Format((string)("[MessageRouter] 补偿请求等待时间 {0:F1}s, 等待中请求数:{1}"), (seconds), (self.argDicts.Count))));
					return;
				}
				}
			}
		}

		public static bool HasExsitSerial(this MessageRouter self, uint serial)
		{
			return self.argDicts.ContainsKey(serial);
		}
	}
}
