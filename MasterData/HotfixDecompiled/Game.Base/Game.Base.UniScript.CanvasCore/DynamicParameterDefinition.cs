namespace Game.Base.UniScript.CanvasCore
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public sealed class DynamicParameterDefinition : IMemoryPackable<DynamicParameterDefinition>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DynamicParameterDefinitionFormatter : MemoryPackFormatter<DynamicParameterDefinition>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DynamicParameterDefinition value)
			{
				DynamicParameterDefinition.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DynamicParameterDefinition value)
			{
				DynamicParameterDefinition.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(DynamicParameterDefinition?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_ID")]
		[MemoryPackOrder(0)]
		internal string _ID;

		[fsSerializeAs("_name")]
		[MemoryPackOrder(1)]
		internal string _name;

		[fsSerializeAs("_type")]
		[MemoryPackOrder(2)]
		internal SerializedTypeInfo _type;

		public string ID
		{
			get
			{
				int num = 1;
				DynamicParameterDefinition dynamicParameterDefinition2 = default;
				object obj2 = default;
				while (true)
				{
					DynamicParameterDefinition dynamicParameterDefinition;
					object obj;
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(_ID))
						{
							num = 4;
							break;
						}
						goto IL_0022;
					case 3:
						dynamicParameterDefinition = dynamicParameterDefinition2;
						obj = obj2;
						TraceRt.WO((obj), (89342617));
						goto IL_0085;
					case 2:
						dynamicParameterDefinition2._ID = (string)obj2;
						goto IL_0022;
					case 4:
						dynamicParameterDefinition = this;
						obj = ((DynamicParameterDefinition)(this)).name;
						if (TraceRt.On)
						{
							obj2 = obj;
							dynamicParameterDefinition2 = dynamicParameterDefinition;
							num = 3;
							break;
						}
						goto IL_0085;
					case 0:
						{
							return _ID;
						}
						IL_0022:
						num = 0;
						break;
						IL_0085:
						obj2 = obj;
						dynamicParameterDefinition2 = dynamicParameterDefinition;
						num = 2;
						break;
					}
				}
			}
			private set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_004b;
				IL_004b:
				num = 2;
				goto IL_0008;
				IL_0008:
				DynamicParameterDefinition dynamicParameterDefinition = default;
				object obj = default;
				while (true)
				{
					DynamicParameterDefinition dynamicParameterDefinition2;
					object obj2;
					switch (num)
					{
					case 1:
						dynamicParameterDefinition2 = dynamicParameterDefinition;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Multiply((1696597931), (1868579))));
						goto IL_0083;
					case 2:
						dynamicParameterDefinition2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							dynamicParameterDefinition = dynamicParameterDefinition2;
							num = 1;
							continue;
						}
						goto IL_0083;
					case 3:
						{
							dynamicParameterDefinition._ID = (string)obj;
							return;
						}
						IL_0083:
						obj = obj2;
						dynamicParameterDefinition = dynamicParameterDefinition2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((69507461));
				goto IL_004b;
			}
		}

		public string name
		{
			get
			{
				return _name;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				DynamicParameterDefinition dynamicParameterDefinition = default;
				object obj = default;
				while (true)
				{
					DynamicParameterDefinition dynamicParameterDefinition2;
					object obj2;
					switch (num)
					{
					case 1:
						dynamicParameterDefinition2 = dynamicParameterDefinition;
						obj2 = obj;
						TraceRt.WO((obj2), (68359455));
						goto IL_0080;
					case 3:
						dynamicParameterDefinition2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							dynamicParameterDefinition = dynamicParameterDefinition2;
							num = 1;
							continue;
						}
						goto IL_0080;
					case 2:
						{
							dynamicParameterDefinition._name = (string)obj;
							return;
						}
						IL_0080:
						obj = obj2;
						dynamicParameterDefinition = dynamicParameterDefinition2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((0x777BD0B0 ^ 1875808871));
				goto IL_0020;
			}
		}

		public Type type
		{
			get
			{
				return (SerializedTypeInfo)(_type);
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_000b;
				}
				goto IL_0033;
				IL_0033:
				num = 4;
				goto IL_000b;
				IL_000b:
				DynamicParameterDefinition dynamicParameterDefinition2 = default;
				SerializedTypeInfo serializedTypeInfo2 = default;
				while (true)
				{
					DynamicParameterDefinition dynamicParameterDefinition;
					SerializedTypeInfo serializedTypeInfo;
					switch (num)
					{
					case 2:
						dynamicParameterDefinition2._type = serializedTypeInfo2;
						return;
					case 4:
						if ((SerializedTypeInfo)(_type) != value)
						{
							num = 0;
							continue;
						}
						return;
					case 0:
						dynamicParameterDefinition = this;
						serializedTypeInfo = new SerializedTypeInfo(value);
						if (TraceRt.On)
						{
							serializedTypeInfo2 = serializedTypeInfo;
							dynamicParameterDefinition2 = dynamicParameterDefinition;
							num = 3;
							continue;
						}
						goto IL_00b7;
					case 3:
						{
							dynamicParameterDefinition = dynamicParameterDefinition2;
							serializedTypeInfo = serializedTypeInfo2;
							TraceRt.WO((serializedTypeInfo), (4752498));
							goto IL_00b7;
						}
						IL_00b7:
						serializedTypeInfo2 = serializedTypeInfo;
						dynamicParameterDefinition2 = dynamicParameterDefinition;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((355696461));
				goto IL_0033;
			}
		}

		[MemoryPackConstructor]
		public DynamicParameterDefinition()
		{
		}

		public DynamicParameterDefinition(string name, Type type)
		{
			((DynamicParameterDefinition)(this)).ID = (string)(Guid.NewGuid().ToString());
			((DynamicParameterDefinition)(this)).name = (string)(name);
			((DynamicParameterDefinition)(this)).type = (Type)(type);
		}

		static DynamicParameterDefinition()
		{
			DynamicParameterDefinition.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_212_default;
			__obf_state_212_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DynamicParameterDefinition[]>)(new ArrayFormatter<DynamicParameterDefinition>()));
				return;
			__obf_state_212_0:
				if (!MemoryPackFormatterProvider.IsRegistered<DynamicParameterDefinition[]>())
				{
					goto __obf_state_212_1;
				}
				return;
			__obf_state_212_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DynamicParameterDefinition>())
				{
					goto __obf_state_212_2;
				}
				goto IL_0037;
			__obf_state_212_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DynamicParameterDefinition>)(new DynamicParameterDefinitionFormatter()));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_212_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DynamicParameterDefinition? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._ID);
			writer.WriteString(value._name);
			writer.WritePackable(in value._type);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DynamicParameterDefinition? value)
		{
			int num = 15;
			SerializedTypeInfo serializedTypeInfo = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			string iD = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					value._type = serializedTypeInfo;
					return;
				case 28:
					value = new DynamicParameterDefinition();
					num = (MemoryPackSerializer.release ? 20 : 3);
					break;
				case 26:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_022c;
				case 25:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_022c;
				case 2:
					iD = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_022c;
				case 30:
					b2 = (byte)num2;
					num = ((b != b2) ? 0 : 12);
					break;
				case 20:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0220;
				case 6:
					value._name = text;
					goto IL_043a;
				case 23:
					num = ((value != null) ? 14 : 11);
					break;
				case 5:
					value._name = text;
					goto IL_0093;
				case 22:
					value._ID = iD;
					goto IL_0220;
				case 11:
					iD = null;
					text = null;
					serializedTypeInfo = null;
					goto IL_00d0;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DynamicParameterDefinition)), ((b2)), ((b)));
					return;
				case 10:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0093;
				case 16:
					if (value == null)
					{
						goto IL_02e6;
					}
					goto IL_0392;
				case 29:
					value = null;
					return;
				case 14:
					iD = value._ID;
					text = value._name;
					serializedTypeInfo = value._type;
					goto IL_00d0;
				case 0:
					num = ((b > b2) ? 24 : 23);
					break;
				case 1:
					iD = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					serializedTypeInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<SerializedTypeInfo>();
					goto IL_02e6;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					_ = 3;
					goto IL_022c;
				case 18:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 7:
					value._type = serializedTypeInfo;
					return;
				case 12:
					num = ((value != null) ? 4 : 1);
					break;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					if (b != 3)
					{
					}
					goto IL_022c;
				case 31:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_045c;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 30;
					}
					else
					{
						num = 29;
					}
					break;
				case 27:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_043a;
				case 21:
					iD = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_022c;
				case 8:
					value._ID = iD;
					value._name = text;
					value._type = serializedTypeInfo;
					return;
				case 9:
					value._ID = iD;
					goto IL_045c;
				case 4:
					{
						iD = value._ID;
						text = value._name;
						serializedTypeInfo = value._type;
						iD = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
						goto IL_0392;
					}
					IL_0093:
					num = 18;
					break;
					IL_022c:
					num = 16;
					break;
					IL_045c:
					num = 27;
					break;
					IL_043a:
					num = 31;
					break;
					IL_0220:
					num = 10;
					break;
					IL_0392:
					num = 8;
					break;
					IL_02e6:
					num = 28;
					break;
					IL_00d0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 2);
						break;
					}
					goto IL_022c;
				}
			}
		}
	}
}
