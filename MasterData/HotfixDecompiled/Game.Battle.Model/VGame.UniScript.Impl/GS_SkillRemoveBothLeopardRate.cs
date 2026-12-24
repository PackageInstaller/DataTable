namespace VGame.UniScript.Impl
{
	[Name("移除双方豹击率", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("空实现节点：Flow直接透传，输出的总共移除数量固定为0（当前未实现）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillRemoveBothLeopardRate : AGlobalScriptBase, IMemoryPackable<GS_SkillRemoveBothLeopardRate>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillRemoveBothLeopardRateFormatter : MemoryPackFormatter<GS_SkillRemoveBothLeopardRate>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillRemoveBothLeopardRate value)
			{
				GS_SkillRemoveBothLeopardRate.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillRemoveBothLeopardRate value)
			{
				GS_SkillRemoveBothLeopardRate.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outFlow;

		[NonSerialized]
		public ValueOutput<FP> totalRemovedRate;

		static GS_SkillRemoveBothLeopardRate()
		{
			GS_SkillRemoveBothLeopardRate.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2164_default;
			__obf_state_2164_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillRemoveBothLeopardRate>())
				{
					goto __obf_state_2164_4;
				}
				goto IL_00b1;
			__obf_state_2164_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillRemoveBothLeopardRate>)(new GS_SkillRemoveBothLeopardRateFormatter()));
				goto IL_00b1;
			__obf_state_2164_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2164_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillRemoveBothLeopardRate[]>)(new ArrayFormatter<GS_SkillRemoveBothLeopardRate>()));
				goto IL_005e;
			__obf_state_2164_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillRemoveBothLeopardRate[]>())
				{
					goto __obf_state_2164_3;
				}
				goto IL_005e;
			__obf_state_2164_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2164_0;
					}
					return;
				}
			IL_00b1:
				goto __obf_state_2164_2;
			IL_005e:
				goto __obf_state_2164_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillRemoveBothLeopardRate? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillRemoveBothLeopardRate? value)
		{
			int num = 15;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					value = new GS_SkillRemoveBothLeopardRate();
					num = ((!MemoryPackSerializer.release) ? 11 : 26);
					break;
				case 41:
					if (7 <= b2)
					{
						num = 33;
						break;
					}
					return;
				case 45:
					value._UID = uID;
					goto IL_018c;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_05a5;
				case 55:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 13;
						break;
					}
					goto IL_01d6;
				case 25:
					if (2 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_01a4;
				case 50:
					value._ID = iD;
					goto IL_0198;
				case 30:
					value.nodeIndex = num3;
					return;
				case 8:
					num = ((value == null) ? 14 : 22);
					break;
				case 28:
					if (5 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_0119;
				case 22:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0805;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 2;
						break;
					}
					goto IL_0490;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0490;
				case 3:
					num = ((b2 <= b) ? 6 : 37);
					break;
				case 44:
					if (5 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_0198;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_0490;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 36;
						break;
					}
					goto IL_0490;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_0484;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 12;
					}
					else
					{
						num = 27;
					}
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 54;
						break;
					}
					goto IL_0490;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillRemoveBothLeopardRate)), ((b)), ((b2)));
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 23;
						break;
					}
					goto IL_0490;
				case 31:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 46;
						break;
					}
					goto IL_0490;
				case 6:
					num = ((value != null) ? 48 : 10);
					break;
				case 27:
					value = null;
					return;
				case 21:
					value._name = text2;
					goto IL_0125;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 49;
						break;
					}
					goto IL_0490;
				case 10:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0523;
				case 32:
					if (4 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_0811;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 43;
						break;
					}
					goto IL_0490;
				case 17:
					value._grouptag = grouptag;
					goto IL_01e2;
				case 35:
					value._grouptag = grouptag;
					goto IL_086e;
				case 53:
					if (3 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_01e2;
				case 13:
					value._tag = text;
					goto IL_01d6;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0490;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_07ad;
				case 40:
					if (6 <= b2)
					{
						num = 39;
						break;
					}
					goto IL_05a5;
				case 4:
					value._tag = text;
					goto IL_0811;
				case 48:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0523;
				case 29:
					if (2 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_0125;
				case 26:
					if ((1) <= b2)
					{
						num = 34;
						break;
					}
					goto IL_0677;
				case 33:
					value.nodeIndex = num3;
					return;
				case 38:
					value._ID = iD;
					goto IL_0119;
				case 11:
					if ((1) <= b2)
					{
						num = 45;
						break;
					}
					goto IL_018c;
				case 34:
					value._UID = uID;
					goto IL_0677;
				case 52:
					if (7 <= b2)
					{
						num = 30;
						break;
					}
					return;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 16;
						break;
					}
					goto IL_0490;
				case 1:
					value._name = text2;
					goto IL_01a4;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 9;
						break;
					}
					goto IL_0490;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 0;
						break;
					}
					goto IL_0490;
				case 24:
					if (3 <= b2)
					{
						num = 35;
						break;
					}
					goto IL_086e;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 51;
						break;
					}
					goto IL_0490;
				case 47:
					if (value == null)
					{
						goto IL_07ad;
					}
					goto IL_0805;
				case 20:
					if (6 <= b2)
					{
						num = 42;
						break;
					}
					goto IL_0484;
				case 12:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 3 : 8);
						break;
					}
					IL_0198:
					num = 20;
					break;
					IL_0484:
					num = 52;
					break;
					IL_01a4:
					num = 53;
					break;
					IL_0677:
					num = 29;
					break;
					IL_07ad:
					num = 5;
					break;
					IL_086e:
					num = 55;
					break;
					IL_01e2:
					num = 32;
					break;
					IL_01d6:
					num = 44;
					break;
					IL_0811:
					num = 28;
					break;
					IL_0523:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 18);
						break;
					}
					goto IL_0490;
					IL_0490:
					num = 47;
					break;
					IL_0805:
					num = 31;
					break;
					IL_0125:
					num = 24;
					break;
					IL_05a5:
					num = 41;
					break;
					IL_0119:
					num = 40;
					break;
					IL_018c:
					num = 25;
					break;
				}
			}
		}
	}
}
