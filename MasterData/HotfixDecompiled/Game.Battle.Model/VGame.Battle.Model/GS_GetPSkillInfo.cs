namespace VGame.Battle.Model
{
	[Name("获取被动技信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetPSkillInfo : AGlobalScriptBase, IMemoryPackable<GS_GetPSkillInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetPSkillInfoFormatter : MemoryPackFormatter<GS_GetPSkillInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetPSkillInfo value)
			{
				GS_GetPSkillInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetPSkillInfo value)
			{
				GS_GetPSkillInfo.Deserialize(ref reader, ref value);
			}
		}

		static GS_GetPSkillInfo()
		{
			GS_GetPSkillInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2417_default;
			__obf_state_2417_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2417_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2417_2;
				}
				return;
			__obf_state_2417_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetPSkillInfo[]>())
				{
					goto __obf_state_2417_4;
				}
				goto IL_009e;
			__obf_state_2417_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetPSkillInfo[]>)(new ArrayFormatter<GS_GetPSkillInfo>()));
				goto IL_009e;
			__obf_state_2417_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetPSkillInfo>)(new GS_GetPSkillInfoFormatter()));
				goto IL_0050;
			__obf_state_2417_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetPSkillInfo>())
					{
						goto __obf_state_2417_3;
					}
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_2417_5;
			IL_009e:
				goto __obf_state_2417_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetPSkillInfo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetPSkillInfo? value)
		{
			int num = 40;
			int num2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03af;
				case 15:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0927;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_03af;
				case 36:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02ac;
				case 31:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_00f3;
				case 47:
					value._grouptag = grouptag;
					goto IL_00f3;
				case 35:
					value._UID = uID;
					goto IL_0927;
				case 13:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_02dc;
				case 37:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_057b;
				case 2:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_056f;
				case 50:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0381;
				case 9:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_03eb;
				case 16:
					value._tag = text2;
					goto IL_056f;
				case 8:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 19:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0747;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_03af;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_021e;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_03af;
				case 28:
					value._name = text;
					goto IL_069e;
				case 17:
					value._UID = uID;
					goto IL_044f;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_03af;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetPSkillInfo)), ((b2)), ((b)));
					return;
				case 0:
					value._tag = text2;
					goto IL_02dc;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_03af;
				case 34:
					value.nodeIndex = num2;
					return;
				case 46:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_044f;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_045b;
				case 39:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_021e;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_03af;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_03af;
				case 30:
					value = null;
					return;
				case 32:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_069e;
				case 33:
					value._name = text;
					goto IL_03a3;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 26:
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
					goto IL_0753;
				case 27:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_03af;
				case 41:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_03a3;
				case 43:
					value._ID = iD;
					goto IL_0747;
				case 25:
					num = ((value != null) ? 1 : 39);
					break;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_057b;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_03af;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_03af;
				case 4:
					b2 = (byte)num3;
					num = ((b == b2) ? 6 : 42);
					break;
				case 3:
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 4;
					break;
				case 7:
					value._grouptag = grouptag;
					goto IL_0381;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_03af;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_03af;
				case 42:
					num = ((b <= b2) ? 25 : 23);
					break;
				case 54:
					value = new GS_GetPSkillInfo();
					num = ((!MemoryPackSerializer.release) ? 46 : 15);
					break;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_02ac;
				case 49:
					value._ID = iD;
					goto IL_03eb;
				case 6:
					num = ((value == null) ? 53 : 26);
					break;
				case 48:
					if (value == null)
					{
						goto IL_045b;
					}
					goto IL_0753;
				case 21:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 55;
							break;
						}
						goto IL_03af;
					}
					IL_02dc:
					num = 19;
					break;
					IL_021e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 29);
						break;
					}
					goto IL_03af;
					IL_03af:
					num = 48;
					break;
					IL_00f3:
					num = 2;
					break;
					IL_0747:
					num = 36;
					break;
					IL_0927:
					num = 32;
					break;
					IL_03eb:
					num = 37;
					break;
					IL_02ac:
					num = 8;
					break;
					IL_0381:
					num = 13;
					break;
					IL_0753:
					num = 14;
					break;
					IL_03a3:
					num = 50;
					break;
					IL_056f:
					num = 9;
					break;
					IL_045b:
					num = 54;
					break;
					IL_057b:
					num = 27;
					break;
					IL_044f:
					num = 41;
					break;
					IL_069e:
					num = 31;
					break;
				}
			}
		}
	}
}
