namespace VGame.UniScript.Impl
{
	[Name("随机移除X个通用灵感", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("从removeTarget身上随机挑选removeCount种通用类Token，每种移除1个；removeTarget不传则默认取Owner。输出实际移除的总数量(取正值)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillRandRemoveCommonToken : AGlobalScriptBase, IMemoryPackable<GS_SkillRandRemoveCommonToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillRandRemoveCommonTokenFormatter : MemoryPackFormatter<GS_SkillRandRemoveCommonToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillRandRemoveCommonToken value)
			{
				GS_SkillRandRemoveCommonToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillRandRemoveCommonToken value)
			{
				GS_SkillRandRemoveCommonToken.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<object> removeTarget;

		[NonSerialized]
		public ValueInput<FP> removeCount;

		[NonSerialized]
		public FlowOutput outFlow;

		[NonSerialized]
		public ValueOutput<FP> finalModifyCount;

		static GS_SkillRandRemoveCommonToken()
		{
			GS_SkillRandRemoveCommonToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2163_default;
			__obf_state_2163_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillRandRemoveCommonToken[]>())
				{
					goto __obf_state_2163_5;
				}
				goto IL_0069;
			__obf_state_2163_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillRandRemoveCommonToken[]>)(new ArrayFormatter<GS_SkillRandRemoveCommonToken>()));
				goto IL_0069;
			__obf_state_2163_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillRandRemoveCommonToken>())
				{
					goto __obf_state_2163_0;
				}
				goto IL_0026;
			__obf_state_2163_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2163_1;
				}
				return;
			__obf_state_2163_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillRandRemoveCommonToken>)(new GS_SkillRandRemoveCommonTokenFormatter()));
				goto IL_0026;
			__obf_state_2163_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0069:
				goto __obf_state_2163_2;
			IL_0026:
				goto __obf_state_2163_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillRandRemoveCommonToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillRandRemoveCommonToken? value)
		{
			int num = 34;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0227;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 11;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 37;
					break;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0227;
				case 23:
					value._ID = iD;
					goto IL_00fc;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_077e;
				case 3:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 32:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0798;
				case 20:
					value._grouptag = grouptag;
					goto IL_019e;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_0227;
				case 26:
					value.nodeIndex = num3;
					return;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_0227;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0798;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0227;
				case 11:
					value = null;
					return;
				case 52:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_077e;
				case 27:
					value._grouptag = grouptag;
					goto IL_047f;
				case 1:
					value._name = text;
					goto IL_01aa;
				case 8:
					value = new GS_SkillRandRemoveCommonToken();
					num = ((!MemoryPackSerializer.release) ? 5 : 14);
					break;
				case 24:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0616;
				case 28:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_01aa;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_0227;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_0227;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0227;
				case 30:
					num = ((value != null) ? 51 : 32);
					break;
				case 31:
					if (value != null)
					{
						goto IL_0497;
					}
					goto IL_05d8;
				case 54:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 55:
					num = ((value == null) ? 49 : 6);
					break;
				case 44:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_047f;
				case 13:
					value._UID = uID;
					goto IL_02db;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_07be;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0227;
				case 19:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_019e;
				case 45:
					num = ((b > b2) ? 42 : 30);
					break;
				case 48:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0446;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_02db;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_05d8;
				case 4:
					value._name = text;
					goto IL_0616;
				case 15:
					value.nodeIndex = num3;
					return;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_0227;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_03fa;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0227;
				case 41:
					value._UID = uID;
					goto IL_045e;
				case 6:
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
					goto IL_0497;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0227;
				case 50:
					value._ID = iD;
					goto IL_0446;
				case 37:
					b2 = (byte)num2;
					num = ((b != b2) ? 45 : 55);
					break;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_0227;
				case 36:
					value._tag = text2;
					goto IL_01e1;
				case 38:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_00fc;
				case 40:
					value._tag = text2;
					goto IL_03fa;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillRandRemoveCommonToken)), ((b2)), ((b)));
					return;
				case 5:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_045e;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0227;
				case 33:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01e1;
				case 29:
					{
						if (6 <= b)
						{
							num = 21;
							break;
						}
						goto IL_07be;
					}
					IL_0616:
					num = 19;
					break;
					IL_01e1:
					num = 48;
					break;
					IL_01aa:
					num = 44;
					break;
					IL_045e:
					num = 24;
					break;
					IL_047f:
					num = 33;
					break;
					IL_03fa:
					num = 38;
					break;
					IL_0446:
					num = 52;
					break;
					IL_077e:
					num = 54;
					break;
					IL_07be:
					num = 3;
					break;
					IL_02db:
					num = 28;
					break;
					IL_00fc:
					num = 29;
					break;
					IL_0497:
					num = 47;
					break;
					IL_05d8:
					num = 8;
					break;
					IL_019e:
					num = 35;
					break;
					IL_0798:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 2);
						break;
					}
					goto IL_0227;
					IL_0227:
					num = 31;
					break;
				}
			}
		}
	}
}
