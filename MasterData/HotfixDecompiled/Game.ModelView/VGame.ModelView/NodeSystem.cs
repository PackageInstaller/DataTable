namespace VGame.ModelView
{
	public class NodeSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<BEditorStoryConfigTable, int> <>9__11_1;

			public static Func<IGrouping<int, BEditorStoryConfigTable>, int> <>9__11_2;

			public static Comparison<BEditorStoryConfigTable> <>9__13_0;

			public static Func<(int storyID, int dialogueNodeID), int> <>9__22_0;

			public static Func<int, string> <>9__23_0;

			internal int <TryGetRangeDataFromTable>b__11_1(BEditorStoryConfigTable r)
			{
				return ((BEditorStoryConfigTable)(r)).Section;
			}

			internal int <TryGetRangeDataFromTable>b__11_2(IGrouping<int, BEditorStoryConfigTable> g)
			{
				return ((IGrouping<int, BEditorStoryConfigTable>)(g)).Key;
			}

			internal int <SortAllStoryDataList>b__13_0(BEditorStoryConfigTable a, BEditorStoryConfigTable b)
			{
								goto __obf_state_1015_default;
				__obf_state_1015_2:
					{
						int num2 = ((BEditorStoryConfigTable)(a)).DialogueNodeID.CompareTo(((BEditorStoryConfigTable)(b)).DialogueNodeID);
						if (num2 != 0)
						{
							return num2;
						}
						goto __obf_state_1015_3;
					}
				__obf_state_1015_default:
					{
						int num2 = ((BEditorStoryConfigTable)(a)).StoryID.CompareTo(((BEditorStoryConfigTable)(b)).StoryID);
						if (num2 == 0)
						{
							goto __obf_state_1015_0;
						}
						return num2;
					}
				__obf_state_1015_0:
					{
						int num2 = string.Compare(((BEditorStoryConfigTable)(a)).CharacterAvatar, ((BEditorStoryConfigTable)(b)).CharacterAvatar, (StringComparison)(4));
						if (num2 == 0)
						{
							goto __obf_state_1015_2;
						}
						return num2;
					}
				__obf_state_1015_3:
					return ((BEditorStoryConfigTable)(a)).Section.CompareTo(((BEditorStoryConfigTable)(b)).Section);


			}

			internal int <CheckDuplicateDialogueNodeIDs>b__22_0((int storyID, int dialogueNodeID) v)
			{
				return v.storyID;
			}

			internal string <ValidateBeforeSave>b__23_0(int d)
			{
				return d.ToString();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public int storyID;

			public int dialogueNodeID;

			internal bool <TryGetRangeDataFromTable>b__0(BEditorStoryConfigTable x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((BEditorStoryConfigTable)(x)).DialogueNodeID == dialogueNodeID;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((BEditorStoryConfigTable)(x)).StoryID != storyID) ? 1 : 2);
				}
			}
		}

		private static NodeSystem _instance;

		private readonly Dictionary<string, NodeData> _nodeDataMap = new Dictionary<string, NodeData>();

		private readonly Dictionary<string, (int storyID, int dialogueNodeID)> _nodeStoryMap = new Dictionary<string, (int, int)>();

		public string BCutscenePrefabPath = "BCutsceneGenerated";

		public Dictionary<string, string> BCutscenePrefabMap = new Dictionary<string, string>();

		public static NodeSystem Instance
		{
			get
			{
				int num = 0;
				NodeSystem result = default;
				while (true)
				{
					NodeSystem nodeSystem;
					switch (num)
					{
					default:
						nodeSystem = _instance;
						if (nodeSystem == null)
						{
							result = nodeSystem;
							num = 2;
							break;
						}
						goto IL_0044;
					case 2:
						nodeSystem = (_instance = new NodeSystem());
						goto IL_0044;
					case 1:
						{
							return result;
						}
						IL_0044:
						result = nodeSystem;
						num = 1;
						break;
					}
				}
			}
		}

		public NodeSystem()
		{
			((NodeSystem)(this)).Init();
		}

		public void Init()
		{
			int num = 0;
			string text = default;
			string[] array2 = default;
			int num2 = default;
			string text2 = default;
			int num3 = default;
			string fileNameWithoutExtension = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					BCutscenePrefabMap.Clear();
					text = System.IO.Path.Combine(Application.dataPath, BCutscenePrefabPath);
					if (!Directory.Exists(text))
					{
						break;
					}
					string[] array;
					try
					{
						array = 0 switch
						{
							_ => Directory.GetFiles(text, "*.prefab", (SearchOption)ExprUtility.Xor((-2097817526), (-2097817525))), 
						};
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						UnityEngine.Debug.LogError((ZString.Format((string)("[NodeSystem] Init: 枚举 Prefab 失败，absDir={0}, error={1}"), (string)(text), (Exception)(ex2))));
						return;
					}
					num = 4;
					while (true)
					{
						switch (num)
						{
						default:
							array2 = array;
							num2 = 0;
							goto IL_021e;
						case 3:
							text2 = text2.Substring(num3);
							goto IL_0199;
						case 6:
							if (num2 >= array2.Length)
							{
								return;
							}
							num = 5;
							continue;
						case 2:
							if (!BCutscenePrefabMap.TryAdd(fileNameWithoutExtension, text2))
							{
								num = 0;
								continue;
							}
							break;
						case 1:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_021e;
						case 5:
						{
							string obj = array2[num2];
							fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(obj);
							text2 = obj.Replace((char)(92), (char)47);
							num3 = text2.IndexOf("Assets/", (StringComparison)(4));
							if (num3 >= 0)
							{
								num = 3;
								continue;
							}
							goto IL_0199;
						}
						case 0:
							{
								UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeSystem] Init: 检测到同名 Prefab，已忽略后者。name={0}, ignoredPath={1}, keptPath={2}"), (string)(fileNameWithoutExtension), (string)(text2), (string)(BCutscenePrefabMap[fileNameWithoutExtension]))));
								break;
							}
							IL_0199:
							num = 2;
							continue;
							IL_021e:
							num = 6;
							continue;
						}
						num = 1;
					}
				}
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeSystem] Init: 目录不存在，跳过加载 Prefab。absDir={0}"), (string)(text))));
					return;
				}
				num = 1;
			}
		}

		public NodeData Get(string nodeGuid)
		{
			_nodeDataMap.TryGetValue(nodeGuid, out var value);
			return value;
		}

		public NodeData GetOrCreate(string nodeGuid, int storyID, int dialogueNodeID, List<RangeData> existingRangeDatas)
		{
			int num = 0;
			object obj2 = default;
			object obj4 = default;
			int num3 = default;
			int num5 = default;
			NodeData value = default;
			NodeData nodeData = default;
			List<RangeData> list = default;
			object obj5 = default;
			object obj6 = default;
			int num7 = default;
			int num8 = default;
			int num9 = default;
			while (true)
			{
				object obj;
				object obj3;
				int num2;
				int num4;
				int num6;
				switch (num)
				{
				case 6:
					obj = obj2;
					obj3 = obj4;
					num2 = num3;
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ad;
				case 3:
					UnityEngine.Debug.Log((ZString.Format((string)("[NodeSystem] GetOrCreate: 使用JSON数据填充到 AllStoryDataList。nodeGuid={0}, storyID={1}, dialogueNodeID={2}, 数据条数={3}"), (string)(nodeGuid), (storyID), (dialogueNodeID), (existingRangeDatas.Count))));
					((NodeSystem)(this)).SetStoryDataToTable((string)(nodeGuid), (storyID), (dialogueNodeID), (List<RangeData>)(existingRangeDatas));
					goto IL_0105;
				default:
					num = ((!_nodeDataMap.TryGetValue(nodeGuid, out value)) ? 7 : 9);
					break;
				case 7:
					_nodeStoryMap[nodeGuid] = (storyID, dialogueNodeID);
					nodeData = new NodeData();
					list = ((NodeSystem)(this)).TryGetRangeDataFromTable((string)(nodeGuid), (storyID), (dialogueNodeID));
					if (list != null)
					{
						num = 14;
						break;
					}
					goto IL_00ed;
				case 14:
					if (list.Count == 0)
					{
						goto IL_00ed;
					}
					num = 11;
					break;
				case 4:
					if (list.Count > 0)
					{
						num = 13;
						break;
					}
					goto IL_01bf;
				case 8:
					if (existingRangeDatas == null)
					{
						num5 = dialogueNodeID;
						num3 = storyID;
						obj4 = nodeGuid;
						obj2 = "[NodeSystem] GetOrCreate: 表格数据为空，尝试使用JSON数据。nodeGuid={0}, storyID={1}, dialogueNodeID={2}, existingRangeDatas={3}条";
						num = 6;
					}
					else
					{
						num5 = dialogueNodeID;
						num3 = storyID;
						obj4 = nodeGuid;
						obj2 = "[NodeSystem] GetOrCreate: 表格数据为空，尝试使用JSON数据。nodeGuid={0}, storyID={1}, dialogueNodeID={2}, existingRangeDatas={3}条";
						num = 1;
					}
					break;
				case 2:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeSystem] GetOrCreate: 无任何数据，创建空白NodeData。storyID={0}, dialogueNodeID={1}"), (storyID), (dialogueNodeID))));
					((NodeData)(nodeData)).InitNew((string)(nodeGuid), (storyID), (dialogueNodeID));
					goto IL_00a0;
				case 9:
					UnityEngine.Debug.Log((ZString.Format((string)("[NodeSystem] GetOrCreate: 节点已存在，返回缓存数据。nodeGuid={0}, storyID={1}, dialogueNodeID={2}"), (string)(nodeGuid), (storyID), (dialogueNodeID))));
					return value;
				case 10:
					if (existingRangeDatas.Count > 0)
					{
						num = 3;
						break;
					}
					goto IL_0105;
				case 11:
					UnityEngine.Debug.Log((ZString.Format((string)("[NodeSystem] GetOrCreate: 从表格获取到数据。storyID={0}, dialogueNodeID={1}, 数据条数={2}"), (storyID), (dialogueNodeID), (list.Count))));
					goto IL_0105;
				case 5:
					UnityEngine.Debug.Log((ZString.Format((string)(obj5), (string)(obj6), (num7), (num8), (num9))));
					list = existingRangeDatas;
					if (existingRangeDatas != null)
					{
						num = 10;
						break;
					}
					goto IL_0105;
				case 1:
					obj = obj2;
					obj3 = obj4;
					num2 = num3;
					num4 = num5;
					num6 = existingRangeDatas.Count;
					goto IL_02ad;
				case 13:
					((NodeData)(nodeData)).LoadFromRangeDatas((string)(nodeGuid), (storyID), (dialogueNodeID), (List<RangeData>)(list));
					goto IL_00a0;
				case 12:
					{
						_nodeDataMap[nodeGuid] = nodeData;
						return nodeData;
					}
					IL_00ed:
					num = 8;
					break;
					IL_00a0:
					num = 12;
					break;
					IL_01bf:
					num = 2;
					break;
					IL_0105:
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_01bf;
					IL_02ad:
					num9 = num6;
					num8 = num4;
					num7 = num2;
					obj6 = obj3;
					obj5 = obj;
					num = 5;
					break;
				}
			}
		}

		private List<RangeData> TryGetRangeDataFromTable(string nodeGuid, int storyID, int dialogueNodeID)
		{
			int num = 8;
			<>c__DisplayClass11_0 obj = default;
			List<BEditorStoryConfigTable> list5 = default;
			List<BEditorStoryConfigTable> list2 = default;
			List<RangeData> list = default;
			Func<BEditorStoryConfigTable, int> func3 = default;
			List<BEditorStoryConfigTable> list4 = default;
			IEnumerable<IGrouping<int, BEditorStoryConfigTable>> enumerable = default;
			Func<IGrouping<int, BEditorStoryConfigTable>, int> func = default;
			RangeData rangeData = default;
			StoryMetaData storyMetaData6 = default;
			StoryMetaData storyMetaData8 = default;
			BEditorStoryConfigTable current2 = default;
			StoryMetaData storyMetaData2 = default;
			StoryMetaData storyMetaData4 = default;
			int actorType = default;
			StoryMetaData storyMetaData10 = default;
			StoryMetaData storyMetaData11 = default;
			while (true)
			{
				List<BEditorStoryConfigTable> list3;
				Func<BEditorStoryConfigTable, int> func2;
				IEnumerable<IGrouping<int, BEditorStoryConfigTable>> enumerable2;
				Func<IGrouping<int, BEditorStoryConfigTable>, int> func4;
				switch (num)
				{
				case 6:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeSystem] TryGetRangeDataFromTable: AllStoryDataList 为null。nodeGuid={0}, storyID={1}, dialogueNodeID={2}"), (string)(nodeGuid), (obj.storyID), (obj.dialogueNodeID))));
					return null;
				case 5:
					UnityEngine.Debug.Log((ZString.Format((string)("[NodeSystem] TryGetRangeDataFromTable: AllStoryDataList 总共有{0}行配置"), (list5.Count))));
					list2 = list5.FindAll(obj.<TryGetRangeDataFromTable>b__0);
					num = ((list2.Count == 0) ? 3 : 2);
					break;
				case 2:
					list = new List<RangeData>();
					list3 = list2;
					func2 = <>c.<>9__11_1;
					if (func2 == null)
					{
						func3 = func2;
						list4 = list3;
						num = 1;
						break;
					}
					goto IL_01a9;
				case 3:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeSystem] TryGetRangeDataFromTable: 未找到匹配的行。nodeGuid={0}, storyID={1}, dialogueNodeID={2}"), (string)(nodeGuid), (obj.storyID), (obj.dialogueNodeID))));
					return null;
				case 1:
					list3 = list4;
					func2 = (<>c.<>9__11_1 = (BEditorStoryConfigTable r) => ((BEditorStoryConfigTable)(r)).Section);
					goto IL_01a9;
				case 0:
					enumerable2 = enumerable;
					func4 = (<>c.<>9__11_2 = (IGrouping<int, BEditorStoryConfigTable> g) => ((IGrouping<int, BEditorStoryConfigTable>)(g)).Key);
					goto IL_01c9;
				default:
					obj = new <>c__DisplayClass11_0();
					obj.storyID = storyID;
					obj.dialogueNodeID = dialogueNodeID;
					list5 = ((NewAnimPreViewEditorModel)(NewAnimPreViewEditorModel.Instance)).AllStoryDataList;
					num = ((list5 != null) ? 5 : 6);
					break;
				case 7:
					enumerable2 = ((IEnumerable<BEditorStoryConfigTable>)(list4)).GroupBy((Func<BEditorStoryConfigTable, int>)(func3));
					func4 = <>c.<>9__11_2;
					if (func4 == null)
					{
						func = func4;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_01c9;
				case 4:
					{
						using (IEnumerator<IGrouping<int, BEditorStoryConfigTable>> enumerator = ((IEnumerable<IGrouping<int, BEditorStoryConfigTable>>)(enumerable)).OrderBy((Func<IGrouping<int, BEditorStoryConfigTable>, int>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_04d4:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_04c3;
										}
										switch (0)
										{
										}
										IGrouping<int, BEditorStoryConfigTable> current = enumerator.Current;
										BEditorStoryConfigTable bEditorStoryConfigTable = ((IEnumerable<BEditorStoryConfigTable>)(current)).First();
										rangeData = new RangeData
										{
											storyID = obj.storyID,
											dialogueID = obj.dialogueNodeID,
											rangeID = ((BEditorStoryConfigTable)(bEditorStoryConfigTable)).Section,
											range = new Vector2Int(((BEditorStoryConfigTable)(bEditorStoryConfigTable)).StartFrame, ((BEditorStoryConfigTable)(bEditorStoryConfigTable)).EndFrame),
											storyMetaDatas = new List<StoryMetaData>()
										};
										using (IEnumerator<BEditorStoryConfigTable> enumerator2 = current.GetEnumerator())
										{
											while (true)
											{
												IL_044c:
												num = 6;
												while (true)
												{
													StoryMetaData storyMetaData;
													StoryMetaData storyMetaData3;
													int num2;
													switch (num)
													{
													case 0:
														storyMetaData = storyMetaData6;
														storyMetaData3 = storyMetaData8;
														num2 = 1;
														break;
													case 6:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_0298;
														}
														num = 3;
														continue;
													default:
													{
														current2 = enumerator2.Current;
														StoryMetaData storyMetaData9 = new StoryMetaData
														{
															storyID = ((BEditorStoryConfigTable)(current2)).StoryID,
															dialogueID = ((BEditorStoryConfigTable)(current2)).DialogueNodeID,
															rangeID = ((BEditorStoryConfigTable)(current2)).Section,
															startFrame = ((BEditorStoryConfigTable)(current2)).StartFrame,
															endFrame = ((BEditorStoryConfigTable)(current2)).EndFrame,
															isLoop = ((BEditorStoryConfigTable)(current2)).IsLoop,
															avatarID = ((BEditorStoryConfigTable)(current2)).CharacterAvatar,
															animation = ((BEditorStoryConfigTable)(current2)).AnimName,
															fov = ((BEditorStoryConfigTable)(current2)).FOV,
															isEnableMeta = ((byte)(1) != 0),
															metaModuleName = ((BEditorStoryConfigTable)(current2)).CharacterAvatar
														};
														if (!((BEditorStoryConfigTable)(current2)).CharacterAvatar.Contains("Cam"))
														{
															storyMetaData8 = storyMetaData9;
															storyMetaData6 = storyMetaData9;
															num = 5;
														}
														else
														{
															storyMetaData8 = storyMetaData9;
															storyMetaData6 = storyMetaData9;
															num = 0;
														}
														continue;
													}
													case 1:
														storyMetaData = storyMetaData2;
														storyMetaData3 = storyMetaData4;
														num2 = 2;
														break;
													case 2:
														goto IL_03e9;
													case 5:
													{
														StoryMetaData storyMetaData5 = storyMetaData6;
														StoryMetaData storyMetaData7 = storyMetaData8;
														if (!int.TryParse(((BEditorStoryConfigTable)(current2)).CharacterAvatar, out var _))
														{
															storyMetaData4 = storyMetaData7;
															storyMetaData2 = storyMetaData5;
															num = 4;
														}
														else
														{
															storyMetaData4 = storyMetaData7;
															storyMetaData2 = storyMetaData5;
															num = 1;
														}
														continue;
													}
													case 4:
														storyMetaData = storyMetaData2;
														storyMetaData3 = storyMetaData4;
														num2 = 0;
														break;
													}
													actorType = num2;
													storyMetaData10 = storyMetaData3;
													storyMetaData11 = storyMetaData;
													num = 2;
													continue;
													IL_03e9:
													StoryMetaData storyMetaData12 = storyMetaData11;
													storyMetaData10.actorType = (ActorType)actorType;
													storyMetaData12.attach = (AttachType)ExprUtility.Multiply((-1691519837), (0));
													StoryMetaData item = storyMetaData12;
													rangeData.storyMetaDatas.Add(item);
													goto IL_044c;
													continue;
													end_IL_0298:
													break;
												}
												break;
											}
										}
										num = 0;
										continue;
									}
									}
									list.Add(rangeData);
									goto IL_04d4;
									continue;
									end_IL_04c3:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							UnityEngine.Debug.Log((ZString.Format((string)("[NodeSystem] TryGetRangeDataFromTable: 命中 storyID={0}, dialogueNodeID={1}，聚合得到 {2} 个 RangeData，共 {3} 行表格"), (obj.storyID), (obj.dialogueNodeID), (list.Count), (list2.Count))));
							return list;
						}
					}
					IL_01a9:
					func3 = func2;
					list4 = list3;
					num = 7;
					break;
					IL_01c9:
					func = func4;
					enumerable = enumerable2;
					num = 4;
					break;
				}
			}
		}

		private unsafe void SetStoryDataToTable(string nodeGuid, int storyID, int dialogueNodeID, List<RangeData> rangeDatas)
		{
			int num = 2;
			NewAnimPreViewEditorModel newAnimPreViewEditorModel = default;
			BEditorStoryConfigTable current = default;
			List<BEditorStoryConfigTable> list = default;
			RangeData current2 = default;
			object obj2 = default;
			StoryMetaData current3 = default;
			BEditorStoryConfigTable bEditorStoryConfigTable4 = default;
			BEditorStoryConfigTable bEditorStoryConfigTable2 = default;
			BEditorStoryConfigTable bEditorStoryConfigTable3 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((NewAnimPreViewEditorModel)(newAnimPreViewEditorModel)).AllStoryDataList == null)
					{
						goto IL_0020;
					}
					num = 0;
					break;
				case 3:
					UnityEngine.Debug.LogError((ZString.Format((string)("[NodeSystem] SetStoryDataToTable: AllStoryDataList 为null，无法填充数据。nodeGuid={0}, storyID={1}, dialogueNodeID={2}"), (string)(nodeGuid), (storyID), (dialogueNodeID))));
					return;
				default:
					newAnimPreViewEditorModel = NewAnimPreViewEditorModel.Instance;
					if (newAnimPreViewEditorModel != null)
					{
						num = 1;
						break;
					}
					goto IL_0020;
				case 0:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						List<BEditorStoryConfigTable>.Enumerator enumerator = ((NewAnimPreViewEditorModel)(newAnimPreViewEditorModel)).AllStoryDataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010c:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00af;
									case 2:
										num2 = ((BEditorStoryConfigTable)(current)).ClipID;
										break;
									default:
										current = enumerator.Current;
										if (((BEditorStoryConfigTable)(current)).ClipID > num2)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_010c;
									continue;
									end_IL_00af:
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								list = new List<BEditorStoryConfigTable>();
								if (rangeDatas != null)
								{
									goto IL_015a;
								}
								break;
							case 0:
							{
								List<RangeData>.Enumerator enumerator2 = rangeDatas.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
											if (!enumerator2.MoveNext())
											{
												break;
											}
											num = 1;
											while (true)
											{
												switch (num)
												{
												default:
													current2 = enumerator2.Current;
													obj2 = current2?.storyMetaDatas;
													num = 2;
													continue;
												case 2:
													if (obj2 != null)
													{
														num = 0;
														continue;
													}
													break;
												case 0:
												{
													List<StoryMetaData>.Enumerator enumerator3 = current2.storyMetaDatas.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0376:
															num = 0;
															while (true)
															{
																BEditorStoryConfigTable bEditorStoryConfigTable;
																string text;
																switch (num)
																{
																default:
																	current3 = enumerator3.Current;
																	if (current3.isEnableMeta)
																	{
																		num = 4;
																		continue;
																	}
																	break;
																case 4:
																{
																	num2 = ExprUtility.Add((num2), (1));
																	bEditorStoryConfigTable4 = (BEditorStoryConfigTable)FormatterServices.GetUninitializedObject(typeof(BEditorStoryConfigTable));
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).ClipID = (num2);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).StoryID = (storyID);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).DialogueNodeID = (dialogueNodeID);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).CharacterAvatar = (string)(current3.avatarID);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).Section = (current2.rangeID);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).StartFrame = (((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref current2.range)))->x);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).EndFrame = (((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref current2.range)))->y);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).IsLoop = ((current3.isLoop ? ((byte)1) : ((byte)0))) != 0;
																	BEditorStoryConfigTable bEditorStoryConfigTable5 = bEditorStoryConfigTable4;
																	if (!string.IsNullOrEmpty(current3.animation))
																	{
																		bEditorStoryConfigTable2 = bEditorStoryConfigTable5;
																		num = 2;
																	}
																	else
																	{
																		bEditorStoryConfigTable2 = bEditorStoryConfigTable5;
																		num = 5;
																	}
																	continue;
																}
																case 2:
																	bEditorStoryConfigTable = bEditorStoryConfigTable2;
																	text = current3.animation;
																	goto IL_039e;
																case 3:
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable3)).AnimName = (string)(obj);
																	((BEditorStoryConfigTable)(bEditorStoryConfigTable4)).FOV = (current3.fov);
																	list.Add(bEditorStoryConfigTable4);
																	break;
																case 5:
																	bEditorStoryConfigTable = bEditorStoryConfigTable2;
																	text = current3.metaModuleName;
																	goto IL_039e;
																case 0:
																	{
																		if (enumerator3.MoveNext())
																		{
																			num = 1;
																			continue;
																		}
																		goto end_IL_01ff;
																	}
																	IL_039e:
																	obj = text;
																	bEditorStoryConfigTable3 = bEditorStoryConfigTable;
																	num = 3;
																	continue;
																}
																goto IL_0376;
																continue;
																end_IL_01ff:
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
													break;
												}
												}
												break;
											}
											continue;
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
								break;
							}
							}
							break;
							IL_015a:
							num = 0;
						}
						switch (0)
						{
						}
						((NewAnimPreViewEditorModel)(newAnimPreViewEditorModel)).ReplaceDialogueRows((storyID), (dialogueNodeID), (List<BEditorStoryConfigTable>)(list));
						NodeSystem.SortAllStoryDataList((List<BEditorStoryConfigTable>)(((NewAnimPreViewEditorModel)(newAnimPreViewEditorModel)).AllStoryDataList));
						UnityEngine.Debug.Log((ZString.Format((string)("[NodeSystem] SetStoryDataToTable: 写回成功。nodeGuid={0}, storyID={1}, dialogueNodeID={2}, 新行数={3}"), (string)(nodeGuid), (storyID), (dialogueNodeID), (list.Count))));
						return;
					}
					IL_0020:
					num = 3;
					break;
				}
			}
		}

		private static void SortAllStoryDataList(List<BEditorStoryConfigTable> list)
		{
			if (list == null)
			{
				return;
			}
			int num = 0;
			List<BEditorStoryConfigTable> list2 = default;
			Comparison<BEditorStoryConfigTable> comparison = default;
			while (true)
			{
				List<BEditorStoryConfigTable> list3;
				Comparison<BEditorStoryConfigTable> comparison2;
				switch (num)
				{
				default:
					if (list.Count > (1))
					{
						num = 2;
						break;
					}
					return;
				case 3:
					list3 = list2;
					comparison2 = (<>c.<>9__13_0 = (BEditorStoryConfigTable a, BEditorStoryConfigTable b) =>
					{
												goto __obf_state_1016_default;
						__obf_state_1016_2:
							{
								int num3 = ((BEditorStoryConfigTable)(a)).DialogueNodeID.CompareTo(((BEditorStoryConfigTable)(b)).DialogueNodeID);
								if (num3 != 0)
								{
									return num3;
								}
								goto __obf_state_1016_3;
							}
						__obf_state_1016_default:
							{
								int num3 = ((BEditorStoryConfigTable)(a)).StoryID.CompareTo(((BEditorStoryConfigTable)(b)).StoryID);
								if (num3 != 0)
								{
									return num3;
								}
								goto __obf_state_1016_0;
							}
						__obf_state_1016_0:
							{
								int num3 = string.Compare(((BEditorStoryConfigTable)(a)).CharacterAvatar, ((BEditorStoryConfigTable)(b)).CharacterAvatar, (StringComparison)(4));
								if (num3 != 0)
								{
									return num3;
								}
								goto __obf_state_1016_2;
							}
						__obf_state_1016_3:
							return ((BEditorStoryConfigTable)(a)).Section.CompareTo(((BEditorStoryConfigTable)(b)).Section);


					});
					goto IL_007b;
				case 2:
					list3 = list;
					comparison2 = <>c.<>9__13_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list2 = list3;
						num = 3;
						break;
					}
					goto IL_007b;
				case 1:
					{
						list2.Sort(comparison);
						return;
					}
					IL_007b:
					comparison = comparison2;
					list2 = list3;
					num = 1;
					break;
				}
			}
		}

		public NodeData Reload(string nodeGuid, int storyID, int dialogueNodeID, List<RangeData> rangeDatas)
		{
			NodeData nodeData = new NodeData();
			((NodeData)(nodeData)).LoadFromRangeDatas((string)(nodeGuid), (storyID), (dialogueNodeID), (List<RangeData>)(rangeDatas));
			_nodeDataMap[nodeGuid] = nodeData;
			return nodeData;
		}

		public void Remove(string nodeGuid)
		{
			_nodeDataMap.Remove(nodeGuid);
			_nodeStoryMap.Remove(nodeGuid);
		}

		public void UpdateDialogueNodeID(string nodeGuid, int newDialogueNodeID)
		{
			int num = 2;
			(int, int) value = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_nodeStoryMap.TryGetValue(nodeGuid, out value) ? 1 : 0);
					break;
				case 1:
					_nodeStoryMap[nodeGuid] = (value.Item1, newDialogueNodeID);
					UnityEngine.Debug.Log((ZString.Format((string)("[NodeSystem] UpdateDialogueNodeID: 更新映射关系。nodeGuid={0}, storyID={1}, oldDialogueNodeID={2}, newDialogueNodeID={3}"), (string)(nodeGuid), (value.Item1), (value.Item2), (newDialogueNodeID))));
					return;
				case 0:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeSystem] UpdateDialogueNodeID: 未找到节点映射关系。nodeGuid={0}"), (string)(nodeGuid))));
					return;
				}
			}
		}

		public void ResetForGraph()
		{
			_nodeDataMap.Clear();
			_nodeStoryMap.Clear();
			UnityEngine.Debug.Log(("[NodeSystem] ResetForGraph: 已清空节点数据，准备加载新 Graph。"));
		}

		public void Clear()
		{
			_nodeDataMap.Clear();
			_nodeStoryMap.Clear();
			BCutscenePrefabMap.Clear();
			_instance = null;
		}

		public void Flush(string nodeGuid)
		{
			int num = 0;
			NodeData value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_nodeDataMap.TryGetValue(nodeGuid, out value))
					{
						return;
					}
					break;
				case 1:
					((NodeData)(value)).Flush();
					return;
				}
				num = 1;
			}
		}

		public void FlushAll()
		{
			switch (0)
			{
			}
			Dictionary<string, NodeData>.Enumerator enumerator = _nodeDataMap.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0049:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 0;
							continue;
						}
						((NodeData)(enumerator.Current.Value)).Flush();
						goto IL_0049;
						continue;
						end_IL_002e:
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
			((NodeSystem)(this)).ValidateBeforeSave();
		}

		public void SyncToAllStoryData(string nodeGuid, NodeData nodeData)
		{
			int num = 1;
			(int, int) value = default;
			NewAnimPreViewEditorModel newAnimPreViewEditorModel = default;
			object obj4 = default;
			object obj3 = default;
			int num6 = default;
			int num5 = default;
			List<RangeData> list = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				object obj5;
				object obj6;
				int num7;
				int num8;
				int num9;
				switch (num)
				{
				default:
					if (!_nodeStoryMap.TryGetValue(nodeGuid, out value))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					if (((NewAnimPreViewEditorModel)(newAnimPreViewEditorModel)).AllStoryDataList == null)
					{
						goto IL_002e;
					}
					num = 0;
					break;
				case 6:
					obj5 = obj4;
					obj6 = obj3;
					num7 = num6;
					num8 = num5;
					num9 = list.Count;
					goto IL_014b;
				case 2:
					UnityEngine.Debug.LogError((ZString.Format((string)("[NodeSystem] SyncToAllStoryData: AllStoryDataList 为null。nodeGuid={0}, storyID={1}, dialogueNodeID={2}"), (string)(nodeGuid), (value.Item1), (value.Item2))));
					return;
				case 7:
					obj5 = obj4;
					obj6 = obj3;
					num7 = num6;
					num8 = num5;
					num9 = 0;
					goto IL_014b;
				case 3:
					newAnimPreViewEditorModel = NewAnimPreViewEditorModel.Instance;
					if (newAnimPreViewEditorModel != null)
					{
						num = 4;
						break;
					}
					goto IL_002e;
				case 0:
				{
					((NodeSystem)(this)).SetStoryDataToTable((string)(nodeGuid), (value.Item1), (value.Item2), (List<RangeData>)(nodeData.RangeDatas));
					int item = value.Item1;
					int item2 = value.Item2;
					List<RangeData> rangeDatas = nodeData.RangeDatas;
					if (rangeDatas == null)
					{
						list = rangeDatas;
						num5 = item2;
						num6 = item;
						obj3 = nodeGuid;
						obj4 = "[NodeSystem] SyncToAllStoryData: 同步成功。nodeGuid={0}, storyID={1}, dialogueNodeID={2}, RangeDatas数量={3}";
						num = 7;
					}
					else
					{
						list = rangeDatas;
						num5 = item2;
						num6 = item;
						obj3 = nodeGuid;
						obj4 = "[NodeSystem] SyncToAllStoryData: 同步成功。nodeGuid={0}, storyID={1}, dialogueNodeID={2}, RangeDatas数量={3}";
						num = 6;
					}
					break;
				}
				case 5:
					{
						UnityEngine.Debug.Log((ZString.Format((string)(obj), (string)(obj2), (num2), (num3), (num4))));
						return;
					}
					IL_002e:
					num = 2;
					break;
					IL_014b:
					num4 = num9;
					num3 = num8;
					num2 = num7;
					obj2 = obj6;
					obj = obj5;
					num = 5;
					break;
				}
			}
		}

		public List<int> CheckDuplicateDialogueNodeIDs()
		{
			int num = 1;
			Func<(int, int), int> func = default;
			Dictionary<string, (int, int)>.ValueCollection valueCollection = default;
			List<int> list = default;
			(int, int) current2 = default;
			while (true)
			{
				Dictionary<string, (int, int)>.ValueCollection valueCollection2;
				Func<(int storyID, int dialogueNodeID), int> func2;
				switch (num)
				{
				case 2:
					valueCollection2 = _nodeStoryMap.Values;
					func2 = <>c.<>9__22_0;
					if (func2 == null)
					{
						func = func2;
						valueCollection = valueCollection2;
						num = 3;
						break;
					}
					goto IL_008b;
				case 3:
					valueCollection2 = valueCollection;
					func2 = (<>c.<>9__22_0 = ((int storyID, int dialogueNodeID) v) => v.storyID);
					goto IL_008b;
				default:
					list = new List<int>();
					if (_nodeStoryMap.Count != 0)
					{
						num = 2;
						break;
					}
					return list;
				case 0:
					{
						using IEnumerator<IGrouping<int, (int, int)>> enumerator = ((IEnumerable<(int, int)>)(valueCollection)).GroupBy((Func<(int, int), int>)(func)).GetEnumerator();
						while (true)
						{
							switch (0)
							{
							}
							if (enumerator.MoveNext())
							{
								switch (0)
								{
								}
								IGrouping<int, (int, int)> current = enumerator.Current;
								HashSet<int> hashSet = new HashSet<int>();
								using (IEnumerator<(int, int)> enumerator2 = current.GetEnumerator())
								{
									while (true)
									{
										IL_0116:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_00ee;
											default:
												current2 = enumerator2.Current;
												num = (((HashSet<int>)(hashSet)).Contains((current2.Item2)) ? 2 : 0);
												continue;
											case 4:
												list.Add(current2.Item2);
												break;
											case 2:
												if (!list.Contains(current2.Item2))
												{
													num = 4;
													continue;
												}
												break;
											case 0:
												((HashSet<int>)(hashSet)).Add((current2.Item2));
												break;
											}
											goto IL_0116;
											continue;
											end_IL_00ee:
											break;
										}
										break;
									}
								}
								continue;
							}
							return list;
						}
					}
					IL_008b:
					func = func2;
					valueCollection = valueCollection2;
					num = 0;
					break;
				}
			}
		}

		public bool ValidateBeforeSave()
		{
			int num = 3;
			List<int> list2 = default;
			object obj4 = default;
			object obj3 = default;
			List<int> list3 = default;
			Func<int, string> func2 = default;
			while (true)
			{
				object obj;
				object obj2;
				List<int> list;
				Func<int, string> func;
				switch (num)
				{
				default:
					list2 = ((NodeSystem)(this)).CheckDuplicateDialogueNodeIDs();
					num = ((list2.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 4 : 0);
					break;
				case 1:
					obj = obj4;
					obj2 = obj3;
					list = list3;
					func = (<>c.<>9__23_0 = (int d) => d.ToString());
					goto IL_00e3;
				case 2:
					UnityEngine.Debug.LogWarning((ZString.Format((string)(obj4), (string)(ZString.Join((string)(obj3), (IEnumerable<string>)(((IEnumerable<int>)(list3)).Select((Func<int, string>)(func2))))))));
					return (byte)(1) != 0;
				case 0:
					obj = "[NodeSystem] 检测到重复的 dialogueNodeID: [{0}]，请检查配置！";
					obj2 = ", ";
					list = list2;
					func = <>c.<>9__23_0;
					if (func == null)
					{
						func2 = func;
						list3 = list;
						obj3 = obj2;
						obj4 = obj;
						num = 1;
						break;
					}
					goto IL_00e3;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00e3:
					func2 = func;
					list3 = list;
					obj3 = obj2;
					obj4 = obj;
					num = 2;
					break;
				}
			}
		}

		public void OpenIntervalEditWindow(string nodeGuid)
		{
		}

		public GameObject GetCutsceneGameObject(int storyID, int dialogueNodeID, out string prefabPath)
		{
			int num = 4;
			string value = default;
			GameObject gameObject2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					string key = ZString.Format((string)("{0}_DialogueNode-{1}"), (storyID), (dialogueNodeID));
					if (BCutscenePrefabMap.TryGetValue(key, out value))
					{
						num = 0;
						continue;
					}
					break;
				}
				case 0:
					gameObject2 = ResManager.LoadPrefab((string)(value));
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					UnityEngine.Debug.LogError((ZString.Format((string)("[NodeSystem] GetCutsceneGameObject: 参数错误。storyID={0}, dialogueNodeID={1}"), (storyID), (dialogueNodeID))));
					return null;
				case 1:
					if (dialogueNodeID <= 0)
					{
						goto IL_0111;
					}
					num = 5;
					continue;
				default:
					prefabPath = null;
					if (storyID > 0)
					{
						num = 1;
						continue;
					}
					goto IL_0111;
				case 3:
					{
						prefabPath = value;
						GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject2));
						if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
						{
							return gameObject;
						}
						break;
					}
					IL_0111:
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}
	}
}
