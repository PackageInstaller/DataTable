namespace VGame.Battle.Model
{
	[Name("延迟触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_Delay : EventNode, IMemoryPackable<TG_Delay>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_DelayFormatter : MemoryPackFormatter<TG_Delay>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_Delay value)
			{
				TG_Delay.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_Delay value)
			{
				TG_Delay.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("time")]
		[MemoryPackOrder(0)]
		public int delayTime;

		public FlowOutput exec;

		static TG_Delay()
		{
			TG_Delay.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2454_default;
			__obf_state_2454_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2454_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_Delay[]>)(new ArrayFormatter<TG_Delay>()));
				goto IL_0072;
			__obf_state_2454_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_Delay[]>())
				{
					goto __obf_state_2454_1;
				}
				goto IL_0072;
			__obf_state_2454_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2454_4;
				}
				return;
			__obf_state_2454_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_Delay>)(new TG_DelayFormatter()));
				goto IL_008d;
			__obf_state_2454_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_Delay>())
					{
						goto __obf_state_2454_5;
					}
					goto IL_008d;
				}
			IL_008d:
				goto __obf_state_2454_0;
			IL_0072:
				goto __obf_state_2454_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_Delay? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.delayTime, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_Delay? value)
		{
			int num = 38;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_039d;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_098c;
				case 3:
					value._UID = uID;
					goto IL_0a2e;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_098c;
				case 59:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.delayTime;
					num3 = value.nodeIndex;
					goto IL_05a8;
				case 13:
					num = ((b <= b2) ? 14 : 9);
					break;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_098c;
				case 34:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_020f;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_0555;
				case 39:
					value._ID = iD;
					goto IL_0310;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 54;
						break;
					}
					goto IL_098c;
				case 15:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.delayTime = num2;
					value.nodeIndex = num3;
					return;
				case 4:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 61:
					value._grouptag = grouptag;
					goto IL_0914;
				case 47:
					value._tag = text2;
					goto IL_04a4;
				case 41:
					value._ID = iD;
					goto IL_039d;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_098c;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_098c;
				case 22:
					b2 = (byte)num4;
					num = ((b == b2) ? 16 : 13);
					break;
				case 7:
					value._grouptag = grouptag;
					goto IL_0442;
				case 29:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0442;
				case 16:
					num = ((value == null) ? 12 : 51);
					break;
				case 32:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0946;
				case 0:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_05b3;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 58;
						break;
					}
					num4 = (MemoryPackSerializer.release ? 8 : 8);
					num = 22;
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_098c;
				case 25:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_08ec;
				case 31:
					value._tag = text2;
					goto IL_014c;
				case 42:
					value._name = text;
					goto IL_08ec;
				case 6:
					value._name = text;
					goto IL_020f;
				case 43:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_04a4;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_098c;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out num2, out num3);
					goto IL_0a3a;
				case 57:
					value.nodeIndex = num3;
					return;
				case 53:
					if (value != null)
					{
						goto IL_0250;
					}
					goto IL_0a3a;
				case 17:
					value = new TG_Delay();
					num = (MemoryPackSerializer.release ? 32 : 19);
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0a2e;
				case 60:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0310;
				case 50:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0244;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.delayTime;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0250;
				case 1:
					value.delayTime = num2;
					goto IL_0244;
				case 2:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0555;
				case 37:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0914;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_098c;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_Delay)), ((b2)), ((b)));
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_098c;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_05b3;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_098c;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_098c;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_098c;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_098c;
				case 40:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 14:
					num = ((value == null) ? 11 : 59);
					break;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_098c;
				case 58:
					value = null;
					return;
				case 26:
					value.delayTime = num2;
					goto IL_06f4;
				case 28:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_06f4;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_098c;
				case 48:
					value._UID = uID;
					goto IL_0946;
				case 45:
					value.nodeIndex = num3;
					return;
				case 24:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_014c;
				case 11:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = 0;
						inputPortValues = null;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						num3 = 0;
						goto IL_05a8;
					}
					IL_06f4:
					num = 4;
					break;
					IL_0442:
					num = 43;
					break;
					IL_0a2e:
					num = 34;
					break;
					IL_05a8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 35);
						break;
					}
					goto IL_098c;
					IL_04a4:
					num = 49;
					break;
					IL_0244:
					num = 40;
					break;
					IL_0914:
					num = 24;
					break;
					IL_039d:
					num = 2;
					break;
					IL_0250:
					num = 15;
					break;
					IL_0a3a:
					num = 17;
					break;
					IL_098c:
					num = 53;
					break;
					IL_014c:
					num = 60;
					break;
					IL_08ec:
					num = 29;
					break;
					IL_0310:
					num = 0;
					break;
					IL_0555:
					num = 28;
					break;
					IL_020f:
					num = 37;
					break;
					IL_05b3:
					num = 50;
					break;
					IL_0946:
					num = 25;
					break;
				}
			}
		}
	}
}
