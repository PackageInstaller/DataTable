namespace VGame.UniScript.Impl
{
	[Name("取子技能配置", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner本次受击时，攻击方使用的子技能索引及配置。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetCurrentSubSkillConfig : ATargetScriptBase, IMemoryPackable<TS_GetCurrentSubSkillConfig>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetCurrentSubSkillConfigFormatter : MemoryPackFormatter<TS_GetCurrentSubSkillConfig>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCurrentSubSkillConfig value)
			{
				TS_GetCurrentSubSkillConfig.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetCurrentSubSkillConfig value)
			{
				TS_GetCurrentSubSkillConfig.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetCurrentSubSkillConfig()
		{
			TS_GetCurrentSubSkillConfig.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2224_default;
			__obf_state_2224_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCurrentSubSkillConfig[]>)(new ArrayFormatter<TS_GetCurrentSubSkillConfig>()));
				goto IL_00b1;
			__obf_state_2224_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCurrentSubSkillConfig>())
				{
					goto __obf_state_2224_1;
				}
				goto IL_0095;
			__obf_state_2224_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2224_0;
				}
				return;
			__obf_state_2224_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2224_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCurrentSubSkillConfig[]>())
				{
					goto __obf_state_2224_4;
				}
				goto IL_00b1;
			__obf_state_2224_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCurrentSubSkillConfig>)(new TS_GetCurrentSubSkillConfigFormatter()));
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_2224_5;
			IL_00b1:
				goto __obf_state_2224_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCurrentSubSkillConfig? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetCurrentSubSkillConfig? value)
		{
			int num = 32;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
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
				case 18:
					num = ((value == null) ? 10 : 8);
					break;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0352;
				case 45:
					value._grouptag = grouptag;
					goto IL_01a8;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0352;
				case 20:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07c3;
				case 43:
					value = new TS_GetCurrentSubSkillConfig();
					num = (MemoryPackSerializer.release ? 31 : 52);
					break;
				case 31:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0901;
				case 48:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_01cc;
				case 28:
					value._tag = text2;
					goto IL_0327;
				case 15:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_01a8;
				case 40:
					value._name = text;
					goto IL_07c3;
				case 29:
					value._grouptag = grouptag;
					goto IL_00ff;
				case 17:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0327;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_0352;
				case 30:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0281;
				case 41:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0714;
				case 27:
					if (7 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 4:
					value._name = text;
					goto IL_015b;
				case 9:
					value._ID = iD;
					goto IL_053e;
				case 3:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0352;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0352;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0352;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 1;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 38;
					break;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetCurrentSubSkillConfig)), ((b2)), ((b)));
					return;
				case 22:
					num = ((value != null) ? 25 : 48);
					break;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_0352;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 23:
					value._tag = text2;
					goto IL_0714;
				case 1:
					value = null;
					return;
				case 13:
					value._UID = uID;
					goto IL_06ef;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0281;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0352;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0123;
				case 38:
					b2 = (byte)num3;
					num = ((b == b2) ? 18 : 14);
					break;
				case 2:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_015b;
				case 37:
					value._ID = iD;
					goto IL_0386;
				case 8:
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
					goto IL_0507;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0352;
				case 14:
					num = ((b > b2) ? 49 : 22);
					break;
				case 54:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0352;
				case 51:
					if (value == null)
					{
						goto IL_0123;
					}
					goto IL_0507;
				case 11:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_053e;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0352;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_0352;
				case 42:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0386;
				case 33:
					value._UID = uID;
					goto IL_0901;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_0352;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_01cc;
				case 0:
					value.nodeIndex = num2;
					return;
				case 47:
					value.nodeIndex = num2;
					return;
				case 44:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_00ff;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_088b;
				case 52:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_06ef;
				case 53:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_088b;
				case 24:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 12;
							break;
						}
						goto IL_0352;
					}
					IL_015b:
					num = 44;
					break;
					IL_0901:
					num = 20;
					break;
					IL_088b:
					num = 27;
					break;
					IL_0714:
					num = 42;
					break;
					IL_01a8:
					num = 17;
					break;
					IL_0281:
					num = 54;
					break;
					IL_0507:
					num = 36;
					break;
					IL_0386:
					num = 53;
					break;
					IL_00ff:
					num = 41;
					break;
					IL_0123:
					num = 43;
					break;
					IL_06ef:
					num = 2;
					break;
					IL_0327:
					num = 11;
					break;
					IL_01cc:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 6);
						break;
					}
					goto IL_0352;
					IL_0352:
					num = 51;
					break;
					IL_07c3:
					num = 15;
					break;
					IL_053e:
					num = 30;
					break;
				}
			}
		}
	}
}
