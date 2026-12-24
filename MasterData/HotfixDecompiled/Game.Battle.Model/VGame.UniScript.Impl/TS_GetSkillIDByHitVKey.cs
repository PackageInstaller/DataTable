namespace VGame.UniScript.Impl
{
	[Name("从模板命中按键取技能ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按指定VKey模板依次检测Owner的虚拟输入，命中哪个按键就返回该按键对应的技能ID。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetSkillIDByHitVKey : ATargetScriptBase, IMemoryPackable<TS_GetSkillIDByHitVKey>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetSkillIDByHitVKeyFormatter : MemoryPackFormatter<TS_GetSkillIDByHitVKey>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetSkillIDByHitVKey value)
			{
				TS_GetSkillIDByHitVKey.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetSkillIDByHitVKey value)
			{
				TS_GetSkillIDByHitVKey.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("tid")]
		[MemoryPackOrder(0)]
		public int templateID;

		static TS_GetSkillIDByHitVKey()
		{
			TS_GetSkillIDByHitVKey.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2237_default;
			__obf_state_2237_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2237_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetSkillIDByHitVKey[]>)(new ArrayFormatter<TS_GetSkillIDByHitVKey>()));
				goto IL_0076;
			__obf_state_2237_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetSkillIDByHitVKey>())
				{
					goto __obf_state_2237_2;
				}
				goto IL_006e;
			__obf_state_2237_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetSkillIDByHitVKey>)(new TS_GetSkillIDByHitVKeyFormatter()));
				goto IL_006e;
			__obf_state_2237_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2237_1;
				}
				return;
			__obf_state_2237_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetSkillIDByHitVKey[]>())
					{
						goto __obf_state_2237_5;
					}
					goto IL_0076;
				}
			IL_0076:
				goto __obf_state_2237_0;
			IL_006e:
				goto __obf_state_2237_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetSkillIDByHitVKey? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.templateID, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetSkillIDByHitVKey? value)
		{
			int num = 51;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num4 = default;
			byte b = default;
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
				case 4:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.templateID = num2;
					value.nodeIndex = num4;
					return;
				case 54:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06c6;
				case 61:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out num2, out num4);
					goto IL_082a;
				case 57:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0151;
				case 55:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0472;
				case 59:
					value._UID = uID;
					goto IL_0526;
				case 53:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0803;
				case 0:
					value.nodeIndex = num4;
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 8)
					{
					}
					goto IL_09a4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 29;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 35;
					break;
				case 14:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_07eb;
				case 20:
					value._grouptag = grouptag;
					goto IL_051a;
				case 35:
					b2 = (byte)num3;
					num = ((b != b2) ? 34 : 56);
					break;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_039c;
				case 60:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_0441;
				case 15:
					value._name = text;
					goto IL_0803;
				case 9:
					value._UID = uID;
					goto IL_0151;
				case 49:
					value = new TS_GetSkillIDByHitVKey();
					num = ((!MemoryPackSerializer.release) ? 18 : 57);
					break;
				case 5:
					value._tag = text2;
					goto IL_06ba;
				case 38:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0970;
				case 52:
					value.nodeIndex = num4;
					return;
				case 22:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_036b;
				case 45:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0696;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_09a4;
				case 40:
					value._tag = text2;
					goto IL_0472;
				case 24:
					num = ((value == null) ? 22 : 48);
					break;
				case 12:
					value._grouptag = grouptag;
					goto IL_06c6;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_09a4;
				case 29:
					value = null;
					return;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_09a4;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.templateID;
					num4 = value.nodeIndex;
					goto IL_036b;
				case 21:
					value._ID = iD;
					goto IL_0696;
				case 37:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 42:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_06a2;
				case 41:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_06ba;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_09a4;
				case 58:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_09a4;
				case 31:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0441;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.templateID;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					goto IL_050e;
				case 17:
					if (value != null)
					{
						goto IL_050e;
					}
					goto IL_082a;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					_ = 8;
					goto IL_09a4;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 58;
						break;
					}
					goto IL_09a4;
				case 23:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_051a;
				case 7:
					value.templateID = num2;
					goto IL_07eb;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_09a4;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_09a4;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_09a4;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_09a4;
				case 56:
					num = ((value != null) ? 1 : 61);
					break;
				case 27:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_039c;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_09a4;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_09a4;
				case 34:
					num = ((b > b2) ? 2 : 24);
					break;
				case 47:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0853;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetSkillIDByHitVKey)), ((b2)), ((b)));
					return;
				case 18:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0526;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 50;
						break;
					}
					goto IL_09a4;
				case 36:
					value._ID = iD;
					goto IL_0970;
				case 43:
					value.templateID = num2;
					goto IL_06a2;
				case 3:
					value._name = text;
					goto IL_0853;
				case 33:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 19;
							break;
						}
						goto IL_09a4;
					}
					IL_0970:
					num = 27;
					break;
					IL_06ba:
					num = 45;
					break;
					IL_0853:
					num = 23;
					break;
					IL_0803:
					num = 54;
					break;
					IL_0441:
					num = 14;
					break;
					IL_0526:
					num = 53;
					break;
					IL_039c:
					num = 42;
					break;
					IL_050e:
					num = 4;
					break;
					IL_051a:
					num = 55;
					break;
					IL_0472:
					num = 38;
					break;
					IL_07eb:
					num = 37;
					break;
					IL_06a2:
					num = 60;
					break;
					IL_06c6:
					num = 41;
					break;
					IL_082a:
					num = 49;
					break;
					IL_0151:
					num = 47;
					break;
					IL_0696:
					num = 31;
					break;
					IL_036b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 46);
						break;
					}
					goto IL_09a4;
					IL_09a4:
					num = 17;
					break;
				}
			}
		}
	}
}
