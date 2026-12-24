namespace Game.Base.UniScript.CanvasCore.Serialization
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class SerializedTypeInfo : ISerializedReflectedInfo, IfsSerializationCallbackReceiver, IMemoryPackable<SerializedTypeInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SerializedTypeInfoFormatter : MemoryPackFormatter<SerializedTypeInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SerializedTypeInfo value)
			{
				SerializedTypeInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SerializedTypeInfo value)
			{
				SerializedTypeInfo.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SerializedTypeInfo?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_baseInfo")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal string _baseInfo;

		[fsSerializeAs("_baseInfoId")]
		[MemoryPackOrder(1)]
		internal ushort _baseInfoId;

		[NonSerialized]
		private Type _type;

		[MemoryPackOnSerializing]
		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00e2;
			IL_00e2:
			num = 4;
			goto IL_0008;
			IL_0008:
			SerializedTypeInfo serializedTypeInfo2 = default;
			object obj2 = default;
			int num3 = default;
			SerializedTypeInfo serializedTypeInfo4 = default;
			while (true)
			{
				SerializedTypeInfo serializedTypeInfo3;
				int num2;
				SerializedTypeInfo serializedTypeInfo;
				object obj;
				switch (num)
				{
				case 2:
					serializedTypeInfo2._baseInfo = (string)obj2;
					serializedTypeInfo3 = this;
					num2 = TypeIdResolver.GetIdByType((Type)(typeof(object)), (Type)(_type));
					if (TraceRt.On)
					{
						num3 = num2;
						serializedTypeInfo4 = serializedTypeInfo3;
						num = 0;
						continue;
					}
					goto IL_012a;
				case 4:
					if (_type != null)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					serializedTypeInfo = serializedTypeInfo2;
					obj = obj2;
					TraceRt.WO((obj), (484457378));
					goto IL_010f;
				case 0:
					serializedTypeInfo3 = serializedTypeInfo4;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((-2118186195), (1806268322))));
					goto IL_012a;
				case 6:
					serializedTypeInfo4._baseInfoId = (ushort)num3;
					return;
				case 3:
					{
						serializedTypeInfo = this;
						obj = _type.FullName;
						if (TraceRt.On)
						{
							obj2 = obj;
							serializedTypeInfo2 = serializedTypeInfo;
							num = 5;
							continue;
						}
						goto IL_010f;
					}
					IL_010f:
					obj2 = obj;
					serializedTypeInfo2 = serializedTypeInfo;
					num = 2;
					continue;
					IL_012a:
					num3 = num2;
					serializedTypeInfo4 = serializedTypeInfo3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((457007266));
			goto IL_00e2;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_012a;
			IL_012a:
			num = 2;
			goto IL_000b;
			IL_000b:
			SerializedTypeInfo serializedTypeInfo2 = default;
			Type type2 = default;
			Type type = default;
			SerializedTypeInfo serializedTypeInfo = default;
			while (true)
			{
				SerializedTypeInfo serializedTypeInfo3;
				Type type3;
				SerializedTypeInfo serializedTypeInfo4;
				Type type4;
				switch (num)
				{
				case 3:
					serializedTypeInfo3 = serializedTypeInfo2;
					type3 = type2;
					TraceRt.WO((type3), (165278889));
					goto IL_014d;
				case 6:
					serializedTypeInfo3 = this;
					type3 = TypeIdResolver.GetTypeById((Type)(typeof(object)), ((_baseInfoId)));
					if (TraceRt.On)
					{
						type2 = type3;
						serializedTypeInfo2 = serializedTypeInfo3;
						num = 3;
						continue;
					}
					goto IL_014d;
				case 5:
					serializedTypeInfo2._type = type2;
					return;
				case 0:
					serializedTypeInfo4 = this;
					type4 = ReflectionTools.GetType((string)(_baseInfo), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Type)(null));
					if (TraceRt.On)
					{
						type = type4;
						serializedTypeInfo = serializedTypeInfo4;
						num = 4;
						continue;
					}
					goto IL_0168;
				case 4:
					serializedTypeInfo4 = serializedTypeInfo;
					type4 = type;
					TraceRt.WO((type4), (7666701));
					goto IL_0168;
				case 8:
					num = ((_baseInfoId == 0) ? 0 : 6);
					continue;
				case 2:
					if (_baseInfo == null)
					{
						return;
					}
					num = 8;
					continue;
				case 7:
					{
						serializedTypeInfo._type = type;
						return;
					}
					IL_014d:
					type2 = type3;
					serializedTypeInfo2 = serializedTypeInfo3;
					num = 5;
					continue;
					IL_0168:
					type = type4;
					serializedTypeInfo = serializedTypeInfo4;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((47845416));
			goto IL_012a;
		}

		[MemoryPackConstructor]
		public SerializedTypeInfo()
		{
		}

		public SerializedTypeInfo(Type info)
		{
			_baseInfo = null;
			_type = info;
		}

		public MemberInfo AsMemberInfo()
		{
			return _type;
		}

		public string AsString()
		{
			return _baseInfo;
		}

		public override string ToString()
		{
			return _baseInfo;
		}

		public static implicit operator Type(SerializedTypeInfo value)
		{
			if (value == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => value._type, 
			};
		}

		static SerializedTypeInfo()
		{
			SerializedTypeInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_257_default;
			__obf_state_257_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SerializedTypeInfo[]>())
				{
					goto __obf_state_257_3;
				}
				return;
			__obf_state_257_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SerializedTypeInfo[]>)(new ArrayFormatter<SerializedTypeInfo>()));
				return;
			__obf_state_257_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SerializedTypeInfo>())
				{
					goto __obf_state_257_1;
				}
				goto IL_002c;
			__obf_state_257_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SerializedTypeInfo>)(new SerializedTypeInfoFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_257_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SerializedTypeInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			SerializedTypeInfo? obj = value;
			if (obj != null)
			{
				((SerializedTypeInfo)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._baseInfo);
			writer.WriteUnmanaged(in value._baseInfoId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SerializedTypeInfo? value)
		{
			int num = 12;
			byte b = default;
			byte b2 = default;
			ushort baseInfoId = default;
			int num2 = default;
			string baseInfo = default;
			SerializedTypeInfo serializedTypeInfo = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num = ((b > b2) ? 4 : 24);
					break;
				case 18:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_035b;
				case 22:
					value._baseInfoId = baseInfoId;
					goto IL_00ec;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ushort>(out *(ushort*)((UIntPtr)(&baseInfoId)));
					if (b != 2)
					{
					}
					goto IL_009f;
				case 17:
					value._baseInfoId = baseInfoId;
					goto IL_00ec;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 8;
					}
					else
					{
						num = 19;
					}
					break;
				case 2:
					baseInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_009f;
				case 9:
					num = ((value == null) ? 20 : 14);
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ushort>(out *(ushort*)((UIntPtr)(&baseInfoId)));
					_ = 2;
					goto IL_009f;
				case 23:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0367;
				case 27:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_00ec;
				case 26:
					if (value == null)
					{
						goto IL_014b;
					}
					goto IL_0204;
				case 3:
					value._baseInfo = baseInfo;
					goto IL_0367;
				case 8:
					b2 = (byte)num2;
					num = ((b == b2) ? 9 : 16);
					break;
				case 0:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_00ec;
				case 14:
					baseInfo = value._baseInfo;
					baseInfoId = value._baseInfoId;
					baseInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ushort>(out *(ushort*)((UIntPtr)(&baseInfoId)));
					goto IL_0204;
				case 15:
				{
					SerializedTypeInfo? obj = value;
					if (obj == null)
					{
						serializedTypeInfo = obj;
						num = 1;
					}
					else
					{
						serializedTypeInfo = obj;
						num = 6;
					}
					break;
				}
				case 20:
					baseInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ushort>(out *(ushort*)((UIntPtr)(&baseInfoId)));
					goto IL_014b;
				case 24:
					num = ((value == null) ? 11 : 10);
					break;
				case 21:
					baseInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_009f;
				case 11:
					baseInfo = null;
					baseInfoId = (ushort)ExprUtility.Multiply((-1691519837), (0));
					goto IL_02f4;
				case 13:
					value._baseInfo = baseInfo;
					goto IL_035b;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SerializedTypeInfo)), ((b2)), ((b)));
					goto IL_00ec;
				case 5:
					value = new SerializedTypeInfo();
					num = ((!MemoryPackSerializer.release) ? 23 : 18);
					break;
				case 10:
					baseInfo = value._baseInfo;
					baseInfoId = value._baseInfoId;
					goto IL_02f4;
				case 19:
					value = null;
					goto IL_00ec;
				case 1:
					return;
				case 25:
					value._baseInfo = baseInfo;
					value._baseInfoId = baseInfoId;
					goto IL_00ec;
				case 6:
					{
						((SerializedTypeInfo)(serializedTypeInfo)).OnAfterDeserialize();
						return;
					}
					IL_02f4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 2);
						break;
					}
					goto IL_009f;
					IL_0367:
					num = 27;
					break;
					IL_009f:
					num = 26;
					break;
					IL_00ec:
					num = 15;
					break;
					IL_0204:
					num = 25;
					break;
					IL_014b:
					num = 5;
					break;
					IL_035b:
					num = 0;
					break;
				}
			}
		}
	}
}
