namespace VGame.UniScript.Impl
{
	[Name("取上一个状态机状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner FSM的上一个叶子状态。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetPreviousFSMStateTag : ATargetScriptBase, IMemoryPackable<TS_GetPreviousFSMStateTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetPreviousFSMStateTagFormatter : MemoryPackFormatter<TS_GetPreviousFSMStateTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetPreviousFSMStateTag value)
			{
				TS_GetPreviousFSMStateTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetPreviousFSMStateTag value)
			{
				TS_GetPreviousFSMStateTag.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetPreviousFSMStateTag()
		{
			TS_GetPreviousFSMStateTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2234_default;
			__obf_state_2234_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2234_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetPreviousFSMStateTag>())
				{
					goto __obf_state_2234_3;
				}
				goto IL_0077;
			__obf_state_2234_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2234_4;
				}
				return;
			__obf_state_2234_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetPreviousFSMStateTag>)(new TS_GetPreviousFSMStateTagFormatter()));
				goto IL_0077;
			__obf_state_2234_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetPreviousFSMStateTag[]>)(new ArrayFormatter<TS_GetPreviousFSMStateTag>()));
				goto IL_006f;
			__obf_state_2234_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetPreviousFSMStateTag[]>())
					{
						goto __obf_state_2234_1;
					}
					goto IL_006f;
				}
			IL_006f:
				goto __obf_state_2234_5;
			IL_0077:
				goto __obf_state_2234_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetPreviousFSMStateTag? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetPreviousFSMStateTag? value)
		{
			int num = 37;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 41;
						break;
					}
					goto IL_01e6;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_0638;
				case 29:
					num = ((b2 <= b) ? 2 : 19);
					break;
				case 8:
					value._UID = uID;
					goto IL_07a7;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 35;
						break;
					}
					goto IL_01e6;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 55:
					value._tag = text2;
					goto IL_023e;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_013f;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_01e6;
				case 46:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 12;
						break;
					}
					goto IL_06ea;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 50;
						break;
					}
					goto IL_01e6;
				case 9:
					value.nodeIndex = num2;
					return;
				case 15:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_064e;
				case 31:
					num = ((value != null) ? 3 : 6);
					break;
				case 7:
					value._grouptag = grouptag;
					goto IL_014b;
				case 51:
					if (5 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_07b3;
				case 27:
					value._tag = text2;
					goto IL_0473;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0411;
				case 38:
					value._ID = iD;
					goto IL_07b3;
				case 12:
					value._UID = uID;
					goto IL_06ea;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 17;
						break;
					}
					goto IL_01e6;
				case 53:
					value._ID = iD;
					goto IL_05ac;
				case 11:
					if (7 <= b2)
					{
						num = 44;
						break;
					}
					return;
				case 45:
					if (3 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_08c2;
				case 2:
					num = ((value == null) ? 15 : 28);
					break;
				case 40:
					value = new TS_GetPreviousFSMStateTag();
					num = ((!MemoryPackSerializer.release) ? 46 : 33);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 0;
						break;
					}
					goto IL_01e6;
				case 48:
					if (7 <= b2)
					{
						num = 9;
						break;
					}
					return;
				case 47:
					if (3 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_014b;
				case 14:
					value._grouptag = grouptag;
					goto IL_08c2;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 7)
					{
					}
					goto IL_01e6;
				case 44:
					value.nodeIndex = num2;
					return;
				case 4:
					if (4 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0473;
				case 39:
					if (5 <= b2)
					{
						num = 53;
						break;
					}
					goto IL_05ac;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 16;
						break;
					}
					goto IL_01e6;
				case 30:
					value._name = text;
					goto IL_05a0;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01e6;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_01e6;
				case 10:
					if (6 <= b2)
					{
						num = 18;
						break;
					}
					goto IL_0638;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_064e;
				case 43:
					if (6 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_013f;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 5;
						break;
					}
					goto IL_01e6;
				case 42:
					if (2 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_05a0;
				case 21:
					b = (byte)num3;
					num = ((b2 != b) ? 29 : 31);
					break;
				case 3:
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
					goto IL_0127;
				case 24:
					if (value != null)
					{
						goto IL_0127;
					}
					goto IL_0411;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_01e6;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 22;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 21;
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 23;
						break;
					}
					goto IL_01e6;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 25;
						break;
					}
					goto IL_01e6;
				case 32:
					if (2 <= b2)
					{
						num = 54;
						break;
					}
					goto IL_03e9;
				case 34:
					if (4 <= b2)
					{
						num = 55;
						break;
					}
					goto IL_023e;
				case 22:
					value = null;
					return;
				case 33:
					if ((1) <= b2)
					{
						num = 8;
						break;
					}
					goto IL_07a7;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetPreviousFSMStateTag)), ((b)), ((b2)));
					return;
				case 54:
					{
						value._name = text;
						goto IL_03e9;
					}
					IL_03e9:
					num = 45;
					break;
					IL_0411:
					num = 40;
					break;
					IL_0473:
					num = 51;
					break;
					IL_07b3:
					num = 43;
					break;
					IL_014b:
					num = 4;
					break;
					IL_0127:
					num = 36;
					break;
					IL_0638:
					num = 48;
					break;
					IL_064e:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 20);
						break;
					}
					goto IL_01e6;
					IL_07a7:
					num = 32;
					break;
					IL_05a0:
					num = 47;
					break;
					IL_01e6:
					num = 24;
					break;
					IL_06ea:
					num = 42;
					break;
					IL_013f:
					num = 11;
					break;
					IL_08c2:
					num = 34;
					break;
					IL_05ac:
					num = 10;
					break;
					IL_023e:
					num = 39;
					break;
				}
			}
		}
	}
}
