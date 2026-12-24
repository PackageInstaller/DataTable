namespace VGame.YIUI.Phone
{
	public class ChatItemDataHandler
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<ChatItemData> <>9__16_0;

			internal bool <ClearLocalChatHistory>b__16_0(ChatItemData d)
			{
				return ((d == null) ? 1 : 0) switch
				{
					1 => (byte)(1) != 0, 
					_ => (d.immortal ? 1 : 0) == 0, 
				};
			}
		}

		private bool needSave;

		private List<ChatItemData> chatItemDatas;

		public readonly List<ChatItemData> immortalChatMsgs = new List<ChatItemData>();

		private int _directoryId;

		private readonly ChatStorageContext _context;

		public ChatItemDataHandler(int directoryId, ChatStorageContext context)
		{
			_directoryId = directoryId;
			_context = context;
		}

		public void Add(ChatItemData chatItemData)
		{
			((ChatItemDataHandler)(this)).Get().Add(chatItemData);
			needSave = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public void Save()
		{
			((ChatItemDataHandler)(this)).SaveChatHistory();
		}

		public List<ChatItemData> Get()
		{
						goto __obf_state_425_default;
			__obf_state_425_0:
				chatItemDatas = ((ChatItemDataHandler)(this)).GetChatHistory();
				((ChatItemDataHandler)(this)).MergeImmortalMsg();
				goto IL_001a;
			__obf_state_425_default:
				if (chatItemDatas == null)
				{
					goto __obf_state_425_0;
				}
				goto IL_001a;
			__obf_state_425_1:
				{
					return chatItemDatas;
				}
			IL_001a:
				goto __obf_state_425_1;


		}

		private List<ChatItemData> GetChatHistory()
		{
			int num = 4;
			ChatHistoryData chatHistoryData = default;
			LocalStorageComponent localStorageComponent = default;
			string text = default;
			object obj3 = default;
			string text2 = default;
			Scene scene = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 6:
					if (chatHistoryData.ChatItemDatas == null)
					{
						goto IL_015e;
					}
					num = 9;
					break;
				case 7:
					obj = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ChatHistoryData>((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01ae;
				case 8:
					localStorageComponent = (LocalStorageComponent)obj3;
					if (localStorageComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0138;
				case 5:
					if (File.Exists(text2))
					{
						if (localStorageComponent == null)
						{
							obj = null;
							goto IL_01ae;
						}
						num = 7;
						break;
					}
					goto IL_00d3;
				default:
					if (!((ChatStorageContext)(_context)).CanPersistLocal)
					{
						return new List<ChatItemData>();
					}
					num = 1;
					break;
				case 10:
					text2 = ((LocalStorageComponent)(localStorageComponent)).FormatAccountStoragePath((string)(text));
					if (!string.IsNullOrEmpty(text2))
					{
						num = 5;
						break;
					}
					goto IL_00d3;
				case 1:
				{
					text = ((ChatStorageContext)(_context)).FormatSaveKey((_directoryId));
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 2;
					}
					else
					{
						scene = scene2;
						num = 11;
					}
					break;
				}
				case 0:
					if (localStorageComponent.CurrentUid == 0L)
					{
						goto IL_0138;
					}
					num = 10;
					break;
				case 3:
					chatHistoryData = (ChatHistoryData)obj4;
					if (chatHistoryData != null)
					{
						num = 6;
						break;
					}
					goto IL_015e;
				case 2:
					obj2 = null;
					goto IL_01a0;
				case 11:
					obj2 = ((Entity)(scene)).LocalStorageComp();
					goto IL_01a0;
				case 9:
					{
						List<ChatItemData>.Enumerator enumerator = chatHistoryData.ChatItemDatas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0214:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										return new List<ChatItemData>();
									default:
										if (enumerator.Current != null)
										{
											goto IL_0214;
										}
										if (localStorageComponent == null)
										{
											goto IL_01eb;
										}
										goto IL_01f4;
									case 2:
										((LocalStorageComponent)(localStorageComponent)).DeleteAccountFile((string)(text));
										goto IL_01eb;
									case 3:
										{
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											break;
										}
										IL_01eb:
										num = 0;
										continue;
									}
									break;
									IL_01f4:
									num = 2;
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
							_ => chatHistoryData.ChatItemDatas, 
						};
					}
					IL_01a0:
					obj3 = obj2;
					num = 8;
					break;
					IL_00d3:
					return new List<ChatItemData>();
					IL_01ae:
					obj4 = obj;
					num = 3;
					break;
					IL_015e:
					return new List<ChatItemData>();
					IL_0138:
					return new List<ChatItemData>();
				}
			}
		}

		private void SaveChatHistory()
		{
			int num = 1;
			ChatItemData current = default;
			string text = default;
			Scene scene = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!needSave)
					{
						return;
					}
					break;
				case 0:
				{
					immortalChatMsgs.Clear();
					List<ChatItemData> list = new List<ChatItemData>();
					List<ChatItemData>.Enumerator enumerator = chatItemDatas.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00be:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 1:
									list.Add(current);
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_005b;
									}
									num = 0;
									continue;
								case 2:
									immortalChatMsgs.Add(current);
									break;
								default:
									current = enumerator.Current;
									num = (current.immortal ? 2 : 1);
									continue;
								}
								goto IL_00be;
								continue;
								end_IL_005b:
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
					while (true)
					{
						object obj;
						switch (num)
						{
						case 3:
						{
							text = ((ChatStorageContext)(_context)).FormatSaveKey((_directoryId));
							Scene scene2 = SceneUtil.FirstClientScene();
							if (scene2 == null)
							{
								scene = scene2;
								num = 4;
							}
							else
							{
								scene = scene2;
								num = 6;
							}
							break;
						}
						case 0:
							localStorageComponent = (LocalStorageComponent)obj2;
							if (localStorageComponent != null)
							{
								if (localStorageComponent != null)
								{
									num = 1;
									break;
								}
								goto IL_01f9;
							}
							return;
						default:
							((ChatItemDataHandler)(this)).RemoveInvalidEndItem((List<ChatItemData>)(list));
							num = ((!((ChatStorageContext)(_context)).CanPersistLocal) ? 7 : 3);
							break;
						case 7:
							needSave = (byte)(0) != 0;
							return;
						case 6:
							obj = ((Entity)(scene)).LocalStorageComp();
							goto IL_0221;
						case 4:
							obj = null;
							goto IL_0221;
						case 1:
							((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((ChatHistoryData)(new ChatHistoryData
							{
								ChatItemDatas = list
							}), (string)(text));
							goto IL_01f9;
						case 5:
							{
								needSave = (byte)(0) != 0;
								return;
							}
							IL_0221:
							obj2 = obj;
							num = 0;
							break;
							IL_01f9:
							num = 5;
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private void RemoveInvalidEndItem(List<ChatItemData> chatList)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= 1;
					goto IL_0049;
				case 9:
					chatList.RemoveAt(num2);
					goto IL_00b2;
				case 5:
					num = ((num2 - (1) < 0) ? 6 : 2);
					break;
				case 6:
					chatList.RemoveAt(num2);
					return;
				case 8:
					if (chatList[ExprUtility.Subtract((chatList.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))].ItemType == (ChatItemType)7)
					{
						num = 3;
						break;
					}
					goto IL_0091;
				default:
					if (chatList.Count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					if (chatList.Count == (1))
					{
						num = 8;
						break;
					}
					goto IL_0091;
				case 11:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					return;
				case 7:
					num2 = chatList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0049;
				case 3:
					chatList.Clear();
					return;
				case 10:
					if (chatList[num2].ItemType == (ChatItemType)7)
					{
						num = 5;
						break;
					}
					goto IL_00b2;
				case 2:
					{
						if (chatList[num2 - ExprUtility.Xor((-2097817526), (-2097817525))].ItemType == (ChatItemType)7)
						{
							num = 9;
							break;
						}
						goto IL_00b2;
					}
					IL_0049:
					num = 11;
					break;
					IL_00b2:
					num = 1;
					break;
					IL_0091:
					num = 7;
					break;
				}
			}
		}

		public unsafe void MergeImmortalMsg()
		{
			int num = 0;
			List<ChatItemData> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (chatItemDatas == null)
					{
						return;
					}
					break;
				case 1:
				{
					((ChatItemDataHandler)(this)).StableSort((List<ChatItemData>)(chatItemDatas));
					((ChatItemDataHandler)(this)).StableSort((List<ChatItemData>)(immortalChatMsgs));
					int num2 = 0;
					int num3 = 0;
					VGame.Core.Pool.PooledObject<List<ChatItemData>> pooledObject = VGame.Core.Pool.ListPool<ChatItemData>.Get(out list);
					try
					{
						while (true)
						{
							num = 6;
							while (true)
							{
								switch (num)
								{
								case 11:
									num = (chatItemDatas[num2].immortal ? 0 : 1);
									continue;
								case 0:
									num2 += 1;
									break;
								case 7:
									list.Add(immortalChatMsgs[num3]);
									num3 += 1;
									break;
								default:
									num = ((num2 >= chatItemDatas.Count) ? 7 : 11);
									continue;
								case 9:
									num = ((chatItemDatas[num2].stamp > immortalChatMsgs[num3].stamp) ? 3 : 10);
									continue;
								case 1:
									num = ((num3 < immortalChatMsgs.Count) ? 9 : 8);
									continue;
								case 8:
									list.Add(chatItemDatas[num2]);
									num2 += 1;
									break;
								case 6:
									if (num2 >= chatItemDatas.Count)
									{
										num = 4;
										continue;
									}
									goto IL_0200;
								case 4:
									if (num3 >= immortalChatMsgs.Count)
									{
										num = 2;
										continue;
									}
									goto IL_0200;
								case 10:
									list.Add(chatItemDatas[num2]);
									num2 += 1;
									break;
								case 3:
									list.Add(immortalChatMsgs[num3]);
									num3 += 1;
									break;
								case 2:
									{
										chatItemDatas.Clear();
										chatItemDatas.AddRange(list);
										((ChatItemDataHandler)(this)).CheckAddLine();
										return;
									}
									IL_0200:
									num = 5;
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
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		public unsafe void StableSort(List<ChatItemData> dataList)
		{
			int num = 0;
			List<ChatItemData> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (dataList.Count <= (1))
					{
						return;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<ChatItemData>> pooledObject = VGame.Core.Pool.ListPool<ChatItemData>.Get(out list);
					try
					{
						switch (0)
						{
						}
						list.Capacity = 50;
						list.AddRange(Enumerable.Repeat((ChatItemData)(null), (dataList.Count)));
						((ChatItemDataHandler)(this)).MergeSort((List<ChatItemData>)(dataList), (List<ChatItemData>)(list), (0), (dataList.Count - (1)));
						return;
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
				num = 1;
			}
		}

		private void MergeSort(List<ChatItemData> dataList, List<ChatItemData> temp, int left, int right)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (left >= right)
					{
						return;
					}
					break;
				case 0:
				{
					int num2 = ExprUtility.Add((left), (ExprUtility.Divide((right - left), (2))));
					((ChatItemDataHandler)(this)).MergeSort((List<ChatItemData>)(dataList), (List<ChatItemData>)(temp), (left), (num2));
					((ChatItemDataHandler)(this)).MergeSort((List<ChatItemData>)(dataList), (List<ChatItemData>)(temp), (num2 + (1)), (right));
					((ChatItemDataHandler)(this)).Merge((List<ChatItemData>)(dataList), (List<ChatItemData>)(temp), (left), (num2), (right));
					return;
				}
				}
				num = 0;
			}
		}

		private void Merge(List<ChatItemData> dataList, List<ChatItemData> temp, int left, int mid, int right)
		{
			int num = 6;
			int num8 = default;
			int num5 = default;
			int num3 = default;
			int num9 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((dataList[num8].stamp <= dataList[num5].stamp) ? 8 : 12);
					continue;
				case 8:
				{
					int num12 = num3;
					num3 = num12 + (1);
					int num13 = num8;
					num8 = num13 + (1);
					temp[num12] = dataList[num13];
					goto IL_0047;
				}
				case 7:
					if (num8 <= mid)
					{
						num = 0;
						continue;
					}
					goto IL_0205;
				case 1:
					if (num9 > right)
					{
						return;
					}
					num = 2;
					continue;
				case 11:
					if (num8 > mid)
					{
						goto IL_00c0;
					}
					num = 3;
					continue;
				case 4:
					num9 = left;
					break;
				case 0:
					if (num5 <= right)
					{
						num = 10;
						continue;
					}
					goto IL_0205;
				default:
					num8 = left;
					num5 = ExprUtility.Add((mid), (ExprUtility.Xor((-2097817526), (-2097817525))));
					num3 = left;
					goto IL_0047;
				case 9:
					num = ((num5 <= right) ? 5 : 4);
					continue;
				case 12:
				{
					int num10 = num3;
					num3 = ExprUtility.Add((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
					int num11 = num5;
					num5 = num11 + (1);
					temp[num10] = dataList[num11];
					goto IL_0047;
				}
				case 2:
					dataList[num9] = temp[num9];
					num9 += 1;
					break;
				case 3:
				{
					int num6 = num3;
					num3 = ExprUtility.Add((num6), (1));
					int num7 = num8;
					num8 = num7 + ExprUtility.Xor((-2097817526), (-2097817525));
					temp[num6] = dataList[num7];
					goto IL_0205;
				}
				case 5:
					{
						int num2 = num3;
						num3 = ExprUtility.Add((num2), (1));
						int num4 = num5;
						num5 = num4 + (1);
						temp[num2] = dataList[num4];
						goto IL_00c0;
					}
					IL_0205:
					num = 11;
					continue;
					IL_00c0:
					num = 9;
					continue;
					IL_0047:
					num = 7;
					continue;
				}
				num = 1;
			}
		}

		public void ClearLocalChatHistory()
		{
			int num = 2;
			List<ChatItemData> list = default;
			Predicate<ChatItemData> match = default;
			while (true)
			{
				List<ChatItemData> list2;
				Predicate<ChatItemData> predicate;
				switch (num)
				{
				case 1:
					list2 = list;
					predicate = (<>c.<>9__16_0 = (ChatItemData d) => ((d == null) ? 1 : 0) switch
					{
						1 => (byte)(1) != 0, 
						_ => (d.immortal ? 1 : 0) == 0, 
					});
					goto IL_005c;
				default:
					list2 = ((ChatItemDataHandler)(this)).Get();
					predicate = <>c.<>9__16_0;
					if (predicate == null)
					{
						match = predicate;
						list = list2;
						num = 1;
						break;
					}
					goto IL_005c;
				case 0:
					{
						list.RemoveAll(match);
						((ChatItemDataHandler)(this)).CheckAddLine();
						needSave = (byte)(1) != 0;
						return;
					}
					IL_005c:
					match = predicate;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public void ResetLocalCache()
		{
			chatItemDatas = null;
			needSave = (byte)(0) != 0;
		}

		public bool HasImmortalMsg()
		{
			int num = 3;
			ChatItemData current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((chatItemDatas != null) ? 0 : 2);
					break;
				default:
					num = ((immortalChatMsgs.Count > 0) ? 1 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
				{
					List<ChatItemData>.Enumerator enumerator = chatItemDatas.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d9:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00ac;
									}
									num = 3;
									continue;
								case 2:
									if (current.immortal)
									{
										num = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								goto IL_00d9;
								continue;
								end_IL_00ac:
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
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		public ChatItemData GetLastImmortalMsg()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (chatItemDatas != null)
					{
						num = 0;
						continue;
					}
					return null;
				case 0:
					return ChatItemDataHandler.FindLastImmortal((List<ChatItemData>)(chatItemDatas));
				}
				ChatItemData chatItemData = ChatItemDataHandler.FindLastImmortal((List<ChatItemData>)(immortalChatMsgs));
				if (chatItemData == null)
				{
					num = 1;
					continue;
				}
				return chatItemData;
			}
		}

		private static ChatItemData FindLastImmortal(List<ChatItemData> list)
		{
			int num2 = default;
			ChatItemData chatItemData = default;
						goto __obf_state_426_default;
			__obf_state_426_0:
				num2 -= 1;
				goto IL_006b;
			__obf_state_426_default:
				num2 = list.Count - (1);
				goto IL_006b;
			__obf_state_426_4:
				if (chatItemData.immortal)
				{
					return chatItemData;
				}
				goto IL_0051;
			__obf_state_426_3:
				chatItemData = list[num2];
				if (chatItemData != null)
				{
					goto __obf_state_426_4;
				}
				goto IL_0051;
			__obf_state_426_1:
				{
					if (num2 >= 0)
					{
						goto __obf_state_426_3;
					}
					return null;
				}
			IL_0051:
				goto __obf_state_426_0;
			IL_006b:
				goto __obf_state_426_1;


		}

		public void CheckAddLine()
		{
			List<ChatItemData> list2 = default;
			int num2 = default;
						goto __obf_state_427_default;
			__obf_state_427_1:
				if (list2[num2].ItemType != (ChatItemType)7)
				{
					goto __obf_state_427_2;
				}
				return;
			__obf_state_427_default:
				list2 = ((ChatItemDataHandler)(this)).Get();
				num2 = list2.Count - ExprUtility.Xor((-2097817526), (-2097817525));
				if (num2 != -1)
				{
					goto __obf_state_427_1;
				}
				return;
			__obf_state_427_2:
				{
					List<ChatItemData> list = list2;
					ChatItemData chatItemData = new ChatItemData();
					int directoryId = _directoryId;
					TraceRt.ViewEnter((461727966));
					DirectoryFriend directory = (DirectoryFriend)(directoryId);
					TraceRt.ViewExit();
					chatItemData.directory = directory;
					chatItemData.ItemType = (ChatItemType)7;
					list.Add(chatItemData);
					return;
				}


		}
	}
}
