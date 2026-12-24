namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[ExposeAsDefinition]
	[ContextDefinedInputs(new Type[]
	{
		typeof(Wild),
		typeof(Enum)
	})]
	[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Selectors")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Select a Result value out of the input cases provided, based on an Enum", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SelectOnEnum<T> : FlowControlNode, IMemoryPackable<SelectOnEnum<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SelectOnEnumFormatter : MemoryPackFormatter<SelectOnEnum<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectOnEnum<T> value)
			{
				SelectOnEnum<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SelectOnEnum<T> value)
			{
				SelectOnEnum<T>.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("_type")]
		private SerializedTypeInfo _type;

		private Type type
		{
			get
			{
				return (SerializedTypeInfo)(_type);
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((365889343));
				}
				if ((SerializedTypeInfo)(_type) != value)
				{
					SerializedTypeInfo serializedTypeInfo = new SerializedTypeInfo(value);
					if (TraceRt.On)
					{
						TraceRt.WO((serializedTypeInfo), (ExprUtility.Xor((1023867367), (561872451))));
					}
					_type = serializedTypeInfo;
				}
			}
		}

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((131937340));
			}
			if (type == null)
			{
				type = typeof(Enum);
			}
			ValueInput selector = ((FlowNode)(this)).AddValueInput((string)(type.Name), (Type)(type), (string)("Enum"));
			if (!(type != typeof(Enum)))
			{
				return;
			}
			string[] names = Enum.GetNames(type);
			ValueInput<T>[] cases = new ValueInput<T>[names.Length];
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < names.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				cases[i] = AddValueInput<T>(ZString.Concat((string)("Is "), (string)(names[i])), names[i]);
			}
			AddValueOutput("Result", "Value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((192818618));
				}
				object obj = ((ValueInput)(selector)).value;
				int num = (int)Enum.Parse(obj.GetType(), obj.ToString());
				return cases[num].value;
			});
		}

		static SelectOnEnum()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SelectOnEnum<T>>())
			{
				MemoryPackFormatterProvider.Register(new SelectOnEnumFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SelectOnEnum<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SelectOnEnum<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectOnEnum<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value._type);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SelectOnEnum<T>? value)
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
			SerializedTypeInfo serializedTypeInfo;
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
					serializedTypeInfo = value._type;
					num = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					goto IL_038a;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
				serializedTypeInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<SerializedTypeInfo>();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SelectOnEnum<T>)), ((b2)), ((b)));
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
					serializedTypeInfo = null;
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
					serializedTypeInfo = value._type;
					num = value.nodeIndex;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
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
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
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
												((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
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
					goto IL_038a;
				}
			}
			value = new SelectOnEnum<T>();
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
					value._type = serializedTypeInfo;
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
					value._type = serializedTypeInfo;
				}
				if (8 <= b)
				{
					value.nodeIndex = num;
				}
			}
			return;
			IL_038a:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
			value._type = serializedTypeInfo;
			value.nodeIndex = num;
		}
	}
}
