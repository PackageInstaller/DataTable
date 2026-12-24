namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[MemoryPackable(GenerateType.Object)]
	public class SimplexNodeWrapper<T> : SimplexNodeWrapper, IMemoryPackable<SimplexNodeWrapper<T>>, IMemoryPackFormatterRegister where T : SimplexNode
	{
		[Preserve]
		private sealed class SimplexNodeWrapperFormatter : MemoryPackFormatter<SimplexNodeWrapper<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SimplexNodeWrapper<T> value)
			{
				SimplexNodeWrapper<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SimplexNodeWrapper<T> value)
			{
				SimplexNodeWrapper<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_simplexNode")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal T _simplexNode;

		public T simplexNode
		{
			get
			{
				if (_simplexNode == null)
				{
					T val = (T)Activator.CreateInstance(typeof(T));
					if (TraceRt.On)
					{
						TraceRt.WS((ExprUtility.Xor((295546289), (200985487))));
					}
					_simplexNode = val;
					if (_simplexNode != null)
					{
						((FlowNode)(this)).GatherPorts();
					}
				}
				return _simplexNode;
			}
		}

		public override string name
		{
			get
			{
				if (simplexNode == null)
				{
					return "NULL";
				}
				return ((SimplexNode)(simplexNode)).name;
			}
		}

		public override string description
		{
			get
			{
				if (simplexNode == null)
				{
					return "NULL";
				}
				return ((SimplexNode)(simplexNode)).description;
			}
		}

		public override Type GetNodeWildDefinitionType()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((532358183));
			}
			return ((Type)(typeof(T))).GetFirstGenericParameterConstraintType();
		}

		public override void OnCreate(Graph assignedGraph)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((7615562));
			}
			if (simplexNode != null)
			{
				((SimplexNode)(simplexNode)).SetDefaultParameters((FlowNode)(this));
			}
		}

		public override void OnGraphStarted()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-97878291), (388570445))));
			}
			if (simplexNode != null)
			{
				((SimplexNode)(simplexNode)).OnGraphStarted();
			}
		}

		public override void OnGraphPaused()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((71286109));
			}
			if (simplexNode != null)
			{
				((SimplexNode)(simplexNode)).OnGraphPaused();
			}
		}

		public override void OnGraphUnpaused()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((172195930));
			}
			if (simplexNode != null)
			{
				((SimplexNode)(simplexNode)).OnGraphUnpaused();
			}
		}

		public override void OnGraphStoped()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((56255606));
			}
			if (simplexNode != null)
			{
				((SimplexNode)(simplexNode)).OnGraphStoped();
			}
		}

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((328890215));
			}
			if (simplexNode != null)
			{
				((SimplexNode)(simplexNode)).RegisterPorts((FlowNode)(this));
			}
		}

		static SimplexNodeWrapper()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SimplexNodeWrapper<T>>())
			{
				MemoryPackFormatterProvider.Register(new SimplexNodeWrapperFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SimplexNodeWrapper<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SimplexNodeWrapper<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SimplexNodeWrapper<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value._simplexNode);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SimplexNodeWrapper<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 8 : 8);
			int iD = default;
			Dictionary<string, object> inputPortValues;
			T value2;
			int num = default;
			string uID;
			string text;
			string grouptag;
			string text2;
			if (b == b2)
			{
				if (value != null)
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					value2 = value._simplexNode;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					reader.ReadValue(ref value2);
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_037b;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				value2 = reader.ReadValue<T>();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SimplexNodeWrapper<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					value2 = null;
					num = 0;
				}
				else
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					value2 = value._simplexNode;
					num = value.nodeIndex;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												reader.ReadValue(ref value2);
												if (b != 7)
												{
													((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
													if (b != 8)
													{
													}
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != ExprUtility.Add((2018297415), (-2018297411)))
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												reader.ReadValue(ref value2);
												if (b != 7)
												{
													((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
													_ = 8;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_037b;
				}
			}
			value = new SimplexNodeWrapper<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value._simplexNode = value2;
				}
				if (8 <= b)
				{
					value.nodeIndex = num;
				}
			}
			else
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (4 <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
				if (7 <= b)
				{
					value._simplexNode = value2;
				}
				if (8 <= b)
				{
					value.nodeIndex = num;
				}
			}
			return;
			IL_037b:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value._simplexNode = value2;
			value.nodeIndex = num;
		}
	}
}
