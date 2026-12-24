namespace VGame.YIUI.Phone
{
	public class ChatDatasManager
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<KeyValuePair<int, ChatItemDataHandler>, int> <>9__26_0;

			public static Func<(int key, int index, ChatItemData value), ChatItemData> <>9__27_0;

			public static Func<(int key, int index, ChatItemData value), int> <>9__27_1;

			public static Func<IGrouping<int, (int key, int index, ChatItemData value)>, int> <>9__27_2;

			public static Func<(int key, int index, ChatItemData value), int> <>9__27_4;

			public static Func<int, int> <>9__27_5;

			public static Func<IGrouping<int, (int key, int index, ChatItemData value)>, List<int>> <>9__27_3;

			internal int <SaveImmortalChatHistory>b__26_0(KeyValuePair<int, ChatItemDataHandler> kvp)
			{
				return kvp.Key;
			}

			internal ChatItemData <DeleteImmortalChatHistory>b__27_0((int key, int index, ChatItemData value) item)
			{
				return item.value;
			}

			internal int <DeleteImmortalChatHistory>b__27_1((int key, int index, ChatItemData value) item)
			{
				return item.key;
			}

			internal int <DeleteImmortalChatHistory>b__27_2(IGrouping<int, (int key, int index, ChatItemData value)> g)
			{
				return ((IGrouping<int, (int, int, ChatItemData)>)(g)).Key;
			}

			internal List<int> <DeleteImmortalChatHistory>b__27_3(IGrouping<int, (int key, int index, ChatItemData value)> g)
			{
				int num = 1;
				IEnumerable<int> enumerable = default;
				IGrouping<int, (int, int, ChatItemData)> grouping = default;
				Func<(int, int, ChatItemData), int> func2 = default;
				Func<int, int> func = default;
				while (true)
				{
					IEnumerable<int> enumerable2;
					Func<int, int> func3;
					IGrouping<int, (int key, int index, ChatItemData value)> grouping2;
					Func<(int key, int index, ChatItemData value), int> func4;
					switch (num)
					{
					case 2:
						enumerable2 = enumerable;
						func3 = (<>9__27_5 = (int i) => i);
						goto IL_00aa;
					case 0:
						grouping2 = grouping;
						func4 = (<>9__27_4 = ((int key, int index, ChatItemData value) item) => item.index);
						goto IL_008f;
					default:
						grouping2 = g;
						func4 = <>9__27_4;
						if (func4 == null)
						{
							func2 = func4;
							grouping = grouping2;
							num = 0;
							break;
						}
						goto IL_008f;
					case 4:
						enumerable2 = ((IEnumerable<(int, int, ChatItemData)>)(grouping)).Select((Func<(int, int, ChatItemData), int>)(func2));
						func3 = <>9__27_5;
						if (func3 == null)
						{
							func = func3;
							enumerable = enumerable2;
							num = 2;
							break;
						}
						goto IL_00aa;
					case 3:
						{
							return ((IEnumerable<int>)(((IEnumerable<int>)(enumerable)).OrderByDescending((Func<int, int>)(func)))).ToList();
						}
						IL_00aa:
						func = func3;
						enumerable = enumerable2;
						num = 3;
						break;
						IL_008f:
						func2 = func4;
						grouping = grouping2;
						num = 4;
						break;
					}
				}
			}

			internal int <DeleteImmortalChatHistory>b__27_4((int key, int index, ChatItemData value) item)
			{
				return item.index;
			}

			internal int <DeleteImmortalChatHistory>b__27_5(int i)
			{
				return i;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitImmortalChatHistory>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatDatasManager <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatDatasManager chatDatasManager = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<NetworkResult<ZoneClientPhoneStoryResp>> eTTask = default;
					NetworkResult<ZoneClientPhoneStoryResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							ZoneClientPhoneStoryReq zoneClientPhoneStoryReq = new ZoneClientPhoneStoryReq();
							((ZoneClientPhoneStoryReq)(zoneClientPhoneStoryReq)).OpType = (0);
							eTTask = ((ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)(((NetworkComponent)(((Entity)(SceneUtil.FirstClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneClientPhoneStoryResp>(((uint)51384339), (IMsg)(zoneClientPhoneStoryReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_0188;
						}
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneClientPhoneStoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 4;
								break;
							}
							goto end_IL_0037;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0188;
						case 1:
							chatDatasManager._immortalChatHistoryCount = ExprUtility.Multiply((-1691519837), (0));
							goto end_IL_0037;
						case 4:
							{
								byte[] array = ((ByteString)(((ZoneClientPhoneStoryResp)(((NetworkResult<ZoneClientPhoneStoryResp>*)((nint)(&networkResult)))->Data)).PhoneTxtInfo)).ToByteArray();
								if (array.Length == 0)
								{
									num2 = 1;
									break;
								}
								try
								{
									BrotliDecompressor brotliDecompressor = default;
									try
									{
										switch (0)
										{
										default:
										{
											ReadOnlySequence<byte> readOnlySequence = ((BrotliDecompressor*)((nint)(&brotliDecompressor)))->Decompress((array));
											List<ChatItemData> list = MemoryPackSerializer.Deserialize<List<ChatItemData>>(in *(ReadOnlySequence<byte>*)((UIntPtr)(&readOnlySequence)), (MemoryPackSerializerOptions?)(null));
											chatDatasManager._immortalChatHistoryCount = list.Count;
											Dictionary<int, ChatItemDataHandler>.ValueCollection.Enumerator enumerator = chatDatasManager._chatDataDic.Values.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0262:
													num2 = 1;
													while (true)
													{
														switch (num2)
														{
														case 1:
															if (!enumerator.MoveNext())
															{
																goto end_IL_0251;
															}
															num2 = 0;
															continue;
														}
														enumerator.Current.immortalChatMsgs.Clear();
														goto IL_0262;
														continue;
														end_IL_0251:
														break;
													}
													break;
												}
											}
											finally
											{
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													case 0:
														((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
														break;
													default:
														if (num < ExprUtility.Multiply((-1691519837), (0)))
														{
															num2 = 0;
															continue;
														}
														break;
													}
													break;
												}
											}
											switch (0)
											{
											default:
											{
												List<ChatItemData>.Enumerator enumerator2 = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0334:
														num2 = 1;
														while (true)
														{
															switch (num2)
															{
															case 1:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_0318;
																}
																num2 = 0;
																continue;
															}
															ChatItemData current = enumerator2.Current;
															((ChatDatasManager)(chatDatasManager)).GetHandler((current.directory.DirectoryId)).immortalChatMsgs.Add(current);
															goto IL_0334;
															continue;
															end_IL_0318:
															break;
														}
														break;
													}
												}
												finally
												{
													num2 = 1;
													while (true)
													{
														switch (num2)
														{
														default:
															if (num < 0)
															{
																goto IL_03b8;
															}
															break;
														case 0:
															((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
															break;
														}
														break;
														IL_03b8:
														num2 = 0;
													}
												}
												switch (0)
												{
												default:
													enumerator = chatDatasManager._chatDataDic.Values.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0429:
															num2 = 0;
															while (true)
															{
																switch (num2)
																{
																case 0:
																	if (!enumerator.MoveNext())
																	{
																		goto end_IL_03fa;
																	}
																	num2 = 1;
																	continue;
																}
																((ChatItemDataHandler)(enumerator.Current)).MergeImmortalMsg();
																goto IL_0429;
																continue;
																end_IL_03fa:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 0;
														while (true)
														{
															switch (num2)
															{
															default:
																if (num < 0)
																{
																	goto IL_0457;
																}
																break;
															case 1:
																((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
																break;
															}
															break;
															IL_0457:
															num2 = 1;
														}
													}
													break;
												}
												break;
											}
											}
											break;
										}
										}
									}
									finally
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 1:
												((IDisposable)brotliDecompressor/*cast due to constrained. prefix*/).Dispose();
												break;
											default:
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													num2 = 1;
													continue;
												}
												break;
											}
											break;
										}
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
									{
										Exception ex2 = ex;
										Log.LogError((string)("【{0}.{1}】 {2}"), (string)("ChatDatasManager"), (string)("InitImmortalChatHistory"), (Exception)(ex2));
										break;
									}
									}
								}
								goto end_IL_0037;
							}
							IL_0188:
							num2 = 5;
							break;
						}
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SaveImmortalChatHistory>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChatDatasManager <>4__this;

			private List<ChatItemData> <immortalChatMsgs>5__2;

			private BrotliCompressor <compressor>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChatDatasManager chatDatasManager = <>4__this;
				try
				{
					int num2 = 6;
					Func<KeyValuePair<int, ChatItemDataHandler>, int> func = default;
					Dictionary<int, ChatItemDataHandler> dictionary = default;
					ETTask eTTask2 = default;
					ETTask<NetworkResult<ZoneClientPhoneStoryResp>> eTTask = default;
					NetworkResult<ZoneClientPhoneStoryResp> networkResult = default;
					while (true)
					{
						Dictionary<int, ChatItemDataHandler> dictionary2;
						Func<KeyValuePair<int, ChatItemDataHandler>, int> func2;
						switch (num2)
						{
						case 4:
							<immortalChatMsgs>5__2 = new List<ChatItemData>();
							dictionary2 = chatDatasManager._chatDataDic;
							func2 = <>c.<>9__26_0;
							if (func2 == null)
							{
								func = func2;
								dictionary = dictionary2;
								num2 = 5;
								continue;
							}
							goto IL_014d;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							if (((ZoneSession)(((Entity)(YIUIComponent.ClientScene)).GetComponent<ZoneSession>())).isLogin)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0032;
						case 1:
							((ChatDatasManager)(chatDatasManager)).DeleteImmortalChatHistory((chatDatasManager._immortalChatHistoryCount - 50));
							goto IL_0057;
						case 5:
							dictionary2 = dictionary;
							func2 = (<>c.<>9__26_0 = (KeyValuePair<int, ChatItemDataHandler> kvp) => kvp.Key);
							goto IL_014d;
						case 0:
							if (chatDatasManager._immortalChatHistoryCount > 50)
							{
								num2 = 1;
								continue;
							}
							goto IL_0057;
						case 2:
							{
								IEnumerator<KeyValuePair<int, ChatItemDataHandler>> enumerator = ((IEnumerable<KeyValuePair<int, ChatItemDataHandler>>)(dictionary)).OrderBy((Func<KeyValuePair<int, ChatItemDataHandler>, int>)(func)).GetEnumerator();
								try
								{
									while (true)
									{
										IL_018c:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_017b;
											}
											KeyValuePair<int, ChatItemDataHandler> current = enumerator.Current;
											<immortalChatMsgs>5__2.AddRange(current.Value.immortalChatMsgs);
											goto IL_018c;
											continue;
											end_IL_017b:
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
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								switch (0)
								{
								}
								<compressor>5__3 = new BrotliCompressor(1, 22);
								break;
							}
							IL_014d:
							func = func2;
							dictionary = dictionary2;
							num2 = 2;
							continue;
							IL_0057:
							num2 = 4;
							continue;
						}
						try
						{
							num2 = ((num != 0) ? 1 : 11);
							while (true)
							{
								switch (num2)
								{
								case 2:
									((ChatDatasManager)(chatDatasManager)).DeleteImmortalChatHistory((<immortalChatMsgs>5__2.Count / 2));
									eTTask2 = ((ETTask)(((ChatDatasManager)(chatDatasManager)).SaveImmortalChatHistory())).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 4;
										break;
									}
									goto IL_057b;
								case 0:
									chatDatasManager._needSaveImmortalChatHistory = (byte)(0) != 0;
									Log.LogInfo((string)("【{0}】 SaveImmortalChatHistory success!"), (string)("ChatDatasManager"));
									goto end_IL_0259;
								case 10:
								{
									MemoryPackSerializer.Serialize(in *(BrotliCompressor*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <compressor>5__3)), in *(List<ChatItemData>?*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <immortalChatMsgs>5__2)), (MemoryPackSerializerOptions?)(null));
									byte[] array = ((BrotliCompressor)(<compressor>5__3)).ToArray();
									ZoneClientPhoneStoryReq zoneClientPhoneStoryReq = new ZoneClientPhoneStoryReq();
									((ZoneClientPhoneStoryReq)(zoneClientPhoneStoryReq)).OpType = (ExprUtility.Xor((-2097817526), (-2097817525)));
									((ZoneClientPhoneStoryReq)(zoneClientPhoneStoryReq)).PhoneTxtInfo = (ByteString)(ByteString.CopyFrom((array)));
									eTTask = ((ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)(((NetworkComponent)(((Entity)(SceneUtil.FirstClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneClientPhoneStoryResp>(((uint)51384339), (IMsg)(zoneClientPhoneStoryReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
									if (!((ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)(eTTask)).IsCompleted)
									{
										num2 = 6;
										break;
									}
									goto IL_040c;
								}
								case 11:
									eTTask = (ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_040c;
								case 3:
									networkResult = ((ETTask<NetworkResult<ZoneClientPhoneStoryResp>>)(eTTask)).GetResult();
									num2 = ((((NetworkResult<ZoneClientPhoneStoryResp>*)((nint)(&networkResult)))->ErrorCode != 0) ? 8 : 0);
									break;
								case 5:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_057b;
								case 6:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									num2 = ((num != (1)) ? 10 : 5);
									break;
								case 9:
									Log.LogError((string)("【{0}】 {1} errorCode {2}"), (string)("ChatDatasManager"), (string)("ZoneClientPhoneStoryResp"), (((NetworkResult<ZoneClientPhoneStoryResp>*)((nint)(&networkResult)))->ErrorCode));
									goto end_IL_0259;
								case 4:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 7:
									((ETTask)(eTTask2)).GetResult();
									Log.LogWarning((string)("【{0}】 {1} errorCode {2}"), (string)("ChatDatasManager"), (string)("ZoneClientPhoneStoryResp"), (string)("ZoneErrSystemPhoneTxtLimit"));
									goto end_IL_0259;
								case 8:
									{
										num2 = ((((NetworkResult<ZoneClientPhoneStoryResp>*)((nint)(&networkResult)))->ErrorCode == -300128) ? 2 : 9);
										break;
									}
									IL_057b:
									num2 = 7;
									break;
									IL_040c:
									num2 = 3;
									break;
								}
								continue;
								end_IL_0259:
								break;
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 1:
									if (<compressor>5__3 != null)
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
									((IDisposable)<compressor>5__3).Dispose();
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0032:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<immortalChatMsgs>5__2 = null;
					<compressor>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<immortalChatMsgs>5__2 = null;
				<compressor>5__3 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static ChatDatasManager _instance;

		private static HashSet<int> _allDirectoryIds = new HashSet<int>();

		private Dictionary<int, ChatItemDataHandler> _chatDataDic = new Dictionary<int, ChatItemDataHandler>();

		private ulong _ownerUid;

		private bool _needSaveImmortalChatHistory;

		private int _immortalChatHistoryCount;

		private const int MaxImmortalChatHistoryCount = 50;

		private readonly ChatStorageContext _context = new ChatStorageContext();

		private bool _switchingStorageContext;

		public static ChatDatasManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new ChatDatasManager();
				}
				return _instance;
			}
		}

		public int CurrentScriptId => _context.ScriptId;

		public static void DisposeInstance()
		{
			_instance = null;
		}

		private void EnsureOwnerAccount()
		{
			int num = 6;
			Scene scene2 = default;
			ulong valueOrDefault = default;
			LocalStorageComponent localStorageComponent2 = default;
			ulong? num4 = default;
			while (true)
			{
				ulong? num2;
				switch (num)
				{
				case 1:
					if (_ownerUid != 0L)
					{
						num = 8;
						break;
					}
					goto IL_00d7;
				default:
				{
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 2;
					}
					else
					{
						scene2 = scene;
						num = 0;
					}
					break;
				}
				case 8:
					Log.LogInfo((string)("【{0}】 账号切换 {1} -> {2}，丢弃上一个账号的内存聊天数据"), (string)("ChatDatasManager"), (_ownerUid), (valueOrDefault));
					_chatDataDic.Clear();
					((HashSet<int>)(_allDirectoryIds)).Clear();
					_needSaveImmortalChatHistory = (byte)(0) != 0;
					_immortalChatHistoryCount = 0;
					goto IL_00d7;
				case 9:
					num2 = null;
					goto IL_0181;
				case 4:
					num2 = localStorageComponent2.CurrentUid;
					goto IL_0181;
				case 0:
				{
					LocalStorageComponent localStorageComponent = ((Entity)(scene2)).LocalStorageComp();
					if (localStorageComponent == null)
					{
						localStorageComponent2 = localStorageComponent;
						num = 9;
					}
					else
					{
						localStorageComponent2 = localStorageComponent;
						num = 4;
					}
					break;
				}
				case 7:
				{
					ulong? num3 = num4;
					valueOrDefault = num3.GetValueOrDefault();
					if (valueOrDefault == 0L)
					{
						return;
					}
					num = 5;
					break;
				}
				case 2:
					num2 = null;
					goto IL_0181;
				case 5:
					if (valueOrDefault == _ownerUid)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					{
						_ownerUid = valueOrDefault;
						return;
					}
					IL_00d7:
					num = 3;
					break;
					IL_0181:
					num4 = num2;
					num = 7;
					break;
				}
			}
		}

		private void EnsureStorageContext()
		{
			int num = 0;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = PhoneStorageContextUtil.GetCultivationScriptId();
					flag = PhoneStorageContextUtil.IsInStoryReviewScope();
					if (num2 == _context.ScriptId)
					{
						num = 3;
						break;
					}
					goto IL_0078;
				case 3:
					if (flag == _context.Reviewing)
					{
						return;
					}
					goto IL_0078;
				default:
					if (_switchingStorageContext)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					{
						_switchingStorageContext = (byte)(1) != 0;
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									if (((ChatStorageContext)(_context)).CanPersistLocal)
									{
										num = 1;
										break;
									}
									goto IL_00ab;
								case 1:
									((ChatDatasManager)(this)).SaveAllInternal();
									goto IL_00ab;
								case 2:
									{
										Log.LogInfo((string)("【{0}】 本地聊天记录上下文切换 scriptId {1} -> {2}, reviewing {3} -> {4}"), (string)("ChatDatasManager"), (_context.ScriptId), (num2), ((_context.Reviewing ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
										_context.ScriptId = num2;
										_context.Reviewing = flag;
										Dictionary<int, ChatItemDataHandler>.ValueCollection.Enumerator enumerator = _chatDataDic.Values.GetEnumerator();
										try
										{
											while (true)
											{
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator.MoveNext())
														{
															return;
														}
														num = 0;
														continue;
													}
													break;
												}
												((ChatItemDataHandler)(enumerator.Current)).ResetLocalCache();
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
									IL_00ab:
									num = 2;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								_switchingStorageContext = (byte)(0) != 0;
								break;
							}
						}
					}
					IL_0078:
					num = 1;
					break;
				}
			}
		}

		public void CollectImmortalRecentMsgs(Dictionary<int, ChatItemData> result)
		{
			if (result == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				((ChatDatasManager)(this)).EnsureOwnerAccount();
				((ChatDatasManager)(this)).EnsureStorageContext();
				Dictionary<int, ChatItemDataHandler>.Enumerator enumerator = _chatDataDic.GetEnumerator();
				try
				{
					KeyValuePair<int, ChatItemDataHandler> current = default;
					ChatItemData chatItemData = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								chatItemData = ((ChatItemDataHandler)(current.Value)).GetLastImmortalMsg();
								if (chatItemData != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								result[current.Key] = chatItemData;
								break;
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

		public void OnStoryReviewExited()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!_context.Reviewing)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!_switchingStorageContext)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					_switchingStorageContext = (byte)(1) != 0;
					try
					{
						switch (0)
						{
						default:
						{
							Log.LogInfo((string)("【{0}】 剧情回顾结束，清除回顾期间的本地聊天记录"), (string)("ChatDatasManager"));
							_context.ScriptId = PhoneStorageContextUtil.GetCultivationScriptId();
							_context.Reviewing = (byte)(0) != 0;
							Dictionary<int, ChatItemDataHandler>.ValueCollection.Enumerator enumerator = _chatDataDic.Values.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											return;
										}
										break;
									}
									((ChatItemDataHandler)(enumerator.Current)).ResetLocalCache();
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
					finally
					{
						switch (0)
						{
						default:
							_switchingStorageContext = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
				}
			}
		}

		public bool DropTransientLocalMessages()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					((ChatDatasManager)(this)).EnsureOwnerAccount();
					((ChatDatasManager)(this)).EnsureStorageContext();
					num = (((ChatStorageContext)(_context)).CanPersistLocal ? 3 : 2);
					break;
				default:
					num = ((!_switchingStorageContext) ? 4 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_switchingStorageContext = (byte)(1) != 0;
					try
					{
						switch (0)
						{
						default:
						{
							Dictionary<int, ChatItemDataHandler>.ValueCollection.Enumerator enumerator = _chatDataDic.Values.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0127:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											goto end_IL_00ef;
										}
										((ChatItemDataHandler)(enumerator.Current)).ResetLocalCache();
										goto IL_0127;
										continue;
										end_IL_00ef:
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
							break;
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							_switchingStorageContext = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
			}
		}

		public List<ChatItemData> GetChatDatas(int directoryId)
		{
			return ((ChatItemDataHandler)(((ChatDatasManager)(this)).GetHandler((directoryId)))).Get();
		}

		private ChatItemDataHandler GetHandler(int directoryId)
		{
						goto __obf_state_428_default;
			__obf_state_428_default:
				((ChatDatasManager)(this)).EnsureOwnerAccount();
				((ChatDatasManager)(this)).EnsureStorageContext();
				if (!_chatDataDic.ContainsKey(directoryId))
				{
					goto __obf_state_428_0;
				}
				goto IL_0048;
			__obf_state_428_0:
				((HashSet<int>)(_allDirectoryIds)).Add((directoryId));
				_chatDataDic[directoryId] = new ChatItemDataHandler(directoryId, _context);
				goto IL_0048;
			__obf_state_428_2:
				{
					return _chatDataDic[directoryId];
				}
			IL_0048:
				goto __obf_state_428_2;


		}

		public void Add(ChatItemData chatItemData)
		{
			int num = 3;
			ChatItemDataHandler chatItemDataHandler = default;
			while (true)
			{
				ChatItemDataHandler chatItemDataHandler2;
				switch (num)
				{
				default:
					chatItemData.stamp = (int)(((TimeInfo)(ET.Singleton<TimeInfo>.Instance)).ClientNow() / (1000));
					chatItemDataHandler2 = ((ChatDatasManager)(this)).GetHandler((chatItemData.directory.DirectoryId));
					if (_context.Reviewing)
					{
						chatItemDataHandler = chatItemDataHandler2;
						num = 0;
						break;
					}
					goto IL_00e8;
				case 0:
					chatItemDataHandler2 = chatItemDataHandler;
					chatItemData.immortal = (byte)(0) != 0;
					goto IL_00e8;
				case 2:
					((ChatItemDataHandler)(chatItemDataHandler)).Add((ChatItemData)(chatItemData));
					if (chatItemData.immortal)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					{
						_needSaveImmortalChatHistory = (byte)(1) != 0;
						_immortalChatHistoryCount += ExprUtility.Xor((-2097817526), (-2097817525));
						return;
					}
					IL_00e8:
					chatItemDataHandler = chatItemDataHandler2;
					num = 2;
					break;
				}
			}
		}

		public void SaveAll()
		{
			((ChatDatasManager)(this)).EnsureStorageContext();
			((ChatDatasManager)(this)).SaveAllInternal();
		}

		private void SaveAllInternal()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, ChatItemDataHandler>.ValueCollection.Enumerator enumerator = _chatDataDic.Values.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_0076:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 1;
								continue;
							}
							ChatItemDataHandler current = enumerator.Current;
							((ChatItemDataHandler)(current)).CheckAddLine();
							((ChatItemDataHandler)(current)).Save();
							goto IL_0076;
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
				num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (_needSaveImmortalChatHistory)
						{
							break;
						}
						return;
					case 1:
						((ETTask)(((ChatDatasManager)(this)).SaveImmortalChatHistory())).Coroutine();
						return;
					}
					num = 1;
				}
			}
			}
		}

		public void Save(int directoryId)
		{
						goto __obf_state_429_default;
			__obf_state_429_default:
				((ChatDatasManager)(this)).EnsureStorageContext();
				if (!_chatDataDic.ContainsKey(directoryId))
				{
					return;
				}
				goto __obf_state_429_1;
			__obf_state_429_0:
				((ETTask)(((ChatDatasManager)(this)).SaveImmortalChatHistory())).Coroutine();
				return;
			__obf_state_429_1:
				((ChatItemDataHandler)(_chatDataDic[directoryId])).CheckAddLine();
				((ChatItemDataHandler)(_chatDataDic[directoryId])).Save();
				if (_needSaveImmortalChatHistory)
				{
					goto __obf_state_429_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<InitImmortalChatHistory>d__25))]
		public unsafe ETTask InitImmortalChatHistory()
		{
			<InitImmortalChatHistory>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SaveImmortalChatHistory>d__26))]
		public unsafe ETTask SaveImmortalChatHistory()
		{
			<SaveImmortalChatHistory>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void DeleteImmortalChatHistory(int count)
		{
			switch (0)
			{
			default:
			{
				List<(int, int, ChatItemData)> list = default;
				VGame.Core.Pool.PooledObject<List<(int, int, ChatItemData)>> pooledObject = VGame.Core.Pool.ListPool<(int, int, ChatItemData)>.Get(out *(List<(int, int, ChatItemData)>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<int, ChatItemDataHandler>.Enumerator enumerator = _chatDataDic.GetEnumerator();
						int num;
						try
						{
							KeyValuePair<int, ChatItemDataHandler> current = default;
							int num2 = default;
							while (true)
							{
								IL_010e:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										list.Add((current.Key, num2, current.Value.immortalChatMsgs[num2]));
										num2 = ExprUtility.Add((num2), (1));
										break;
									case 1:
										goto IL_00c3;
									default:
										current = enumerator.Current;
										num2 = 0;
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_005f;
									}
									num = 1;
									continue;
									IL_00c3:
									if (num2 >= current.Value.immortalChatMsgs.Count)
									{
										goto IL_010e;
									}
									num = 0;
									continue;
									end_IL_005f:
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
						num = 2;
						List<(int, int, ChatItemData)> list2 = default;
						Func<(int, int, ChatItemData), int> func3 = default;
						Func<IGrouping<int, (int, int, ChatItemData)>, int> func6 = default;
						IEnumerable<IGrouping<int, (int, int, ChatItemData)>> enumerable3 = default;
						List<(int, int, ChatItemData)> list5 = default;
						Func<(int, int, ChatItemData), ChatItemData> func10 = default;
						IEnumerable<IGrouping<int, (int, int, ChatItemData)>> enumerable = default;
						Func<IGrouping<int, (int, int, ChatItemData)>, int> func = default;
						Func<IGrouping<int, (int, int, ChatItemData)>, List<int>> func2 = default;
						while (true)
						{
							IEnumerable<IGrouping<int, (int, int, ChatItemData)>> enumerable4;
							Func<IGrouping<int, (int key, int index, ChatItemData value)>, int> func8;
							List<(int, int, ChatItemData)> list3;
							Func<(int key, int index, ChatItemData value), int> func4;
							IEnumerable<IGrouping<int, (int, int, ChatItemData)>> enumerable2;
							Func<IGrouping<int, (int, int, ChatItemData)>, int> func5;
							Func<IGrouping<int, (int key, int index, ChatItemData value)>, List<int>> func7;
							List<(int, int, ChatItemData)> list4;
							Func<(int key, int index, ChatItemData value), ChatItemData> func9;
							switch (num)
							{
							case 7:
								enumerable4 = ((IEnumerable<(int, int, ChatItemData)>)(list2)).GroupBy((Func<(int, int, ChatItemData), int>)(func3));
								func8 = <>c.<>9__27_2;
								if (func8 == null)
								{
									func6 = func8;
									enumerable3 = enumerable4;
									num = 6;
									break;
								}
								goto IL_02cf;
							case 6:
								enumerable4 = enumerable3;
								func8 = (<>c.<>9__27_2 = (IGrouping<int, (int key, int index, ChatItemData value)> g) => ((IGrouping<int, (int, int, ChatItemData)>)(g)).Key);
								goto IL_02cf;
							case 0:
								list3 = ((IEnumerable<(int, int, ChatItemData)>)(((IEnumerable<(int, int, ChatItemData)>)(((IEnumerable<(int, int, ChatItemData)>)(list5)).OrderBy((Func<(int, int, ChatItemData), ChatItemData>)(func10)))).Take((count)))).ToList();
								func4 = <>c.<>9__27_1;
								if (func4 == null)
								{
									func3 = func4;
									list2 = list3;
									num = 5;
									break;
								}
								goto IL_02af;
							case 4:
								enumerable2 = enumerable;
								func5 = func;
								func7 = (<>c.<>9__27_3 = (IGrouping<int, (int key, int index, ChatItemData value)> g) =>
								{
									int num3 = 1;
									IEnumerable<int> enumerable5 = default;
									IGrouping<int, (int, int, ChatItemData)> grouping = default;
									Func<(int, int, ChatItemData), int> func12 = default;
									Func<int, int> func11 = default;
									while (true)
									{
										IEnumerable<int> enumerable6;
										Func<int, int> func13;
										IGrouping<int, (int key, int index, ChatItemData value)> grouping2;
										Func<(int key, int index, ChatItemData value), int> func14;
										switch (num3)
										{
										case 2:
											enumerable6 = enumerable5;
											func13 = (<>c.<>9__27_5 = (int i) => i);
											goto IL_00aa;
										case 0:
											grouping2 = grouping;
											func14 = (<>c.<>9__27_4 = ((int key, int index, ChatItemData value) item) => item.index);
											goto IL_008f;
										default:
											grouping2 = g;
											func14 = <>c.<>9__27_4;
											if (func14 == null)
											{
												func12 = func14;
												grouping = grouping2;
												num3 = 0;
												break;
											}
											goto IL_008f;
										case 4:
											enumerable6 = ((IEnumerable<(int, int, ChatItemData)>)(grouping)).Select((Func<(int, int, ChatItemData), int>)(func12));
											func13 = <>c.<>9__27_5;
											if (func13 == null)
											{
												func11 = func13;
												enumerable5 = enumerable6;
												num3 = 2;
												break;
											}
											goto IL_00aa;
										case 3:
											{
												return ((IEnumerable<int>)(((IEnumerable<int>)(enumerable5)).OrderByDescending((Func<int, int>)(func11)))).ToList();
											}
											IL_00aa:
											func11 = func13;
											enumerable5 = enumerable6;
											num3 = 3;
											break;
											IL_008f:
											func12 = func14;
											grouping = grouping2;
											num3 = 4;
											break;
										}
									}
								});
								goto IL_02f1;
							default:
								list4 = list;
								func9 = <>c.<>9__27_0;
								if (func9 == null)
								{
									func10 = func9;
									list5 = list4;
									num = 1;
									break;
								}
								goto IL_028f;
							case 5:
								list3 = list2;
								func4 = (<>c.<>9__27_1 = ((int key, int index, ChatItemData value) item) => item.key);
								goto IL_02af;
							case 1:
								list4 = list5;
								func9 = (<>c.<>9__27_0 = ((int key, int index, ChatItemData value) item) => item.value);
								goto IL_028f;
							case 3:
								enumerable2 = enumerable3;
								func5 = func6;
								func7 = <>c.<>9__27_3;
								if (func7 == null)
								{
									func2 = func7;
									func = func5;
									enumerable = enumerable2;
									num = 4;
									break;
								}
								goto IL_02f1;
							case 8:
								{
									Dictionary<int, List<int>> dictionary = ((IEnumerable<IGrouping<int, (int, int, ChatItemData)>>)(enumerable)).ToDictionary((Func<IGrouping<int, (int, int, ChatItemData)>, int>)(func), (Func<IGrouping<int, (int, int, ChatItemData)>, List<int>>)(func2));
									Dictionary<int, List<int>>.Enumerator enumerator2 = dictionary.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
											{
												if (!enumerator2.MoveNext())
												{
													break;
												}
												switch (0)
												{
												}
												KeyValuePair<int, List<int>> current2 = enumerator2.Current;
												List<ChatItemData> immortalChatMsgs = _chatDataDic[current2.Key].immortalChatMsgs;
												List<int>.Enumerator enumerator3 = current2.Value.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0395:
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 1:
																if (!enumerator3.MoveNext())
																{
																	goto end_IL_0379;
																}
																num = 0;
																continue;
															}
															int current3 = enumerator3.Current;
															immortalChatMsgs.RemoveAt(current3);
															goto IL_0395;
															continue;
															end_IL_0379:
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
														((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												continue;
											}
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									}
									Dictionary<int, List<int>>.KeyCollection.Enumerator enumerator4 = dictionary.Keys.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0486:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator4.MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_0475;
												}
												int current4 = enumerator4.Current;
												((ChatItemDataHandler)(_chatDataDic[current4])).MergeImmortalMsg();
												goto IL_0486;
												continue;
												end_IL_0475:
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
											((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									}
									_immortalChatHistoryCount = ExprUtility.Subtract((list.Count), (count));
									_needSaveImmortalChatHistory = (byte)(1) != 0;
									return;
								}
								IL_02af:
								func3 = func4;
								list2 = list3;
								num = 7;
								break;
								IL_028f:
								func10 = func9;
								list5 = list4;
								num = 0;
								break;
								IL_02f1:
								func2 = func7;
								func = func5;
								enumerable = enumerable2;
								num = 8;
								break;
								IL_02cf:
								func6 = func8;
								enumerable3 = enumerable4;
								num = 3;
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void DeleteAll()
		{
			int num = 4;
			Scene scene = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
					obj = ((Entity)(scene)).LocalStorageComp();
					goto IL_0153;
				case 5:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 9;
					}
					break;
				}
				case 10:
					((ChatDatasManager)(this)).DeleteAllLocalInMemory();
					Log.LogWarning((string)("【{0}】 DeleteAll 剧情回顾中，仅清理内存聊天记录"), (string)("ChatDatasManager"));
					return;
				case 8:
					num = (SceneUtil.IsInDebugScene() ? 3 : 2);
					break;
				case 3:
					((ChatDatasManager)(this)).DeleteAllLocalInMemory();
					Log.LogWarning((string)("【{0}】 DeleteAll 调试场景无有效账号，仅清理内存聊天记录"), (string)("ChatDatasManager"));
					return;
				case 0:
					if (localStorageComponent.CurrentUid != 0L)
					{
						num = 6;
						break;
					}
					goto IL_00a2;
				default:
					num = (PhoneStorageContextUtil.IsInStoryReviewScope() ? 10 : 5);
					break;
				case 7:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_00a2;
				case 1:
					obj = null;
					goto IL_0153;
				case 2:
					Log.LogError((string)("【{0}】 DeleteAll 跳过：未获取到有效账号"), (string)("ChatDatasManager"));
					return;
				case 6:
					{
						((ChatDatasManager)(this)).EnsureOwnerAccount();
						((ChatDatasManager)(this)).EnsureStorageContext();
						((ChatDatasManager)(this)).DeleteAllLocalInMemory();
						((ChatDatasManager)(this)).DeleteAllLocalChatHistoryFiles((LocalStorageComponent)(localStorageComponent));
						((ChatDatasManager)(this)).SaveAllInternal();
						return;
					}
					IL_0153:
					obj2 = obj;
					num = 7;
					break;
					IL_00a2:
					num = 8;
					break;
				}
			}
		}

		private unsafe void DeleteAllLocalChatHistoryFiles(LocalStorageComponent localStorage)
		{
			switch (0)
			{
			default:
			{
				string text = ((LocalStorageComponent)(localStorage)).FormatAccountStorageFolder((string)("ChatHistory"));
				int num;
				try
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (Directory.Exists(text))
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							Directory.Delete(text, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
							break;
						default:
							if (!string.IsNullOrEmpty(text))
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						Log.LogError((string)("【{0}】 删除本地聊天记录目录失败，路径 {1}，操作异常 {2}"), (string)("ChatDatasManager"), (string)(text), (Exception)(ex2));
						break;
					}
					}
				}
				num = 0;
				TbPhoneDirectory tbPhoneDirectory = default;
				object obj = default;
				Tables tables2 = default;
				HashSet<int> hashSet = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 2:
						obj2 = null;
						goto IL_0174;
					case 3:
						tbPhoneDirectory = (TbPhoneDirectory)obj;
						if (tbPhoneDirectory != null)
						{
							num = 4;
							continue;
						}
						break;
					case 1:
						obj2 = ((Tables)(tables2)).TbPhoneDirectory;
						goto IL_0174;
					default:
					{
						hashSet = new HashSet<int>(_chatDataDic.Keys);
						((HashSet<int>)(hashSet)).AddRange((IEnumerable<int>)(_allDirectoryIds));
						Tables tables = CfgManager.tables;
						if (tables == null)
						{
							tables2 = tables;
							num = 2;
						}
						else
						{
							tables2 = tables;
							num = 1;
						}
						continue;
					}
					case 4:
						{
							List<PhoneDirectory>.Enumerator enumerator = ((TbPhoneDirectory)(tbPhoneDirectory)).DataList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01ae:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											goto end_IL_019d;
										}
										PhoneDirectory current = enumerator.Current;
										((HashSet<int>)(hashSet)).Add((((PhoneDirectory)(current)).ID));
										goto IL_01ae;
										continue;
										end_IL_019d:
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
							break;
						}
						IL_0174:
						obj = obj2;
						num = 3;
						continue;
					}
					break;
				}
				switch (0)
				{
				default:
				{
					HashSet<int>.Enumerator enumerator2 = hashSet.GetEnumerator();
					try
					{
						string text2 = default;
						string text3 = default;
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									((LocalStorageComponent)(localStorage)).DeleteAccountFile((string)(text2));
									break;
								default:
								{
									int num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->Current;
									text2 = ZString.Format((string)("ChatHistory{0}"), (num2));
									text3 = ((LocalStorageComponent)(localStorage)).FormatAccountStoragePath((string)(text2));
									if (!string.IsNullOrEmpty(text3))
									{
										num = 3;
										continue;
									}
									break;
								}
								case 3:
									if (File.Exists(text3))
									{
										num = 0;
										continue;
									}
									break;
								case 2:
									if (((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
									{
										num = 1;
										continue;
									}
									return;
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		public unsafe void DeleteAllLocalInMemory()
		{
			switch (0)
			{
			}
			List<int> list = default;
			VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
			try
			{
				switch (0)
				{
				}
				Dictionary<int, ChatItemDataHandler>.Enumerator enumerator = _chatDataDic.GetEnumerator();
				try
				{
					KeyValuePair<int, ChatItemDataHandler> current = default;
					while (true)
					{
						IL_00ae:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								((ChatItemDataHandler)(current.Value)).ClearLocalChatHistory();
								if (!((ChatItemDataHandler)(current.Value)).HasImmortalMsg())
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								list.Add(current.Key);
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_005c;
							}
							goto IL_00ae;
							continue;
							end_IL_005c:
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
				List<int>.Enumerator enumerator2 = list.GetEnumerator();
				try
				{
					while (true)
					{
						IL_014d:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator2.MoveNext())
								{
									goto end_IL_0131;
								}
								num = 1;
								continue;
							}
							int current2 = enumerator2.Current;
							_chatDataDic.Remove(current2);
							goto IL_014d;
							continue;
							end_IL_0131:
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
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				((HashSet<int>)(_allDirectoryIds)).Clear();
				((HashSet<int>)(_allDirectoryIds)).AddRange((IEnumerable<int>)(_chatDataDic.Keys));
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}
	}
}
