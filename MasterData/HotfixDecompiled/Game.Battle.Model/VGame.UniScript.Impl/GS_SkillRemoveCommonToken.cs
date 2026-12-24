namespace VGame.UniScript.Impl
{
	[Name("移除通用灵感", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把removeTarget身上所有对抗类(Against)Token全部移除；removeTarget不传则默认取Owner。输出实际移除的总数量(取正值)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillRemoveCommonToken : AGlobalScriptBase, IMemoryPackable<GS_SkillRemoveCommonToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillRemoveCommonTokenFormatter : MemoryPackFormatter<GS_SkillRemoveCommonToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillRemoveCommonToken value)
			{
				GS_SkillRemoveCommonToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillRemoveCommonToken value)
			{
				GS_SkillRemoveCommonToken.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<object> removeTarget;

		[NonSerialized]
		public FlowOutput outFlow;

		[NonSerialized]
		public ValueOutput<FP> totalRemovedCount;

		static GS_SkillRemoveCommonToken()
		{
			GS_SkillRemoveCommonToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2165_default;
			__obf_state_2165_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillRemoveCommonToken>)(new GS_SkillRemoveCommonTokenFormatter()));
				goto IL_006e;
			__obf_state_2165_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillRemoveCommonToken[]>)(new ArrayFormatter<GS_SkillRemoveCommonToken>()));
				goto IL_00b1;
			__obf_state_2165_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillRemoveCommonToken[]>())
				{
					goto __obf_state_2165_3;
				}
				goto IL_00b1;
			__obf_state_2165_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillRemoveCommonToken>())
				{
					goto __obf_state_2165_2;
				}
				goto IL_006e;
			__obf_state_2165_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2165_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2165_1;
					}
					return;
				}
			IL_00b1:
				goto __obf_state_2165_5;
			IL_006e:
				goto __obf_state_2165_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillRemoveCommonToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillRemoveCommonToken? value)
		{
			int num = 11;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0458;
				case 34:
					num = ((value == null) ? 9 : 43);
					break;
				case 42:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0464;
				case 17:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0210;
				case 36:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0436;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 32;
					}
					else
					{
						num = 40;
					}
					break;
				case 8:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_06d2;
				case 40:
					value = null;
					return;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0458;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillRemoveCommonToken)), ((b2)), ((b)));
					return;
				case 32:
					b2 = (byte)num3;
					num = ((b != b2) ? 15 : 34);
					break;
				case 16:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0458;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0697;
				case 22:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_01db;
				case 2:
					value._tag = text;
					goto IL_07a3;
				case 38:
					value.nodeIndex = num2;
					return;
				case 27:
					value = new GS_SkillRemoveCommonToken();
					num = (MemoryPackSerializer.release ? 42 : 6);
					break;
				case 25:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0697;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0458;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_02dd;
				case 26:
					value.nodeIndex = num2;
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_0458;
				case 33:
					value._UID = uID;
					goto IL_0183;
				case 49:
					value._name = text2;
					goto IL_0436;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 31;
						break;
					}
					goto IL_0458;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0458;
				case 15:
					num = ((b <= b2) ? 19 : 51);
					break;
				case 43:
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
					goto IL_02a9;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_0458;
				case 13:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0177;
				case 39:
					if (value == null)
					{
						goto IL_00ff;
					}
					goto IL_02a9;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0458;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_0458;
				case 20:
					value._ID = iD;
					goto IL_02e9;
				case 28:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0637;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_0458;
				case 46:
					value._UID = uID;
					goto IL_0464;
				case 29:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06d2;
				case 24:
					value._grouptag = grouptag;
					goto IL_0177;
				case 19:
					num = ((value != null) ? 8 : 29);
					break;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0458;
				case 30:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_04f3;
				case 50:
					value._ID = iD;
					goto IL_04f3;
				case 47:
					value._name = text2;
					goto IL_0210;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0458;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_07a3;
				case 12:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_02dd;
				case 44:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_02e9;
				case 21:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0183;
				case 14:
					value._grouptag = grouptag;
					goto IL_0637;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0458;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_00ff;
				case 35:
					value._tag = text;
					goto IL_01db;
				case 55:
					{
						if (7 <= b)
						{
							num = 26;
							break;
						}
						return;
					}
					IL_07a3:
					num = 30;
					break;
					IL_0210:
					num = 28;
					break;
					IL_01db:
					num = 44;
					break;
					IL_0697:
					num = 55;
					break;
					IL_04f3:
					num = 12;
					break;
					IL_0458:
					num = 39;
					break;
					IL_0464:
					num = 36;
					break;
					IL_0637:
					num = 53;
					break;
					IL_02e9:
					num = 25;
					break;
					IL_00ff:
					num = 27;
					break;
					IL_0177:
					num = 22;
					break;
					IL_02a9:
					num = 16;
					break;
					IL_06d2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 48 : 0);
						break;
					}
					goto IL_0458;
					IL_0183:
					num = 17;
					break;
					IL_0436:
					num = 13;
					break;
					IL_02dd:
					num = 21;
					break;
				}
			}
		}
	}
}
