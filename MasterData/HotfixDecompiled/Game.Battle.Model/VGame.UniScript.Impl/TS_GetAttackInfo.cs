namespace VGame.UniScript.Impl
{
	[Name("取攻击信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner本次受击的攻击信息，输出是否背击。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetAttackInfo : ATargetScriptBase, IMemoryPackable<TS_GetAttackInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetAttackInfoFormatter : MemoryPackFormatter<TS_GetAttackInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetAttackInfo value)
			{
				TS_GetAttackInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetAttackInfo value)
			{
				TS_GetAttackInfo.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetAttackInfo()
		{
			TS_GetAttackInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2221_default;
			__obf_state_2221_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2221_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetAttackInfo>())
				{
					goto __obf_state_2221_1;
				}
				goto IL_00b1;
			__obf_state_2221_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetAttackInfo[]>)(new ArrayFormatter<TS_GetAttackInfo>()));
				goto IL_009b;
			__obf_state_2221_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2221_0;
				}
				return;
			__obf_state_2221_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetAttackInfo[]>())
				{
					goto __obf_state_2221_3;
				}
				goto IL_009b;
			__obf_state_2221_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetAttackInfo>)(new TS_GetAttackInfoFormatter()));
					goto IL_00b1;
				}
			IL_00b1:
				goto __obf_state_2221_5;
			IL_009b:
				goto __obf_state_2221_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetAttackInfo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetAttackInfo? value)
		{
			int num = 50;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_0207;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0416;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_06ed;
				case 53:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_04a5;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0207;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0207;
				case 44:
					value._UID = uID;
					goto IL_0103;
				case 43:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_00f3;
				case 2:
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
					goto IL_0499;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0207;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0207;
				case 51:
					value._ID = iD;
					goto IL_0790;
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetAttackInfo)), ((b2)), ((b)));
					return;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_0207;
				case 0:
					value.nodeIndex = num2;
					return;
				case 48:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 24:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_03fe;
				case 12:
					value = null;
					return;
				case 35:
					num = ((value == null) ? 20 : 2);
					break;
				case 32:
					if (value == null)
					{
						goto IL_0416;
					}
					goto IL_0499;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0207;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_03e5;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0207;
				case 3:
					value._UID = uID;
					goto IL_05ac;
				case 45:
					value._name = text2;
					goto IL_04a5;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_0207;
				case 15:
					value.nodeIndex = num2;
					return;
				case 26:
					value._grouptag = grouptag;
					goto IL_0462;
				case 49:
					value._ID = iD;
					goto IL_03fe;
				case 17:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_06ed;
				case 23:
					value._grouptag = grouptag;
					goto IL_08df;
				case 55:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_00f3;
				case 42:
					b2 = (byte)num3;
					num = ((b == b2) ? 35 : 5);
					break;
				case 5:
					num = ((b <= b2) ? 25 : 46);
					break;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0207;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0207;
				case 13:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_03e5;
				case 33:
					value._tag = text;
					goto IL_0784;
				case 27:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_08df;
				case 11:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_057c;
				case 7:
					value._name = text2;
					goto IL_057c;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_0207;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 42;
					}
					else
					{
						num = 12;
					}
					break;
				case 30:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0462;
				case 25:
					num = ((value != null) ? 55 : 43);
					break;
				case 4:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0620;
				case 14:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_05ac;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_0207;
				case 38:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0784;
				case 52:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 31:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0790;
				case 16:
					value = new TS_GetAttackInfo();
					num = (MemoryPackSerializer.release ? 14 : 10);
					break;
				case 41:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					value._tag = text;
					goto IL_0620;
				case 10:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0103;
				case 1:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 29;
							break;
						}
						goto IL_0207;
					}
					IL_0103:
					num = 11;
					break;
					IL_03fe:
					num = 13;
					break;
					IL_0620:
					num = 24;
					break;
					IL_0207:
					num = 32;
					break;
					IL_0790:
					num = 17;
					break;
					IL_04a5:
					num = 27;
					break;
					IL_057c:
					num = 30;
					break;
					IL_0784:
					num = 31;
					break;
					IL_0499:
					num = 41;
					break;
					IL_00f3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 54);
						break;
					}
					goto IL_0207;
					IL_06ed:
					num = 48;
					break;
					IL_08df:
					num = 38;
					break;
					IL_0416:
					num = 16;
					break;
					IL_0462:
					num = 4;
					break;
					IL_05ac:
					num = 53;
					break;
					IL_03e5:
					num = 52;
					break;
				}
			}
		}
	}
}
