namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("角色卡数值比较", 0)]
	public class CT_CheckCharacterAttr : CConditionTask, IMemoryPackable<CT_CheckCharacterAttr>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCharacterAttrFormatter : MemoryPackFormatter<CT_CheckCharacterAttr>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterAttr value)
			{
				CT_CheckCharacterAttr.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterAttr value)
			{
				cfg.script.CT_CheckCharacterAttr.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ip")]
		[LubanName("Ipid")]
		[MemoryPackOrder(0)]
		public cfg.ip_character.IPCharacterEnum Ipid;

		[fsSerializeAs("b")]
		[LubanName("BuffType")]
		[MemoryPackOrder(1)]
		public cfg.Board.ECellBuff BuffType;

		[fsSerializeAs("attribute")]
		[LubanName("attribute")]
		[MemoryPackOrder(2)]
		public cfg.Cultivation.EAttributeType Attribute;

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(3)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(4)]
		public int Value;

		public const int __ID__ = 798195293;

		[MemoryPackConstructor]
		public CT_CheckCharacterAttr()
		{
		}

		public CT_CheckCharacterAttr(ByteBuf _buf)
			: base(_buf)
		{
			Ipid = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
			BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
			Attribute = (cfg.Cultivation.EAttributeType)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckCharacterAttr DeserializeCT_CheckCharacterAttr(ByteBuf _buf)
		{
			return new CT_CheckCharacterAttr(_buf);
		}

		public override int GetTypeId()
		{
			return 798195293;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Ipid:";
			array[3] = Ipid.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",BuffType:";
			array[5] = BuffType.ToString();
			array[6] = ",Attribute:";
			array[7] = Attribute.ToString();
			array[8] = ",CmpType:";
			array[9] = CmpType.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Value:";
			array[11] = Value.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckCharacterAttr()
		{
			cfg.script.CT_CheckCharacterAttr.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2005_default;
			__obf_state_2005_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterAttr[]>())
				{
					goto __obf_state_2005_7;
				}
				goto IL_011e;
			__obf_state_2005_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterAttr>())
				{
					goto __obf_state_2005_8;
				}
				goto IL_0183;
			__obf_state_2005_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterAttr>)(new CT_CheckCharacterAttrFormatter()));
				goto IL_0183;
			__obf_state_2005_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2005_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.ip_character.IPCharacterEnum>())
				{
					goto __obf_state_2005_5;
				}
				goto IL_013a;
			__obf_state_2005_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.ip_character.IPCharacterEnum>)(new UnmanagedFormatter<cfg.ip_character.IPCharacterEnum>()));
				goto IL_013a;
			__obf_state_2005_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.EAttributeType>)(new UnmanagedFormatter<cfg.Cultivation.EAttributeType>()));
				goto IL_00ec;
			__obf_state_2005_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterAttr[]>)(new ArrayFormatter<CT_CheckCharacterAttr>()));
				goto IL_011e;
			__obf_state_2005_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2005_6;
				}
				goto IL_0098;
			__obf_state_2005_10:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.EAttributeType>())
				{
					goto __obf_state_2005_4;
				}
				goto IL_00ec;
			__obf_state_2005_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2005_0;
				}
				return;
			__obf_state_2005_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
					goto IL_0098;
				}
			IL_011e:
				goto __obf_state_2005_3;
			IL_0183:
				goto __obf_state_2005_11;
			IL_0098:
				goto __obf_state_2005_10;
			IL_00ec:
				goto __obf_state_2005_1;
			IL_013a:
				goto __obf_state_2005_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterAttr? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Ipid, in value.BuffType, in value.Attribute, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterAttr? value)
		{
			int num = 52;
			bool invert = default;
			byte b = default;
			cfg.ip_character.IPCharacterEnum ipid = default;
			ENumericCmpType cmpType = default;
			bool isUserDisabled = default;
			cfg.Board.ECellBuff buffType = default;
			cfg.Cultivation.EAttributeType attribute = default;
			int value2 = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckCharacterAttr cT_CheckCharacterAttr = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0187;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0187;
				case 57:
					value.CmpType = cmpType;
					goto IL_04da;
				case 0:
					value.Ipid = ipid;
					goto IL_05c2;
				case 58:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_049b;
				case 21:
					value.CmpType = cmpType;
					goto IL_0825;
				case 45:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					buffType = value.BuffType;
					attribute = value.Attribute;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_0819;
				case 24:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Ipid = ipid;
					value.BuffType = buffType;
					value.Attribute = attribute;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_049b;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCharacterAttr)), ((b2)), ((b)));
					goto IL_049b;
				case 19:
					value.BuffType = buffType;
					goto IL_048f;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_0187;
				case 35:
					value.Ipid = ipid;
					goto IL_087c;
				case 34:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0428;
				case 32:
					value.BuffType = buffType;
					goto IL_0932;
				case 48:
					if (value == null)
					{
						goto IL_0265;
					}
					goto IL_0819;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 28;
					}
					else
					{
						num = 23;
					}
					break;
				case 2:
					num = ((b <= b2) ? 3 : 41);
					break;
				case 10:
					value.Attribute = attribute;
					goto IL_04b4;
				case 14:
					num = ((value == null) ? 31 : 45);
					break;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_048f;
				case 53:
				{
					CT_CheckCharacterAttr? obj = value;
					if (obj == null)
					{
						cT_CheckCharacterAttr = obj;
						num = 5;
					}
					else
					{
						cT_CheckCharacterAttr = obj;
						num = 46;
					}
					break;
				}
				case 23:
					value = null;
					goto IL_049b;
				case 44:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					buffType = value.BuffType;
					attribute = value.Attribute;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_0418;
				case 56:
					value._isUserDisabled = isUserDisabled;
					goto IL_0591;
				case 4:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_05c2;
				case 43:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_04b4;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 7;
					goto IL_0187;
				case 28:
					b2 = (byte)num2;
					num = ((b == b2) ? 14 : 2);
					break;
				case 29:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_051d;
				case 36:
					value = new CT_CheckCharacterAttr();
					num = ((!MemoryPackSerializer.release) ? 18 : 37);
					break;
				case 6:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0932;
				case 22:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_04da;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_0187;
				case 54:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b1;
				case 40:
					value.Invert = invert;
					goto IL_0428;
				case 20:
					value.Value = value2;
					goto IL_049b;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_0187;
				case 42:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0825;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0187;
				case 47:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_07f0;
				case 49:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					ipid = (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					buffType = (cfg.Board.ECellBuff)(0);
					attribute = (cfg.Cultivation.EAttributeType)(0);
					cmpType = (ENumericCmpType)ExprUtility.Multiply((-1691519837), (0));
					value2 = 0;
					goto IL_0418;
				case 13:
					value.Attribute = attribute;
					goto IL_051d;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.ip_character.IPCharacterEnum, cfg.Board.ECellBuff, cfg.Cultivation.EAttributeType, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out ipid, out buffType, out attribute, out cmpType, out value2);
					goto IL_0265;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0187;
				case 18:
					if ((1) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0591;
				case 16:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_087c;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0187;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 7)
					{
					}
					goto IL_0187;
				case 51:
					value.Invert = invert;
					goto IL_07f0;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0187;
				case 3:
					num = ((value == null) ? 49 : 44);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0187;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_0187;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0187;
				case 7:
					value.Value = value2;
					goto IL_049b;
				case 5:
					return;
				case 15:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_049b;
				case 37:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_01b1;
				case 46:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCharacterAttr)).OnAfterDeserialize();
						return;
					}
					IL_0819:
					num = 24;
					break;
					IL_0825:
					num = 58;
					break;
					IL_04b4:
					num = 42;
					break;
					IL_049b:
					num = 53;
					break;
					IL_07f0:
					num = 4;
					break;
					IL_04da:
					num = 15;
					break;
					IL_05c2:
					num = 27;
					break;
					IL_01b1:
					num = 47;
					break;
					IL_0265:
					num = 36;
					break;
					IL_0932:
					num = 29;
					break;
					IL_0428:
					num = 16;
					break;
					IL_051d:
					num = 22;
					break;
					IL_087c:
					num = 6;
					break;
					IL_0187:
					num = 48;
					break;
					IL_0591:
					num = 34;
					break;
					IL_0418:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 30 : 50);
						break;
					}
					goto IL_0187;
					IL_048f:
					num = 43;
					break;
				}
			}
		}
	}
}
