namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class StoryTreeGraph : FlowGraph, IMemoryPackable<StoryTreeGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StoryTreeGraphFormatter : MemoryPackFormatter<StoryTreeGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryTreeGraph value)
			{
				StoryTreeGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryTreeGraph value)
			{
				StoryTreeGraph.Deserialize(ref reader, ref value);
			}
		}

		public override string NodeGroup => "StoryTree";

		public override bool ContainsGraphType(Type nodeType)
		{
			int num = 0;
			Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (type2 != null)
					{
						num = 3;
						break;
					}
					goto IL_00ee;
				case 6:
					return (byte)(0) != 0;
				case 8:
					num = ((!type2.IsDefined(typeof(GraphType), (byte)(0) != 0)) ? 2 : 10);
					break;
				case 12:
					num = (typeof(FlowControlNode).IsAssignableFrom(nodeType) ? 9 : 5);
					break;
				case 9:
					type2 = nodeType;
					goto IL_005b;
				default:
					num = ((nodeType == null) ? 6 : 11);
					break;
				case 2:
					type2 = type2.BaseType;
					goto IL_005b;
				case 3:
					if (type2 != typeof(Node))
					{
						num = 8;
						break;
					}
					goto IL_00ee;
				case 11:
					num = (typeof(IStoryTreeNode).IsAssignableFrom(nodeType) ? 7 : 12);
					break;
				case 7:
					return (byte)(1) != 0;
				case 10:
					return ((GraphType)((GraphType)System.Attribute.GetCustomAttribute(type2, typeof(GraphType)))).value == (EGraphType)ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return (byte)(1) != 0;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00ee:
					num = 4;
					break;
					IL_005b:
					num = 1;
					break;
				}
			}
		}

		public override void OnBeforeSerialize()
		{
			TraceRt.ViewEnter((368664846));
			((Graph)(this)).OnBeforeSerialize();
			TraceRt.ViewExit();
			((StoryTreeGraph)(this)).UpdateBranchID();
		}

		public override void OnAddNode()
		{
			((Graph)(this)).OnAddNode();
			((StoryTreeGraph)(this)).UpdateBranchID();
		}

		private unsafe void UpdateBranchID()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Xor((-2097817526), (-2097817525));
				HashSet<int> hashSet = default;
				PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
				try
				{
					switch (0)
					{
					default:
					{
						List<IStoryBranch> list = default;
						PooledObject<List<IStoryBranch>> pooledObject2 = ListPool<IStoryBranch>.Get(out *(List<IStoryBranch>*)((UIntPtr)(&list)));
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
									while (true)
									{
										IL_00f0:
										int num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 3:
												list.Add(storyBranch);
												break;
											case 2:
												num2 = ((!((HashSet<int>)(hashSet)).Contains((((IStoryBranch)(storyBranch)).BranchID))) ? 4 : 3);
												continue;
											default:
												storyBranch = enumerator.Current as IStoryBranch;
												if (storyBranch != null)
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
												goto end_IL_00a4;
											case 4:
												((HashSet<int>)(hashSet)).Add((((IStoryBranch)(storyBranch)).BranchID));
												break;
											}
											goto IL_00f0;
											continue;
											end_IL_00a4:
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
									List<IStoryBranch>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										IStoryBranch current = default;
										while (true)
										{
											int num2 = 3;
											while (true)
											{
												switch (num2)
												{
												case 4:
													num2 = ((!((HashSet<int>)(hashSet)).Contains((num))) ? 0 : 1);
													continue;
												default:
													current = enumerator2.Current;
													goto IL_0217;
												case 0:
													break;
												case 3:
													if (!enumerator2.MoveNext())
													{
														return;
													}
													num2 = 2;
													continue;
												case 1:
													{
														num += 1;
														goto IL_0217;
													}
													IL_0217:
													num2 = 4;
													continue;
												}
												break;
											}
											((IStoryBranch)(current)).BranchID = (num);
											((HashSet<int>)(hashSet)).Add((num));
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

		static StoryTreeGraph()
		{
			StoryTreeGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1204_default;
			__obf_state_1204_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryTreeGraph[]>)(new ArrayFormatter<StoryTreeGraph>()));
				return;
			__obf_state_1204_3:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryTreeGraph[]>())
				{
					goto __obf_state_1204_0;
				}
				return;
			__obf_state_1204_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryTreeGraph>)(new StoryTreeGraphFormatter()));
				goto IL_002f;
			__obf_state_1204_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<StoryTreeGraph>())
					{
						goto __obf_state_1204_2;
					}
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_1204_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryTreeGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			StoryTreeGraph? obj = value;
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryTreeGraph? value)
		{
			int num = 0;
			byte b = default;
			int num2 = default;
			GraphSource graphSource = default;
			int num3 = default;
			byte b2 = default;
			int graphCurIndex = default;
			int nodeCurIndex = default;
			string text = default;
			StoryTreeGraph storyTreeGraph = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 26;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 44;
					break;
				case 35:
					value._graphSource = graphSource;
					goto IL_0316;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_03e2;
				case 44:
					b2 = (byte)num2;
					num = ((b != b2) ? 39 : 16);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_03e2;
				case 39:
					num = ((b <= b2) ? 40 : 25);
					break;
				case 30:
					return;
				case 27:
					if (value == null)
					{
						goto IL_017b;
					}
					goto IL_02ac;
				case 2:
					value._graphId = num3;
					goto IL_014c;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b != 5)
					{
					}
					goto IL_03e2;
				case 17:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0365;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_03e2;
				case 34:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0515;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(StoryTreeGraph)), ((b2)), ((b)));
					goto IL_0515;
				case 6:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0515;
				case 7:
					value.name = text;
					goto IL_02b8;
				case 38:
					value._graphCurIndex = graphCurIndex;
					goto IL_0365;
				case 1:
					value._graphCurIndex = graphCurIndex;
					goto IL_06df;
				case 26:
					value = null;
					goto IL_0515;
				case 45:
					value = new StoryTreeGraph();
					num = (MemoryPackSerializer.release ? 8 : 12);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_03e2;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_03e2;
				case 22:
					text = null;
					graphSource = null;
					num3 = 0;
					graphCurIndex = 0;
					nodeCurIndex = 0;
					goto IL_04fe;
				case 46:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0316;
				case 43:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0406;
				case 32:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_066b;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_03e2;
				case 29:
					text = value.name;
					graphSource = value._graphSource;
					num3 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_04fe;
				case 15:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0515;
				case 8:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_02b8;
				case 33:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num3;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0515;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_06df;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_03e2;
				case 20:
					text = value.name;
					graphSource = value._graphSource;
					num3 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_02ac;
				case 18:
					value._graphId = num3;
					goto IL_0406;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_03e2;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_017b;
				case 40:
					num = ((value == null) ? 22 : 29);
					break;
				case 37:
				{
					StoryTreeGraph? obj = value;
					if (obj == null)
					{
						storyTreeGraph = obj;
						num = 30;
					}
					else
					{
						storyTreeGraph = obj;
						num = 21;
					}
					break;
				}
				case 16:
					num = ((value == null) ? 36 : 20);
					break;
				case 3:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0515;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_03e2;
				case 9:
					value._graphSource = graphSource;
					goto IL_066b;
				case 12:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_03ee;
				case 28:
					value.name = text;
					goto IL_03ee;
				case 23:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_014c;
				case 21:
					{
						((Graph)(storyTreeGraph)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_03ee:
					num = 32;
					break;
					IL_02b8:
					num = 46;
					break;
					IL_0515:
					num = 37;
					break;
					IL_0316:
					num = 23;
					break;
					IL_0365:
					num = 15;
					break;
					IL_014c:
					num = 17;
					break;
					IL_066b:
					num = 43;
					break;
					IL_0406:
					num = 4;
					break;
					IL_02ac:
					num = 33;
					break;
					IL_04fe:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 41);
						break;
					}
					goto IL_03e2;
					IL_017b:
					num = 45;
					break;
					IL_03e2:
					num = 27;
					break;
					IL_06df:
					num = 6;
					break;
				}
			}
		}

		public StoryTreeGraph()
		{
			TraceRt.ViewEnter((359671726));
			base..ctor();
			TraceRt.ViewExit();
		}
	}
}
