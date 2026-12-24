namespace VGame.UniScript.Impl
{
	[Name("MainIdEqual", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断Owner队伍当前主战角色的ConfigId是否等于传入的id，是走True，否走False，同时输出布尔值Value。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_MainIdEqual : AGlobalScriptBase, IMemoryPackable<GS_MainIdEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_MainIdEqualFormatter : MemoryPackFormatter<GS_MainIdEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_MainIdEqual value)
			{
				GS_MainIdEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_MainIdEqual value)
			{
				GS_MainIdEqual.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> id;

		[NonSerialized]
		public FlowOutput outTrue;

		[NonSerialized]
		public FlowOutput outFalse;

		static GS_MainIdEqual()
		{
			GS_MainIdEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2116_default;
			__obf_state_2116_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_MainIdEqual[]>)(new ArrayFormatter<GS_MainIdEqual>()));
				goto IL_008a;
			__obf_state_2116_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_MainIdEqual[]>())
				{
					goto __obf_state_2116_2;
				}
				goto IL_008a;
			__obf_state_2116_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_MainIdEqual>)(new GS_MainIdEqualFormatter()));
				goto IL_00a6;
			__obf_state_2116_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2116_0;
				}
				return;
			__obf_state_2116_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2116_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_MainIdEqual>())
					{
						goto __obf_state_2116_5;
					}
					goto IL_00a6;
				}
			IL_008a:
				goto __obf_state_2116_1;
			IL_00a6:
				goto __obf_state_2116_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_MainIdEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_MainIdEqual? value)
		{
			int num = 35;
			byte b = default;
			string text = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_024b;
				case 36:
					value._tag = text;
					goto IL_0437;
				case 6:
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
					goto IL_07f6;
				case 34:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 13:
					value._grouptag = grouptag;
					goto IL_0467;
				case 27:
					value._name = text2;
					goto IL_065f;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 55;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 48;
					break;
				case 31:
					value = new GS_MainIdEqual();
					num = ((!MemoryPackSerializer.release) ? 40 : 23);
					break;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_066b;
				case 25:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_04f9;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_066b;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_066b;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_MainIdEqual)), ((b2)), ((b)));
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_066b;
				case 5:
					value._name = text2;
					goto IL_0473;
				case 23:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_045b;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_066b;
				case 4:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_02d3;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_066b;
				case 41:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_011d;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_066b;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_057c;
				case 9:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 40:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_05fd;
				case 48:
					b2 = (byte)num3;
					num = ((b != b2) ? 52 : 54);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_066b;
				case 44:
					value._UID = uID;
					goto IL_05fd;
				case 24:
					value._ID = iD;
					goto IL_024b;
				case 37:
					value._UID = uID;
					goto IL_045b;
				case 52:
					num = ((b <= b2) ? 47 : 32);
					break;
				case 29:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04f9;
				case 33:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0473;
				case 1:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0437;
				case 3:
					value._tag = text;
					goto IL_02d3;
				case 39:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0649;
				case 55:
					value = null;
					return;
				case 7:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_066b;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_066b;
				case 54:
					num = ((value != null) ? 6 : 49);
					break;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_066b;
				case 42:
					value._grouptag = grouptag;
					goto IL_011d;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0557;
				case 17:
					value._ID = iD;
					goto IL_0697;
				case 28:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0467;
				case 20:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_057c;
				case 15:
					value.nodeIndex = num2;
					return;
				case 47:
					num = ((value != null) ? 29 : 25);
					break;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_066b;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0649;
				case 26:
					if (value == null)
					{
						goto IL_0557;
					}
					goto IL_07f6;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_066b;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_066b;
				case 45:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0697;
				case 14:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_065f;
				case 11:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_02d3:
					num = 18;
					break;
					IL_07f6:
					num = 9;
					break;
					IL_0437:
					num = 45;
					break;
					IL_045b:
					num = 14;
					break;
					IL_0473:
					num = 28;
					break;
					IL_0697:
					num = 39;
					break;
					IL_0557:
					num = 31;
					break;
					IL_0649:
					num = 34;
					break;
					IL_04f9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 46);
						break;
					}
					goto IL_066b;
					IL_065f:
					num = 41;
					break;
					IL_0467:
					num = 1;
					break;
					IL_066b:
					num = 26;
					break;
					IL_05fd:
					num = 33;
					break;
					IL_057c:
					num = 7;
					break;
					IL_024b:
					num = 20;
					break;
					IL_011d:
					num = 4;
					break;
				}
			}
		}
	}
}
