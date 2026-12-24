namespace VGame.UniScript.Impl
{
	[Name("回复PP", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给recoverTarget所在队伍回复recoverValue点PP；recoverTarget未接则默认Owner。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RecoverPP : AGlobalScriptBase, IMemoryPackable<GS_RecoverPP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RecoverPPFormatter : MemoryPackFormatter<GS_RecoverPP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RecoverPP value)
			{
				GS_RecoverPP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RecoverPP value)
			{
				GS_RecoverPP.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> recoverTarget;

		[NonSerialized]
		public ValueInput<FP> recoverValue;

		[NonSerialized]
		public FlowOutput output;

		static GS_RecoverPP()
		{
			GS_RecoverPP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2140_default;
			__obf_state_2140_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RecoverPP>())
				{
					goto __obf_state_2140_5;
				}
				goto IL_007c;
			__obf_state_2140_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2140_4;
				}
				return;
			__obf_state_2140_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RecoverPP>)(new GS_RecoverPPFormatter()));
				goto IL_007c;
			__obf_state_2140_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2140_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RecoverPP[]>)(new ArrayFormatter<GS_RecoverPP>()));
				goto IL_0063;
			__obf_state_2140_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_RecoverPP[]>())
					{
						goto __obf_state_2140_2;
					}
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_2140_0;
			IL_007c:
				goto __obf_state_2140_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RecoverPP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RecoverPP? value)
		{
			int num = 46;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_033b;
				case 9:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0735;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 15;
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_033b;
				case 12:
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
					_ = 7;
					goto IL_033b;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RecoverPP)), ((b2)), ((b)));
					return;
				case 55:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_08b6;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_033b;
				case 51:
					value._tag = text2;
					goto IL_0936;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 48 : 10);
					break;
				case 48:
					num = ((b > b2) ? 35 : 53);
					break;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_0135;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_05d1;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_033b;
				case 43:
					if (value != null)
					{
						goto IL_05b5;
					}
					goto IL_08aa;
				case 2:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_05d1;
				case 45:
					value._tag = text2;
					goto IL_0553;
				case 54:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_020b;
				case 1:
					value.nodeIndex = num2;
					return;
				case 47:
					value._UID = uID;
					goto IL_08b6;
				case 34:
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
					goto IL_05b5;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_033b;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_033b;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0936;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_033b;
				case 39:
					value._ID = iD;
					goto IL_07b5;
				case 11:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_010c;
				case 30:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0624;
				case 53:
					num = ((value == null) ? 17 : 54);
					break;
				case 50:
					value._grouptag = grouptag;
					goto IL_010c;
				case 44:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_050d;
				case 5:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 33:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0355;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_033b;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_033b;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_033b;
				case 10:
					num = ((value == null) ? 3 : 34);
					break;
				case 14:
					value.nodeIndex = num2;
					return;
				case 42:
					value._grouptag = grouptag;
					goto IL_0624;
				case 17:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_020b;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_033b;
				case 0:
					value._UID = uID;
					goto IL_0735;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_033b;
				case 27:
					value._ID = iD;
					goto IL_0355;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_033b;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08aa;
				case 40:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0135;
				case 52:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_07b5;
				case 38:
					value._name = text;
					goto IL_050d;
				case 24:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_090e;
				case 26:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0553;
				case 29:
					value = new GS_RecoverPP();
					num = ((!MemoryPackSerializer.release) ? 9 : 55);
					break;
				case 16:
					value._name = text;
					goto IL_090e;
				case 20:
					{
						value = null;
						return;
					}
					IL_0553:
					num = 33;
					break;
					IL_090e:
					num = 30;
					break;
					IL_05b5:
					num = 12;
					break;
					IL_08aa:
					num = 29;
					break;
					IL_05d1:
					num = 5;
					break;
					IL_0135:
					num = 18;
					break;
					IL_0735:
					num = 24;
					break;
					IL_0355:
					num = 40;
					break;
					IL_050d:
					num = 11;
					break;
					IL_033b:
					num = 43;
					break;
					IL_0624:
					num = 21;
					break;
					IL_0936:
					num = 52;
					break;
					IL_010c:
					num = 26;
					break;
					IL_07b5:
					num = 2;
					break;
					IL_020b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 25);
						break;
					}
					goto IL_033b;
					IL_08b6:
					num = 44;
					break;
				}
			}
		}
	}
}
