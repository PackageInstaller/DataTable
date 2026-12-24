namespace VGame.UniScript.Impl
{
	[Name("命中分歧逻辑", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按上一次判定框结果走分支：击中闪避框且敌方处于闪避/拼刀态→被闪避；击中格挡框且敌方处于拼刀态→被拼刀；其余情况→命中。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillHitBranchLogic : AGlobalScriptBase, IMemoryPackable<GS_SkillHitBranchLogic>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillHitBranchLogicFormatter : MemoryPackFormatter<GS_SkillHitBranchLogic>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillHitBranchLogic value)
			{
				GS_SkillHitBranchLogic.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillHitBranchLogic value)
			{
				GS_SkillHitBranchLogic.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outHit;

		[NonSerialized]
		public FlowOutput outParried;

		[NonSerialized]
		public FlowOutput outDodged;

		static GS_SkillHitBranchLogic()
		{
			GS_SkillHitBranchLogic.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2161_default;
			__obf_state_2161_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillHitBranchLogic[]>())
				{
					goto __obf_state_2161_1;
				}
				goto IL_0029;
			__obf_state_2161_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2161_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2161_0;
				}
				return;
			__obf_state_2161_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillHitBranchLogic[]>)(new ArrayFormatter<GS_SkillHitBranchLogic>()));
				goto IL_0029;
			__obf_state_2161_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillHitBranchLogic>)(new GS_SkillHitBranchLogicFormatter()));
				goto IL_00a0;
			__obf_state_2161_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillHitBranchLogic>())
					{
						goto __obf_state_2161_5;
					}
					goto IL_00a0;
				}
			IL_00a0:
				goto __obf_state_2161_4;
			IL_0029:
				goto __obf_state_2161_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillHitBranchLogic? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillHitBranchLogic? value)
		{
			int num = 34;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0540;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_063b;
				case 50:
					if (value == null)
					{
						goto IL_0518;
					}
					goto IL_067c;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_0701;
				case 39:
					value._ID = iD;
					goto IL_03f6;
				case 35:
					value._name = text;
					goto IL_022e;
				case 3:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0174;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_0701;
				case 1:
					value._tag = text2;
					goto IL_069e;
				case 45:
					value._grouptag = grouptag;
					goto IL_031b;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_0701;
				case 12:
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
					goto IL_067c;
				case 22:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_022e;
				case 25:
					num = ((b <= b2) ? 41 : 17);
					break;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_0540;
				case 28:
					value = null;
					return;
				case 41:
					num = ((value == null) ? 44 : 48);
					break;
				case 38:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 55:
					b2 = (byte)num3;
					num = ((b == b2) ? 47 : 25);
					break;
				case 42:
					value._ID = iD;
					goto IL_060b;
				case 47:
					num = ((value != null) ? 12 : 19);
					break;
				case 13:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_03f6;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0701;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0518;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0701;
				case 4:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 46;
						break;
					}
					goto IL_0701;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_0701;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_0701;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0701;
				case 54:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_00ff;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillHitBranchLogic)), ((b2)), ((b)));
					return;
				case 8:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03ad;
				case 32:
					value.nodeIndex = num2;
					return;
				case 31:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_077d;
				case 23:
					value._UID = uID;
					goto IL_01d4;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0701;
				case 2:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_060b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 28;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 55;
					break;
				case 27:
					value._grouptag = grouptag;
					goto IL_03ad;
				case 10:
					value._name = text;
					goto IL_00ff;
				case 44:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_063b;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0701;
				case 26:
					value._UID = uID;
					goto IL_0917;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0174;
				case 11:
					value.nodeIndex = num2;
					return;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0701;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0701;
				case 14:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_031b;
				case 51:
					value._tag = text2;
					goto IL_077d;
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_01d4;
				case 33:
					value = new GS_SkillHitBranchLogic();
					num = ((!MemoryPackSerializer.release) ? 18 : 36);
					break;
				case 36:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0917;
				case 24:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_069e;
				case 37:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 20;
							break;
						}
						goto IL_0701;
					}
					IL_03f6:
					num = 21;
					break;
					IL_0540:
					num = 4;
					break;
					IL_0917:
					num = 22;
					break;
					IL_067c:
					num = 53;
					break;
					IL_0518:
					num = 33;
					break;
					IL_01d4:
					num = 54;
					break;
					IL_063b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 29 : 52);
						break;
					}
					goto IL_0701;
					IL_077d:
					num = 13;
					break;
					IL_03ad:
					num = 31;
					break;
					IL_031b:
					num = 24;
					break;
					IL_00ff:
					num = 8;
					break;
					IL_069e:
					num = 2;
					break;
					IL_0701:
					num = 50;
					break;
					IL_0174:
					num = 38;
					break;
					IL_022e:
					num = 14;
					break;
					IL_060b:
					num = 3;
					break;
				}
			}
		}
	}
}
