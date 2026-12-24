namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class TriggerGraph : FlowGraph, IStoryGraph, IMemoryPackable<TriggerGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TriggerGraphFormatter : MemoryPackFormatter<TriggerGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TriggerGraph value)
			{
				TriggerGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TriggerGraph value)
			{
				TriggerGraph.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		[fsHideInInspector]
		public int storyType;

		[NonSerialized]
		public bool SilentPhoneMsg = (byte)(1) != 0;

		public override string NodeGroup => "Story";

		protected override int StoryIdForLog
		{
			get
			{
				int num = 2;
				Story story = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
						return ((Story)(story)).StoryId;
					}
					Story story2 = ((Graph)(this)).Agent<Story>();
					if (story2 == null)
					{
						story = story2;
						num = 1;
					}
					else
					{
						story = story2;
						num = 0;
					}
				}
			}
		}

		public override bool ContainsGraphType(Type nodeType)
		{
			StoryTypeAttribute storyTypeAttribute = default;
						goto __obf_state_1205_default;
			__obf_state_1205_3:
				return (byte)(0) != 0;
			__obf_state_1205_1:
				if (!storyTypeAttribute.storyType.Contains(storyType))
				{
					goto __obf_state_1205_3;
				}
				goto IL_004f;
			__obf_state_1205_default:
				storyTypeAttribute = (StoryTypeAttribute)System.Attribute.GetCustomAttribute(nodeType, typeof(StoryTypeAttribute));
				if (storyTypeAttribute != null)
				{
					goto __obf_state_1205_1;
				}
				goto IL_004f;
			__obf_state_1205_0:
				{
					return ((Graph)(this)).ContainsGraphType((Type)(nodeType));
				}
			IL_004f:
				goto __obf_state_1205_0;


		}

		public override void OnBeforeSerialize()
		{
			TraceRt.ViewEnter((419681303));
			((Graph)(this)).OnBeforeSerialize();
			TraceRt.ViewExit();
			((TriggerGraph)(this)).UpdateNodeExtID();
		}

		public override void OnAddNode()
		{
			((Graph)(this)).OnAddNode();
			((TriggerGraph)(this)).UpdateNodeExtID();
		}

		public unsafe void UpdateNodeExtID()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				HashSet<int> hashSet = default;
				PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
				try
				{
					switch (0)
					{
					default:
					{
						List<StoryCmdNodeBase> list = default;
						PooledObject<List<StoryCmdNodeBase>> pooledObject2 = ListPool<StoryCmdNodeBase>.Get(out *(List<StoryCmdNodeBase>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								int num2 = 1;
								HashSet<int> hashSet2 = default;
								PooledObject<HashSet<int>> pooledObject3 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet2)));
								try
								{
									switch (0)
									{
									default:
									{
										List<IStoryBranch> list2 = default;
										PooledObject<List<IStoryBranch>> pooledObject4 = ListPool<IStoryBranch>.Get(out *(List<IStoryBranch>*)((UIntPtr)(&list2)));
										try
										{
											switch (0)
											{
											default:
											{
												List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
												try
												{
													IStoryBranch storyBranch = default;
													Node current = default;
													StoryCmdNodeBase storyCmdNodeBase = default;
													while (true)
													{
														IL_01d0:
														int num3 = 6;
														while (true)
														{
															switch (num3)
															{
															case 3:
																storyBranch = current as IStoryBranch;
																if (storyBranch != null)
																{
																	num3 = 9;
																	continue;
																}
																break;
															default:
																current = enumerator.Current;
																storyCmdNodeBase = current as StoryCmdNodeBase;
																num3 = ((storyCmdNodeBase != null) ? 1 : 3);
																continue;
															case 8:
																list2.Add(storyBranch);
																break;
															case 4:
																((HashSet<int>)(hashSet2)).Add((((IStoryBranch)(storyBranch)).BranchID));
																break;
															case 7:
																if (!((HashSet<int>)(hashSet2)).Contains((((IStoryBranch)(storyBranch)).BranchID)))
																{
																	num3 = 4;
																	continue;
																}
																goto IL_0210;
															case 9:
																if (((IStoryBranch)(storyBranch)).BranchID != 0)
																{
																	num3 = 7;
																	continue;
																}
																goto IL_0210;
															case 6:
																if (enumerator.MoveNext())
																{
																	num3 = 5;
																	continue;
																}
																goto end_IL_0107;
															case 2:
																((HashSet<int>)(hashSet)).Add((storyCmdNodeBase.CmdNodeID));
																break;
															case 0:
																list.Add(storyCmdNodeBase);
																break;
															case 1:
																{
																	num3 = ((!((HashSet<int>)(hashSet)).Contains((storyCmdNodeBase.CmdNodeID))) ? 2 : 0);
																	continue;
																}
																IL_0210:
																num3 = 8;
																continue;
															}
															goto IL_01d0;
															continue;
															end_IL_0107:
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
													List<StoryCmdNodeBase>.Enumerator enumerator2 = list.GetEnumerator();
													try
													{
														StoryCmdNodeBase current2 = default;
														while (true)
														{
															IL_031c:
															int num3 = 0;
															while (true)
															{
																switch (num3)
																{
																case 2:
																	num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525))));
																	goto IL_0330;
																default:
																	current2 = enumerator2.Current;
																	goto IL_0330;
																case 1:
																	num3 = (((HashSet<int>)(hashSet)).Contains((num)) ? 2 : 3);
																	continue;
																case 0:
																	if (enumerator2.MoveNext())
																	{
																		num3 = 4;
																		continue;
																	}
																	goto end_IL_02dd;
																case 3:
																	break;
																	IL_0330:
																	num3 = 1;
																	continue;
																}
																current2.CmdNodeID = num;
																((HashSet<int>)(hashSet)).Add((num));
																goto IL_031c;
																continue;
																end_IL_02dd:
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
													default:
													{
														List<IStoryBranch>.Enumerator enumerator3 = list2.GetEnumerator();
														try
														{
															IStoryBranch current3 = default;
															while (true)
															{
																int num3 = 2;
																while (true)
																{
																	switch (num3)
																	{
																	case 4:
																		num3 = ((!((HashSet<int>)(hashSet2)).Contains((num2))) ? 1 : 3);
																		continue;
																	default:
																		current3 = enumerator3.Current;
																		goto IL_0407;
																	case 3:
																		num2 += ExprUtility.Xor((-2097817526), (-2097817525));
																		goto IL_0407;
																	case 2:
																		if (!enumerator3.MoveNext())
																		{
																			return;
																		}
																		num3 = 0;
																		continue;
																	case 1:
																		break;
																		IL_0407:
																		num3 = 4;
																		continue;
																	}
																	break;
																}
																((IStoryBranch)(current3)).BranchID = (num2);
																((HashSet<int>)(hashSet2)).Add((num2));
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
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)pooledObject4/*cast due to constrained. prefix*/).Dispose();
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
										((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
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
								((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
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

		protected override void OnGraphStarted()
		{
			switch (0)
			{
			default:
			{
				TraceRt.ViewEnter((160146028));
				((FlowGraph)(this)).OnGraphStarted();
				TraceRt.ViewExit();
				string text = string.Empty;
				List<Node>.Enumerator enumerator = ((Graph)(this)).allNodes.GetEnumerator();
				int num;
				try
				{
					Node current = default;
					StoryTypeAttribute storyTypeAttribute = default;
					while (true)
					{
						IL_007a:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								string text2 = text;
								Node node = current;
								TraceRt.ViewEnter((480702090));
								string text3 = ((Node)(node)).name;
								TraceRt.ViewExit();
								text = ZString.Format((string)("{0}, {1}"), (string)(text2), (string)(text3));
								break;
							}
							default:
								current = enumerator.Current;
								storyTypeAttribute = ((Type)(current.GetType())).RTGetAttribute<StoryTypeAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								if (storyTypeAttribute != null)
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								if (!storyTypeAttribute.storyType.Contains(storyType))
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0061;
							}
							goto IL_007a;
							continue;
							end_IL_0061:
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
					case 0:
						Log.LogError((string)(ZString.Format((string)("节点{0}类型与剧情类型{1}不符"), (string)(text), (storyType))));
						return;
					}
					if (!string.IsNullOrEmpty(text))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
			}
		}

		static TriggerGraph()
		{
			TriggerGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1206_default;
			__obf_state_1206_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TriggerGraph[]>())
				{
					goto __obf_state_1206_3;
				}
				return;
			__obf_state_1206_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TriggerGraph>)(new TriggerGraphFormatter()));
				goto IL_0026;
			__obf_state_1206_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TriggerGraph>())
				{
					goto __obf_state_1206_2;
				}
				goto IL_0026;
			__obf_state_1206_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TriggerGraph[]>)(new ArrayFormatter<TriggerGraph>()));
					return;
				}
			IL_0026:
				goto __obf_state_1206_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TriggerGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			TriggerGraph? obj = value;
			if (obj != null)
			{
				((Graph)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.name);
			writer.WritePackable(in value._graphSource);
			writer.WriteUnmanaged(in value._graphId, in value._graphCurIndex, in value._nodeCurIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TriggerGraph? value)
		{
			int num = 16;
			int num2 = default;
			byte b = default;
			GraphSource graphSource = default;
			int graphCurIndex = default;
			int nodeCurIndex = default;
			byte b2 = default;
			int num3 = default;
			TriggerGraph triggerGraph = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((value != null) ? 36 : 17);
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0263;
				case 17:
					text = null;
					graphSource = null;
					num2 = 0;
					graphCurIndex = 0;
					nodeCurIndex = 0;
					goto IL_06cf;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0263;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 18 : 30);
					break;
				case 14:
					value._graphSource = graphSource;
					goto IL_03e7;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_0263;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0263;
				case 23:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0521;
				case 5:
					value._graphId = num2;
					goto IL_03fd;
				case 12:
				{
					TriggerGraph? obj = value;
					if (obj == null)
					{
						triggerGraph = obj;
						num = 32;
					}
					else
					{
						triggerGraph = obj;
						num = 21;
					}
					break;
				}
				case 9:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_010b;
				case 40:
					value.name = text;
					goto IL_01fc;
				case 45:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_01b9;
				case 39:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_00db;
				case 33:
					value._graphCurIndex = graphCurIndex;
					goto IL_074b;
				case 19:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_010b;
				case 31:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_04fd;
				case 0:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_074b;
				case 30:
					num = ((value == null) ? 28 : 39);
					break;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0263;
				case 38:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_03fd;
				case 37:
					value._graphId = num2;
					goto IL_01b9;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_02d3;
				case 46:
					value.name = text;
					goto IL_04fd;
				case 4:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_010b;
				case 26:
					value = null;
					goto IL_010b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 26;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 11;
					break;
				case 18:
					num = ((b <= b2) ? 6 : 15);
					break;
				case 24:
					value = new TriggerGraph();
					num = ((!MemoryPackSerializer.release) ? 1 : 31);
					break;
				case 36:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_06cf;
				case 32:
					return;
				case 44:
					if (value != null)
					{
						goto IL_00db;
					}
					goto IL_02d3;
				case 41:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_03e7;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TriggerGraph)), ((b2)), ((b)));
					goto IL_010b;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_0263;
				case 22:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_010b;
				case 34:
					value._graphSource = graphSource;
					goto IL_02eb;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_01fc;
				case 7:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_02eb;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0263;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b != 5)
					{
					}
					goto IL_0263;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_0263;
				case 3:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_010b;
				case 2:
					value._graphCurIndex = graphCurIndex;
					goto IL_0521;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0263;
				case 21:
					{
						((Graph)(triggerGraph)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_00db:
					num = 22;
					break;
					IL_01b9:
					num = 0;
					break;
					IL_01fc:
					num = 7;
					break;
					IL_02eb:
					num = 45;
					break;
					IL_010b:
					num = 12;
					break;
					IL_0263:
					num = 44;
					break;
					IL_03fd:
					num = 23;
					break;
					IL_0521:
					num = 9;
					break;
					IL_02d3:
					num = 24;
					break;
					IL_06cf:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 25);
						break;
					}
					goto IL_0263;
					IL_03e7:
					num = 38;
					break;
					IL_04fd:
					num = 41;
					break;
					IL_074b:
					num = 3;
					break;
				}
			}
		}

		public TriggerGraph()
		{
			TraceRt.ViewEnter((0x519ED5EA ^ 1592271947));
			base..ctor();
			TraceRt.ViewExit();
		}
	}
}
