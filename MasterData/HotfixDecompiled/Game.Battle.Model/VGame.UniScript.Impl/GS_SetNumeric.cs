namespace VGame.UniScript.Impl
{
	[Name("设置Numeric", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把target的指定数值(numeric)直接设置为amount（覆盖式赋值，非增减）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SetNumeric : AGlobalScriptBase, IMemoryPackable<GS_SetNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SetNumericFormatter : MemoryPackFormatter<GS_SetNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetNumeric value)
			{
				GS_SetNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SetNumeric value)
			{
				GS_SetNumeric.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.numeric.ENumericId> numeric;

		public ValueInput<FP> amount;

		public ValueInput<Unit> target;

		[NonSerialized]
		public FlowOutput output;

		static GS_SetNumeric()
		{
			GS_SetNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2153_default;
			__obf_state_2153_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2153_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetNumeric>)(new GS_SetNumericFormatter()));
				goto IL_003a;
			__obf_state_2153_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetNumeric[]>())
				{
					goto __obf_state_2153_4;
				}
				goto IL_009b;
			__obf_state_2153_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetNumeric>())
				{
					goto __obf_state_2153_3;
				}
				goto IL_003a;
			__obf_state_2153_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetNumeric[]>)(new ArrayFormatter<GS_SetNumeric>()));
				goto IL_009b;
			__obf_state_2153_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2153_0;
					}
					return;
				}
			IL_003a:
				goto __obf_state_2153_5;
			IL_009b:
				goto __obf_state_2153_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SetNumeric? value)
		{
			int num = 5;
			byte b2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 50:
					value._name = text;
					goto IL_01d5;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SetNumeric)), ((b2)), ((b)));
					return;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_040d;
				case 47:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04de;
				case 31:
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
					goto IL_038e;
				case 20:
					value._name = text;
					goto IL_0130;
				case 48:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_061a;
				case 53:
					num = ((value == null) ? 34 : 31);
					break;
				case 2:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0836;
				case 18:
					value.nodeIndex = num2;
					return;
				case 14:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_01d5;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_072d;
				case 27:
					value._tag = text2;
					goto IL_0626;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 10;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 35;
					break;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_061a;
				case 38:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_040d;
				case 39:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_061a;
				case 3:
					value._ID = iD;
					goto IL_0118;
				case 40:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0491;
				case 43:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0205;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_061a;
				case 0:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_088c;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_061a;
				case 23:
					num = ((b <= b2) ? 4 : 25);
					break;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0475;
				case 15:
					value.nodeIndex = num2;
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_061a;
				case 30:
					value._tag = text2;
					goto IL_088c;
				case 12:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 21:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_072d;
				case 17:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_053d;
				case 7:
					value._grouptag = grouptag;
					goto IL_053d;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_04de;
				case 44:
					value._UID = uID;
					goto IL_0836;
				case 22:
					value = new GS_SetNumeric();
					num = ((!MemoryPackSerializer.release) ? 2 : 51);
					break;
				case 35:
					b2 = (byte)num3;
					num = ((b == b2) ? 53 : 23);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_061a;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_061a;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_061a;
				case 42:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0130;
				case 41:
					if (value != null)
					{
						goto IL_038e;
					}
					goto IL_0475;
				case 46:
					value._ID = iD;
					goto IL_0205;
				case 4:
					num = ((value != null) ? 37 : 38);
					break;
				case 52:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0626;
				case 36:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0118;
				case 11:
					value._UID = uID;
					goto IL_03b6;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_061a;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_061a;
				case 10:
					value = null;
					return;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_061a;
				case 51:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_03b6;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_061a;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_061a;
				case 9:
					{
						value._grouptag = grouptag;
						goto IL_0491;
					}
					IL_03b6:
					num = 42;
					break;
					IL_0130:
					num = 17;
					break;
					IL_038e:
					num = 48;
					break;
					IL_061a:
					num = 41;
					break;
					IL_04de:
					num = 39;
					break;
					IL_0626:
					num = 43;
					break;
					IL_072d:
					num = 12;
					break;
					IL_053d:
					num = 0;
					break;
					IL_040d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 54);
						break;
					}
					goto IL_061a;
					IL_0475:
					num = 22;
					break;
					IL_0836:
					num = 14;
					break;
					IL_088c:
					num = 36;
					break;
					IL_0205:
					num = 47;
					break;
					IL_01d5:
					num = 40;
					break;
					IL_0491:
					num = 52;
					break;
					IL_0118:
					num = 21;
					break;
				}
			}
		}
	}
}
