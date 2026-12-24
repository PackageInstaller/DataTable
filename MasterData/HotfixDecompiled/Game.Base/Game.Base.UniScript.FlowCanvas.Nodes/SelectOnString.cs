namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[ExposeAsDefinition]
	[ContextDefinedInputs(new Type[]
	{
		typeof(Wild),
		typeof(string)
	})]
	[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Selectors")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Select a Result value out of the input cases provided, based on a String", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SelectOnString<T> : FlowControlNode, IMemoryPackable<SelectOnString<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SelectOnStringFormatter : MemoryPackFormatter<SelectOnString<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectOnString<T> value)
			{
				SelectOnString<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SelectOnString<T> value)
			{
				SelectOnString<T>.Deserialize(ref reader, ref value);
			}
		}

		[Name("Cases", 0)]
		[MemoryPackOrder(0)]
		[fsSerializeAs("stringCases")]
		public List<string> stringCases = new List<string>();

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((205100852));
			}
			ValueInput<string> selector = ((FlowNode)(this)).AddValueInput<string>((string)("Value"), (string)(""));
			ValueInput<T>[] cases = new ValueInput<T>[stringCases.Count];
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < stringCases.Count; i += 1)
			{
				if (stringCases[i] != null)
				{
					cases[i] = AddValueInput<T>(ZString.Format((string)("Is \"{0}\""), (string)(stringCases[i].ToString())), i.ToString());
				}
			}
			ValueInput<T> defaultCase = AddValueInput<T>("Default");
			AddValueOutput("Result", "Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((470113986));
				}
				string text = ((ValueInput<string>)(selector)).value;
				if (text != null)
				{
					for (int j = 0; j < cases.Length; j += 1)
					{
						if (text.Equals(stringCases[j], (StringComparison)5))
						{
							return cases[j].value;
						}
					}
				}
				return defaultCase.value;
			});
		}

		static SelectOnString()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SelectOnString<T>>())
			{
				MemoryPackFormatterProvider.Register(new SelectOnStringFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SelectOnString<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SelectOnString<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectOnString<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.stringCases);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SelectOnString<T>? value)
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
			List<string> list;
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
					list = value.stringCases;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_0381;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SelectOnString<T>)), ((b2)), ((b)));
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
					list = null;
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
					list = value.stringCases;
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
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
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
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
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
			value = new SelectOnString<T>();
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
					value.stringCases = list;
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
					value.stringCases = list;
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
			value.stringCases = list;
			value.nodeIndex = num;
		}
	}
}
