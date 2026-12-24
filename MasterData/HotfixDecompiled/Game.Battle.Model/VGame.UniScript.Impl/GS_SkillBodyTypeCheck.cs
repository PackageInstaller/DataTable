namespace VGame.UniScript.Impl
{
	[Name("体型检测", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断当前主战角色（或敌方主战角色）的体型，按塔菲/成女170/少女160/萝莉145分别走对应输出端口；不匹配则无输出。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillBodyTypeCheck : AGlobalScriptBase, IMemoryPackable<GS_SkillBodyTypeCheck>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillBodyTypeCheckFormatter : MemoryPackFormatter<GS_SkillBodyTypeCheck>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillBodyTypeCheck value)
			{
				GS_SkillBodyTypeCheck.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillBodyTypeCheck value)
			{
				GS_SkillBodyTypeCheck.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> checkEnemy;

		[NonSerialized]
		public FlowOutput outTaffy;

		[NonSerialized]
		public FlowOutput outAdultWoman;

		[NonSerialized]
		public FlowOutput outGirl;

		[NonSerialized]
		public FlowOutput outLoli;

		static GS_SkillBodyTypeCheck()
		{
			GS_SkillBodyTypeCheck.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2158_default;
			__obf_state_2158_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillBodyTypeCheck[]>())
				{
					goto __obf_state_2158_1;
				}
				goto IL_0036;
			__obf_state_2158_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillBodyTypeCheck>)(new GS_SkillBodyTypeCheckFormatter()));
				goto IL_0026;
			__obf_state_2158_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillBodyTypeCheck>())
				{
					goto __obf_state_2158_4;
				}
				goto IL_0026;
			__obf_state_2158_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2158_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2158_2;
				}
				return;
			__obf_state_2158_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillBodyTypeCheck[]>)(new ArrayFormatter<GS_SkillBodyTypeCheck>()));
					goto IL_0036;
				}
			IL_0036:
				goto __obf_state_2158_3;
			IL_0026:
				goto __obf_state_2158_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillBodyTypeCheck? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillBodyTypeCheck? value)
		{
			int num = 13;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					value.nodeIndex = num2;
					return;
				case 53:
					value = null;
					return;
				case 41:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillBodyTypeCheck)), ((b2)), ((b)));
					return;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0593;
				case 52:
					value._grouptag = grouptag;
					goto IL_01c3;
				case 12:
					value._UID = uID;
					goto IL_03e1;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0593;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_0767;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 46:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0767;
				case 21:
					value._UID = uID;
					goto IL_0923;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_073a;
				case 15:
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
					goto IL_0141;
				case 5:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0556;
				case 27:
					value._grouptag = grouptag;
					goto IL_0469;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0593;
				case 34:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_087d;
				case 35:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_01c3;
				case 4:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0359;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0593;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0593;
				case 49:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0923;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_0593;
				case 29:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0469;
				case 55:
					value._name = text;
					goto IL_0415;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_05bf;
				case 2:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_070c;
				case 30:
					value.nodeIndex = num2;
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0593;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 53;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 8;
					break;
				case 54:
					value._tag = text2;
					goto IL_0359;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 22);
					break;
				case 36:
					value._ID = iD;
					goto IL_087d;
				case 10:
					if (value == null)
					{
						goto IL_011d;
					}
					goto IL_0141;
				case 17:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_073a;
				case 25:
					num = ((value == null) ? 3 : 15);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0593;
				case 44:
					value = new GS_SkillBodyTypeCheck();
					num = ((!MemoryPackSerializer.release) ? 33 : 49);
					break;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_0593;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0593;
				case 22:
					num = ((b <= b2) ? 51 : 11);
					break;
				case 16:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_05bf;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0593;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0593;
				case 33:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_03e1;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_011d;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_0593;
				case 28:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0838;
				case 18:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0593;
				case 51:
					num = ((value != null) ? 17 : 7);
					break;
				case 6:
					value._ID = iD;
					goto IL_0556;
				case 23:
					value._tag = text2;
					goto IL_0838;
				case 26:
					value._name = text;
					goto IL_070c;
				case 32:
					{
						if (2 <= b)
						{
							num = 55;
							break;
						}
						goto IL_0415;
					}
					IL_03e1:
					num = 2;
					break;
					IL_0359:
					num = 5;
					break;
					IL_0838:
					num = 34;
					break;
					IL_01c3:
					num = 28;
					break;
					IL_087d:
					num = 46;
					break;
					IL_0469:
					num = 4;
					break;
					IL_0556:
					num = 16;
					break;
					IL_0141:
					num = 39;
					break;
					IL_011d:
					num = 44;
					break;
					IL_073a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 43);
						break;
					}
					goto IL_0593;
					IL_0593:
					num = 10;
					break;
					IL_0923:
					num = 32;
					break;
					IL_070c:
					num = 35;
					break;
					IL_05bf:
					num = 41;
					break;
					IL_0415:
					num = 29;
					break;
					IL_0767:
					num = 18;
					break;
				}
			}
		}
	}
}
