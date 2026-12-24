namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[ExposeAsDefinition]
	[ContextDefinedInputs(new Type[]
	{
		typeof(Wild),
		typeof(float)
	})]
	[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Selectors")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Select a Result value out of the input cases provided, based on an Integer", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SelectRange<T> : FlowControlNode, IMemoryPackable<SelectRange<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SelectRangeFormatter : MemoryPackFormatter<SelectRange<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectRange<T> value)
			{
				SelectRange<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SelectRange<T> value)
			{
				SelectRange<T>.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("PortValue")]
		public List<FP> PortValue = new List<FP>();

		protected unsafe override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((350668429));
			}
			ValueInput<FP> selector = ((FlowNode)(this)).AddValueInput<FP>((string)("Value"), (string)(""));
			ValueInput<T>[] cases = new ValueInput<T>[PortValue.Count];
			for (int num = 0; num < PortValue.Count; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				FP fP = PortValue[num];
				if (num == 0)
				{
					cases[num] = AddValueInput<T>(ZString.Concat((string)("x <= "), (string)(((FP*)((nint)(&fP)))->ToString((string)("F")))), num.ToString());
				}
				else if (num == PortValue.Count - (1))
				{
					cases[num] = AddValueInput<T>(ZString.Concat((string)("x > "), (string)(num.ToString("F"))), num.ToString());
				}
				else
				{
					cases[num] = AddValueInput<T>(ZString.Format((string)("{0:F} < x <= {1:F}"), (PortValue[num - (1)]), (fP)), num.ToString());
				}
			}
			ValueInput<T> defaultCase = AddValueInput<T>("Default");
			AddValueOutput("Result", "Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((130422067));
				}
				FP fP2 = ((ValueInput<FP>)(selector)).value;
				for (int i = 0; i < cases.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					FP fP3 = PortValue[i];
					bool flag = (byte)(0) != 0;
					if ((i == 0) ? (fP2) <= (fP3) : ((i != PortValue.Count - (1)) ? ((!(fP2) > (PortValue[i - (1)])) ? ((byte)(0) != 0) : (fP2) <= (fP3)) : (fP2) > (fP3)))
					{
						return cases[i].value;
					}
				}
				return defaultCase.value;
			});
		}

		static SelectRange()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SelectRange<T>>())
			{
				MemoryPackFormatterProvider.Register(new SelectRangeFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SelectRange<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SelectRange<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<FP>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<FP>>)(new ListFormatter<FP>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectRange<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.PortValue);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SelectRange<T>? value)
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
			List<FP> portValue;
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
					portValue = value.PortValue;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<FP>?*)((UIntPtr)(&portValue)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_0381;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				portValue = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<FP>>();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SelectRange<T>)), ((b2)), ((b)));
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
					portValue = null;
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
					portValue = value.PortValue;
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
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<FP>?*)((UIntPtr)(&portValue)));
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
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<FP>?*)((UIntPtr)(&portValue)));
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
					goto IL_0381;
				}
			}
			value = new SelectRange<T>();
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
					value.PortValue = portValue;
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
					value.PortValue = portValue;
				}
				if (8 <= b)
				{
					value.nodeIndex = num;
				}
			}
			return;
			IL_0381:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value.PortValue = portValue;
			value.nodeIndex = num;
		}
	}
}
