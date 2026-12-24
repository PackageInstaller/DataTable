namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[MemoryPackable(GenerateType.Object)]
	public class GS_Foreach : ForEach<object>, IMemoryPackable<GS_Foreach>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ForeachFormatter : MemoryPackFormatter<GS_Foreach>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Foreach value)
			{
				GS_Foreach.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_Foreach value)
			{
				GS_Foreach.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GS_Foreach?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static GS_Foreach()
		{
			GS_Foreach.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_91_default;
			__obf_state_91_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Foreach>())
				{
					goto __obf_state_91_0;
				}
				goto IL_00a0;
			__obf_state_91_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Foreach[]>)(new ArrayFormatter<GS_Foreach>()));
				goto IL_007c;
			__obf_state_91_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_91_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Foreach[]>())
				{
					goto __obf_state_91_4;
				}
				goto IL_007c;
			__obf_state_91_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Foreach>)(new GS_ForeachFormatter()));
				goto IL_00a0;
			__obf_state_91_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_91_5;
					}
					return;
				}
			IL_00a0:
				goto __obf_state_91_2;
			IL_007c:
				goto __obf_state_91_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Foreach? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_Foreach? value)
		{
			int num = 6;
			byte b = default;
			string grouptag = default;
			string text = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_04d4;
				case 27:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_04d4;
				case 40:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_06c3;
				case 47:
					value._tag = text;
					goto IL_038d;
				case 5:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 49:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02b4;
				case 13:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_04d4;
				case 50:
					value._UID = uID;
					goto IL_0226;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_04d4;
				case 16:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0267;
				case 51:
					value = null;
					return;
				case 42:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02d1;
				case 12:
					value._tag = text;
					goto IL_0890;
				case 55:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0226;
				case 54:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03b8;
				case 30:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_031a;
				case 33:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_038d;
				case 45:
					value = new GS_Foreach();
					num = ((!MemoryPackSerializer.release) ? 55 : 25);
					break;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_04d4;
				case 9:
					b2 = (byte)num3;
					num = ((b != b2) ? 8 : 21);
					break;
				case 53:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0273;
				case 35:
					value._ID = iD;
					goto IL_06cf;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_04d4;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_04d4;
				case 48:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_06cf;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 51;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 9;
					break;
				case 25:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_066b;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_04d4;
				case 3:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0683;
				case 1:
					value._name = text2;
					goto IL_0267;
				case 52:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_04d4;
				case 14:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_04d4;
				case 4:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0766;
				case 28:
					if (value != null)
					{
						goto IL_02b4;
					}
					goto IL_03b8;
				case 26:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03e9;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_02d1;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GS_Foreach)), ((b2)), ((b)));
					return;
				case 11:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_04d4;
				case 15:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_04d4;
				case 21:
					num = ((value == null) ? 54 : 49);
					break;
				case 39:
					value._name = text2;
					goto IL_0273;
				case 8:
					num = ((b > b2) ? 43 : 20);
					break;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0890;
				case 2:
					value._grouptag = grouptag;
					goto IL_06c3;
				case 44:
					value.nodeIndex = num2;
					return;
				case 20:
					num = ((value != null) ? 19 : 4);
					break;
				case 37:
					value._grouptag = grouptag;
					goto IL_031a;
				case 18:
					value._UID = uID;
					goto IL_066b;
				case 0:
					value.nodeIndex = num2;
					return;
				case 32:
					value._ID = iD;
					goto IL_0683;
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0766;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_04d4;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_04d4;
				case 10:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_03e9;
				case 38:
					{
						if (7 <= b)
						{
							num = 44;
							break;
						}
						return;
					}
					IL_02b4:
					num = 10;
					break;
					IL_04d4:
					num = 28;
					break;
					IL_031a:
					num = 33;
					break;
					IL_03b8:
					num = 45;
					break;
					IL_03e9:
					num = 38;
					break;
					IL_0766:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 52);
						break;
					}
					goto IL_04d4;
					IL_038d:
					num = 48;
					break;
					IL_0890:
					num = 3;
					break;
					IL_0683:
					num = 42;
					break;
					IL_02d1:
					num = 5;
					break;
					IL_066b:
					num = 53;
					break;
					IL_0267:
					num = 40;
					break;
					IL_06c3:
					num = 17;
					break;
					IL_06cf:
					num = 26;
					break;
					IL_0226:
					num = 16;
					break;
					IL_0273:
					num = 30;
					break;
				}
			}
		}
	}
}
