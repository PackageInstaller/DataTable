namespace VGame.UniScript.Impl
{
	[Name("增加爆点分数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner队伍增加num点爆点分数。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_AddRoundSource : ATargetScriptBase, IMemoryPackable<TS_AddRoundSource>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_AddRoundSourceFormatter : MemoryPackFormatter<TS_AddRoundSource>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddRoundSource value)
			{
				TS_AddRoundSource.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_AddRoundSource value)
			{
				TS_AddRoundSource.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> num;

		[NonSerialized]
		public FlowOutput output;

		static TS_AddRoundSource()
		{
			TS_AddRoundSource.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2211_default;
			__obf_state_2211_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddRoundSource>)(new TS_AddRoundSourceFormatter()));
				goto IL_0084;
			__obf_state_2211_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2211_2;
				}
				return;
			__obf_state_2211_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddRoundSource[]>)(new ArrayFormatter<TS_AddRoundSource>()));
				goto IL_0055;
			__obf_state_2211_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_AddRoundSource[]>())
				{
					goto __obf_state_2211_3;
				}
				goto IL_0055;
			__obf_state_2211_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2211_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_AddRoundSource>())
					{
						goto __obf_state_2211_1;
					}
					goto IL_0084;
				}
			IL_0084:
				goto __obf_state_2211_0;
			IL_0055:
				goto __obf_state_2211_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddRoundSource? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_AddRoundSource? value)
		{
			int num = 49;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0134;
				case 5:
					num = ((b <= b2) ? 17 : 10);
					break;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0251;
				case 28:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_02bd;
				case 27:
					value._name = text2;
					goto IL_027f;
				case 25:
					value._name = text2;
					goto IL_02bd;
				case 24:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06e5;
				case 39:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 17:
					num = ((value == null) ? 8 : 29);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_05af;
				case 21:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_083a;
				case 40:
					value = new TS_AddRoundSource();
					num = ((!MemoryPackSerializer.release) ? 38 : 50);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_05af;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_05af;
				case 19:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02b1;
				case 12:
					value._grouptag = grouptag;
					goto IL_06e5;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_05af;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_04f8;
				case 7:
					value._UID = uID;
					goto IL_0371;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_05af;
				case 55:
					value._UID = uID;
					goto IL_066a;
				case 11:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0359;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 13;
					break;
				case 52:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0365;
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
					goto IL_02a5;
				case 26:
					value._tag = text;
					goto IL_0359;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 33;
						break;
					}
					goto IL_05af;
				case 30:
					value = null;
					return;
				case 46:
					num = ((value != null) ? 15 : 42);
					break;
				case 31:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 45:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0882;
				case 47:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_027f;
				case 13:
					b2 = (byte)num3;
					num = ((b != b2) ? 5 : 46);
					break;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_05af;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_05af;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 53;
						break;
					}
					goto IL_05af;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_AddRoundSource)), ((b2)), ((b)));
					return;
				case 38:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_066a;
				case 0:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0251;
				case 14:
					value.nodeIndex = num2;
					return;
				case 1:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_05af;
				case 44:
					value.nodeIndex = num2;
					return;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_05af;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_05af;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_05af;
				case 23:
					value._ID = iD;
					goto IL_0365;
				case 22:
					value._grouptag = grouptag;
					goto IL_02b1;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0371;
				case 2:
					value._ID = iD;
					goto IL_0882;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_05af;
				case 29:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0134;
				case 9:
					if (value == null)
					{
						goto IL_021d;
					}
					goto IL_02a5;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_021d;
				case 35:
					value._tag = text;
					goto IL_04f8;
				case 41:
					{
						value._inputPortValues = inputPortValues;
						goto IL_083a;
					}
					IL_021d:
					num = 40;
					break;
					IL_04f8:
					num = 45;
					break;
					IL_027f:
					num = 19;
					break;
					IL_02b1:
					num = 4;
					break;
					IL_02bd:
					num = 24;
					break;
					IL_0882:
					num = 21;
					break;
					IL_083a:
					num = 31;
					break;
					IL_02a5:
					num = 39;
					break;
					IL_0251:
					num = 1;
					break;
					IL_0365:
					num = 0;
					break;
					IL_0134:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 34);
						break;
					}
					goto IL_05af;
					IL_05af:
					num = 9;
					break;
					IL_0359:
					num = 52;
					break;
					IL_066a:
					num = 28;
					break;
					IL_06e5:
					num = 11;
					break;
					IL_0371:
					num = 47;
					break;
				}
			}
		}
	}
}
