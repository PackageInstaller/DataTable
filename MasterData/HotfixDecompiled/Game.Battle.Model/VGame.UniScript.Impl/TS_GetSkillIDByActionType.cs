namespace VGame.UniScript.Impl
{
	[Name("根据Action获取技能ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("根据Action类型，从Owner角色配置的ActionMap中查出对应的技能ID。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetSkillIDByActionType : ATargetScriptBase, IMemoryPackable<TS_GetSkillIDByActionType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetSkillIDByActionTypeFormatter : MemoryPackFormatter<TS_GetSkillIDByActionType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetSkillIDByActionType value)
			{
				TS_GetSkillIDByActionType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetSkillIDByActionType value)
			{
				TS_GetSkillIDByActionType.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.action.EActionType> actionType;

		static TS_GetSkillIDByActionType()
		{
			TS_GetSkillIDByActionType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2236_default;
			__obf_state_2236_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2236_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetSkillIDByActionType[]>())
				{
					goto __obf_state_2236_0;
				}
				goto IL_00a3;
			__obf_state_2236_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetSkillIDByActionType>())
				{
					goto __obf_state_2236_5;
				}
				goto IL_005e;
			__obf_state_2236_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetSkillIDByActionType[]>)(new ArrayFormatter<TS_GetSkillIDByActionType>()));
				goto IL_00a3;
			__obf_state_2236_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2236_2;
				}
				return;
			__obf_state_2236_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetSkillIDByActionType>)(new TS_GetSkillIDByActionTypeFormatter()));
					goto IL_005e;
				}
			IL_00a3:
				goto __obf_state_2236_3;
			IL_005e:
				goto __obf_state_2236_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetSkillIDByActionType? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetSkillIDByActionType? value)
		{
			int num = 17;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_06ce;
				case 47:
					num = ((b > b2) ? 55 : 36);
					break;
				case 12:
					value._grouptag = grouptag;
					goto IL_05fb;
				case 42:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05fb;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_06ce;
				case 20:
					value = null;
					return;
				case 1:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02dd;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_06ce;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_04f1;
				case 23:
					value._UID = uID;
					goto IL_061c;
				case 8:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 24:
					num = ((value == null) ? 13 : 32);
					break;
				case 44:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_061c;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_02dd;
				case 0:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_03bb;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 29;
						break;
					}
					goto IL_06ce;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 37;
					break;
				case 27:
					value._tag = text;
					goto IL_0352;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_06ce;
				case 43:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_02d1;
				case 31:
					value.nodeIndex = num3;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_06ce;
				case 39:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_076c;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_06ce;
				case 28:
					value._ID = iD;
					goto IL_08a8;
				case 34:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0607;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_06ce;
				case 46:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0607;
				case 54:
					value._grouptag = grouptag;
					goto IL_0746;
				case 32:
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
					goto IL_011c;
				case 53:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 49:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_065f;
				case 16:
					value._name = text2;
					goto IL_065f;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_06ce;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 10;
						break;
					}
					goto IL_06ce;
				case 40:
					value._UID = uID;
					goto IL_03bb;
				case 33:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0746;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_06ce;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0352;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_06ce;
				case 48:
					value._name = text2;
					goto IL_02d1;
				case 9:
					if (value != null)
					{
						goto IL_011c;
					}
					goto IL_04f1;
				case 6:
					value = new TS_GetSkillIDByActionType();
					num = ((!MemoryPackSerializer.release) ? 44 : 0);
					break;
				case 50:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_073a;
				case 55:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetSkillIDByActionType)), ((b2)), ((b)));
					return;
				case 52:
					value.nodeIndex = num3;
					return;
				case 19:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 5:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_08a8;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0437;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_06ce;
				case 15:
					value._ID = iD;
					goto IL_073a;
				case 36:
					num = ((value != null) ? 34 : 46);
					break;
				case 18:
					value._tag = text;
					goto IL_076c;
				case 37:
					b2 = (byte)num2;
					num = ((b == b2) ? 24 : 47);
					break;
				case 51:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0437;
				case 30:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 22;
							break;
						}
						goto IL_06ce;
					}
					IL_04f1:
					num = 6;
					break;
					IL_0352:
					num = 5;
					break;
					IL_0437:
					num = 8;
					break;
					IL_02dd:
					num = 53;
					break;
					IL_073a:
					num = 1;
					break;
					IL_03bb:
					num = 43;
					break;
					IL_065f:
					num = 33;
					break;
					IL_011c:
					num = 19;
					break;
					IL_0746:
					num = 35;
					break;
					IL_06ce:
					num = 9;
					break;
					IL_0607:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 25);
						break;
					}
					goto IL_06ce;
					IL_05fb:
					num = 39;
					break;
					IL_08a8:
					num = 51;
					break;
					IL_061c:
					num = 49;
					break;
					IL_076c:
					num = 50;
					break;
					IL_02d1:
					num = 42;
					break;
				}
			}
		}
	}
}
