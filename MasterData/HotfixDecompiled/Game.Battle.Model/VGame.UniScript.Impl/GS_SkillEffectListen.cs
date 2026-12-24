namespace VGame.UniScript.Impl
{
	[Name("技能特效监听", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听技能相关打点事件（技能开始/结束/切换状态/触发/开始特效/触发特效），触发时自动播放对应特效和技能UI。Start入口开始监听，Stop入口停止监听。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillEffectListen : AGlobalScriptBase, IMemoryPackable<GS_SkillEffectListen>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillEffectListenFormatter : MemoryPackFormatter<GS_SkillEffectListen>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillEffectListen value)
			{
				GS_SkillEffectListen.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillEffectListen value)
			{
				GS_SkillEffectListen.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<BattleSkillType> skillType;

		[NonSerialized]
		public FlowOutput output;

		static GS_SkillEffectListen()
		{
			GS_SkillEffectListen.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillEffectListen>)(new GS_SkillEffectListenFormatter()));
					goto IL_0092;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillEffectListen>())
					{
						num = 1;
						continue;
					}
					goto IL_0092;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillEffectListen[]>())
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillEffectListen[]>)(new ArrayFormatter<GS_SkillEffectListen>()));
					break;
				case 0:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
						return;
					}
					IL_0092:
					num = 5;
					continue;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillEffectListen? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillEffectListen? value)
		{
			int num = 38;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_027a;
				case 3:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0635;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_00f3;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_00f3;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_00f3;
				case 17:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_066f;
				case 25:
					value.nodeIndex = num3;
					return;
				case 12:
					value._ID = iD;
					goto IL_027a;
				case 6:
					value.nodeIndex = num3;
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_00f3;
				case 46:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0552;
				case 33:
					value._ID = iD;
					goto IL_01e4;
				case 28:
					value._name = text;
					goto IL_03f9;
				case 22:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 35:
					value._grouptag = grouptag;
					goto IL_0262;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_00f3;
				case 34:
					value._tag = text2;
					goto IL_026e;
				case 47:
					value = null;
					return;
				case 44:
					if (value == null)
					{
						goto IL_02f5;
					}
					goto IL_092a;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_00f3;
				case 45:
					value._UID = uID;
					goto IL_02dc;
				case 7:
					b2 = (byte)num2;
					num = ((b == b2) ? 52 : 53);
					break;
				case 4:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_024b;
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_03d0;
				case 0:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0262;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 47;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 7;
					break;
				case 27:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_03f9;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0552;
				case 9:
					value = new GS_SkillEffectListen();
					num = (MemoryPackSerializer.release ? 37 : 3);
					break;
				case 14:
					value._tag = text2;
					goto IL_031d;
				case 52:
					num = ((value != null) ? 51 : 54);
					break;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_00f3;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 48;
						break;
					}
					goto IL_00f3;
				case 32:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_00f3;
				case 37:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_02dc;
				case 23:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_026e;
				case 30:
					value._grouptag = grouptag;
					goto IL_086b;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_00f3;
				case 16:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_01e4;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillEffectListen)), ((b2)), ((b)));
					return;
				case 15:
					num = ((value == null) ? 42 : 18);
					break;
				case 43:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_086b;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_00f3;
				case 11:
					value._name = text;
					goto IL_066f;
				case 51:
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
					goto IL_092a;
				case 13:
					value._UID = uID;
					goto IL_0635;
				case 53:
					num = ((b > b2) ? 1 : 15);
					break;
				case 42:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03d0;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_00f3;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_00f3;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_024b;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_02f5;
				case 50:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_031d;
				case 24:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 21:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 19;
							break;
						}
						goto IL_00f3;
					}
					IL_0635:
					num = 17;
					break;
					IL_02dc:
					num = 27;
					break;
					IL_092a:
					num = 22;
					break;
					IL_02f5:
					num = 9;
					break;
					IL_026e:
					num = 16;
					break;
					IL_086b:
					num = 50;
					break;
					IL_0262:
					num = 23;
					break;
					IL_03f9:
					num = 43;
					break;
					IL_01e4:
					num = 4;
					break;
					IL_031d:
					num = 5;
					break;
					IL_00f3:
					num = 44;
					break;
					IL_0552:
					num = 32;
					break;
					IL_03d0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 2);
						break;
					}
					goto IL_00f3;
					IL_066f:
					num = 0;
					break;
					IL_027a:
					num = 46;
					break;
					IL_024b:
					num = 24;
					break;
				}
			}
		}
	}
}
