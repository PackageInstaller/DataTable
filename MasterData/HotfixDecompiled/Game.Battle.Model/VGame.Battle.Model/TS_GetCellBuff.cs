namespace VGame.Battle.Model
{
	[Name("获取棋格增益", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetCellBuff : ATargetScriptBase, IMemoryPackable<TS_GetCellBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetCellBuffFormatter : MemoryPackFormatter<TS_GetCellBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCellBuff value)
			{
				TS_GetCellBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetCellBuff value)
			{
				TS_GetCellBuff.Deserialize(ref reader, ref value);
			}
		}

		public List<cfg.Board.ECellBuff> ret = new List<cfg.Board.ECellBuff>();

		static TS_GetCellBuff()
		{
			TS_GetCellBuff.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2382_default;
			__obf_state_2382_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2382_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCellBuff[]>())
				{
					goto __obf_state_2382_4;
				}
				goto IL_007e;
			__obf_state_2382_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCellBuff[]>)(new ArrayFormatter<TS_GetCellBuff>()));
				goto IL_007e;
			__obf_state_2382_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCellBuff>())
				{
					goto __obf_state_2382_5;
				}
				goto IL_002e;
			__obf_state_2382_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2382_0;
				}
				return;
			__obf_state_2382_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCellBuff>)(new TS_GetCellBuffFormatter()));
					goto IL_002e;
				}
			IL_007e:
				goto __obf_state_2382_2;
			IL_002e:
				goto __obf_state_2382_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCellBuff? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetCellBuff? value)
		{
			int num = 51;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value._name = text;
					goto IL_01dc;
				case 12:
					value._name = text;
					goto IL_068e;
				case 27:
					value._grouptag = grouptag;
					goto IL_070a;
				case 40:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0149;
				case 46:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_02e9;
				case 34:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_08f0;
				case 19:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0280;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_02e9;
				case 50:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 24:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_04d7;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_02e9;
				case 6:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08e5;
				case 21:
					value.nodeIndex = num2;
					return;
				case 13:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_068e;
				case 28:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0896;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 14:
					value.nodeIndex = num2;
					return;
				case 0:
					value = new TS_GetCellBuff();
					num = (MemoryPackSerializer.release ? 45 : 47);
					break;
				case 53:
					value._tag = text2;
					goto IL_04d7;
				case 44:
					value._UID = uID;
					goto IL_07b4;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetCellBuff)), ((b2)), ((b)));
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_02e9;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_02e9;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_02e9;
				case 22:
					if (value != null)
					{
						goto IL_0532;
					}
					goto IL_0682;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02e9;
				case 37:
					value._tag = text2;
					goto IL_06e7;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_02e9;
				case 47:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_01e8;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08e5;
				case 1:
					value._ID = iD;
					goto IL_08f0;
				case 10:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_072e;
				case 33:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_070a;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_02e9;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_02e9;
				case 2:
					value._ID = iD;
					goto IL_0280;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0532;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_02e9;
				case 11:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_06e7;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_072e;
				case 36:
					num = ((value != null) ? 15 : 30);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_02e9;
				case 39:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_01dc;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 4;
						break;
					}
					goto IL_02e9;
				case 17:
					num = ((b > b2) ? 7 : 42);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 18;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 43;
					break;
				case 43:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 36);
					break;
				case 45:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_07b4;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0682;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_0149;
				case 35:
					value._grouptag = grouptag;
					goto IL_0896;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02e9;
				case 18:
					value = null;
					return;
				case 55:
					value._UID = uID;
					goto IL_01e8;
				case 42:
					{
						num = ((value != null) ? 5 : 6);
						break;
					}
					IL_08f0:
					num = 40;
					break;
					IL_0896:
					num = 11;
					break;
					IL_068e:
					num = 33;
					break;
					IL_08e5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 48);
						break;
					}
					goto IL_02e9;
					IL_02e9:
					num = 22;
					break;
					IL_01dc:
					num = 28;
					break;
					IL_04d7:
					num = 19;
					break;
					IL_0149:
					num = 50;
					break;
					IL_072e:
					num = 46;
					break;
					IL_01e8:
					num = 13;
					break;
					IL_06e7:
					num = 34;
					break;
					IL_0532:
					num = 52;
					break;
					IL_0682:
					num = 0;
					break;
					IL_070a:
					num = 24;
					break;
					IL_0280:
					num = 10;
					break;
					IL_07b4:
					num = 39;
					break;
				}
			}
		}
	}
}
