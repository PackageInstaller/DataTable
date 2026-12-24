namespace VGame.UniScript.Impl
{
	[Name("持续技能特效", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("持续型技能的通用光效与UI控制：Start进入时播放起手光效并激活UI，Trigger每次触发时再播一段光效，End结束时收起UI。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ContinuousSkillEffect : AGlobalScriptBase, IMemoryPackable<GS_ContinuousSkillEffect>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ContinuousSkillEffectFormatter : MemoryPackFormatter<GS_ContinuousSkillEffect>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ContinuousSkillEffect value)
			{
				GS_ContinuousSkillEffect.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ContinuousSkillEffect value)
			{
				GS_ContinuousSkillEffect.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<BattleSkillType> skillType;

		[NonSerialized]
		public FlowOutput output;

		static GS_ContinuousSkillEffect()
		{
			GS_ContinuousSkillEffect.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2090_default;
			__obf_state_2090_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2090_0;
				}
				return;
			__obf_state_2090_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ContinuousSkillEffect[]>())
				{
					goto __obf_state_2090_4;
				}
				goto IL_0026;
			__obf_state_2090_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ContinuousSkillEffect>())
				{
					goto __obf_state_2090_3;
				}
				goto IL_009b;
			__obf_state_2090_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2090_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ContinuousSkillEffect[]>)(new ArrayFormatter<GS_ContinuousSkillEffect>()));
				goto IL_0026;
			__obf_state_2090_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ContinuousSkillEffect>)(new GS_ContinuousSkillEffectFormatter()));
					goto IL_009b;
				}
			IL_0026:
				goto __obf_state_2090_1;
			IL_009b:
				goto __obf_state_2090_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ContinuousSkillEffect? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ContinuousSkillEffect? value)
		{
			int num = 3;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			byte b = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0889;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ContinuousSkillEffect)), ((b2)), ((b)));
					return;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0401;
				case 55:
					value._name = text;
					goto IL_0634;
				case 10:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0376;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_02de;
				case 53:
					value._ID = iD;
					goto IL_0865;
				case 27:
					value._grouptag = grouptag;
					goto IL_075d;
				case 21:
					value._tag = text2;
					goto IL_08b3;
				case 8:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0865;
				case 33:
					num = ((value == null) ? 20 : 52);
					break;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_0672;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_0401;
				case 44:
					num = ((b <= b2) ? 33 : 41);
					break;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0401;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0401;
				case 46:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0274;
				case 25:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0628;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_0376;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_0401;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 36;
						break;
					}
					goto IL_0401;
				case 37:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 38:
					value.nodeIndex = num2;
					return;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0401;
				case 18:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 11:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_08b3;
				case 13:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0634;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0889;
				case 7:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0299;
				case 32:
					value = new GS_ContinuousSkillEffect();
					num = (MemoryPackSerializer.release ? 7 : 25);
					break;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0401;
				case 17:
					value._UID = uID;
					goto IL_0299;
				case 48:
					if (value == null)
					{
						goto IL_02de;
					}
					goto IL_0303;
				case 24:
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
					goto IL_0303;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_0401;
				case 6:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0751;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0401;
				case 35:
					b2 = (byte)num3;
					num = ((b != b2) ? 44 : 12);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 35;
					}
					else
					{
						num = 14;
					}
					break;
				case 5:
					value._name = text;
					goto IL_0751;
				case 50:
					value._UID = uID;
					goto IL_0628;
				case 47:
					value._ID = iD;
					goto IL_0382;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_0401;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0401;
				case 0:
					value.nodeIndex = num2;
					return;
				case 45:
					value._tag = text2;
					goto IL_078c;
				case 28:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 40:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0672;
				case 14:
					value = null;
					return;
				case 39:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_075d;
				case 12:
					num = ((value == null) ? 49 : 24);
					break;
				case 30:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0382;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_078c;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0401;
				case 54:
					value._grouptag = grouptag;
					goto IL_0274;
				case 15:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 29;
							break;
						}
						goto IL_0401;
					}
					IL_02de:
					num = 32;
					break;
					IL_0628:
					num = 13;
					break;
					IL_0274:
					num = 11;
					break;
					IL_0401:
					num = 48;
					break;
					IL_078c:
					num = 30;
					break;
					IL_0376:
					num = 18;
					break;
					IL_0382:
					num = 10;
					break;
					IL_0634:
					num = 46;
					break;
					IL_0672:
					num = 28;
					break;
					IL_0751:
					num = 39;
					break;
					IL_0303:
					num = 37;
					break;
					IL_0889:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 42);
						break;
					}
					goto IL_0401;
					IL_0299:
					num = 6;
					break;
					IL_08b3:
					num = 8;
					break;
					IL_075d:
					num = 1;
					break;
					IL_0865:
					num = 40;
					break;
				}
			}
		}
	}
}
