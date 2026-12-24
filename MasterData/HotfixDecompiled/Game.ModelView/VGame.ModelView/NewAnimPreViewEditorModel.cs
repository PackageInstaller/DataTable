namespace VGame.ModelView
{
	public class NewAnimPreViewEditorModel
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<BEditorStoryConfigTable, int> <>9__17_0;

			public static Comparison<BEditorStoryConfigTable> <>9__18_0;

			internal int <CheckStoryData>b__17_0(BEditorStoryConfigTable x)
			{
				return ((BEditorStoryConfigTable)(x)).StoryID;
			}

			internal int <SaveStoryData>b__18_0(BEditorStoryConfigTable a, BEditorStoryConfigTable b)
			{
				int num = 8;
				object obj = default;
				int num2 = default;
				object obj2 = default;
				bool flag = default;
				while (true)
				{
					string text2;
					string text;
					int num3;
					int num4;
					switch (num)
					{
					case 4:
						text2 = ((BEditorStoryConfigTable)(a)).CharacterAvatar;
						if (text2 == null)
						{
							obj = text2;
							num = 3;
							break;
						}
						goto IL_01db;
					case 0:
						text = string.Empty;
						goto IL_01f7;
					case 7:
						num4 = num2;
						goto IL_019f;
					default:
						num4 = ((BEditorStoryConfigTable)(a)).StoryID.CompareTo(((BEditorStoryConfigTable)(b)).StoryID);
						if (num4 != 0)
						{
							return num4;
						}
						num = 1;
						break;
					case 2:
					{
						bool flag2 = ((string)obj2).StartsWith("cam", (StringComparison)5);
						if (flag == flag2)
						{
							num = 6;
							break;
						}
						if (!flag)
						{
							num = 9;
							break;
						}
						num3 = -1;
						goto IL_0205;
					}
					case 9:
						num3 = 1;
						goto IL_0205;
					case 10:
						num4 = ((BEditorStoryConfigTable)(a)).Section.CompareTo(((BEditorStoryConfigTable)(b)).Section);
						if (num4 == 0)
						{
							num = 11;
							break;
						}
						return num4;
					case 6:
						num4 = string.Compare(((BEditorStoryConfigTable)(a)).CharacterAvatar, ((BEditorStoryConfigTable)(b)).CharacterAvatar, (StringComparison)(4));
						goto IL_019f;
					case 3:
						text2 = string.Empty;
						goto IL_01db;
					case 1:
						num4 = ((BEditorStoryConfigTable)(a)).DialogueNodeID.CompareTo(((BEditorStoryConfigTable)(b)).DialogueNodeID);
						if (num4 != 0)
						{
							return num4;
						}
						num = 4;
						break;
					case 5:
						flag = ((string)obj).StartsWith("cam", (StringComparison)5);
						text = ((BEditorStoryConfigTable)(b)).CharacterAvatar;
						if (text == null)
						{
							obj2 = text;
							num = 0;
							break;
						}
						goto IL_01f7;
					case 11:
						{
							return ((BEditorStoryConfigTable)(a)).ClipID.CompareTo(((BEditorStoryConfigTable)(b)).ClipID);
						}
						IL_0205:
						num2 = num3;
						num = 7;
						break;
						IL_019f:
						if (num4 == 0)
						{
							num = 10;
							break;
						}
						return num4;
						IL_01f7:
						obj2 = text;
						num = 2;
						break;
						IL_01db:
						obj = text2;
						num = 5;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public int storyID;

			internal bool <ChangeStoryData>b__0(BEditorStoryConfigTable x)
			{
				return ((BEditorStoryConfigTable)(x)).StoryID == storyID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public int newStoryID;

			internal bool <NewStory>b__0(BEditorStoryConfigTable x)
			{
				return ((BEditorStoryConfigTable)(x)).StoryID == newStoryID;
			}
		}

		private static NewAnimPreViewEditorModel _instance;

		private NewDataTools _newDataTools;

		public static NewAnimPreViewEditorModel Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new NewAnimPreViewEditorModel();
				}
				return _instance;
			}
		}

		public static int StoryID { get; set; }

		public List<BEditorStoryConfigTable> AllStoryDataList { get; private set; }

		private NewAnimPreViewEditorModel()
		{
			int num = 0;
			NewAnimPreViewEditorModel newAnimPreViewEditorModel = default;
			List<BEditorStoryConfigTable> list = default;
			while (true)
			{
				NewAnimPreViewEditorModel newAnimPreViewEditorModel2;
				List<BEditorStoryConfigTable> list2;
				switch (num)
				{
				case 1:
					newAnimPreViewEditorModel2 = newAnimPreViewEditorModel;
					list2 = new List<BEditorStoryConfigTable>();
					goto IL_005d;
				default:
					_newDataTools = new NewDataTools();
					base..ctor();
					newAnimPreViewEditorModel2 = this;
					list2 = ((NewDataTools)(_newDataTools)).GetAllStoryData();
					if (list2 == null)
					{
						list = list2;
						newAnimPreViewEditorModel = newAnimPreViewEditorModel2;
						num = 1;
						break;
					}
					goto IL_005d;
				case 2:
					{
						((NewAnimPreViewEditorModel)(newAnimPreViewEditorModel)).AllStoryDataList = (List<BEditorStoryConfigTable>)(list);
						return;
					}
					IL_005d:
					list = list2;
					newAnimPreViewEditorModel = newAnimPreViewEditorModel2;
					num = 2;
					break;
				}
			}
		}

		public void Clear()
		{
			_instance = null;
		}

		public void ChangeStoryData(int storyID)
		{
			int num = 0;
			<>c__DisplayClass14_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					NewAnimPreViewEditorModel.StoryID = (obj.storyID);
					return;
				}
				obj = new <>c__DisplayClass14_0();
				obj.storyID = storyID;
				if (((NewAnimPreViewEditorModel)(this)).AllStoryDataList.Find(obj.<ChangeStoryData>b__0) != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public List<BEditorStoryConfigTable> GetStoryData(int storyID)
		{
			return ((NewDataTools)(_newDataTools)).GetStoryData((storyID));
		}

		public List<BEditorStoryConfigTable> GetDialogueData(int storyID, int dialogueID)
		{
			return ((NewDataTools)(_newDataTools)).GetDialogueData((storyID), (dialogueID));
		}

		public bool CheckStoryData()
		{
			int num = 1;
			BEditorStoryConfigTable current = default;
			object obj3 = default;
			int num7 = default;
			int num6 = default;
			int num5 = default;
			object obj2 = default;
			BEditorStoryConfigTable current2 = default;
			List<BEditorStoryConfigTable> list3 = default;
			int num8 = default;
			Func<BEditorStoryConfigTable, int> func2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.Log(("[NewAnimPreViewEditorModel] CheckStoryData: 当前没有任何剧情数据，跳过检查"));
					return (byte)(1) != 0;
				case 3:
					if (((NewAnimPreViewEditorModel)(this)).AllStoryDataList.Count == 0)
					{
						goto IL_005e;
					}
					num = 0;
					break;
				default:
					if (((NewAnimPreViewEditorModel)(this)).AllStoryDataList != null)
					{
						num = 3;
						break;
					}
					goto IL_005e;
				case 0:
					{
						List<string> list = new List<string>();
						HashSet<int> hashSet = new HashSet<int>();
						List<BEditorStoryConfigTable>.Enumerator enumerator = ((NewAnimPreViewEditorModel)(this)).AllStoryDataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01bd:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										list.Add(ZString.Format((string)("ClipID 重复：{0} (StoryID={1}, DialogueNodeID={2})"), (((BEditorStoryConfigTable)(current)).ClipID), (((BEditorStoryConfigTable)(current)).StoryID), (((BEditorStoryConfigTable)(current)).DialogueNodeID)));
										break;
									case 3:
										list.Add(ZString.Format((string)("存在非法 ClipID={0} (StoryID={1}, DialogueNodeID={2})"), (((BEditorStoryConfigTable)(current)).ClipID), (((BEditorStoryConfigTable)(current)).StoryID), (((BEditorStoryConfigTable)(current)).DialogueNodeID)));
										break;
									default:
										current = enumerator.Current;
										num = ((((BEditorStoryConfigTable)(current)).ClipID <= 0) ? 3 : 4);
										continue;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00ab;
									case 4:
										if (!((HashSet<int>)(hashSet)).Add((((BEditorStoryConfigTable)(current)).ClipID)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_01bd;
									continue;
									end_IL_00ab:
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
						default:
						{
							HashSet<string> hashSet2 = new HashSet<string>();
							enumerator = ((NewAnimPreViewEditorModel)(this)).AllStoryDataList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02f2:
									num = 1;
									while (true)
									{
										object obj;
										int num2;
										int num3;
										int num4;
										string text;
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0233;
											}
											num = 2;
											continue;
										case 0:
											obj = obj3;
											num2 = num7;
											num3 = num6;
											num4 = num5;
											text = string.Empty;
											goto IL_0363;
										case 3:
										{
											string text2 = ZString.Format((string)(obj3), (num7), (num6), (num5), (string)(obj2));
											if (!((HashSet<string>)(hashSet2)).Add((string)(text2)))
											{
												num = 4;
												continue;
											}
											break;
										}
										case 4:
											list.Add(ZString.Format((string)("剧情[{0}]分支[{1}]区间[{2}] AnimName=[{3}] 配置重复"), (((BEditorStoryConfigTable)(current2)).StoryID), (((BEditorStoryConfigTable)(current2)).DialogueNodeID), (((BEditorStoryConfigTable)(current2)).Section), (string)(((BEditorStoryConfigTable)(current2)).AnimName)));
											break;
										default:
											{
												current2 = enumerator.Current;
												obj = "{0}_{1}_{2}_{3}";
												num2 = ((BEditorStoryConfigTable)(current2)).StoryID;
												num3 = ((BEditorStoryConfigTable)(current2)).DialogueNodeID;
												num4 = ((BEditorStoryConfigTable)(current2)).Section;
												text = ((BEditorStoryConfigTable)(current2)).AnimName;
												if (text == null)
												{
													obj2 = text;
													num5 = num4;
													num6 = num3;
													num7 = num2;
													obj3 = obj;
													num = 0;
													continue;
												}
												goto IL_0363;
											}
											IL_0363:
											obj2 = text;
											num5 = num4;
											num6 = num3;
											num7 = num2;
											obj3 = obj;
											num = 3;
											continue;
										}
										goto IL_02f2;
										continue;
										end_IL_0233:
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
								List<BEditorStoryConfigTable> list2;
								Func<BEditorStoryConfigTable, int> func;
								switch (num)
								{
								case 4:
									list2 = list3;
									func = (<>c.<>9__17_0 = (BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).StoryID);
									goto IL_054f;
								case 1:
									UnityEngine.Debug.LogError((ZString.Format((string)("  [{0}] {1}"), (num8 + (1)), (string)(list[num8]))));
									num8 += 1;
									goto IL_03d9;
								default:
									num = ((list.Count == 0) ? 3 : 5);
									break;
								case 6:
								{
									int num9 = ((IEnumerable<int>)(((IEnumerable<int>)(((IEnumerable<BEditorStoryConfigTable>)(list3)).Select((Func<BEditorStoryConfigTable, int>)(func2)))).Distinct())).Count();
									UnityEngine.Debug.Log((ZString.Format((string)("[NewAnimPreViewEditorModel] CheckStoryData 通过：剧情数={0}, 配置行={1}"), (num9), (((NewAnimPreViewEditorModel)(this)).AllStoryDataList.Count))));
									return (byte)(1) != 0;
								}
								case 5:
									UnityEngine.Debug.LogError((ZString.Format((string)("[NewAnimPreViewEditorModel] CheckStoryData 失败，共发现 {0} 个错误："), (list.Count))));
									num8 = 0;
									goto IL_03d9;
								case 0:
									num = ((num8 < list.Count) ? 1 : 7);
									break;
								case 3:
									list2 = ((NewAnimPreViewEditorModel)(this)).AllStoryDataList;
									func = <>c.<>9__17_0;
									if (func == null)
									{
										func2 = func;
										list3 = list2;
										num = 4;
										break;
									}
									goto IL_054f;
								case 7:
									{
										return (byte)(0) != 0;
									}
									IL_054f:
									func2 = func;
									list3 = list2;
									num = 6;
									break;
									IL_03d9:
									num = 0;
									break;
								}
							}
						}
						}
					}
					IL_005e:
					num = 2;
					break;
				}
			}
		}

		public List<BEditorStoryConfigTable> SaveStoryData()
		{
			try
			{
				int num = 4;
				List<BEditorStoryConfigTable> list = default;
				Comparison<BEditorStoryConfigTable> comparison = default;
				while (true)
				{
					List<BEditorStoryConfigTable> list2;
					Comparison<BEditorStoryConfigTable> comparison2;
					switch (num)
					{
					case 2:
						UnityEngine.Debug.LogWarning(("[NewAnimPreViewEditorModel] SaveStoryData: AllStoryDataList 为空"));
						return null;
					case 0:
						list2 = list;
						comparison2 = (<>c.<>9__18_0 = (BEditorStoryConfigTable a, BEditorStoryConfigTable b) =>
						{
							int num2 = 8;
							object obj = default;
							int num3 = default;
							object obj2 = default;
							bool flag = default;
							while (true)
							{
								string text2;
								string text;
								int num4;
								int num5;
								switch (num2)
								{
								case 4:
									text2 = ((BEditorStoryConfigTable)(a)).CharacterAvatar;
									if (text2 == null)
									{
										obj = text2;
										num2 = 3;
										break;
									}
									goto IL_01db;
								case 0:
									text = string.Empty;
									goto IL_01f7;
								case 7:
									num5 = num3;
									goto IL_019f;
								default:
									num5 = ((BEditorStoryConfigTable)(a)).StoryID.CompareTo(((BEditorStoryConfigTable)(b)).StoryID);
									if (num5 != 0)
									{
										return num5;
									}
									num2 = 1;
									break;
								case 2:
								{
									bool flag2 = ((string)obj2).StartsWith("cam", (StringComparison)5);
									if (flag == flag2)
									{
										num2 = 6;
										break;
									}
									if (!flag)
									{
										num2 = 9;
										break;
									}
									num4 = -1;
									goto IL_0205;
								}
								case 9:
									num4 = 1;
									goto IL_0205;
								case 10:
									num5 = ((BEditorStoryConfigTable)(a)).Section.CompareTo(((BEditorStoryConfigTable)(b)).Section);
									if (num5 != 0)
									{
										return num5;
									}
									num2 = 11;
									break;
								case 6:
									num5 = string.Compare(((BEditorStoryConfigTable)(a)).CharacterAvatar, ((BEditorStoryConfigTable)(b)).CharacterAvatar, (StringComparison)(4));
									goto IL_019f;
								case 3:
									text2 = string.Empty;
									goto IL_01db;
								case 1:
									num5 = ((BEditorStoryConfigTable)(a)).DialogueNodeID.CompareTo(((BEditorStoryConfigTable)(b)).DialogueNodeID);
									if (num5 != 0)
									{
										return num5;
									}
									num2 = 4;
									break;
								case 5:
									flag = ((string)obj).StartsWith("cam", (StringComparison)5);
									text = ((BEditorStoryConfigTable)(b)).CharacterAvatar;
									if (text == null)
									{
										obj2 = text;
										num2 = 0;
										break;
									}
									goto IL_01f7;
								case 11:
									{
										return ((BEditorStoryConfigTable)(a)).ClipID.CompareTo(((BEditorStoryConfigTable)(b)).ClipID);
									}
									IL_0205:
									num3 = num4;
									num2 = 7;
									break;
									IL_019f:
									if (num5 != 0)
									{
										return num5;
									}
									num2 = 10;
									break;
									IL_01f7:
									obj2 = text;
									num2 = 2;
									break;
									IL_01db:
									obj = text2;
									num2 = 5;
									break;
								}
							}
						});
						goto IL_00a9;
					case 3:
						((NewAnimPreViewEditorModel)(this)).FixClipIDs();
						list2 = ((NewAnimPreViewEditorModel)(this)).AllStoryDataList;
						comparison2 = <>c.<>9__18_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list = list2;
							num = 0;
							break;
						}
						goto IL_00a9;
					default:
						num = ((((NewAnimPreViewEditorModel)(this)).AllStoryDataList != null) ? 3 : 2);
						break;
					case 1:
						{
							list.Sort(comparison);
							_newDataTools.BEditorConfig = ((NewAnimPreViewEditorModel)(this)).AllStoryDataList;
							UnityEngine.Debug.Log((ZString.Format((string)("[NewAnimPreViewEditorModel] SaveStoryData 整理完成，共 {0} 条剧情配置"), (((NewAnimPreViewEditorModel)(this)).AllStoryDataList.Count))));
							return ((NewAnimPreViewEditorModel)(this)).AllStoryDataList;
						}
						IL_00a9:
						comparison = comparison2;
						list = list2;
						num = 1;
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
					UnityEngine.Debug.LogError((ZString.Format((string)("[NewAnimPreViewEditorModel] SaveStoryData 失败：{0}"), (Exception)(ex2))));
					return null;
				}
				}
			}
		}

		private void FixClipIDs()
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				HashSet<int> hashSet = new HashSet<int>();
				List<BEditorStoryConfigTable>.Enumerator enumerator = ((NewAnimPreViewEditorModel)(this)).AllStoryDataList.GetEnumerator();
				try
				{
					BEditorStoryConfigTable current = default;
					while (true)
					{
						IL_0088:
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0049;
								}
								num2 = 3;
								continue;
							case 4:
								num = ((BEditorStoryConfigTable)(current)).ClipID;
								break;
							default:
								current = enumerator.Current;
								if (((BEditorStoryConfigTable)(current)).ClipID > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 2:
								if (((BEditorStoryConfigTable)(current)).ClipID > num)
								{
									num2 = 4;
									continue;
								}
								break;
							case 1:
								if (((HashSet<int>)(hashSet)).Add((((BEditorStoryConfigTable)(current)).ClipID)))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							goto IL_0088;
							continue;
							end_IL_0049:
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
				default:
					enumerator = ((NewAnimPreViewEditorModel)(this)).AllStoryDataList.GetEnumerator();
					try
					{
						BEditorStoryConfigTable current2 = default;
						while (true)
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 2:
									num += ExprUtility.Xor((-2097817526), (-2097817525));
									((BEditorStoryConfigTable)(current2)).ClipID = (num);
									((HashSet<int>)(hashSet)).Add((((BEditorStoryConfigTable)(current2)).ClipID));
									break;
								default:
									current2 = enumerator.Current;
									if (((BEditorStoryConfigTable)(current2)).ClipID <= 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num2 = 0;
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
			}
			}
		}

		public bool NewStory(int newStoryID)
		{
			int num = 1;
			<>c__DisplayClass20_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogError((ZString.Format((string)("[NewAnimPreViewEditorModel] NewStory: 非法 StoryID={0}"), (obj.newStoryID))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					NewAnimPreViewEditorModel.StoryID = (obj.newStoryID);
					return (((IEnumerable<BEditorStoryConfigTable>)(((NewAnimPreViewEditorModel)(this)).AllStoryDataList)).Any((Func<BEditorStoryConfigTable, bool>)(new Func<BEditorStoryConfigTable, bool>(obj.<NewStory>b__0))) ? 1 : 0) == 0;
				}
				obj = new <>c__DisplayClass20_0();
				obj.newStoryID = newStoryID;
				num = ((obj.newStoryID > 0) ? 0 : 2);
			}
		}

		public void ReplaceDialogueRows(int storyID, int dialogueNodeID, List<BEditorStoryConfigTable> newRows)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (newRows.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((NewAnimPreViewEditorModel)(this)).AllStoryDataList.AddRange(newRows);
					return;
				}
				((NewAnimPreViewEditorModel)(this)).AllStoryDataList.RemoveAll((BEditorStoryConfigTable x) =>
				{
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							return ((BEditorStoryConfigTable)(x)).DialogueNodeID == dialogueNodeID;
						default:
							num2 = ((((BEditorStoryConfigTable)(x)).StoryID != storyID) ? 0 : 1);
							break;
						case 0:
							return (byte)(0) != 0;
						}
					}
				});
				if (newRows != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ReplaceStoryRows(int storyID, List<BEditorStoryConfigTable> newRows)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (newRows.Count > 0)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((NewAnimPreViewEditorModel)(this)).AllStoryDataList.AddRange(newRows);
					return;
				}
				((NewAnimPreViewEditorModel)(this)).AllStoryDataList.RemoveAll((BEditorStoryConfigTable x) => ((BEditorStoryConfigTable)(x)).StoryID == storyID);
				if (newRows != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}
	}
}
