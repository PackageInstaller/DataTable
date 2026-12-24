namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Enumerate a value (usualy a list or array) for each of it's elements", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Iterators")]
	[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class ForEach<T> : FlowControlNode, IMemoryPackable<ForEach<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ForEachFormatter : MemoryPackFormatter<ForEach<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEach<T> value)
			{
				ForEach<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref ForEach<T> value)
			{
				ForEach<T>.Deserialize(ref reader, ref value);
			}
		}

		private T currentObject;

		private int currentIndex;

		private bool broken;

		protected unsafe override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((412839344));
			}
			ValueInput<List<T>> list = AddValueInput<List<T>>("Value");
			AddValueOutput("Current", () => currentObject);
			((FlowNode)(this)).AddValueOutput((string)("Index"), (ValueHandler<int>)((ValueHandler<int>)(() => currentIndex)), (string)(""));
			FlowOutput fCurrent = ((FlowNode)(this)).AddFlowOutput((string)("Do"), (string)(""));
			FlowOutput fFinish = ((FlowNode)(this)).AddFlowOutput((string)("Done"), (string)(""));
			((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((408399404));
				}
				ForEach<T> forEach = this;
				int num = -1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (523185644));
				}
				forEach.currentIndex = num;
				List<T> value = list.value;
				if (value == null)
				{
					((FlowOutput)(fFinish)).Call((f));
				}
				else
				{
					ForEach<T> forEach2 = this;
					int num2 = 0;
					if (TraceRt.On)
					{
						num2 = TraceRt.WI((num2), (72410943));
					}
					forEach2.broken = (byte)num2 != 0;
					((Flow*)((nint)(&f)))->BeginBreakBlock((FlowBreak)((FlowBreak)(() =>
					{
						if (TraceRt.On)
						{
							TraceRt.E0((373199797));
						}
						ForEach<T> forEach5 = this;
						int num4 = 1;
						if (TraceRt.On)
						{
							num4 = TraceRt.WI((num4), (517866917));
						}
						forEach5.broken = (byte)num4 != 0;
					})));
					foreach (T item in value)
					{
						if (broken)
						{
							break;
						}
						ForEach<T> forEach3 = this;
						if (TraceRt.On)
						{
							TraceRt.WS((156574041));
						}
						forEach3.currentObject = item;
						ForEach<T> forEach4 = this;
						int num3 = currentIndex + ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num3 = TraceRt.WI((num3), (ExprUtility.Multiply((602125299), (1308205267))));
						}
						forEach4.currentIndex = num3;
						((FlowOutput)(fCurrent)).Call((f));
					}
					((Flow*)((nint)(&f)))->EndBreakBlock();
					((FlowOutput)(fFinish)).Call((f));
				}
			})), (string)(""));
			((FlowNode)(this)).AddFlowInput((string)("Break"), (FlowHandler)((FlowHandler)((Flow f) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((383734297));
				}
				ForEach<T> forEach = this;
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (498203292));
				}
				forEach.broken = (byte)num != 0;
			})), (string)(""));
		}

		static ForEach()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<ForEach<T>>())
			{
				MemoryPackFormatterProvider.Register(new ForEachFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<ForEach<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<ForEach<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEach<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ForEach<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 7 : 7);
			int iD = default;
			Dictionary<string, object> inputPortValues;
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
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_032b;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ForEach<T>)), ((b2)), ((b)));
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
					num = ExprUtility.Multiply((-1691519837), (0));
				}
				else
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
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
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
												if (b != 7)
												{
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
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
												_ = 7;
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
					goto IL_032b;
				}
			}
			value = new ForEach<T>();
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
					value.nodeIndex = num;
				}
			}
			else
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
					value.nodeIndex = num;
				}
			}
			return;
			IL_032b:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value.nodeIndex = num;
		}
	}
}
