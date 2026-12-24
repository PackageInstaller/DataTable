namespace VGame.Battle.Model
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetChessBuffState : ATargetScriptBase, IMemoryPackable<TS_SetChessBuffState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetChessBuffStateFormatter : MemoryPackFormatter<TS_SetChessBuffState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetChessBuffState value)
			{
				TS_SetChessBuffState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetChessBuffState value)
			{
				TS_SetChessBuffState.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<bool> bBuff;

		public FlowOutput output;

		static TS_SetChessBuffState()
		{
			TS_SetChessBuffState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2388_default;
			__obf_state_2388_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetChessBuffState[]>())
				{
					goto __obf_state_2388_2;
				}
				goto IL_0074;
			__obf_state_2388_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2388_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetChessBuffState>())
				{
					goto __obf_state_2388_3;
				}
				goto IL_005b;
			__obf_state_2388_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetChessBuffState[]>)(new ArrayFormatter<TS_SetChessBuffState>()));
				goto IL_0074;
			__obf_state_2388_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetChessBuffState>)(new TS_SetChessBuffStateFormatter()));
				goto IL_005b;
			__obf_state_2388_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2388_0;
					}
					return;
				}
			IL_0074:
				goto __obf_state_2388_5;
			IL_005b:
				goto __obf_state_2388_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetChessBuffState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetChessBuffState? value)
		{
			int num = 22;
			byte b = default;
			int iD = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_02af;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_02af;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_02af;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_02af;
				case 12:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_03ff;
				case 31:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0686;
				case 24:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0272;
				case 15:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02af;
				case 33:
					num = ((value == null) ? 7 : 1);
					break;
				case 5:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 47:
					value._name = text;
					goto IL_0272;
				case 14:
					value._UID = uID;
					goto IL_0386;
				case 6:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_037b;
				case 2:
					b2 = (byte)num3;
					num = ((b == b2) ? 33 : 41);
					break;
				case 27:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0386;
				case 19:
					value._grouptag = grouptag;
					goto IL_03ff;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 37;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 2;
					break;
				case 11:
					value._UID = uID;
					goto IL_0266;
				case 39:
					value._grouptag = grouptag;
					goto IL_0425;
				case 17:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0266;
				case 20:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_025a;
				case 0:
					value._tag = text2;
					goto IL_034d;
				case 28:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0425;
				case 1:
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
					goto IL_0775;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_02af;
				case 36:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0835;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_02af;
				case 37:
					value = null;
					return;
				case 55:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_024e;
				case 10:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01da;
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 50:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_037b;
				case 25:
					value.nodeIndex = num2;
					return;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_024e;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_02af;
				case 43:
					value._name = text;
					goto IL_025a;
				case 29:
					value._tag = text2;
					goto IL_0835;
				case 34:
					value._ID = iD;
					goto IL_01da;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_02af;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_02af;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07f1;
				case 54:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0296;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_02af;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0686;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_034d;
				case 41:
					num = ((b > b2) ? 32 : 48);
					break;
				case 40:
					value.nodeIndex = num2;
					return;
				case 8:
					value = new TS_SetChessBuffState();
					num = ((!MemoryPackSerializer.release) ? 17 : 27);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_02af;
				case 48:
					num = ((value == null) ? 6 : 50);
					break;
				case 35:
					value._ID = iD;
					goto IL_0296;
				case 44:
					if (value != null)
					{
						goto IL_0775;
					}
					goto IL_07f1;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetChessBuffState)), ((b2)), ((b)));
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_02af;
				case 45:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_02af;
					}
					IL_02af:
					num = 44;
					break;
					IL_0272:
					num = 28;
					break;
					IL_0296:
					num = 31;
					break;
					IL_07f1:
					num = 8;
					break;
					IL_037b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 3 : 16);
						break;
					}
					goto IL_02af;
					IL_0686:
					num = 5;
					break;
					IL_01da:
					num = 55;
					break;
					IL_024e:
					num = 15;
					break;
					IL_0386:
					num = 20;
					break;
					IL_0835:
					num = 54;
					break;
					IL_0775:
					num = 53;
					break;
					IL_034d:
					num = 10;
					break;
					IL_025a:
					num = 12;
					break;
					IL_03ff:
					num = 36;
					break;
					IL_0425:
					num = 4;
					break;
					IL_0266:
					num = 24;
					break;
				}
			}
		}
	}
}
