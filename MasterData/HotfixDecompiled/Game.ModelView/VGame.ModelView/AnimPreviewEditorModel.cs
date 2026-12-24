namespace VGame.ModelView
{
	public class AnimPreviewEditorModel
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public StoryMetaData metaData;

			internal bool <OldVersionCfg>b__0(StoryDialogueNode n)
			{
				return n.dialogueID == metaData.dialogueID;
			}

			internal bool <OldVersionCfg>b__1(RangeData r)
			{
				return r.rangeID == metaData.rangeID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public int dialogueID;

			internal bool <DeleteDialogueNode>b__0(StoryDialogueNode node)
			{
				return node.dialogueID == dialogueID;
			}
		}

		private static AnimPreviewEditorModel _instance;

		private Dictionary<int, StoryData> _AllStoryData;

		private DataTools _DataTools = new DataTools();

		public StoryData currentStoryData;

		public Action<StoryData> OnStoryDataChanged;

		public static AnimPreviewEditorModel Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new AnimPreviewEditorModel();
				}
				return _instance;
			}
		}

		public Dictionary<int, StoryData> AllStoryData => _AllStoryData;

		public int currentStoryID => currentStoryData.storyID;

		public StoryData ChangeStoryData(int storyID)
		{
			int num = 4;
			Action<StoryData> action = default;
			StoryData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					break;
				case 2:
					action(currentStoryData);
					goto case 0;
				default:
					if (_AllStoryData.TryGetValue(storyID, out value))
					{
						num = 3;
						break;
					}
					return null;
				case 3:
				{
					currentStoryData = value;
					Action<StoryData> onStoryDataChanged = OnStoryDataChanged;
					if (onStoryDataChanged == null)
					{
						action = onStoryDataChanged;
						num = 0;
					}
					else
					{
						action = onStoryDataChanged;
						num = 2;
					}
					break;
				}
				case 1:
					return currentStoryData;
				}
			}
		}

		private AnimPreviewEditorModel()
		{
			((AnimPreviewEditorModel)(this)).OldVersionCfg();
		}

		private void OldVersionCfg()
		{
			switch (0)
			{
			}
			_AllStoryData = new Dictionary<int, StoryData>();
			((DataTools)(_DataTools)).LoadData((string)(null));
			List<StoryMetaData>.Enumerator enumerator = ((DataTools)(_DataTools)).allStoryData.GetEnumerator();
			try
			{
				<>c__DisplayClass13_0 obj = default;
				StoryData value = default;
				StoryDialogueNode storyDialogueNode = default;
				RangeData rangeData = default;
				while (true)
				{
					IL_00bf:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							obj = new <>c__DisplayClass13_0();
							obj.metaData = enumerator.Current;
							if (!_AllStoryData.TryGetValue(obj.metaData.storyID, out value))
							{
								num = 4;
								continue;
							}
							goto IL_0084;
						case 0:
							storyDialogueNode = ((IEnumerable<StoryDialogueNode>)(value.storyDialogueDatas)).FirstOrDefault((Func<StoryDialogueNode, bool>)(new Func<StoryDialogueNode, bool>(obj.<OldVersionCfg>b__0)));
							if (storyDialogueNode == null)
							{
								num = 7;
								continue;
							}
							break;
						case 4:
							value = new StoryData
							{
								storyID = obj.metaData.storyID
							};
							_AllStoryData[obj.metaData.storyID] = value;
							goto IL_0084;
						case 3:
							goto IL_0122;
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_005b;
							}
							num = 5;
							continue;
						case 1:
							rangeData = new RangeData
							{
								storyID = obj.metaData.storyID,
								dialogueID = obj.metaData.dialogueID,
								rangeID = obj.metaData.rangeID,
								range = new Vector2Int(obj.metaData.startFrame, obj.metaData.endFrame)
							};
							storyDialogueNode.rangeDatas.Add(rangeData);
							goto IL_0153;
						case 6:
							rangeData = ((IEnumerable<RangeData>)(storyDialogueNode.rangeDatas)).FirstOrDefault((Func<RangeData, bool>)(new Func<RangeData, bool>(obj.<OldVersionCfg>b__1)));
							if (rangeData == null)
							{
								num = 1;
								continue;
							}
							goto IL_0153;
						case 7:
							{
								storyDialogueNode = new StoryDialogueNode
								{
									storyID = obj.metaData.storyID,
									dialogueID = obj.metaData.dialogueID
								};
								value.storyDialogueDatas.Add(storyDialogueNode);
								break;
							}
							IL_0084:
							num = 0;
							continue;
							IL_0153:
							num = 3;
							continue;
						}
						num = 6;
						continue;
						IL_0122:
						rangeData.storyMetaDatas.Add(obj.metaData);
						goto IL_00bf;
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
			switch (0)
			{
			}
			UnityEngine.Debug.Log((ZString.Format((string)("成功加载 {0} 条剧情数据，转换为 {1} 个剧情数据组"), (((DataTools)(_DataTools)).allStoryData.Count), (_AllStoryData.Count))));
		}

		public void NewStoryData()
		{
			int num = ((AnimPreviewEditorModel)(this)).FindStoryID();
			currentStoryData = new StoryData();
			currentStoryData.storyID = num;
			_AllStoryData[num] = currentStoryData;
		}

		private int FindStoryID()
		{
			int num = 0;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 1001;
				default:
					list = ((IEnumerable<int>)(_AllStoryData.Keys)).ToList();
					num = ((list.Count <= 0) ? 2 : 1);
					break;
				case 1:
					list.Sort();
					return ExprUtility.Add((list[list.Count - (1)]), (1));
				}
			}
		}

		public void DeleteStoryData()
		{
		}

		public bool CheckStoryData()
		{
			switch (0)
			{
			default:
			{
				List<string> list = new List<string>();
				int num = ExprUtility.Multiply((-1691519837), (0));
				int num2 = ExprUtility.Multiply((-1691519837), (0));
				int num3 = 0;
				Dictionary<int, StoryData>.Enumerator enumerator = _AllStoryData.GetEnumerator();
				int num4;
				try
				{
					KeyValuePair<int, StoryData> current = default;
					StoryData value = default;
					StoryDialogueNode current2 = default;
					RangeData current3 = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							num4 = 2;
							while (true)
							{
								switch (num4)
								{
								case 1:
									list.Add(ZString.Format((string)("剧情ID不一致：字典key={0}, 实际storyID={1}"), (current.Key), (value.storyID)));
									goto IL_0096;
								default:
									current = enumerator.Current;
									num += ExprUtility.Xor((-2097817526), (-2097817525));
									value = current.Value;
									if (value.storyID != current.Key)
									{
										num4 = 1;
										continue;
									}
									goto IL_0096;
								case 0:
									break;
									IL_0096:
									num4 = 0;
									continue;
								}
								break;
							}
							HashSet<int> hashSet = new HashSet<int>();
							List<StoryDialogueNode>.Enumerator enumerator2 = value.storyDialogueDatas.GetEnumerator();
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
										num4 = 5;
										while (true)
										{
											switch (num4)
											{
											default:
												current2 = enumerator2.Current;
												num2 = ExprUtility.Add((num2), (1));
												num4 = ((!((HashSet<int>)(hashSet)).Contains((current2.dialogueID))) ? 0 : 4);
												continue;
											case 4:
												list.Add(ZString.Format((string)("剧情[{0}]存在重复的剧情分支ID: {1}"), (value.storyID), (current2.dialogueID)));
												goto IL_01dc;
											case 0:
												((HashSet<int>)(hashSet)).Add((current2.dialogueID));
												goto IL_01dc;
											case 2:
												if (current2.storyID != value.storyID)
												{
													num4 = 3;
													continue;
												}
												goto IL_01ae;
											case 3:
												list.Add(ZString.Format((string)("剧情[{0}]下的分支节点storyID不一致：期望={0}, 实际={1}"), (value.storyID), (current2.storyID)));
												goto IL_01ae;
											case 1:
												break;
												IL_01ae:
												num4 = 1;
												continue;
												IL_01dc:
												num4 = 2;
												continue;
											}
											break;
										}
										HashSet<int> hashSet2 = new HashSet<int>();
										List<RangeData>.Enumerator enumerator3 = current2.rangeDatas.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0275:
												num4 = 2;
												while (true)
												{
													switch (num4)
													{
													case 1:
														list.Add(ZString.Format((string)("剧情[{0}]分支[{1}]存在重复的区间ID: {2}"), (value.storyID), (current2.dialogueID), (current3.rangeID)));
														break;
													case 2:
														if (enumerator3.MoveNext())
														{
															num4 = 3;
															continue;
														}
														goto end_IL_025a;
													case 0:
														((HashSet<int>)(hashSet2)).Add((current3.rangeID));
														break;
													default:
														current3 = enumerator3.Current;
														num3 += 1;
														num4 = ((!((HashSet<int>)(hashSet2)).Contains((current3.rangeID))) ? 0 : 1);
														continue;
													}
													goto IL_0275;
													continue;
													end_IL_025a:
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num4 = 3;
				int num5 = default;
				while (true)
				{
					switch (num4)
					{
					case 1:
						UnityEngine.Debug.LogError((ZString.Format((string)("数据检查完成，发现{0}个错误："), (list.Count))));
						num5 = 0;
						goto IL_04ef;
					case 4:
						UnityEngine.Debug.LogError((ZString.Format((string)("  [{0}] {1}"), (num5 + (1)), (string)(list[num5]))));
						num5 += 1;
						goto IL_04ef;
					case 0:
						num4 = ((num5 >= list.Count) ? 5 : 4);
						break;
					case 2:
						UnityEngine.Debug.Log((ZString.Format((string)("数据检查通过，共{0}个剧情，{1}个分支节点，{2}个区间"), (num), (num2), (num3))));
						return (byte)(1) != 0;
					default:
						num4 = ((list.Count == 0) ? 2 : 1);
						break;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_04ef:
						num4 = 0;
						break;
					}
				}
			}
			}
		}

		public void SaveStoryData()
		{
			try
			{
				switch (0)
				{
				}
				List<StoryMetaData> list = new List<StoryMetaData>();
				Dictionary<int, StoryData>.Enumerator enumerator = _AllStoryData.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							switch (0)
							{
							}
							List<StoryDialogueNode>.Enumerator enumerator2 = enumerator.Current.Value.storyDialogueDatas.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0087:
									int num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0076;
											}
											num = 1;
											continue;
										}
										StoryDialogueNode current = enumerator2.Current;
										list.AddRange(((StoryDialogueNode)(current)).GetAllData());
										goto IL_0087;
										continue;
										end_IL_0076:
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				((DataTools)(_DataTools)).SetAllStoryData((List<StoryMetaData>)(list));
				((DataTools)(_DataTools)).SaveData((string)(null));
				UnityEngine.Debug.Log((ZString.Format((string)("成功保存 {0} 条剧情数据"), (list.Count))));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.LogError((ZString.Format((string)("保存数据失败: {0}"), (string)(ex2.Message))));
			}
		}

		public bool NewStory(int newStoryID)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_AllStoryData.ContainsKey(newStoryID)) ? 1 : 0);
					break;
				case 0:
					UnityEngine.Debug.LogError((ZString.Format((string)("当前剧情数据已存在 {0}"), (newStoryID))));
					return (byte)(0) != 0;
				case 1:
				{
					StoryData storyData = new StoryData();
					storyData.storyID = newStoryID;
					_AllStoryData[newStoryID] = storyData;
					currentStoryData = storyData;
					((AnimPreviewEditorModel)(this)).ChangeStoryData((newStoryID));
					return (byte)(1) != 0;
				}
				}
			}
		}

		public bool NewDialogueNode()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_AllStoryData.ContainsKey(((AnimPreviewEditorModel)(this)).currentStoryID) ? 1 : 0);
					break;
				case 0:
					UnityEngine.Debug.LogError((ZString.Format((string)("当前剧情数据不存在 {0}"), (((AnimPreviewEditorModel)(this)).currentStoryID))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
				{
					StoryData storyData = _AllStoryData[((AnimPreviewEditorModel)(this)).currentStoryID];
					StoryDialogueNode storyDialogueNode = new StoryDialogueNode();
					storyDialogueNode.storyID = ((AnimPreviewEditorModel)(this)).currentStoryID;
					storyDialogueNode.dialogueID = storyData.storyDialogueDatas.Count;
					((StoryData)(storyData)).AddData((StoryDialogueNode)(storyDialogueNode));
					return (byte)(1) != 0;
				}
				}
			}
		}

		public bool DeleteDialogueNode(int dialogueID)
		{
			int num = 0;
			StoryData storyData = default;
			StoryDialogueNode storyDialogueNode = default;
			<>c__DisplayClass21_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					UnityEngine.Debug.LogError((ZString.Format((string)("当前剧情数据不存在 {0}"), (((AnimPreviewEditorModel)(this)).currentStoryID))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					storyData = _AllStoryData[((AnimPreviewEditorModel)(this)).currentStoryID];
					storyDialogueNode = ((IEnumerable<StoryDialogueNode>)(storyData.storyDialogueDatas)).FirstOrDefault((Func<StoryDialogueNode, bool>)(new Func<StoryDialogueNode, bool>(obj.<DeleteDialogueNode>b__0)));
					num = ((storyDialogueNode == null) ? 1 : 2);
					break;
				default:
					obj = new <>c__DisplayClass21_0();
					obj.dialogueID = dialogueID;
					num = ((!_AllStoryData.ContainsKey(((AnimPreviewEditorModel)(this)).currentStoryID)) ? 4 : 3);
					break;
				case 2:
					((StoryData)(storyData)).RemoveData((StoryDialogueNode)(storyDialogueNode));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public void Clear()
		{
			_AllStoryData.Clear();
			currentStoryData = null;
			_instance = null;
		}
	}
}
