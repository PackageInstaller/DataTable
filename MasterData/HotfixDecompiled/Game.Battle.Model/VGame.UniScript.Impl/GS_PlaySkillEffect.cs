namespace VGame.UniScript.Impl
{
	[Name("播放技能特效", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按skillType在owner身上播放技能特效：Others类型只播放一次；Out约2.1秒后触发。levelOffset已不再使用。owner未接则用Owner本人。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_PlaySkillEffect : AsyncNode, IMemoryPackable<GS_PlaySkillEffect>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_PlaySkillEffectFormatter : MemoryPackFormatter<GS_PlaySkillEffect>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PlaySkillEffect value)
			{
				GS_PlaySkillEffect.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_PlaySkillEffect value)
			{
				GS_PlaySkillEffect.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<IUniAgent> owner;

		[NonSerialized]
		public ValueInput<BattleSkillType> skillType;

		[NonSerialized]
		public ValueInput<int> levelOffset;

		[NonSerialized]
		public FlowOutput output;

		[NonSerialized]
		public bool doOnceDone;

		static GS_PlaySkillEffect()
		{
			GS_PlaySkillEffect.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2133_default;
			__obf_state_2133_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2133_5;
				}
				return;
			__obf_state_2133_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PlaySkillEffect>)(new GS_PlaySkillEffectFormatter()));
				goto IL_008a;
			__obf_state_2133_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2133_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PlaySkillEffect[]>)(new ArrayFormatter<GS_PlaySkillEffect>()));
				goto IL_0026;
			__obf_state_2133_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_PlaySkillEffect>())
				{
					goto __obf_state_2133_4;
				}
				goto IL_008a;
			__obf_state_2133_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_PlaySkillEffect[]>())
					{
						goto __obf_state_2133_1;
					}
					goto IL_0026;
				}
			IL_008a:
				goto __obf_state_2133_0;
			IL_0026:
				goto __obf_state_2133_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PlaySkillEffect? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_PlaySkillEffect? value)
		{
			int num = 10;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			byte b = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					value._UID = uID;
					goto IL_0368;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 50;
						break;
					}
					goto IL_0374;
				case 21:
					num = ((value != null) ? 16 : 19);
					break;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_PlaySkillEffect)), ((b)), ((b2)));
					return;
				case 5:
					value._grouptag = grouptag;
					goto IL_0270;
				case 17:
					value._grouptag = grouptag;
					goto IL_06c8;
				case 3:
					if (3 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0270;
				case 38:
					if (value == null)
					{
						goto IL_0156;
					}
					goto IL_04ac;
				case 35:
					value._ID = iD;
					goto IL_017a;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 39;
						break;
					}
					goto IL_0374;
				case 49:
					if (7 <= b2)
					{
						num = 46;
						break;
					}
					return;
				case 30:
					if (2 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_035c;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0156;
				case 41:
					if ((1) <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0677;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 54;
						break;
					}
					goto IL_0374;
				case 24:
					if (4 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0492;
				case 20:
					if (7 <= b2)
					{
						num = 43;
						break;
					}
					return;
				case 43:
					value.nodeIndex = num3;
					return;
				case 15:
					if (3 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_06c8;
				case 9:
					num = ((b2 <= b) ? 31 : 0);
					break;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_04ac;
				case 29:
					value._UID = uID;
					goto IL_0677;
				case 22:
					value._ID = iD;
					goto IL_090f;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 18;
						break;
					}
					goto IL_0374;
				case 27:
					if (5 <= b2)
					{
						num = 35;
						break;
					}
					goto IL_017a;
				case 6:
					if (5 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_090f;
				case 28:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0374;
				case 40:
					value._tag = text2;
					goto IL_028c;
				case 53:
					if (2 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_01a0;
				case 7:
					if (6 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_020b;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 8;
						break;
					}
					goto IL_0374;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 33;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 55;
					break;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 34;
						break;
					}
					goto IL_0374;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 12;
						break;
					}
					goto IL_0374;
				case 32:
					if ((1) <= b2)
					{
						num = 47;
						break;
					}
					goto IL_0368;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_0374;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_023c;
				case 2:
					value._name = text;
					goto IL_035c;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_020b;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 13;
						break;
					}
					goto IL_0374;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_0374;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 42;
						break;
					}
					goto IL_0374;
				case 11:
					value = new GS_PlaySkillEffect();
					num = (MemoryPackSerializer.release ? 32 : 41);
					break;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_0374;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0325;
				case 44:
					value._name = text;
					goto IL_01a0;
				case 45:
					if (4 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_028c;
				case 23:
					value._tag = text2;
					goto IL_0492;
				case 51:
					if (6 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_023c;
				case 33:
					value = null;
					return;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0325;
				case 31:
					num = ((value == null) ? 4 : 25);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 36;
						break;
					}
					goto IL_0374;
				case 46:
					value.nodeIndex = num3;
					return;
				case 55:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 21 : 9);
						break;
					}
					IL_0368:
					num = 30;
					break;
					IL_06c8:
					num = 45;
					break;
					IL_0325:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 52);
						break;
					}
					goto IL_0374;
					IL_0270:
					num = 24;
					break;
					IL_0492:
					num = 27;
					break;
					IL_023c:
					num = 49;
					break;
					IL_0677:
					num = 53;
					break;
					IL_0374:
					num = 38;
					break;
					IL_035c:
					num = 15;
					break;
					IL_017a:
					num = 7;
					break;
					IL_020b:
					num = 20;
					break;
					IL_01a0:
					num = 3;
					break;
					IL_028c:
					num = 6;
					break;
					IL_04ac:
					num = 28;
					break;
					IL_0156:
					num = 11;
					break;
					IL_090f:
					num = 51;
					break;
				}
			}
		}
	}
}
