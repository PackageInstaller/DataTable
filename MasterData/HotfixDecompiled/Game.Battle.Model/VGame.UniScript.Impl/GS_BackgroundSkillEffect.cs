namespace VGame.UniScript.Impl
{
	[Name("后台技能特效", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner挂点3上播放对应技能类型的通用光效，等0.1s触发切换UI，再等1.5s关UI后走Out。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_BackgroundSkillEffect : AsyncNode, IMemoryPackable<GS_BackgroundSkillEffect>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_BackgroundSkillEffectFormatter : MemoryPackFormatter<GS_BackgroundSkillEffect>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BackgroundSkillEffect value)
			{
				GS_BackgroundSkillEffect.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_BackgroundSkillEffect value)
			{
				GS_BackgroundSkillEffect.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<BattleSkillType> battleSkillType;

		[NonSerialized]
		public FlowOutput output;

		static GS_BackgroundSkillEffect()
		{
			GS_BackgroundSkillEffect.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2073_default;
			__obf_state_2073_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2073_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2073_4;
				}
				return;
			__obf_state_2073_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BackgroundSkillEffect[]>())
				{
					goto __obf_state_2073_0;
				}
				goto IL_007c;
			__obf_state_2073_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BackgroundSkillEffect>())
				{
					goto __obf_state_2073_5;
				}
				goto IL_0074;
			__obf_state_2073_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BackgroundSkillEffect[]>)(new ArrayFormatter<GS_BackgroundSkillEffect>()));
				goto IL_007c;
			__obf_state_2073_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BackgroundSkillEffect>)(new GS_BackgroundSkillEffectFormatter()));
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_2073_3;
			IL_007c:
				goto __obf_state_2073_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BackgroundSkillEffect? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_BackgroundSkillEffect? value)
		{
			int num = 43;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0173;
				case 4:
					num = ((value != null) ? 26 : 48);
					break;
				case 7:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					num = ((value == null) ? 41 : 44);
					break;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_0173;
				case 40:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_070b;
				case 23:
					num = ((b <= b2) ? 39 : 15);
					break;
				case 27:
					value._inputPortValues = inputPortValues;
					goto IL_06d7;
				case 41:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06f0;
				case 0:
					value._ID = iD;
					goto IL_070b;
				case 30:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_01c7;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0173;
				case 45:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_018b;
				case 52:
					b2 = (byte)num3;
					num = ((b != b2) ? 23 : 4);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_0173;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0173;
				case 21:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0681;
				case 46:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 32:
					value = new GS_BackgroundSkillEffect();
					num = ((!MemoryPackSerializer.release) ? 25 : 8);
					break;
				case 24:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0723;
				case 22:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 49:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0816;
				case 42:
					if (value != null)
					{
						goto IL_01af;
					}
					goto IL_07fe;
				case 55:
					value._name = text2;
					goto IL_01c7;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0173;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_0173;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0173;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0173;
				case 3:
					value.nodeIndex = num2;
					return;
				case 25:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_065d;
				case 38:
					value.nodeIndex = num2;
					return;
				case 26:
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
					goto IL_01af;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0173;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0173;
				case 54:
					value._UID = uID;
					goto IL_03f5;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 11;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 52;
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0173;
				case 17:
					value._tag = text;
					goto IL_018b;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0236;
				case 16:
					value._grouptag = grouptag;
					goto IL_0723;
				case 53:
					value._name = text2;
					goto IL_044f;
				case 47:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_025a;
				case 18:
					value._grouptag = grouptag;
					goto IL_025a;
				case 35:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06d7;
				case 1:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_044f;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_BackgroundSkillEffect)), ((b2)), ((b)));
					return;
				case 31:
					value._UID = uID;
					goto IL_065d;
				case 19:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0236;
				case 13:
					value._tag = text;
					goto IL_0816;
				case 44:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_06f0;
				case 29:
					value._ID = iD;
					goto IL_0681;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0173;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_03f5;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07fe;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_0173;
				case 11:
					{
						value = null;
						return;
					}
					IL_06d7:
					num = 22;
					break;
					IL_0681:
					num = 35;
					break;
					IL_025a:
					num = 49;
					break;
					IL_044f:
					num = 47;
					break;
					IL_0236:
					num = 46;
					break;
					IL_0173:
					num = 42;
					break;
					IL_03f5:
					num = 1;
					break;
					IL_018b:
					num = 40;
					break;
					IL_065d:
					num = 30;
					break;
					IL_070b:
					num = 19;
					break;
					IL_01c7:
					num = 24;
					break;
					IL_01af:
					num = 7;
					break;
					IL_07fe:
					num = 32;
					break;
					IL_0816:
					num = 21;
					break;
					IL_06f0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 34);
						break;
					}
					goto IL_0173;
					IL_0723:
					num = 45;
					break;
				}
			}
		}
	}
}
