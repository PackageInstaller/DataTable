namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[MemoryPackable(GenerateType.Object)]
	public class MissingVariableType : NonMemoryPackableVariable<object>, IMissingRecoverable, IMemoryPackable<MissingVariableType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MissingVariableTypeFormatter : MemoryPackFormatter<MissingVariableType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingVariableType value)
			{
				MissingVariableType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MissingVariableType value)
			{
				MissingVariableType.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MissingVariableType?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_missingType")]
		[MemoryPackOrder(0)]
		private long _missingType;

		[fsSerializeAs("_missingTypeName")]
		[MemoryPackOrder(1)]
		private string _missingTypeName;

		[fsSerializeAs("_recoveryState")]
		[MemoryPackOrder(2)]
		private string _recoveryState;

		public long missingType
		{
			get
			{
				return _missingType;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				long num2 = default;
				MissingVariableType missingVariableType = default;
				while (true)
				{
					MissingVariableType missingVariableType2;
					long num3;
					switch (num)
					{
					case 0:
						missingVariableType2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							missingVariableType = missingVariableType2;
							num = 3;
							continue;
						}
						goto IL_008f;
					case 3:
						missingVariableType2 = missingVariableType;
						num3 = TraceRt.WL((num2), (247973169));
						goto IL_008f;
					case 2:
						{
							missingVariableType._missingType = num2;
							return;
						}
						IL_008f:
						num2 = num3;
						missingVariableType = missingVariableType2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((150156450), ((int)ExprUtility.Xor((value), (value >> 32))));
				goto IL_0020;
			}
		}

		string IMissingRecoverable.missingTypeName
		{
			get
			{
				return _missingTypeName;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				object obj = default;
				MissingVariableType missingVariableType = default;
				while (true)
				{
					MissingVariableType missingVariableType2;
					object obj2;
					switch (num)
					{
					case 3:
						missingVariableType2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingVariableType = missingVariableType2;
							num = 0;
							continue;
						}
						goto IL_008c;
					case 0:
						missingVariableType2 = missingVariableType;
						obj2 = obj;
						TraceRt.WO((obj2), (0xBA101C9 ^ 482450047));
						goto IL_008c;
					case 1:
						{
							missingVariableType._missingTypeName = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						missingVariableType = missingVariableType2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((-1975673831), (-1395362601))));
				goto IL_0020;
			}
		}

		public string recoveryState
		{
			get
			{
				return _recoveryState;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0077;
				IL_0077:
				num = 2;
				goto IL_0008;
				IL_0008:
				MissingVariableType missingVariableType = default;
				object obj = default;
				while (true)
				{
					MissingVariableType missingVariableType2;
					object obj2;
					switch (num)
					{
					case 3:
						missingVariableType2 = missingVariableType;
						obj2 = obj;
						TraceRt.WO((obj2), (143476520));
						goto IL_008c;
					case 2:
						missingVariableType2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingVariableType = missingVariableType2;
							num = 3;
							continue;
						}
						goto IL_008c;
					case 0:
						{
							missingVariableType._recoveryState = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						missingVariableType = missingVariableType2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((-801469781), (-634146717))));
				goto IL_0077;
			}
		}

		static MissingVariableType()
		{
			MissingVariableType.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_256_default;
			__obf_state_256_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingVariableType>())
				{
					goto __obf_state_256_0;
				}
				goto IL_0045;
			__obf_state_256_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingVariableType[]>)(new ArrayFormatter<MissingVariableType>()));
				return;
			__obf_state_256_1:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingVariableType[]>())
				{
					goto __obf_state_256_2;
				}
				return;
			__obf_state_256_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingVariableType>)(new MissingVariableTypeFormatter()));
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_256_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingVariableType? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._isPublic);
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value._debugBoundValue);
			}
			writer.WriteUnmanaged(in value.isReadonly, in value.isSkillID);
			writer.WriteString(value._propertyPath);
			writer.WriteUnmanaged(in value._missingType);
			writer.WriteString(value._missingTypeName);
			writer.WriteString(value._recoveryState);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MissingVariableType? value)
		{
			int num = 64;
			bool flag3 = default;
			byte b = default;
			bool flag = default;
			bool flag2 = default;
			string text3 = default;
			long num2 = default;
			string missingTypeName = default;
			string text = default;
			string text2 = default;
			bool isPublic = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					goto IL_0941;
				case 3:
					if (8 <= b)
					{
						num = 25;
						break;
					}
					goto IL_09c7;
				case 14:
					flag = value.isReadonly;
					flag2 = value.isSkillID;
					text3 = value._propertyPath;
					num2 = value._missingType;
					missingTypeName = value._missingTypeName;
					text = value._recoveryState;
					goto IL_0275;
				case 69:
					text2 = null;
					isPublic = (byte)(0) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					text3 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					missingTypeName = null;
					text = null;
					goto IL_0275;
				case 49:
					value._recoveryState = text;
					return;
				case 74:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0893;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					goto IL_0b87;
				case 71:
					if (value != null)
					{
						goto IL_02d7;
					}
					goto IL_052b;
				case 30:
					num = ((value == null) ? 45 : 78);
					break;
				case 44:
					value._recoveryState = text;
					return;
				case 70:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 61;
						break;
					}
					goto IL_0c21;
				case 45:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
					num = (MemoryPackSerializer.release ? 27 : 13);
					break;
				case 50:
					value.isSkillID = flag2;
					goto IL_078f;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_0c21;
				case 16:
					value._debugBoundValue = flag3;
					goto IL_0590;
				case 23:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0340;
				case 21:
					value._debugBoundValue = flag3;
					goto IL_0c92;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					goto IL_040c;
				case 65:
					if (4 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0818;
				case 55:
					value = null;
					return;
				case 38:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03ce;
				case 36:
					flag3 = (byte)(0) != 0;
					goto IL_043f;
				case 33:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 9)
					{
					}
					goto IL_0c21;
				case 53:
					value = new MissingVariableType();
					num = ((!MemoryPackSerializer.release) ? 4 : 17);
					break;
				case 72:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_052b;
				case 40:
					value._name = text2;
					goto IL_0783;
				case 78:
					text2 = value._name;
					isPublic = value._isPublic;
					num = ((!MemoryPackSerializer.release) ? 36 : 68);
					break;
				case 15:
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_0c21;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0c21;
				case 48:
					if (7 <= b)
					{
						num = 76;
						break;
					}
					goto IL_071b;
				case 39:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 25:
					value._missingTypeName = missingTypeName;
					goto IL_09c7;
				case 22:
					text2 = value._name;
					isPublic = value._isPublic;
					num = (MemoryPackSerializer.release ? 34 : 42);
					break;
				case 62:
					value.isReadonly = flag;
					value.isSkillID = flag2;
					value._propertyPath = text3;
					value._missingType = num2;
					value._missingTypeName = missingTypeName;
					value._recoveryState = text;
					return;
				case 17:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0783;
				case 18:
					flag = value.isReadonly;
					flag2 = value.isSkillID;
					text3 = value._propertyPath;
					num2 = value._missingType;
					missingTypeName = value._missingTypeName;
					text = value._recoveryState;
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
					if (!MemoryPackSerializer.release)
					{
						num = 29;
						break;
					}
					goto IL_0b87;
				case 58:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0b32;
				case 8:
					if (6 <= b)
					{
						num = 67;
						break;
					}
					goto IL_03fc;
				case 27:
					flag3 = (byte)(0) != 0;
					goto IL_040c;
				case 60:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_0c21;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0c21;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 9 : 8);
						num = 5;
					}
					else
					{
						num = 55;
					}
					break;
				case 61:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_0c21;
				case 52:
					num = ((b > b2) ? 24 : 59);
					break;
				case 76:
					value._missingTypeName = missingTypeName;
					goto IL_071b;
				case 68:
					flag3 = value._debugBoundValue;
					goto IL_043f;
				case 10:
					value.isReadonly = flag;
					goto IL_0893;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MissingVariableType)), ((b2)), ((b)));
					return;
				case 2:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_078f;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_02d7;
				case 67:
					value._propertyPath = text3;
					goto IL_03fc;
				case 19:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0c21;
				case 59:
					num = ((value == null) ? 69 : 22);
					break;
				case 0:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0738;
				case 4:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0195;
				case 5:
					b2 = (byte)num3;
					num = ((b != b2) ? 52 : 30);
					break;
				case 11:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0590;
				case 20:
					value._name = text2;
					value._isPublic = isPublic;
					if (MemoryPackSerializer.release)
					{
						num = 21;
						break;
					}
					goto IL_0c92;
				case 26:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0507;
				case 75:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0c21;
				case 47:
					value._isPublic = isPublic;
					goto IL_0507;
				case 51:
					value._propertyPath = text3;
					goto IL_0738;
				case 63:
					if (3 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0300;
				case 34:
					flag3 = value._debugBoundValue;
					goto IL_05aa;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 28;
						break;
					}
					goto IL_0c21;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0c21;
				case 28:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 33;
						break;
					}
					goto IL_0c21;
				case 7:
					value._missingType = num2;
					goto IL_0340;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0c21;
				case 37:
					value._missingType = num2;
					goto IL_03ce;
				case 1:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 70;
						break;
					}
					goto IL_0c21;
				case 54:
					value._isPublic = isPublic;
					goto IL_0b32;
				case 66:
					value.isSkillID = flag2;
					goto IL_0818;
				case 42:
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_05aa;
				case 43:
					value._name = text2;
					goto IL_0195;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
					if (b != 2)
					{
						if (!MemoryPackSerializer.release)
						{
							num = 57;
							break;
						}
						goto IL_0941;
					}
					goto IL_0c21;
				case 73:
					value.isReadonly = flag;
					goto IL_0300;
				case 77:
					if (9 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 31:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						_ = 8;
						goto IL_0c21;
					}
					IL_0783:
					num = 26;
					break;
					IL_05aa:
					num = 14;
					break;
					IL_043f:
					num = 18;
					break;
					IL_0300:
					num = 65;
					break;
					IL_0893:
					num = 2;
					break;
					IL_0507:
					num = 63;
					break;
					IL_03ce:
					num = 48;
					break;
					IL_0818:
					num = 0;
					break;
					IL_0195:
					num = 58;
					break;
					IL_0738:
					num = 38;
					break;
					IL_040c:
					num = 72;
					break;
					IL_0c92:
					num = 62;
					break;
					IL_0340:
					num = 3;
					break;
					IL_0590:
					num = 74;
					break;
					IL_078f:
					num = 8;
					break;
					IL_0275:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 60 : 75);
						break;
					}
					goto IL_0c21;
					IL_0941:
					num = 15;
					break;
					IL_03fc:
					num = 23;
					break;
					IL_0b32:
					num = 11;
					break;
					IL_09c7:
					num = 77;
					break;
					IL_0c21:
					num = 71;
					break;
					IL_071b:
					num = 39;
					break;
					IL_02d7:
					num = 20;
					break;
					IL_052b:
					num = 53;
					break;
					IL_0b87:
					num = 32;
					break;
				}
			}
		}
	}
}
