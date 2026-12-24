namespace VGame.Battle.Model
{
	[Name("获取非角色类棋子总数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetNoCharacterChessCnt : ATargetScriptBase, IMemoryPackable<TS_GetNoCharacterChessCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetNoCharacterChessCntFormatter : MemoryPackFormatter<TS_GetNoCharacterChessCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNoCharacterChessCnt value)
			{
				TS_GetNoCharacterChessCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetNoCharacterChessCnt value)
			{
				TS_GetNoCharacterChessCnt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("buffTypeOutputs")]
		[MemoryPackOrder(0)]
		[Name("Cases", 0)]
		public List<cfg.Board.ECellBuff> buffTypeOutputs = new List<cfg.Board.ECellBuff>();

		static TS_GetNoCharacterChessCnt()
		{
			TS_GetNoCharacterChessCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2426_default;
			__obf_state_2426_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNoCharacterChessCnt>())
				{
					goto __obf_state_2426_4;
				}
				goto IL_0102;
			__obf_state_2426_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetNoCharacterChessCnt[]>())
				{
					goto __obf_state_2426_5;
				}
				goto IL_00d8;
			__obf_state_2426_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2426_7;
				}
				return;
			__obf_state_2426_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Board.ECellBuff>>())
				{
					goto __obf_state_2426_0;
				}
				goto IL_0036;
			__obf_state_2426_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNoCharacterChessCnt>)(new TS_GetNoCharacterChessCntFormatter()));
				goto IL_0102;
			__obf_state_2426_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetNoCharacterChessCnt[]>)(new ArrayFormatter<TS_GetNoCharacterChessCnt>()));
				goto IL_00d8;
			__obf_state_2426_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Board.ECellBuff>>)(new ListFormatter<cfg.Board.ECellBuff>()));
				goto IL_0036;
			__obf_state_2426_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				return;
			__obf_state_2426_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00a6;
			__obf_state_2426_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2426_3;
					}
					goto IL_00a6;
				}
			IL_0102:
				goto __obf_state_2426_2;
			IL_00a6:
				goto __obf_state_2426_9;
			IL_00d8:
				goto __obf_state_2426_6;
			IL_0036:
				goto __obf_state_2426_8;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetNoCharacterChessCnt? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.buffTypeOutputs);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetNoCharacterChessCnt? value)
		{
			int num = 46;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			List<cfg.Board.ECellBuff> list = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_04ee;
				case 23:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 31:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.buffTypeOutputs;
					num2 = value.nodeIndex;
					goto IL_057a;
				case 43:
					value.buffTypeOutputs = list;
					goto IL_05ca;
				case 9:
					value._tag = text;
					goto IL_0365;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_054f;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Board.ECellBuff>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0485;
				case 41:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.buffTypeOutputs = list;
					value.nodeIndex = num2;
					return;
				case 39:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0393;
				case 55:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_033f;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_04ee;
				case 52:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_02c8;
				case 18:
					value._UID = uID;
					goto IL_06a1;
				case 19:
					if ((1) <= b)
					{
						num = 60;
						break;
					}
					goto IL_092e;
				case 56:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0a15;
				case 60:
					value._UID = uID;
					goto IL_092e;
				case 40:
					value._tag = text;
					goto IL_02c8;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_04ee;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 12;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 35;
					break;
				case 2:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num2 = 0;
					goto IL_057a;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_04ee;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 59;
						break;
					}
					goto IL_04ee;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_04ee;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 36;
						break;
					}
					goto IL_04ee;
				case 7:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_04ee;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 24;
						break;
					}
					goto IL_04ee;
				case 57:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0365;
				case 33:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_07e1;
				case 35:
					b2 = (byte)num3;
					num = ((b != b2) ? 47 : 14);
					break;
				case 21:
					value._grouptag = grouptag;
					goto IL_07e1;
				case 29:
					value._name = text2;
					goto IL_02f4;
				case 3:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02f4;
				case 54:
					value._name = text2;
					goto IL_033f;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_04ee;
				case 61:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_054f;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_04ee;
				case 11:
					num = ((value != null) ? 31 : 2);
					break;
				case 38:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_05ca;
				case 16:
					value.buffTypeOutputs = list;
					goto IL_0839;
				case 25:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.buffTypeOutputs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_034b;
				case 12:
					value = null;
					return;
				case 22:
					value._grouptag = grouptag;
					goto IL_0a15;
				case 44:
					value = new TS_GetNoCharacterChessCnt();
					num = (MemoryPackSerializer.release ? 19 : 30);
					break;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0393;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetNoCharacterChessCnt)), ((b2)), ((b)));
					return;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_04ee;
				case 6:
					value._ID = iD;
					goto IL_0791;
				case 13:
					if (value != null)
					{
						goto IL_034b;
					}
					goto IL_0485;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_06a1;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_04ee;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_04ee;
				case 14:
					num = ((value == null) ? 26 : 25);
					break;
				case 1:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0839;
				case 4:
					value.nodeIndex = num2;
					return;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_04ee;
				case 49:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0791;
				case 47:
					num = ((b > b2) ? 42 : 11);
					break;
				case 53:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_086b;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_04ee;
				case 8:
					value.nodeIndex = num2;
					return;
				case 50:
					{
						value._ID = iD;
						goto IL_086b;
					}
					IL_0485:
					num = 44;
					break;
					IL_086b:
					num = 61;
					break;
					IL_0365:
					num = 53;
					break;
					IL_054f:
					num = 38;
					break;
					IL_05ca:
					num = 7;
					break;
					IL_0791:
					num = 39;
					break;
					IL_0a15:
					num = 57;
					break;
					IL_034b:
					num = 41;
					break;
					IL_0839:
					num = 23;
					break;
					IL_092e:
					num = 3;
					break;
					IL_06a1:
					num = 55;
					break;
					IL_057a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 27);
						break;
					}
					goto IL_04ee;
					IL_02c8:
					num = 49;
					break;
					IL_02f4:
					num = 33;
					break;
					IL_04ee:
					num = 13;
					break;
					IL_07e1:
					num = 52;
					break;
					IL_033f:
					num = 56;
					break;
					IL_0393:
					num = 1;
					break;
				}
			}
		}
	}
}
