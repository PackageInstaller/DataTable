namespace VGame.UniScript.Impl
{
	[Name("获取格挡方向", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按Owner当前子技能的攻击方向(AttackDir)走对应出口：Right/Up/Down分别输出，其余方向(Left/Far/Air/Bullet/Right2/Down2/Wrestle)统一走Left。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillGetBlockDir : AGlobalScriptBase, IMemoryPackable<GS_SkillGetBlockDir>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillGetBlockDirFormatter : MemoryPackFormatter<GS_SkillGetBlockDir>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillGetBlockDir value)
			{
				GS_SkillGetBlockDir.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillGetBlockDir value)
			{
				GS_SkillGetBlockDir.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outLeft;

		[NonSerialized]
		public FlowOutput outRight;

		[NonSerialized]
		public FlowOutput outUp;

		[NonSerialized]
		public FlowOutput outDown;

		static GS_SkillGetBlockDir()
		{
			GS_SkillGetBlockDir.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2160_default;
			__obf_state_2160_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2160_2;
				}
				return;
			__obf_state_2160_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillGetBlockDir>())
				{
					goto __obf_state_2160_3;
				}
				goto IL_0092;
			__obf_state_2160_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillGetBlockDir[]>())
				{
					goto __obf_state_2160_1;
				}
				goto IL_0026;
			__obf_state_2160_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2160_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillGetBlockDir>)(new GS_SkillGetBlockDirFormatter()));
				goto IL_0092;
			__obf_state_2160_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillGetBlockDir[]>)(new ArrayFormatter<GS_SkillGetBlockDir>()));
					goto IL_0026;
				}
			IL_0092:
				goto __obf_state_2160_5;
			IL_0026:
				goto __obf_state_2160_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillGetBlockDir? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillGetBlockDir? value)
		{
			int num = 16;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_0320;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_084c;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_0320;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0320;
				case 26:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_02b2;
				case 42:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_01ab;
				case 50:
					value._name = text;
					goto IL_03fb;
				case 19:
					value._name = text;
					goto IL_080a;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 36;
						break;
					}
					goto IL_0320;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillGetBlockDir)), ((b2)), ((b)));
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0320;
				case 15:
					value.nodeIndex = num3;
					return;
				case 29:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_05fa;
				case 34:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0760;
				case 23:
					if (7 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 13:
					value._ID = iD;
					goto IL_0760;
				case 35:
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
					goto IL_0280;
				case 31:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0638;
				case 14:
					num = ((value != null) ? 28 : 37);
					break;
				case 44:
					num = ((b > b2) ? 30 : 14);
					break;
				case 10:
					value._ID = iD;
					goto IL_015d;
				case 27:
					value._grouptag = grouptag;
					goto IL_062c;
				case 22:
					num = ((value == null) ? 2 : 35);
					break;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0320;
				case 17:
					if (value != null)
					{
						goto IL_0280;
					}
					goto IL_0724;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_0320;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0314;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0724;
				case 53:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_062c;
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_01ab;
				case 47:
					value.nodeIndex = num3;
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_0320;
				case 21:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 6:
					value = new GS_SkillGetBlockDir();
					num = (MemoryPackSerializer.release ? 31 : 1);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0320;
				case 54:
					value._tag = text2;
					goto IL_02b2;
				case 40:
					value = null;
					return;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0320;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0320;
				case 39:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0314;
				case 51:
					value._UID = uID;
					goto IL_02ee;
				case 3:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0320;
				case 18:
					value._grouptag = grouptag;
					goto IL_07b5;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_084c;
				case 33:
					value._tag = text2;
					goto IL_05fa;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 40;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 7;
					break;
				case 48:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_03fb;
				case 20:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_07b5;
				case 4:
					value._UID = uID;
					goto IL_0638;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0320;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 25:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_015d;
				case 32:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_080a;
				case 7:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 44);
					break;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_02ee;
				case 12:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 3;
							break;
						}
						goto IL_0320;
					}
					IL_084c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 12);
						break;
					}
					goto IL_0320;
					IL_02b2:
					num = 34;
					break;
					IL_0638:
					num = 48;
					break;
					IL_0280:
					num = 38;
					break;
					IL_0320:
					num = 17;
					break;
					IL_0760:
					num = 39;
					break;
					IL_07b5:
					num = 26;
					break;
					IL_02ee:
					num = 32;
					break;
					IL_05fa:
					num = 25;
					break;
					IL_0314:
					num = 21;
					break;
					IL_080a:
					num = 53;
					break;
					IL_0724:
					num = 6;
					break;
					IL_03fb:
					num = 20;
					break;
					IL_062c:
					num = 29;
					break;
					IL_015d:
					num = 42;
					break;
					IL_01ab:
					num = 23;
					break;
				}
			}
		}
	}
}
