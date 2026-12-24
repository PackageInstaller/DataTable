namespace VGame.Battle.Model
{
	[Name("计时触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_Timer : EventNode, IMemoryPackable<TG_Timer>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_TimerFormatter : MemoryPackFormatter<TG_Timer>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_Timer value)
			{
				TG_Timer.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_Timer value)
			{
				TG_Timer.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("it")]
		[MemoryPackOrder(0)]
		public int intervalTime = ExprUtility.Add((-2060908889), (2060908989));

		[NonSerialized]
		public FlowOutput exec;

		static TG_Timer()
		{
			TG_Timer.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2459_default;
			__obf_state_2459_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_Timer>)(new TG_TimerFormatter()));
				goto IL_0063;
			__obf_state_2459_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_Timer>())
				{
					goto __obf_state_2459_2;
				}
				goto IL_0063;
			__obf_state_2459_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_Timer[]>())
				{
					goto __obf_state_2459_5;
				}
				goto IL_002e;
			__obf_state_2459_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2459_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2459_4;
				}
				return;
			__obf_state_2459_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_Timer[]>)(new ArrayFormatter<TG_Timer>()));
					goto IL_002e;
				}
			IL_0063:
				goto __obf_state_2459_3;
			IL_002e:
				goto __obf_state_2459_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_Timer? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.intervalTime, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_Timer? value)
		{
			int num = 43;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b = default;
			int num4 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.intervalTime;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_02c6;
				case 5:
					value = new TG_Timer();
					num = ((!MemoryPackSerializer.release) ? 8 : 10);
					break;
				case 61:
					value._grouptag = grouptag;
					goto IL_02ae;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0590;
				case 20:
					num = ((value == null) ? 28 : 29);
					break;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0590;
				case 9:
					value._grouptag = grouptag;
					goto IL_061e;
				case 0:
					value._name = text2;
					goto IL_0a4f;
				case 18:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_05f0;
				case 54:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num4 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 25;
					}
					else
					{
						num = 54;
					}
					break;
				case 34:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_02ae;
				case 55:
					num = ((value == null) ? 27 : 47);
					break;
				case 8:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0955;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0590;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0590;
				case 38:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 19:
					value._tag = text;
					goto IL_05f0;
				case 42:
					if (value != null)
					{
						goto IL_02c6;
					}
					goto IL_08c0;
				case 40:
					value._tag = text;
					goto IL_0123;
				case 29:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.intervalTime;
					num3 = value.nodeIndex;
					goto IL_08d8;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_0373;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_0590;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0590;
				case 59:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 23:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_096d;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_Timer)), ((b2)), ((b)));
					return;
				case 56:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0373;
				case 28:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					num3 = 0;
					goto IL_08d8;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0590;
				case 17:
					num = ((b <= b2) ? 20 : 4);
					break;
				case 60:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0123;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_0590;
				case 7:
					value._ID = iD;
					goto IL_093d;
				case 46:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_07c7;
				case 3:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_08e3;
				case 50:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0a4f;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out num2, out num3);
					goto IL_08c0;
				case 49:
					value.intervalTime = num2;
					goto IL_08e3;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_0590;
				case 39:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_093d;
				case 22:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0759;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_0590;
				case 24:
					value._name = text2;
					goto IL_096d;
				case 51:
					value.nodeIndex = num3;
					return;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0590;
				case 1:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_010b;
				case 35:
					value._inputPortValues = inputPortValues;
					goto IL_0759;
				case 13:
					value._UID = uID;
					goto IL_0955;
				case 44:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.intervalTime = num2;
					value.nodeIndex = num3;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_0590;
				case 57:
					value._ID = iD;
					goto IL_07c7;
				case 25:
					b2 = (byte)num4;
					num = ((b == b2) ? 55 : 17);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0590;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0590;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0a0a;
				case 31:
					value.nodeIndex = num3;
					return;
				case 26:
					value.intervalTime = num2;
					goto IL_010b;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_0590;
				case 48:
					value._UID = uID;
					goto IL_0a0a;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0590;
				case 33:
					{
						if (3 <= b)
						{
							num = 9;
							break;
						}
						goto IL_061e;
					}
					IL_05f0:
					num = 39;
					break;
					IL_0123:
					num = 46;
					break;
					IL_0a0a:
					num = 23;
					break;
					IL_08c0:
					num = 5;
					break;
					IL_0a4f:
					num = 33;
					break;
					IL_010b:
					num = 59;
					break;
					IL_0759:
					num = 3;
					break;
					IL_061e:
					num = 60;
					break;
					IL_0955:
					num = 50;
					break;
					IL_08e3:
					num = 38;
					break;
					IL_07c7:
					num = 56;
					break;
					IL_093d:
					num = 22;
					break;
					IL_0590:
					num = 42;
					break;
					IL_096d:
					num = 34;
					break;
					IL_02c6:
					num = 44;
					break;
					IL_0373:
					num = 1;
					break;
					IL_08d8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 11);
						break;
					}
					goto IL_0590;
					IL_02ae:
					num = 18;
					break;
				}
			}
		}
	}
}
