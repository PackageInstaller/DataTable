namespace VGame.UniScript.Impl
{
	[Name("暂停逻辑状态机", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按pause开关暂停或恢复target身上的FSM状态机。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_PauseFSM : AGlobalScriptBase, IMemoryPackable<GS_PauseFSM>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_PauseFSMFormatter : MemoryPackFormatter<GS_PauseFSM>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PauseFSM value)
			{
				GS_PauseFSM.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_PauseFSM value)
			{
				GS_PauseFSM.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Unit> target;

		public ValueInput<bool> pause;

		static GS_PauseFSM()
		{
			GS_PauseFSM.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2132_default;
			__obf_state_2132_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_PauseFSM[]>())
				{
					goto __obf_state_2132_5;
				}
				goto IL_004d;
			__obf_state_2132_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PauseFSM[]>)(new ArrayFormatter<GS_PauseFSM>()));
				goto IL_004d;
			__obf_state_2132_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PauseFSM>)(new GS_PauseFSMFormatter()));
				goto IL_005d;
			__obf_state_2132_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_PauseFSM>())
				{
					goto __obf_state_2132_4;
				}
				goto IL_005d;
			__obf_state_2132_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2132_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2132_1;
					}
					return;
				}
			IL_004d:
				goto __obf_state_2132_2;
			IL_005d:
				goto __obf_state_2132_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PauseFSM? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_PauseFSM? value)
		{
			int num = 32;
			int iD = default;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_04f3;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_PauseFSM)), ((b2)), ((b)));
					return;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_04f3;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_04f3;
				case 18:
					value._grouptag = grouptag;
					goto IL_0913;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_04f3;
				case 20:
					value._name = text2;
					goto IL_0432;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 55;
						break;
					}
					goto IL_04f3;
				case 52:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 16:
					num = ((b <= b2) ? 30 : 21);
					break;
				case 12:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_06d5;
				case 53:
					value.nodeIndex = num2;
					return;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0860;
				case 24:
					value._ID = iD;
					goto IL_06d5;
				case 11:
					value._UID = uID;
					goto IL_07b7;
				case 1:
					value = null;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 1;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 19;
					break;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01d3;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_04f3;
				case 30:
					num = ((value != null) ? 5 : 45);
					break;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_04f3;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_04f3;
				case 34:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0604;
				case 51:
					value._name = text2;
					goto IL_0533;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_04f3;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0796;
				case 33:
					num = ((value == null) ? 48 : 37);
					break;
				case 36:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0387;
				case 17:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_07b7;
				case 4:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 7:
					if (value != null)
					{
						goto IL_01bb;
					}
					goto IL_01d3;
				case 44:
					value._ID = iD;
					goto IL_05cf;
				case 19:
					b2 = (byte)num3;
					num = ((b == b2) ? 33 : 16);
					break;
				case 2:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0533;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_04f3;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_04f3;
				case 45:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0796;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_04f3;
				case 3:
					value = new GS_PauseFSM();
					num = ((!MemoryPackSerializer.release) ? 15 : 17);
					break;
				case 14:
					value._grouptag = grouptag;
					goto IL_0604;
				case 15:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_059b;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01bb;
				case 22:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0860;
				case 13:
					value.nodeIndex = num2;
					return;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_04f3;
				case 46:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 28:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_011c;
				case 27:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_02e2;
				case 42:
					value._tag = text;
					goto IL_0387;
				case 47:
					value._UID = uID;
					goto IL_059b;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_04f3;
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_02e2;
				case 8:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_05cf;
				case 50:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0432;
				case 54:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0913;
				case 23:
					{
						value._tag = text;
						goto IL_011c;
					}
					IL_02e2:
					num = 52;
					break;
					IL_04f3:
					num = 7;
					break;
					IL_011c:
					num = 8;
					break;
					IL_01d3:
					num = 3;
					break;
					IL_059b:
					num = 50;
					break;
					IL_0432:
					num = 34;
					break;
					IL_05cf:
					num = 22;
					break;
					IL_01bb:
					num = 46;
					break;
					IL_07b7:
					num = 2;
					break;
					IL_0387:
					num = 12;
					break;
					IL_0860:
					num = 4;
					break;
					IL_0796:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 9);
						break;
					}
					goto IL_04f3;
					IL_0913:
					num = 28;
					break;
					IL_06d5:
					num = 27;
					break;
					IL_0533:
					num = 54;
					break;
					IL_0604:
					num = 36;
					break;
				}
			}
		}
	}
}
