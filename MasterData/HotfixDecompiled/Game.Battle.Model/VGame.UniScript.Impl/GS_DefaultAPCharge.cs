namespace VGame.UniScript.Impl
{
	[Name("默认AP充能", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("被动技能初始时给自身充满能量，之后每次己方或敌方使用AP，都按对应AP值给技能加充能。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_DefaultAPCharge : AGlobalScriptBase, IMemoryPackable<GS_DefaultAPCharge>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_DefaultAPChargeFormatter : MemoryPackFormatter<GS_DefaultAPCharge>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_DefaultAPCharge value)
			{
				GS_DefaultAPCharge.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_DefaultAPCharge value)
			{
				GS_DefaultAPCharge.Deserialize(ref reader, ref value);
			}
		}

		static GS_DefaultAPCharge()
		{
			GS_DefaultAPCharge.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2093_default;
			__obf_state_2093_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2093_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_DefaultAPCharge[]>())
				{
					goto __obf_state_2093_0;
				}
				goto IL_005e;
			__obf_state_2093_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_DefaultAPCharge>())
				{
					goto __obf_state_2093_5;
				}
				goto IL_008a;
			__obf_state_2093_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_DefaultAPCharge[]>)(new ArrayFormatter<GS_DefaultAPCharge>()));
				goto IL_005e;
			__obf_state_2093_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2093_2;
				}
				return;
			__obf_state_2093_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_DefaultAPCharge>)(new GS_DefaultAPChargeFormatter()));
					goto IL_008a;
				}
			IL_005e:
				goto __obf_state_2093_3;
			IL_008a:
				goto __obf_state_2093_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_DefaultAPCharge? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_DefaultAPCharge? value)
		{
			int num = 20;
			int num2 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0179;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0502;
				case 31:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_06f7;
				case 44:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_020c;
				case 53:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0663;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0179;
				case 38:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0755;
				case 5:
					num = ((value == null) ? 7 : 12);
					break;
				case 23:
					value._ID = iD;
					goto IL_066f;
				case 40:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0569;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0179;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0179;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0179;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_07c7;
				case 55:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0502;
				case 54:
					value._grouptag = grouptag;
					goto IL_0755;
				case 15:
					num = ((b <= b2) ? 5 : 35);
					break;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07f8;
				case 47:
					value._name = text;
					goto IL_0286;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0179;
				case 33:
					value._UID = uID;
					goto IL_06f7;
				case 39:
					value._name = text;
					goto IL_0663;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0179;
				case 22:
					value.nodeIndex = num2;
					return;
				case 21:
					num = ((value == null) ? 14 : 1);
					break;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 3:
					if (value != null)
					{
						goto IL_04ed;
					}
					goto IL_07f8;
				case 4:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 37:
					value._UID = uID;
					goto IL_0452;
				case 45:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_066f;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0179;
				case 1:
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
					goto IL_04ed;
				case 8:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0286;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_0179;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0721;
				case 13:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0292;
				case 32:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0721;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_0179;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0179;
				case 29:
					value = null;
					return;
				case 51:
					value._tag = text2;
					goto IL_020c;
				case 41:
					b2 = (byte)num3;
					num = ((b != b2) ? 15 : 21);
					break;
				case 26:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0452;
				case 25:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0179;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_0179;
				case 43:
					value._ID = iD;
					goto IL_0292;
				case 27:
					value = new GS_DefaultAPCharge();
					num = (MemoryPackSerializer.release ? 26 : 31);
					break;
				case 50:
					value._grouptag = grouptag;
					goto IL_01ea;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_DefaultAPCharge)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 41;
					}
					else
					{
						num = 29;
					}
					break;
				case 0:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_01ea;
				case 49:
					value.nodeIndex = num2;
					return;
				case 46:
					value._tag = text2;
					goto IL_0569;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_07c7;
				case 11:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 19;
							break;
						}
						goto IL_0179;
					}
					IL_07f8:
					num = 27;
					break;
					IL_0755:
					num = 40;
					break;
					IL_01ea:
					num = 44;
					break;
					IL_07c7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 48 : 28);
						break;
					}
					goto IL_0179;
					IL_0502:
					num = 25;
					break;
					IL_0663:
					num = 38;
					break;
					IL_0292:
					num = 55;
					break;
					IL_0721:
					num = 4;
					break;
					IL_020c:
					num = 13;
					break;
					IL_0569:
					num = 45;
					break;
					IL_066f:
					num = 32;
					break;
					IL_0452:
					num = 53;
					break;
					IL_04ed:
					num = 52;
					break;
					IL_0179:
					num = 3;
					break;
					IL_06f7:
					num = 8;
					break;
					IL_0286:
					num = 0;
					break;
				}
			}
		}
	}
}
