namespace VGame.Battle.Model
{
	[Name("获取强化格统计信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetBuffCellInfo : ATargetScriptBase, IMemoryPackable<TS_GetBuffCellInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetBuffCellInfoFormatter : MemoryPackFormatter<TS_GetBuffCellInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetBuffCellInfo value)
			{
				TS_GetBuffCellInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetBuffCellInfo value)
			{
				TS_GetBuffCellInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("buffTypeOutputs")]
		[MemoryPackOrder(0)]
		[Name("Buff", 0)]
		public cfg.Board.ECellBuff Buff = (cfg.Board.ECellBuff)100000;

		static TS_GetBuffCellInfo()
		{
			TS_GetBuffCellInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2425_default;
			__obf_state_2425_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0031;
			__obf_state_2425_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetBuffCellInfo[]>())
				{
					goto __obf_state_2425_1;
				}
				goto IL_009a;
			__obf_state_2425_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetBuffCellInfo[]>)(new ArrayFormatter<TS_GetBuffCellInfo>()));
				goto IL_009a;
			__obf_state_2425_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetBuffCellInfo>)(new TS_GetBuffCellInfoFormatter()));
				goto IL_00b3;
			__obf_state_2425_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2425_3;
				}
				return;
			__obf_state_2425_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				return;
			__obf_state_2425_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetBuffCellInfo>())
				{
					goto __obf_state_2425_5;
				}
				goto IL_00b3;
			__obf_state_2425_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2425_0;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_2425_6;
			IL_009a:
				goto __obf_state_2425_4;
			IL_00b3:
				goto __obf_state_2425_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetBuffCellInfo? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.Buff, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetBuffCellInfo? value)
		{
			int num = 5;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			string text = default;
			string grouptag = default;
			int iD = default;
			cfg.Board.ECellBuff buff = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					value._name = text;
					goto IL_013b;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_095e;
				case 31:
					num = ((value != null) ? 57 : 12);
					break;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0284;
				case 38:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07af;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					buff = value.Buff;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buff);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_051b;
				case 1:
					value._UID = uID;
					goto IL_04da;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0284;
				case 41:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_06ed;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_0284;
				case 37:
					if (value != null)
					{
						goto IL_051b;
					}
					goto IL_09ed;
				case 39:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_013b;
				case 33:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_04b6;
				case 2:
					value._grouptag = grouptag;
					goto IL_0a09;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 11;
						break;
					}
					goto IL_0284;
				case 16:
					value.nodeIndex = num2;
					return;
				case 24:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_095e;
				case 50:
					value.nodeIndex = num2;
					return;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 54 : 17);
					break;
				case 51:
					value._ID = iD;
					goto IL_06ed;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0284;
				case 0:
					value._name = text;
					goto IL_078c;
				case 54:
					num = ((b <= b2) ? 31 : 28);
					break;
				case 13:
					value.Buff = buff;
					goto IL_02c8;
				case 58:
					value = new TS_GetBuffCellInfo();
					num = (MemoryPackSerializer.release ? 7 : 30);
					break;
				case 56:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_078c;
				case 3:
					value._tag = text2;
					goto IL_05cf;
				case 20:
					value._UID = uID;
					goto IL_02ec;
				case 61:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_02c8;
				case 45:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02d4;
				case 59:
					value._tag = text2;
					goto IL_012f;
				case 25:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Buff = buff;
					value.nodeIndex = num2;
					return;
				case 12:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					buff = (cfg.Board.ECellBuff)(0);
					num2 = 0;
					goto IL_07a4;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0284;
				case 47:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_012f;
				case 10:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 60;
						break;
					}
					goto IL_0284;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 42;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 21;
					break;
				case 9:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_05cf;
				case 46:
					value.Buff = buff;
					goto IL_04b6;
				case 48:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0a09;
				case 60:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0284;
				case 6:
					value._grouptag = grouptag;
					goto IL_0952;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_02ec;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buff);
					if (b != 7)
					{
						num = 8;
						break;
					}
					goto IL_0284;
				case 57:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					buff = value.Buff;
					num2 = value.nodeIndex;
					goto IL_07a4;
				case 36:
					value._ID = iD;
					goto IL_02d4;
				case 17:
					num = ((value == null) ? 23 : 43);
					break;
				case 30:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_04da;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0284;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_07af;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0284;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0284;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff, int>(out buff, out num2);
					goto IL_09ed;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0284;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_0284;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0284;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetBuffCellInfo)), ((b2)), ((b)));
					return;
				case 42:
					value = null;
					return;
				case 22:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0952;
				case 53:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 44:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buff);
						if (b != 7)
						{
							num = 55;
							break;
						}
						goto IL_0284;
					}
					IL_051b:
					num = 25;
					break;
					IL_078c:
					num = 48;
					break;
					IL_07af:
					num = 33;
					break;
					IL_0952:
					num = 47;
					break;
					IL_0a09:
					num = 9;
					break;
					IL_04b6:
					num = 10;
					break;
					IL_095e:
					num = 61;
					break;
					IL_0284:
					num = 37;
					break;
					IL_09ed:
					num = 58;
					break;
					IL_07a4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 15);
						break;
					}
					goto IL_0284;
					IL_012f:
					num = 45;
					break;
					IL_06ed:
					num = 38;
					break;
					IL_02d4:
					num = 24;
					break;
					IL_02ec:
					num = 56;
					break;
					IL_05cf:
					num = 41;
					break;
					IL_013b:
					num = 22;
					break;
					IL_04da:
					num = 39;
					break;
					IL_02c8:
					num = 53;
					break;
				}
			}
		}
	}
}
