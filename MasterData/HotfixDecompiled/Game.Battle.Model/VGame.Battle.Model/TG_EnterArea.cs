namespace VGame.Battle.Model
{
	[Name("区域触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_EnterArea : EventNode, IMemoryPackable<TG_EnterArea>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_EnterAreaFormatter : MemoryPackFormatter<TG_EnterArea>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_EnterArea value)
			{
				TG_EnterArea.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_EnterArea value)
			{
				TG_EnterArea.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("circle")]
		[MemoryPackOrder(0)]
		public CircleObject circle = new CircleObject((FP)(ExprUtility.Multiply((-1691519837), (0))), (FP)(0), (FP)(0), (FP)(0));

		public FlowOutput exec;

		static TG_EnterArea()
		{
			TG_EnterArea.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2455_default;
			__obf_state_2455_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2455_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_EnterArea>())
				{
					goto __obf_state_2455_5;
				}
				goto IL_0026;
			__obf_state_2455_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_EnterArea>)(new TG_EnterAreaFormatter()));
				goto IL_0026;
			__obf_state_2455_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_EnterArea[]>())
				{
					goto __obf_state_2455_2;
				}
				goto IL_0066;
			__obf_state_2455_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2455_0;
				}
				return;
			__obf_state_2455_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_EnterArea[]>)(new ArrayFormatter<TG_EnterArea>()));
					goto IL_0066;
				}
			IL_0026:
				goto __obf_state_2455_4;
			IL_0066:
				goto __obf_state_2455_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_EnterArea? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value.circle);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_EnterArea? value)
		{
			int num = 43;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			CircleObject circleObject = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0a32;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0617;
				case 56:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0775;
				case 60:
					num = ((b > b2) ? 61 : 16);
					break;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_01d7;
				case 38:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_01d7;
				case 14:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					circleObject = null;
					num3 = 0;
					goto IL_051d;
				case 17:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0a19;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_0617;
				case 25:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_06e2;
				case 57:
					value._ID = iD;
					goto IL_0295;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0617;
				case 54:
					value.nodeIndex = num3;
					return;
				case 3:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_07f9;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0617;
				case 30:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_055d;
				case 27:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0867;
				case 41:
					value._grouptag = grouptag;
					goto IL_06e2;
				case 9:
					value._tag = text;
					goto IL_0775;
				case 29:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_082b;
				case 10:
					num = ((value != null) ? 5 : 33);
					break;
				case 40:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_02be;
				case 20:
					value._UID = uID;
					goto IL_07f9;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0617;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					circleObject = value.circle;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref circleObject);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0585;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_0617;
				case 58:
					b2 = (byte)num2;
					num = ((b != b2) ? 60 : 10);
					break;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0617;
				case 42:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 39:
					value._name = text2;
					goto IL_02ca;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0617;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0867;
				case 21:
					value = null;
					return;
				case 51:
					if (value != null)
					{
						goto IL_0585;
					}
					goto IL_05b5;
				case 48:
					value.nodeIndex = num3;
					return;
				case 59:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_02ca;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_0617;
				case 16:
					num = ((value == null) ? 14 : 37);
					break;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					circleObject = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CircleObject>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_05b5;
				case 24:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.circle = circleObject;
					value.nodeIndex = num3;
					return;
				case 50:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_09b0;
				case 0:
					value._UID = uID;
					goto IL_02be;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref circleObject);
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_0617;
				case 13:
					value.circle = circleObject;
					goto IL_0a32;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 32;
						break;
					}
					goto IL_0617;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0617;
				case 61:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_EnterArea)), ((b2)), ((b)));
					return;
				case 35:
					value._tag = text;
					goto IL_082b;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref circleObject);
					if (b != 7)
					{
						num = 7;
						break;
					}
					goto IL_0617;
				case 18:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_01ae;
				case 26:
					value = new TG_EnterArea();
					num = (MemoryPackSerializer.release ? 40 : 3);
					break;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0617;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					circleObject = value.circle;
					num3 = value.nodeIndex;
					goto IL_051d;
				case 46:
					value._name = text2;
					goto IL_055d;
				case 4:
					value.circle = circleObject;
					goto IL_0a19;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0617;
				case 12:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_0617;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 21;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 58;
					break;
				case 6:
					value._ID = iD;
					goto IL_09b0;
				case 52:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0295;
				case 55:
					{
						value._grouptag = grouptag;
						goto IL_01ae;
					}
					IL_0775:
					num = 52;
					break;
					IL_082b:
					num = 50;
					break;
					IL_0867:
					num = 17;
					break;
					IL_055d:
					num = 18;
					break;
					IL_01ae:
					num = 29;
					break;
					IL_01d7:
					num = 22;
					break;
					IL_07f9:
					num = 59;
					break;
					IL_09b0:
					num = 27;
					break;
					IL_0295:
					num = 38;
					break;
					IL_06e2:
					num = 56;
					break;
					IL_05b5:
					num = 26;
					break;
					IL_02ca:
					num = 25;
					break;
					IL_0a32:
					num = 12;
					break;
					IL_0617:
					num = 51;
					break;
					IL_0a19:
					num = 42;
					break;
					IL_0585:
					num = 24;
					break;
					IL_051d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 2);
						break;
					}
					goto IL_0617;
					IL_02be:
					num = 30;
					break;
				}
			}
		}
	}
}
