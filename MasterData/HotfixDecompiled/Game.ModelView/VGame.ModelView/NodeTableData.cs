namespace VGame.ModelView
{
	[Serializable]
	public class NodeTableData
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<IntervalColumn, int> <>9__14_0;

			internal int <RepairCells>b__14_0(IntervalColumn c)
			{
				return c.rangeID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public string moduleName;

			internal bool <AddModuleRow>b__0(ModuleRow r)
			{
				return r.moduleName == moduleName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public string moduleName;

			internal bool <RemoveModuleRow>b__0(ModuleRow r)
			{
				return r.moduleName == moduleName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public string moduleName;

			internal bool <SetCell>b__0(ModuleRow r)
			{
				return r.moduleName == moduleName;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public HashSet<int> validIDs;

			internal bool <RepairCells>b__1(IntervalCell c)
			{
				return (((HashSet<int>)(validIDs)).Contains((c.rangeID)) ? 1 : 0) == 0;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public int oldRangeID;

			public Func<IntervalCell, bool> <>9__1;

			internal bool <UpdateRangeID>b__0(IntervalColumn c)
			{
				return c.rangeID == oldRangeID;
			}

			internal bool <UpdateRangeID>b__1(IntervalCell c)
			{
				return c.rangeID == oldRangeID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public int rangeID;

			public Predicate<IntervalCell> <>9__1;

			internal bool <RemoveInterval>b__0(IntervalColumn c)
			{
				return c.rangeID == rangeID;
			}

			internal bool <RemoveInterval>b__1(IntervalCell c)
			{
				return c.rangeID == rangeID;
			}
		}

		[HideInInspector]
		public int _nextRangeID = 1;

		public List<IntervalColumn> intervalColumns = new List<IntervalColumn>();

		public List<ModuleRow> moduleRows = new List<ModuleRow>();

		public bool HasInterval()
		{
			return intervalColumns.Count > 0;
		}

		public IntervalColumn AddInterval(int startFrame = 0, int endFrame = 300)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((NodeTableData)(this)).IsRangeOverlapping((startFrame), (endFrame), (-1)) ? 1 : 2);
					break;
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] AddInterval: 区间范围 [{0}-{1}] 与现有区间重叠"), (startFrame), (endFrame))));
					return null;
				case 2:
				{
					IntervalColumn intervalColumn = new IntervalColumn();
					int nextRangeID = _nextRangeID;
					_nextRangeID = nextRangeID + (1);
					intervalColumn.rangeID = nextRangeID;
					intervalColumn.range = new Vector2Int(startFrame, endFrame);
					IntervalColumn intervalColumn2 = intervalColumn;
					intervalColumns.Add(intervalColumn2);
					List<ModuleRow>.Enumerator enumerator = moduleRows.GetEnumerator();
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
									return intervalColumn2;
								}
								break;
							}
							enumerator.Current.cells.Add(new IntervalCell
							{
								rangeID = intervalColumn2.rangeID,
								enabled = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
							});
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

		public unsafe bool IsRangeOverlapping(int startFrame, int endFrame, int excludeRangeID = -1)
		{
			switch (0)
			{
			default:
			{
				List<IntervalColumn>.Enumerator enumerator = intervalColumns.GetEnumerator();
				try
				{
					IntervalColumn current = default;
					while (true)
					{
						IL_005f:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (endFrame > ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref current.range)))->x)
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current.rangeID != excludeRangeID)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (startFrame < ((Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref current.range)))->y)
								{
									num = 4;
									continue;
								}
								break;
							case 3:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_002e;
							}
							goto IL_005f;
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public bool IsRangeIDExists(int rangeID, int excludeRangeID = -1)
		{
			switch (0)
			{
			default:
			{
				List<IntervalColumn>.Enumerator enumerator = intervalColumns.GetEnumerator();
				try
				{
					IntervalColumn current = default;
					while (true)
					{
						IL_00a0:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_002e;
							case 2:
								if (current.rangeID == rangeID)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current.rangeID != excludeRangeID)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							goto IL_00a0;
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
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		public bool UpdateRangeID(int oldRangeID, int newRangeID)
		{
			<>c__DisplayClass7_0 obj = default;
			IntervalColumn intervalColumn = default;
			List<IntervalCell> list2 = default;
			IntervalCell intervalCell = default;
			Func<IntervalCell, bool> func2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					UnityEngine.Debug.LogWarning(("[NodeTableData] UpdateRangeID: 区间ID必须大于0"));
					return (byte)(0) != 0;
				case 3:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] UpdateRangeID: 区间ID {0} 不存在"), (obj.oldRangeID))));
					return (byte)(0) != 0;
				case 5:
					num = ((newRangeID <= 0) ? 6 : 2);
					break;
				default:
					obj = new <>c__DisplayClass7_0();
					obj.oldRangeID = oldRangeID;
					num = (((NodeTableData)(this)).IsRangeIDExists((newRangeID), (obj.oldRangeID)) ? 1 : 5);
					break;
				case 2:
					intervalColumn = ((IEnumerable<IntervalColumn>)(intervalColumns)).FirstOrDefault((Func<IntervalColumn, bool>)(new Func<IntervalColumn, bool>(obj.<UpdateRangeID>b__0)));
					num = ((intervalColumn == null) ? 3 : 0);
					break;
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] UpdateRangeID: 区间ID {0} 已存在"), (newRangeID))));
					return (byte)(0) != 0;
				case 0:
				{
					intervalColumn.rangeID = newRangeID;
					List<ModuleRow>.Enumerator enumerator = moduleRows.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0188:
							num = 0;
							while (true)
							{
								List<IntervalCell> list;
								Func<IntervalCell, bool> func;
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_015d;
									}
									num = 2;
									continue;
								case 4:
									list = list2;
									func = (obj.<>9__1 = obj.<UpdateRangeID>b__1);
									goto IL_0207;
								case 3:
									intervalCell = ((IEnumerable<IntervalCell>)(list2)).FirstOrDefault((Func<IntervalCell, bool>)(func2));
									if (intervalCell != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									intervalCell.rangeID = newRangeID;
									break;
								default:
									{
										list = enumerator.Current.cells;
										func = obj.<>9__1;
										if (func == null)
										{
											func2 = func;
											list2 = list;
											num = 4;
											continue;
										}
										goto IL_0207;
									}
									IL_0207:
									func2 = func;
									list2 = list;
									num = 3;
									continue;
								}
								goto IL_0188;
								continue;
								end_IL_015d:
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
										goto __obf_state_1017_default;
					__obf_state_1017_2:
						_nextRangeID = newRangeID + ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_026c;
					__obf_state_1017_default:
						if (newRangeID >= _nextRangeID)
						{
							goto __obf_state_1017_2;
						}
						goto IL_026c;
					__obf_state_1017_0:
						{
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					IL_026c:
						goto __obf_state_1017_0;


				}
				}
			}
		}

		public bool RemoveInterval(int rangeID)
		{
			int num = 0;
			<>c__DisplayClass8_0 obj = default;
			int num2 = default;
			List<IntervalCell> list2 = default;
			Predicate<IntervalCell> match = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass8_0();
					obj.rangeID = rangeID;
					num2 = intervalColumns.FindIndex(obj.<RemoveInterval>b__0);
					num = ((num2 < 0) ? 1 : 2);
					break;
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] RemoveInterval: rangeID={0} 不存在"), (obj.rangeID))));
					return (byte)(0) != 0;
				case 2:
				{
					intervalColumns.RemoveAt(num2);
					List<ModuleRow>.Enumerator enumerator = moduleRows.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f3:
							num = 1;
							while (true)
							{
								List<IntervalCell> list;
								Predicate<IntervalCell> predicate;
								switch (num)
								{
								case 2:
									goto IL_00d1;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00b8;
									}
									num = 0;
									continue;
								case 3:
									list = list2;
									predicate = (obj.<>9__1 = obj.<RemoveInterval>b__1);
									break;
								default:
									list = enumerator.Current.cells;
									predicate = obj.<>9__1;
									if (predicate == null)
									{
										match = predicate;
										list2 = list;
										num = 3;
										continue;
									}
									break;
								}
								match = predicate;
								list2 = list;
								num = 2;
								continue;
								IL_00d1:
								list2.RemoveAll(match);
								goto IL_00f3;
								continue;
								end_IL_00b8:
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
						_ => (byte)(1) != 0, 
					};
				}
				}
			}
		}

		public bool RemoveIntervalAt(int index)
		{
						goto __obf_state_1018_default;
			__obf_state_1018_default:
				if (index >= 0)
				{
					goto __obf_state_1018_1;
				}
				goto IL_0036;
			__obf_state_1018_1:
				if (index >= intervalColumns.Count)
				{
					goto IL_0036;
				}
				goto __obf_state_1018_0;
			__obf_state_1018_3:
				UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] RemoveIntervalAt: index={0} 越界"), (index))));
				return (byte)(0) != 0;
			__obf_state_1018_0:
				{
					return ((NodeTableData)(this)).RemoveInterval((intervalColumns[index].rangeID));
				}
			IL_0036:
				goto __obf_state_1018_3;


		}

		public ModuleRow AddModuleRow(string moduleName)
		{
			int num = 2;
			<>c__DisplayClass10_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass10_0();
					obj.moduleName = moduleName;
					num = ((!((IEnumerable<ModuleRow>)(moduleRows)).Any((Func<ModuleRow, bool>)(new Func<ModuleRow, bool>(obj.<AddModuleRow>b__0)))) ? 0 : 1);
					break;
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] AddModuleRow: 模块 '{0}' 已存在"), (string)(obj.moduleName))));
					return null;
				case 0:
				{
					ModuleRow moduleRow = new ModuleRow
					{
						moduleName = obj.moduleName
					};
					List<IntervalColumn>.Enumerator enumerator = intervalColumns.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ff:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00ac;
									}
									num = 0;
									continue;
								}
								IntervalColumn current = enumerator.Current;
								moduleRow.cells.Add(new IntervalCell
								{
									rangeID = current.rangeID,
									enabled = ((byte)(0) != 0)
								});
								goto IL_00ff;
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
					switch (0)
					{
					default:
						moduleRows.Add(moduleRow);
						return moduleRow;
					}
				}
				}
			}
		}

		public bool RemoveModuleRow(int index, string moduleName)
		{
			int num = 6;
			int num2 = default;
			<>c__DisplayClass11_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 7:
					num2 = moduleRows.FindIndex(obj.<RemoveModuleRow>b__0);
					num = ((num2 >= 0) ? 0 : 5);
					break;
				case 8:
					num = (string.IsNullOrEmpty(obj.moduleName) ? 2 : 7);
					break;
				default:
					obj = new <>c__DisplayClass11_0();
					obj.moduleName = moduleName;
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_0071;
				case 2:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] RemoveModuleRow: index={0} 越界"), (index))));
					return (byte)(0) != 0;
				case 4:
					if (index < moduleRows.Count)
					{
						num = 3;
						break;
					}
					goto IL_0071;
				case 3:
					moduleRows.RemoveAt(index);
					goto IL_003e;
				case 0:
					moduleRows.RemoveAt(num2);
					goto IL_003e;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_003e:
					num = 1;
					break;
					IL_0071:
					num = 8;
					break;
				}
			}
		}

		public void SetCell(string moduleName, int rangeID, bool enabled)
		{
			int num = 2;
			<>c__DisplayClass12_0 obj = default;
			ModuleRow moduleRow = default;
			IntervalCell intervalCell = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass12_0();
					obj.moduleName = moduleName;
					moduleRow = ((IEnumerable<ModuleRow>)(moduleRows)).FirstOrDefault((Func<ModuleRow, bool>)(new Func<ModuleRow, bool>(obj.<SetCell>b__0)));
					num = ((moduleRow == null) ? 1 : 4);
					break;
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] SetCell: 模块 '{0}' 不存在"), (string)(obj.moduleName))));
					return;
				case 0:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[NodeTableData] SetCell: rangeID={rangeID} 在模块 '{0}' 中不存在"), (string)(obj.moduleName))));
					return;
				case 4:
					intervalCell = ((ModuleRow)(moduleRow)).GetCell((rangeID));
					num = ((intervalCell == null) ? 0 : 3);
					break;
				case 3:
					intervalCell.enabled = enabled;
					return;
				}
			}
		}

		public bool GetCell(string moduleName, int rangeID)
		{
			int num = 1;
			ModuleRow moduleRow = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ModuleRow)(moduleRow)).IsEnabled((rangeID));
				case 0:
					return (byte)(0) != 0;
				}
				moduleRow = ((IEnumerable<ModuleRow>)(moduleRows)).FirstOrDefault((Func<ModuleRow, bool>)((Func<ModuleRow, bool>)((ModuleRow r) => r.moduleName == moduleName)));
				num = ((moduleRow != null) ? 2 : 0);
			}
		}

		public void RepairCells()
		{
			switch (0)
			{
			default:
			{
				List<ModuleRow>.Enumerator enumerator = moduleRows.GetEnumerator();
				try
				{
					<>c__DisplayClass14_0 obj3 = default;
					List<IntervalColumn> list2 = default;
					ModuleRow current = default;
					<>c__DisplayClass14_0 obj2 = default;
					IntervalColumn current2 = default;
					Func<IntervalColumn, int> func2 = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							<>c__DisplayClass14_0 obj;
							List<IntervalColumn> list;
							Func<IntervalColumn, int> func;
							switch (num)
							{
							case 2:
								obj = obj3;
								list = list2;
								func = (<>c.<>9__14_0 = (IntervalColumn c) => c.rangeID);
								break;
							case 3:
							{
								if (!enumerator.MoveNext())
								{
									return;
								}
								switch (0)
								{
								}
								current = enumerator.Current;
								obj2 = new <>c__DisplayClass14_0();
								List<IntervalColumn>.Enumerator enumerator2 = intervalColumns.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00af:
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												current2 = enumerator2.Current;
												if (((ModuleRow)(current)).GetCell((current2.rangeID)) == null)
												{
													num = 2;
													continue;
												}
												break;
											case 0:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0070;
												}
												num = 1;
												continue;
											case 2:
												current.cells.Add(new IntervalCell
												{
													rangeID = current2.rangeID,
													enabled = ((byte)(0) != 0)
												});
												break;
											}
											goto IL_00af;
											continue;
											end_IL_0070:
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
								continue;
							}
							case 1:
								goto end_IL_0136;
							default:
								obj = obj2;
								list = intervalColumns;
								func = <>c.<>9__14_0;
								if (func == null)
								{
									func2 = func;
									list2 = list;
									obj3 = obj;
									num = 2;
									continue;
								}
								break;
							}
							func2 = func;
							list2 = list;
							obj3 = obj;
							num = 1;
							continue;
							end_IL_0136:
							break;
						}
						obj3.validIDs = new HashSet<int>(((IEnumerable<IntervalColumn>)(list2)).Select((Func<IntervalColumn, int>)(func2)));
						current.cells.RemoveAll(obj2.<RepairCells>b__1);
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

		public void InitDefault()
		{
			moduleRows.Clear();
			intervalColumns.Clear();
			_nextRangeID = 1;
		}
	}
}
