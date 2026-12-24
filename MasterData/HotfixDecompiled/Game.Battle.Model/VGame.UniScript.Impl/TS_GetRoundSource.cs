namespace VGame.UniScript.Impl
{
	[Name("爆点得分", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner所在队伍当前的爆点分数，输出己方分数和敌方分数。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetRoundSource : ATargetScriptBase, IMemoryPackable<TS_GetRoundSource>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetRoundSourceFormatter : MemoryPackFormatter<TS_GetRoundSource>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetRoundSource value)
			{
				TS_GetRoundSource.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetRoundSource value)
			{
				TS_GetRoundSource.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetRoundSource()
		{
			TS_GetRoundSource.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2235_default;
			__obf_state_2235_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2235_5;
				}
				return;
			__obf_state_2235_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetRoundSource[]>)(new ArrayFormatter<TS_GetRoundSource>()));
				goto IL_0069;
			__obf_state_2235_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetRoundSource>)(new TS_GetRoundSourceFormatter()));
				goto IL_0061;
			__obf_state_2235_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetRoundSource>())
				{
					goto __obf_state_2235_2;
				}
				goto IL_0061;
			__obf_state_2235_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2235_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetRoundSource[]>())
					{
						goto __obf_state_2235_1;
					}
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_2235_3;
			IL_0061:
				goto __obf_state_2235_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetRoundSource? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetRoundSource? value)
		{
			int num = 24;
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
				case 41:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0772;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_00f3;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_00f3;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04a9;
				case 22:
					value._UID = uID;
					goto IL_0173;
				case 4:
					value._UID = uID;
					goto IL_057a;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_00f3;
				case 37:
					value._ID = iD;
					goto IL_05de;
				case 31:
					num = ((b > b2) ? 17 : 52);
					break;
				case 3:
					num = ((value == null) ? 6 : 5);
					break;
				case 9:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_024f;
				case 39:
					value = new TS_GetRoundSource();
					num = (MemoryPackSerializer.release ? 0 : 55);
					break;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_00f3;
				case 54:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_062d;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetRoundSource)), ((b2)), ((b)));
					return;
				case 55:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_057a;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_00f3;
				case 50:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_04a9;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_00f3;
				case 51:
					value._name = text;
					goto IL_024f;
				case 32:
					value.nodeIndex = num2;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_00f3;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_00f3;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_00f3;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_00f3;
				case 11:
					if (value != null)
					{
						goto IL_0645;
					}
					goto IL_084c;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_00f3;
				case 21:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_04dd;
				case 10:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05de;
				case 53:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 44:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_086f;
				case 23:
					value._tag = text2;
					goto IL_053a;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_00ff;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_00f3;
				case 7:
					value._name = text;
					goto IL_0167;
				case 18:
					value._grouptag = grouptag;
					goto IL_062d;
				case 13:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_00ff;
				case 42:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 27:
					value._inputPortValues = inputPortValues;
					goto IL_086f;
				case 5:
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
					goto IL_0645;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_053a;
				case 47:
					value._ID = iD;
					goto IL_0772;
				case 29:
					value._grouptag = grouptag;
					goto IL_04dd;
				case 1:
					b2 = (byte)num3;
					num = ((b != b2) ? 31 : 3);
					break;
				case 2:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0167;
				case 52:
					num = ((value == null) ? 50 : 48);
					break;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_00f3;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_00f3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 1;
					}
					else
					{
						num = 45;
					}
					break;
				case 49:
					value._tag = text2;
					goto IL_04e9;
				case 36:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_04e9;
				case 14:
					value.nodeIndex = num2;
					return;
				case 45:
					value = null;
					return;
				case 0:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0173;
				case 6:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						goto IL_084c;
					}
					IL_04e9:
					num = 10;
					break;
					IL_057a:
					num = 2;
					break;
					IL_062d:
					num = 33;
					break;
					IL_0173:
					num = 9;
					break;
					IL_04a9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 19);
						break;
					}
					goto IL_00f3;
					IL_024f:
					num = 21;
					break;
					IL_0167:
					num = 54;
					break;
					IL_00ff:
					num = 42;
					break;
					IL_053a:
					num = 41;
					break;
					IL_086f:
					num = 53;
					break;
					IL_0772:
					num = 13;
					break;
					IL_00f3:
					num = 11;
					break;
					IL_04dd:
					num = 36;
					break;
					IL_0645:
					num = 38;
					break;
					IL_084c:
					num = 39;
					break;
					IL_05de:
					num = 44;
					break;
				}
			}
		}
	}
}
