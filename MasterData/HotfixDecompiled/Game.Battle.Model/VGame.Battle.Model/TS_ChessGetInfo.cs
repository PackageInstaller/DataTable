namespace VGame.Battle.Model
{
	[Name("获取棋子信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class TS_ChessGetInfo : ATargetScriptBase, IMemoryPackable<TS_ChessGetInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ChessGetInfoFormatter : MemoryPackFormatter<TS_ChessGetInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ChessGetInfo value)
			{
				TS_ChessGetInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ChessGetInfo value)
			{
				TS_ChessGetInfo.Deserialize(ref reader, ref value);
			}
		}

		static TS_ChessGetInfo()
		{
			TS_ChessGetInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2381_default;
			__obf_state_2381_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ChessGetInfo>)(new TS_ChessGetInfoFormatter()));
				goto IL_00ba;
			__obf_state_2381_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ChessGetInfo[]>())
				{
					goto __obf_state_2381_3;
				}
				goto IL_0067;
			__obf_state_2381_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2381_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2381_1;
				}
				return;
			__obf_state_2381_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ChessGetInfo[]>)(new ArrayFormatter<TS_ChessGetInfo>()));
				goto IL_0067;
			__obf_state_2381_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_ChessGetInfo>())
					{
						goto __obf_state_2381_2;
					}
					goto IL_00ba;
				}
			IL_0067:
				goto __obf_state_2381_4;
			IL_00ba:
				goto __obf_state_2381_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ChessGetInfo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ChessGetInfo? value)
		{
			int num = 24;
			int iD = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					value._UID = uID;
					goto IL_077f;
				case 11:
					if (value == null)
					{
						goto IL_037f;
					}
					goto IL_069b;
				case 16:
					value._grouptag = grouptag;
					goto IL_08f3;
				case 20:
					value._ID = iD;
					goto IL_07b3;
				case 13:
					if (3 <= b2)
					{
						num = 16;
						break;
					}
					goto IL_08f3;
				case 34:
					if (6 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_02dc;
				case 0:
					value._grouptag = grouptag;
					goto IL_06f0;
				case 15:
					if (7 <= b2)
					{
						num = 4;
						break;
					}
					return;
				case 52:
					if (3 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_06f0;
				case 43:
					num = ((value == null) ? 12 : 8);
					break;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 10;
						break;
					}
					goto IL_0155;
				case 45:
					if (5 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_07b3;
				case 47:
					if (2 <= b2)
					{
						num = 55;
						break;
					}
					goto IL_04ff;
				case 27:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 26:
					if (2 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_0321;
				case 54:
					value._tag = text2;
					goto IL_078b;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 44;
						break;
					}
					goto IL_0648;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 9;
						break;
					}
					goto IL_0155;
				case 51:
					if (6 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_087e;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 39;
						break;
					}
					goto IL_077f;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 53;
						break;
					}
					goto IL_0155;
				case 31:
					value.nodeIndex = num2;
					return;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 38;
						break;
					}
					goto IL_0155;
				case 19:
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
					goto IL_069b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 7)
					{
					}
					goto IL_0155;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 29;
						break;
					}
					goto IL_0155;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 18;
						break;
					}
					goto IL_0155;
				case 36:
					value = null;
					return;
				case 35:
					num = ((b2 > b) ? 28 : 43);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 33;
						break;
					}
					goto IL_0155;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0155;
				case 4:
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 36;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 40;
					break;
				case 32:
					value = new TS_ChessGetInfo();
					num = ((!MemoryPackSerializer.release) ? 22 : 21);
					break;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 17;
						break;
					}
					goto IL_0155;
				case 55:
					value._name = text;
					goto IL_04ff;
				case 6:
					if (5 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_01cf;
				case 30:
					if (7 <= b2)
					{
						num = 31;
						break;
					}
					return;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 49;
						break;
					}
					goto IL_0155;
				case 41:
					value._UID = uID;
					goto IL_052c;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_02dc;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 23;
						break;
					}
					goto IL_0155;
				case 22:
					if ((1) <= b2)
					{
						num = 41;
						break;
					}
					goto IL_052c;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0155;
				case 12:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0683;
				case 44:
					value._tag = text2;
					goto IL_0648;
				case 5:
					value._ID = iD;
					goto IL_01cf;
				case 25:
					value._name = text;
					goto IL_0321;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 37;
						break;
					}
					goto IL_0155;
				case 1:
					num = ((value != null) ? 19 : 46);
					break;
				case 40:
					b = (byte)num3;
					num = ((b2 == b) ? 1 : 35);
					break;
				case 8:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0683;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_037f;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_087e;
				case 42:
					if (4 <= b2)
					{
						num = 54;
						break;
					}
					goto IL_078b;
				case 28:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ChessGetInfo)), ((b)), ((b2)));
						return;
					}
					IL_087e:
					num = 30;
					break;
					IL_02dc:
					num = 15;
					break;
					IL_0683:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 3);
						break;
					}
					goto IL_0155;
					IL_0648:
					num = 45;
					break;
					IL_078b:
					num = 6;
					break;
					IL_077f:
					num = 26;
					break;
					IL_0321:
					num = 52;
					break;
					IL_052c:
					num = 47;
					break;
					IL_01cf:
					num = 34;
					break;
					IL_04ff:
					num = 13;
					break;
					IL_07b3:
					num = 51;
					break;
					IL_08f3:
					num = 14;
					break;
					IL_0155:
					num = 11;
					break;
					IL_069b:
					num = 27;
					break;
					IL_037f:
					num = 32;
					break;
					IL_06f0:
					num = 42;
					break;
				}
			}
		}
	}
}
