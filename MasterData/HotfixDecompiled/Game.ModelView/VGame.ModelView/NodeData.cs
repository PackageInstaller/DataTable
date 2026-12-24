namespace VGame.ModelView
{
	public class NodeData
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public IntervalColumn col;

			internal bool <FlushToRangeDatas>b__0(RangeData r)
			{
				return r.rangeID == col.rangeID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_1
		{
			public ModuleRow row;

			internal bool <FlushToRangeDatas>b__1(StoryMetaData m)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return m.metaModuleName == row.moduleName;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((m.actorType == row.actorType) ? 1 : 0);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_1
		{
			public IntervalColumn col;

			internal bool <BuildTableFromRangeDatas>b__0(RangeData r)
			{
				return r.rangeID == col.rangeID;
			}
		}

		public string NodeGuid;

		[Game.Base.UniScript.CanvasCore.Design.Name("剧情ID", 0)]
		public int StoryID;

		[Game.Base.UniScript.CanvasCore.Design.Name("剧情分支节点ID", 0)]
		public int DialogueNodeID;

		public List<RangeData> RangeDatas = new List<RangeData>();

		public NodeTableData TableData = new NodeTableData();

		public bool IsInitialized;

		public void InitNew(string nodeGuid, int storyID, int dialogueNodeID)
		{
			NodeGuid = nodeGuid;
			StoryID = storyID;
			DialogueNodeID = dialogueNodeID;
			RangeDatas.Clear();
			((NodeTableData)(TableData)).InitDefault();
			IsInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public void LoadFromRangeDatas(string nodeGuid, int storyID, int dialogueNodeID, List<RangeData> rangeDatas)
		{
			int num = 1;
			List<RangeData> rangeDatas2 = default;
			NodeData nodeData = default;
			while (true)
			{
				NodeData nodeData2;
				List<RangeData> list;
				switch (num)
				{
				default:
					NodeGuid = nodeGuid;
					StoryID = storyID;
					DialogueNodeID = dialogueNodeID;
					nodeData2 = this;
					list = rangeDatas;
					if (list == null)
					{
						rangeDatas2 = list;
						nodeData = nodeData2;
						num = 0;
						break;
					}
					goto IL_0053;
				case 0:
					nodeData2 = nodeData;
					list = new List<RangeData>();
					goto IL_0053;
				case 2:
					{
						nodeData.RangeDatas = rangeDatas2;
						((NodeData)(this)).BuildTableFromRangeDatas();
						IsInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0053:
					rangeDatas2 = list;
					nodeData = nodeData2;
					num = 2;
					break;
				}
			}
		}

		public void BuildTableFromRangeDatas()
		{
			int num = 1;
			StoryMetaData current = default;
			RangeData current2 = default;
			ModuleRow moduleRow = default;
			RangeData rangeData = default;
			Func<StoryMetaData, bool> func = default;
			List<StoryMetaData> list2 = default;
			StoryMetaData storyMetaData = default;
			<>c__DisplayClass8_1 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					TableData.intervalColumns.Clear();
					TableData.moduleRows.Clear();
					TableData._nextRangeID = 1;
					if (RangeDatas.Count == 0)
					{
						return;
					}
					break;
				case 0:
				{
					HashSet<string> hashSet = new HashSet<string>();
					List<string> list = new List<string>();
					Dictionary<string, ActorType> dictionary = new Dictionary<string, ActorType>();
					List<RangeData>.Enumerator enumerator = RangeDatas.GetEnumerator();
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
								List<StoryMetaData>.Enumerator enumerator2 = enumerator.Current.storyMetaDatas.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0133:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 0:
												((HashSet<string>)(hashSet)).Add((string)(current.metaModuleName));
												list.Add(current.metaModuleName);
												dictionary[current.metaModuleName] = current.actorType;
												break;
											case 3:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_00ce;
												}
												num = 2;
												continue;
											case 1:
												if (!((HashSet<string>)(hashSet)).Contains((string)(current.metaModuleName)))
												{
													num = 0;
													continue;
												}
												break;
											default:
												current = enumerator2.Current;
												if (!string.IsNullOrEmpty(current.metaModuleName))
												{
													num = 1;
													continue;
												}
												break;
											}
											goto IL_0133;
											continue;
											end_IL_00ce:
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
					default:
						enumerator = RangeDatas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02cd:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										TableData._nextRangeID = ExprUtility.Add((current2.rangeID), (1));
										break;
									default:
									{
										current2 = enumerator.Current;
										IntervalColumn item = new IntervalColumn
										{
											rangeID = current2.rangeID,
											range = current2.range
										};
										TableData.intervalColumns.Add(item);
										if (current2.rangeID >= TableData._nextRangeID)
										{
											num = 0;
											continue;
										}
										break;
									}
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_023d;
									}
									goto IL_02cd;
									continue;
									end_IL_023d:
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
							List<string>.Enumerator enumerator3 = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
										{
											if (!enumerator3.MoveNext())
											{
												return;
											}
											switch (0)
											{
											}
											string moduleName = enumerator3.Current;
											moduleRow = new ModuleRow
											{
												moduleName = moduleName,
												actorType = dictionary[moduleName]
											};
											List<IntervalColumn>.Enumerator enumerator4 = TableData.intervalColumns.GetEnumerator();
											try
											{
												Func<StoryMetaData, bool> func3 = default;
												while (true)
												{
													IL_0495:
													num = 3;
													while (true)
													{
														List<StoryMetaData> list3;
														Func<StoryMetaData, bool> func2;
														switch (num)
														{
														case 2:
															list3 = rangeData.storyMetaDatas;
															func2 = func3;
															if (func2 == null)
															{
																func = func2;
																list2 = list3;
																num = 1;
																continue;
															}
															goto IL_0506;
														case 3:
															if (!enumerator4.MoveNext())
															{
																goto end_IL_03cb;
															}
															num = 5;
															continue;
														case 1:
															list3 = list2;
															func2 = (func3 = (StoryMetaData m) => m.metaModuleName == moduleName);
															goto IL_0506;
														case 0:
															storyMetaData = ((IEnumerable<StoryMetaData>)(list2)).FirstOrDefault((Func<StoryMetaData, bool>)(func));
															if (storyMetaData != null)
															{
																num = 4;
																continue;
															}
															break;
														case 4:
															moduleRow.cells.Add(new IntervalCell
															{
																rangeID = obj.col.rangeID,
																enabled = storyMetaData.isEnableMeta
															});
															break;
														default:
															{
																obj = new <>c__DisplayClass8_1();
																obj.col = enumerator4.Current;
																rangeData = ((IEnumerable<RangeData>)(RangeDatas)).FirstOrDefault((Func<RangeData, bool>)(new Func<RangeData, bool>(obj.<BuildTableFromRangeDatas>b__0)));
																if (rangeData != null)
																{
																	num = 2;
																	continue;
																}
																break;
															}
															IL_0506:
															func = func2;
															list2 = list3;
															num = 0;
															continue;
														}
														goto IL_0495;
														continue;
														end_IL_03cb:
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
											num = 1;
											continue;
										}
										}
										break;
									}
									TableData.moduleRows.Add(moduleRow);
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
						}
						}
					}
				}
				}
				num = 0;
			}
		}

		public void Flush()
		{
			((NodeData)(this)).FlushToRangeDatas();
			((NodeSystem)(NodeSystem.Instance)).SyncToAllStoryData((string)(NodeGuid), (NodeData)(this));
		}

		private unsafe void FlushToRangeDatas()
		{
			switch (0)
			{
			}
			List<RangeData> list = new List<RangeData>();
			List<IntervalColumn>.Enumerator enumerator = TableData.intervalColumns.GetEnumerator();
			try
			{
				<>c__DisplayClass10_0 obj = default;
				RangeData rangeData2 = default;
				RangeData rangeData = default;
				IntervalCell intervalCell = default;
				<>c__DisplayClass10_1 obj2 = default;
				StoryMetaData storyMetaData = default;
				while (true)
				{
					IL_039a:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0369;
							}
							num = 1;
							while (true)
							{
								RangeData rangeData3;
								switch (num)
								{
								default:
									obj = new <>c__DisplayClass10_0();
									obj.col = enumerator.Current;
									rangeData3 = ((IEnumerable<RangeData>)(RangeDatas)).FirstOrDefault((Func<RangeData, bool>)(new Func<RangeData, bool>(obj.<FlushToRangeDatas>b__0)));
									if (rangeData3 == null)
									{
										rangeData2 = rangeData3;
										num = 0;
										continue;
									}
									goto IL_00e6;
								case 0:
									rangeData3 = new RangeData
									{
										storyID = StoryID,
										dialogueID = DialogueNodeID,
										rangeID = obj.col.rangeID,
										range = obj.col.range
									};
									goto IL_00e6;
								case 2:
									{
										rangeData = rangeData2;
										rangeData.storyID = StoryID;
										rangeData.dialogueID = DialogueNodeID;
										rangeData.range = obj.col.range;
										List<ModuleRow>.Enumerator enumerator2 = TableData.moduleRows.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0181:
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 2:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_013e;
														}
														num = 3;
														continue;
													case 4:
														rangeData.storyMetaDatas.Add(new StoryMetaData
														{
															isEnableMeta = intervalCell.enabled,
															metaModuleName = obj2.row.moduleName,
															storyID = StoryID,
															dialogueID = DialogueNodeID,
															rangeID = rangeData.rangeID,
															startFrame = ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rangeData.range)))->x,
															endFrame = ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rangeData.range)))->y,
															actorType = obj2.row.actorType
														});
														break;
													default:
														obj2 = new <>c__DisplayClass10_1();
														obj2.row = enumerator2.Current;
														intervalCell = ((ModuleRow)(obj2.row)).GetCell((obj.col.rangeID));
														if (intervalCell != null)
														{
															num = 1;
															continue;
														}
														break;
													case 0:
														storyMetaData.isEnableMeta = intervalCell.enabled;
														storyMetaData.startFrame = ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rangeData.range)))->x;
														storyMetaData.endFrame = ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rangeData.range)))->y;
														storyMetaData.actorType = obj2.row.actorType;
														storyMetaData.metaModuleName = obj2.row.moduleName;
														storyMetaData.storyID = StoryID;
														storyMetaData.dialogueID = DialogueNodeID;
														storyMetaData.rangeID = rangeData.rangeID;
														break;
													case 1:
														storyMetaData = ((IEnumerable<StoryMetaData>)(rangeData.storyMetaDatas)).FirstOrDefault((Func<StoryMetaData, bool>)(new Func<StoryMetaData, bool>(obj2.<FlushToRangeDatas>b__1)));
														num = ((storyMetaData == null) ? 4 : 0);
														continue;
													}
													goto IL_0181;
													continue;
													end_IL_013e:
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
										num = 0;
										break;
									}
									IL_00e6:
									rangeData2 = rangeData3;
									num = 2;
									continue;
								}
								break;
							}
							continue;
						}
						list.Add(rangeData);
						goto IL_039a;
						continue;
						end_IL_0369:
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
			RangeDatas = list;
		}

		public IntervalColumn AddInterval(int startFrame, int endFrame)
		{
			int num = 1;
			IntervalColumn intervalColumn = default;
			while (true)
			{
				IntervalColumn intervalColumn2;
				switch (num)
				{
				case 0:
					intervalColumn2 = intervalColumn;
					((NodeData)(this)).Flush();
					goto IL_0050;
				default:
					intervalColumn2 = ((NodeTableData)(TableData)).AddInterval((startFrame), (endFrame));
					if (intervalColumn2 != null)
					{
						intervalColumn = intervalColumn2;
						num = 0;
						break;
					}
					goto IL_0050;
				case 2:
					{
						return intervalColumn;
					}
					IL_0050:
					intervalColumn = intervalColumn2;
					num = 2;
					break;
				}
			}
		}

		public bool RemoveIntervalAt(int index)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num3 = (((NodeTableData)(TableData)).RemoveIntervalAt((index)) ? 1 : 0);
					if (num3 != 0)
					{
						num2 = num3;
						num = 2;
						break;
					}
					goto IL_004f;
				case 2:
					num3 = num2;
					((NodeData)(this)).Flush();
					goto IL_004f;
				case 1:
					{
						return (byte)num2 != 0;
					}
					IL_004f:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public ModuleRow AddModuleRow(string moduleName, ActorType actorType = ActorType.None)
		{
			int num = 1;
			ModuleRow moduleRow = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					moduleRow.actorType = actorType;
					((NodeData)(this)).Flush();
					break;
				case 3:
					moduleRow = ((NodeTableData)(TableData)).AddModuleRow((string)(moduleName));
					if (moduleRow != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					UnityEngine.Debug.LogWarning(("没有区间存在"));
					return null;
				default:
					num = (((NodeTableData)(TableData)).HasInterval() ? 3 : 0);
					continue;
				}
				break;
			}
			return moduleRow;
		}

		public bool RemoveModuleRowAt(int index, string moduleName)
		{
						goto __obf_state_1014_default;
			__obf_state_1014_2:
				return (byte)(0) != 0;
			__obf_state_1014_default:
				if (index >= 0)
				{
					goto __obf_state_1014_0;
				}
				goto IL_004a;
			__obf_state_1014_0:
				if (index < TableData.moduleRows.Count)
				{
					goto __obf_state_1014_3;
				}
				goto IL_004a;
			__obf_state_1014_3:
				{
					((NodeTableData)(TableData)).RemoveModuleRow((index), (string)(moduleName));
					((NodeData)(this)).Flush();
					return (byte)(1) != 0;
				}
			IL_004a:
				goto __obf_state_1014_2;


		}

		public void OnCellChanged()
		{
			((NodeData)(this)).Flush();
		}
	}
}
