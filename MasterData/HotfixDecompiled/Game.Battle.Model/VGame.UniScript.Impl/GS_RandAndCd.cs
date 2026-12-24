namespace VGame.UniScript.Impl
{
	[Name("Rand&Cd", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("被动技能触发闸：checkCd开启时先看技能CD是否可用；再按randNum做随机判定；两者通过后消耗一次技能CD并走Success。同时监听双方AP消耗为技能自动充能。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RandAndCd : AGlobalScriptBase, IMemoryPackable<GS_RandAndCd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RandAndCdFormatter : MemoryPackFormatter<GS_RandAndCd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RandAndCd value)
			{
				GS_RandAndCd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RandAndCd value)
			{
				GS_RandAndCd.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<FP> randNum;

		[NonSerialized]
		public ValueInput<bool> checkCd;

		[NonSerialized]
		public FlowOutput success;

		static GS_RandAndCd()
		{
			GS_RandAndCd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2137_default;
			__obf_state_2137_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RandAndCd[]>)(new ArrayFormatter<GS_RandAndCd>()));
				goto IL_00b1;
			__obf_state_2137_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RandAndCd>())
				{
					goto __obf_state_2137_2;
				}
				goto IL_0037;
			__obf_state_2137_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RandAndCd>)(new GS_RandAndCdFormatter()));
				goto IL_0037;
			__obf_state_2137_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2137_0;
				}
				return;
			__obf_state_2137_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RandAndCd[]>())
				{
					goto __obf_state_2137_4;
				}
				goto IL_00b1;
			__obf_state_2137_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0037:
				goto __obf_state_2137_1;
			IL_00b1:
				goto __obf_state_2137_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RandAndCd? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RandAndCd? value)
		{
			int num = 48;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 31:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_07fd;
				case 14:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_00f3;
				case 20:
					value._grouptag = grouptag;
					goto IL_0227;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RandAndCd)), ((b2)), ((b)));
					return;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_051a;
				case 44:
					value._name = text;
					goto IL_0526;
				case 28:
					b2 = (byte)num3;
					num = ((b != b2) ? 29 : 1);
					break;
				case 15:
					if (value != null)
					{
						goto IL_030a;
					}
					goto IL_051a;
				case 25:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_01b6;
				case 45:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 35:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0526;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_054f;
				case 26:
					value.nodeIndex = num2;
					return;
				case 37:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0704;
				case 21:
					value._tag = text2;
					goto IL_038d;
				case 18:
					value._tag = text2;
					goto IL_023f;
				case 22:
					value.nodeIndex = num2;
					return;
				case 33:
					value._UID = uID;
					goto IL_01ed;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_01b6;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_01b6;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 40;
						break;
					}
					goto IL_01b6;
				case 17:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0227;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01b6;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_01b6;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_01b6;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_01b6;
				case 38:
					value = null;
					return;
				case 13:
					value._grouptag = grouptag;
					goto IL_00f3;
				case 3:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_038d;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_054f;
				case 7:
					num = ((value == null) ? 41 : 51);
					break;
				case 46:
					value._name = text;
					goto IL_0610;
				case 29:
					num = ((b <= b2) ? 7 : 24);
					break;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_01b6;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_01e1;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_01b6;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_04bd;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_07fd;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_01b6;
				case 32:
					value._ID = iD;
					goto IL_0543;
				case 54:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 8:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0610;
				case 6:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_01ed;
				case 52:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_023f;
				case 2:
					value = new GS_RandAndCd();
					num = (MemoryPackSerializer.release ? 6 : 23);
					break;
				case 27:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0543;
				case 30:
					value._UID = uID;
					goto IL_04bd;
				case 36:
					value._ID = iD;
					goto IL_0704;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 28;
					}
					else
					{
						num = 38;
					}
					break;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_01b6;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_01b6;
				case 11:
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
					goto IL_030a;
				case 1:
					num = ((value != null) ? 11 : 10);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_01b6;
				case 47:
					{
						if (6 <= b)
						{
							num = 16;
							break;
						}
						goto IL_01e1;
					}
					IL_0526:
					num = 17;
					break;
					IL_01ed:
					num = 8;
					break;
					IL_023f:
					num = 37;
					break;
					IL_038d:
					num = 27;
					break;
					IL_0704:
					num = 31;
					break;
					IL_054f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 55);
						break;
					}
					goto IL_01b6;
					IL_051a:
					num = 2;
					break;
					IL_0543:
					num = 47;
					break;
					IL_0227:
					num = 52;
					break;
					IL_04bd:
					num = 35;
					break;
					IL_01e1:
					num = 45;
					break;
					IL_07fd:
					num = 54;
					break;
					IL_0610:
					num = 14;
					break;
					IL_01b6:
					num = 15;
					break;
					IL_030a:
					num = 25;
					break;
					IL_00f3:
					num = 3;
					break;
				}
			}
		}
	}
}
