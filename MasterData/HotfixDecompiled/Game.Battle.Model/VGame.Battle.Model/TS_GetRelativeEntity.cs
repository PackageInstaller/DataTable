namespace VGame.Battle.Model
{
	[Name("获取相关对象", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetRelativeEntity : ATargetScriptBase, IMemoryPackable<TS_GetRelativeEntity>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetRelativeEntityFormatter : MemoryPackFormatter<TS_GetRelativeEntity>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetRelativeEntity value)
			{
				TS_GetRelativeEntity.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetRelativeEntity value)
			{
				TS_GetRelativeEntity.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetRelativeEntity()
		{
			TS_GetRelativeEntity.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2427_default;
			__obf_state_2427_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetRelativeEntity>())
				{
					goto __obf_state_2427_0;
				}
				goto IL_006e;
			__obf_state_2427_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetRelativeEntity>)(new TS_GetRelativeEntityFormatter()));
				goto IL_006e;
			__obf_state_2427_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetRelativeEntity[]>)(new ArrayFormatter<TS_GetRelativeEntity>()));
				goto IL_002e;
			__obf_state_2427_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2427_2;
				}
				return;
			__obf_state_2427_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2427_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetRelativeEntity[]>())
					{
						goto __obf_state_2427_5;
					}
					goto IL_002e;
				}
			IL_006e:
				goto __obf_state_2427_1;
			IL_002e:
				goto __obf_state_2427_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetRelativeEntity? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetRelativeEntity? value)
		{
			int num = 50;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 53:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_06c2;
				case 28:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_01a5;
				case 45:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0852;
				case 55:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_02e9;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0396;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0396;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_0396;
				case 40:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_06e7;
				case 33:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0622;
				case 10:
					value._ID = iD;
					goto IL_0343;
				case 44:
					value._UID = uID;
					goto IL_02d3;
				case 18:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 7:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 17:
					value._name = text;
					goto IL_0171;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_0396;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0396;
				case 21:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_025c;
				case 15:
					if (value != null)
					{
						goto IL_0428;
					}
					goto IL_0434;
				case 26:
					value.nodeIndex = num3;
					return;
				case 36:
					value = new TS_GetRelativeEntity();
					num = ((!MemoryPackSerializer.release) ? 52 : 33);
					break;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0852;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetRelativeEntity)), ((b2)), ((b)));
					return;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0396;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0396;
				case 49:
					value._tag = text2;
					goto IL_06c2;
				case 42:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 22:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0343;
				case 24:
					value.nodeIndex = num3;
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_0396;
				case 52:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_02d3;
				case 48:
					value._tag = text2;
					goto IL_06e7;
				case 5:
					value = null;
					return;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0396;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0428;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 27;
						break;
					}
					goto IL_0396;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_0396;
				case 12:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_082e;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0396;
				case 25:
					value._grouptag = grouptag;
					goto IL_0268;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 5;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 30;
					break;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_025c;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0396;
				case 54:
					value._name = text;
					goto IL_07a0;
				case 41:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_07a0;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0434;
				case 47:
					value._UID = uID;
					goto IL_0622;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_082e;
				case 4:
					num = ((b > b2) ? 20 : 46);
					break;
				case 2:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0268;
				case 30:
					b2 = (byte)num2;
					num = ((b == b2) ? 8 : 4);
					break;
				case 29:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0171;
				case 38:
					value._ID = iD;
					goto IL_02e9;
				case 51:
					value._grouptag = grouptag;
					goto IL_01a5;
				case 46:
					num = ((value == null) ? 45 : 16);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_0396;
				case 8:
					{
						num = ((value == null) ? 19 : 13);
						break;
					}
					IL_0434:
					num = 36;
					break;
					IL_025c:
					num = 7;
					break;
					IL_02e9:
					num = 12;
					break;
					IL_0171:
					num = 28;
					break;
					IL_07a0:
					num = 2;
					break;
					IL_0343:
					num = 21;
					break;
					IL_02d3:
					num = 41;
					break;
					IL_0268:
					num = 53;
					break;
					IL_082e:
					num = 42;
					break;
					IL_0852:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 35);
						break;
					}
					goto IL_0396;
					IL_0622:
					num = 29;
					break;
					IL_06c2:
					num = 22;
					break;
					IL_06e7:
					num = 55;
					break;
					IL_01a5:
					num = 40;
					break;
					IL_0396:
					num = 15;
					break;
					IL_0428:
					num = 18;
					break;
				}
			}
		}
	}
}
