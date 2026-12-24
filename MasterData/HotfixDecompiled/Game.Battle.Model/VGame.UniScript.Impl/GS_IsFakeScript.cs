namespace VGame.UniScript.Impl
{
	[Name("是否为假剧本", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("读取当前战斗的假剧本状态，包括战斗中途插入的假剧本。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_IsFakeScript : AGlobalScriptBase, IMemoryPackable<GS_IsFakeScript>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_IsFakeScriptFormatter : MemoryPackFormatter<GS_IsFakeScript>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsFakeScript value)
			{
				GS_IsFakeScript.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_IsFakeScript value)
			{
				GS_IsFakeScript.Deserialize(ref reader, ref value);
			}
		}

		static GS_IsFakeScript()
		{
			GS_IsFakeScript.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2110_default;
			__obf_state_2110_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_IsFakeScript[]>())
				{
					goto __obf_state_2110_1;
				}
				goto IL_009d;
			__obf_state_2110_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsFakeScript>)(new GS_IsFakeScriptFormatter()));
				goto IL_0055;
			__obf_state_2110_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2110_5;
				}
				return;
			__obf_state_2110_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_IsFakeScript>())
				{
					goto __obf_state_2110_0;
				}
				goto IL_0055;
			__obf_state_2110_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsFakeScript[]>)(new ArrayFormatter<GS_IsFakeScript>()));
				goto IL_009d;
			__obf_state_2110_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_009d:
				goto __obf_state_2110_4;
			IL_0055:
				goto __obf_state_2110_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsFakeScript? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_IsFakeScript? value)
		{
			int num = 18;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					value._UID = uID;
					goto IL_04db;
				case 10:
					value.nodeIndex = num2;
					return;
				case 52:
					num = ((b <= b2) ? 51 : 19);
					break;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_IsFakeScript)), ((b2)), ((b)));
					return;
				case 42:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_06cf;
				case 25:
					num = ((value == null) ? 26 : 15);
					break;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_0496;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03b9;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0496;
				case 5:
					value = new GS_IsFakeScript();
					num = ((!MemoryPackSerializer.release) ? 3 : 32);
					break;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_0496;
				case 30:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0142;
				case 32:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_04db;
				case 8:
					value._name = text2;
					goto IL_068f;
				case 4:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 52);
					break;
				case 17:
					value._grouptag = grouptag;
					goto IL_07ab;
				case 22:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 28:
					value._ID = iD;
					goto IL_08eb;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0496;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_0496;
				case 31:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0197;
				case 20:
					value._ID = iD;
					goto IL_0197;
				case 47:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_068f;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_0496;
				case 34:
					value._UID = uID;
					goto IL_02a8;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_02a8;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_06cf;
				case 6:
					value.nodeIndex = num2;
					return;
				case 51:
					num = ((value == null) ? 1 : 37);
					break;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0496;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 12;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 4;
					break;
				case 35:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_08eb;
				case 11:
					if (value == null)
					{
						goto IL_0436;
					}
					goto IL_06c3;
				case 15:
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
					goto IL_06c3;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0496;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_0496;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0496;
				case 24:
					value._grouptag = grouptag;
					goto IL_0166;
				case 39:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_078f;
				case 27:
					value._tag = text;
					goto IL_0509;
				case 49:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0509;
				case 33:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_02d0;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_02d0;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0496;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0496;
				case 54:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0496;
				case 23:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0166;
				case 50:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_07ab;
				case 12:
					value = null;
					return;
				case 45:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0436;
				case 36:
					value._name = text2;
					goto IL_0142;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0496;
				case 1:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_03b9;
				case 29:
					{
						value._tag = text;
						goto IL_078f;
					}
					IL_08eb:
					num = 42;
					break;
					IL_06cf:
					num = 22;
					break;
					IL_07ab:
					num = 39;
					break;
					IL_02d0:
					num = 54;
					break;
					IL_0509:
					num = 35;
					break;
					IL_078f:
					num = 31;
					break;
					IL_0166:
					num = 49;
					break;
					IL_068f:
					num = 23;
					break;
					IL_06c3:
					num = 45;
					break;
					IL_0436:
					num = 5;
					break;
					IL_0496:
					num = 11;
					break;
					IL_0142:
					num = 50;
					break;
					IL_04db:
					num = 47;
					break;
					IL_02a8:
					num = 30;
					break;
					IL_0197:
					num = 33;
					break;
					IL_03b9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 43);
						break;
					}
					goto IL_0496;
				}
			}
		}
	}
}
