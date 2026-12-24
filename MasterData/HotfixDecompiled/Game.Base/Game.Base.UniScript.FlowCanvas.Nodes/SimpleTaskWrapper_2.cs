namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("SimpleTask")]
	[MemoryPackable(GenerateType.Object)]
	public class SimpleTaskWrapper<T> : SimpleTaskWrapper, IMemoryPackable<SimpleTaskWrapper<T>>, IMemoryPackFormatterRegister where T : SimpleTask
	{
		[Preserve]
		private sealed class SimpleTaskWrapperFormatter : MemoryPackFormatter<SimpleTaskWrapper<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SimpleTaskWrapper<T> value)
			{
				SimpleTaskWrapper<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SimpleTaskWrapper<T> value)
			{
				SimpleTaskWrapper<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_ActionTask")]
		[MemoryPackOrder(0)]
		internal T _SimpleTask;

		public T SimpleTask
		{
			get
			{
				if (_SimpleTask == null)
				{
					T simpleTask = (T)Activator.CreateInstance(typeof(T));
					if (TraceRt.On)
					{
						TraceRt.WS((293673725));
					}
					_SimpleTask = simpleTask;
					if (_SimpleTask != null)
					{
						((FlowNode)(this)).GatherPorts();
					}
				}
				return _SimpleTask;
			}
		}

		public override string name
		{
			get
			{
				if (SimpleTask == null)
				{
					return "NULL";
				}
				return ((Task)(SimpleTask)).name;
			}
		}

		public override string description
		{
			get
			{
				if (SimpleTask == null)
				{
					return "NULL";
				}
				return ((Task)(SimpleTask)).description;
			}
		}

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((397357672));
			}
			if (SimpleTask == null)
			{
				return;
			}
			FieldInfo[] fields = typeof(T).GetFields((BindingFlags)ExprUtility.Multiply((-875938825), (1760768908)));
			Dictionary<string, ValueInput> Inputs = new Dictionary<string, ValueInput>();
			Dictionary<string, ValueInput> dictionary = Inputs;
			if (TraceRt.On)
			{
				TraceRt.WS((187617738));
			}
			dictionary.Clear();
			FieldInfo[] array = fields;
			for (int num = 0; num < array.Length; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				FieldInfo fieldInfo = array[num];
				Dictionary<string, ValueInput> dictionary2 = Inputs;
				string key = fieldInfo.Name;
				ValueInput value = ((FlowNode)(this)).AddValueInput((string)(fieldInfo.Name), (Type)(fieldInfo.FieldType), (string)(""));
				if (TraceRt.On)
				{
					TraceRt.WS((113974923));
				}
				dictionary2.Add(key, value);
			}
			FlowOutput outPort = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
			((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((0x24F5DF5C ^ 613225983));
				}
				Type type = SimpleTask.GetType();
				foreach (KeyValuePair<string, ValueInput> item in Inputs)
				{
					string key2 = item.Key;
					ValueInput value2 = item.Value;
					FieldInfo field = type.GetField(key2, (BindingFlags)(21));
					if (!(field == null))
					{
						field.SetValue(SimpleTask, ((ValueInput)(value2)).value);
					}
				}
				((Task)(SimpleTask)).SetOwnerSystem((ITaskSystem)(((Node)(this)).graph));
				((SimpleTask)(SimpleTask)).Execute((IUniAgent)(((Graph)(((Node)(this)).graph)).agent));
				((FlowOutput)(outPort)).Call((f));
			})), (string)(""));
		}

		static SimpleTaskWrapper()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SimpleTaskWrapper<T>>())
			{
				MemoryPackFormatterProvider.Register(new SimpleTaskWrapperFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SimpleTaskWrapper<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SimpleTaskWrapper<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SimpleTaskWrapper<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value._SimpleTask);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SimpleTaskWrapper<T>? value)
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
					value2 = value._SimpleTask;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					reader.ReadValue(ref value2);
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_036f;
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SimpleTaskWrapper<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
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
					value2 = value._SimpleTask;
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
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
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
					goto IL_036f;
				}
			}
			value = new SimpleTaskWrapper<T>();
			if (!MemoryPackSerializer.release)
			{
				if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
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
					value._SimpleTask = value2;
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
					value._SimpleTask = value2;
				}
				if (8 <= b)
				{
					value.nodeIndex = num;
				}
			}
			return;
			IL_036f:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value._SimpleTask = value2;
			value.nodeIndex = num;
		}
	}
}
