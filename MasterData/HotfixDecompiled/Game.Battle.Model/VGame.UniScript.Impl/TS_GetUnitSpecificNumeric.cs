namespace VGame.UniScript.Impl
{
	[Name("获取角色指定属性", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/数值")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner指定数值(Numeric)的最终值。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetUnitSpecificNumeric : ATargetScriptBase, IMemoryPackable<TS_GetUnitSpecificNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetUnitSpecificNumericFormatter : MemoryPackFormatter<TS_GetUnitSpecificNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetUnitSpecificNumeric value)
			{
				TS_GetUnitSpecificNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetUnitSpecificNumeric value)
			{
				TS_GetUnitSpecificNumeric.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.numeric.ENumericId> numeric;

		static TS_GetUnitSpecificNumeric()
		{
			TS_GetUnitSpecificNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2242_default;
			__obf_state_2242_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2242_5;
				}
				return;
			__obf_state_2242_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetUnitSpecificNumeric[]>())
				{
					goto __obf_state_2242_2;
				}
				goto IL_004d;
			__obf_state_2242_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetUnitSpecificNumeric[]>)(new ArrayFormatter<TS_GetUnitSpecificNumeric>()));
				goto IL_004d;
			__obf_state_2242_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2242_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetUnitSpecificNumeric>())
				{
					goto __obf_state_2242_0;
				}
				goto IL_007e;
			__obf_state_2242_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetUnitSpecificNumeric>)(new TS_GetUnitSpecificNumericFormatter()));
					goto IL_007e;
				}
			IL_004d:
				goto __obf_state_2242_3;
			IL_007e:
				goto __obf_state_2242_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetUnitSpecificNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetUnitSpecificNumeric? value)
		{
			int num = 42;
			byte b = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0395;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 30;
					}
					else
					{
						num = 36;
					}
					break;
				case 9:
					value.nodeIndex = num2;
					return;
				case 1:
					value._name = text;
					goto IL_03d7;
				case 28:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0513;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_07ec;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_07ec;
				case 39:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_03d7;
				case 37:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 31:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_01e8;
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
					goto IL_0333;
				case 7:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 49:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_010c;
				case 30:
					b2 = (byte)num3;
					num = ((b == b2) ? 46 : 6);
					break;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_07ec;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_07ec;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_07ec;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_07ec;
				case 47:
					value._ID = iD;
					goto IL_0771;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_07ec;
				case 36:
					value = null;
					return;
				case 50:
					value._UID = uID;
					goto IL_0513;
				case 52:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0265;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_07ec;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_07ec;
				case 21:
					num = ((value == null) ? 40 : 35);
					break;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0259;
				case 16:
					value._name = text;
					goto IL_036d;
				case 38:
					if (value != null)
					{
						goto IL_0333;
					}
					goto IL_0460;
				case 34:
					value = new TS_GetUnitSpecificNumeric();
					num = ((!MemoryPackSerializer.release) ? 28 : 52);
					break;
				case 29:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_036d;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_07ec;
				case 13:
					value._ID = iD;
					goto IL_010c;
				case 23:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06a2;
				case 0:
					value._tag = text2;
					goto IL_06a2;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_07ec;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetUnitSpecificNumeric)), ((b2)), ((b)));
					return;
				case 44:
					value._UID = uID;
					goto IL_0265;
				case 22:
					value._grouptag = grouptag;
					goto IL_01e8;
				case 2:
					value._grouptag = grouptag;
					goto IL_0395;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0635;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_07ec;
				case 32:
					value._tag = text2;
					goto IL_0400;
				case 33:
					value.nodeIndex = num2;
					return;
				case 6:
					num = ((b <= b2) ? 21 : 25);
					break;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0400;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_07ec;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_049f;
				case 12:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0259;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_07ec;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0460;
				case 40:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0635;
				case 46:
					num = ((value == null) ? 4 : 11);
					break;
				case 45:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 27:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0771;
				case 26:
					{
						if (6 <= b)
						{
							num = 24;
							break;
						}
						goto IL_049f;
					}
					IL_0771:
					num = 26;
					break;
					IL_07ec:
					num = 38;
					break;
					IL_049f:
					num = 45;
					break;
					IL_0395:
					num = 43;
					break;
					IL_0400:
					num = 27;
					break;
					IL_0513:
					num = 29;
					break;
					IL_0635:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 51 : 15);
						break;
					}
					goto IL_07ec;
					IL_010c:
					num = 12;
					break;
					IL_03d7:
					num = 20;
					break;
					IL_06a2:
					num = 49;
					break;
					IL_0333:
					num = 37;
					break;
					IL_0460:
					num = 34;
					break;
					IL_036d:
					num = 31;
					break;
					IL_0259:
					num = 7;
					break;
					IL_01e8:
					num = 23;
					break;
					IL_0265:
					num = 39;
					break;
				}
			}
		}
	}
}
