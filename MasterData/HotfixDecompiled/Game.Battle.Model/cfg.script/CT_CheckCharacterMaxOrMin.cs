namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("角色卡数值最值", 0)]
	public class CT_CheckCharacterMaxOrMin : CConditionTask, IMemoryPackable<CT_CheckCharacterMaxOrMin>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCharacterMaxOrMinFormatter : MemoryPackFormatter<CT_CheckCharacterMaxOrMin>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterMaxOrMin value)
			{
				CT_CheckCharacterMaxOrMin.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterMaxOrMin value)
			{
				cfg.script.CT_CheckCharacterMaxOrMin.Deserialize(ref reader, ref value);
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

		[fsSerializeAs("bMax")]
		[LubanName("bMax")]
		[MemoryPackOrder(3)]
		public bool BMax;

		public const int __ID__ = 425060567;

		[MemoryPackConstructor]
		public CT_CheckCharacterMaxOrMin()
		{
		}

		public CT_CheckCharacterMaxOrMin(ByteBuf _buf)
			: base(_buf)
		{
			Ipid = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
			BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
			Attribute = (cfg.Cultivation.EAttributeType)((ByteBuf)(_buf)).ReadInt();
			BMax = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_CheckCharacterMaxOrMin DeserializeCT_CheckCharacterMaxOrMin(ByteBuf _buf)
		{
			return new CT_CheckCharacterMaxOrMin(_buf);
		}

		public override int GetTypeId()
		{
			return 425060567;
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
			string[] array = new string[11];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Ipid:";
			array[3] = Ipid.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",BuffType:";
			array[5] = BuffType.ToString();
			array[6] = ",Attribute:";
			array[7] = Attribute.ToString();
			array[8] = ",BMax:";
			array[9] = BMax.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckCharacterMaxOrMin()
		{
			cfg.script.CT_CheckCharacterMaxOrMin.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2006_default;
			__obf_state_2006_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterMaxOrMin>)(new CT_CheckCharacterMaxOrMinFormatter()));
				goto IL_00db;
			__obf_state_2006_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				goto IL_0098;
			__obf_state_2006_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2006_9;
				}
				goto IL_0098;
			__obf_state_2006_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterMaxOrMin[]>)(new ArrayFormatter<CT_CheckCharacterMaxOrMin>()));
				goto IL_00d0;
			__obf_state_2006_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.EAttributeType>)(new UnmanagedFormatter<cfg.Cultivation.EAttributeType>()));
				return;
			__obf_state_2006_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterMaxOrMin[]>())
				{
					goto __obf_state_2006_7;
				}
				goto IL_00d0;
			__obf_state_2006_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterMaxOrMin>())
				{
					goto __obf_state_2006_4;
				}
				goto IL_00db;
			__obf_state_2006_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.ip_character.IPCharacterEnum>())
				{
					goto __obf_state_2006_0;
				}
				goto IL_00c5;
			__obf_state_2006_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.ip_character.IPCharacterEnum>)(new UnmanagedFormatter<cfg.ip_character.IPCharacterEnum>()));
				goto IL_00c5;
			__obf_state_2006_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.EAttributeType>())
					{
						goto __obf_state_2006_2;
					}
					return;
				}
			IL_00db:
				goto __obf_state_2006_3;
			IL_00c5:
				goto __obf_state_2006_5;
			IL_0098:
				goto __obf_state_2006_1;
			IL_00d0:
				goto __obf_state_2006_8;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterMaxOrMin? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Ipid, in value.BuffType, in value.Attribute, in value.BMax);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterMaxOrMin? value)
		{
			int num = 47;
			cfg.Cultivation.EAttributeType attribute = default;
			byte b = default;
			bool isUserDisabled = default;
			cfg.Board.ECellBuff buffType = default;
			bool invert = default;
			cfg.ip_character.IPCharacterEnum ipid = default;
			bool bMax = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckCharacterMaxOrMin cT_CheckCharacterMaxOrMin = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_0101;
				case 20:
					return;
				case 26:
					num = ((value != null) ? 4 : 39);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 35;
						break;
					}
					goto IL_0101;
				case 45:
					value.BuffType = buffType;
					goto IL_02ba;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					buffType = value.BuffType;
					attribute = value.Attribute;
					bMax = value.BMax;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bMax);
					goto IL_073d;
				case 44:
					num = ((value != null) ? 37 : 3);
					break;
				case 38:
					if (value != null)
					{
						goto IL_073d;
					}
					goto IL_079b;
				case 10:
					value.Ipid = ipid;
					goto IL_01fe;
				case 52:
					value.Attribute = attribute;
					goto IL_0755;
				case 31:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_01fe;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0485;
				case 49:
					b2 = (byte)num2;
					num = ((b != b2) ? 14 : 26);
					break;
				case 6:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0755;
				case 14:
					num = ((b <= b2) ? 44 : 41);
					break;
				case 23:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_06a1;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0101;
				case 3:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					ipid = (cfg.ip_character.IPCharacterEnum)(0);
					buffType = (cfg.Board.ECellBuff)(0);
					attribute = (cfg.Cultivation.EAttributeType)(0);
					bMax = (byte)(0) != 0;
					goto IL_02e3;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bMax);
					_ = 6;
					goto IL_0101;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 49;
					}
					else
					{
						num = 18;
					}
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0101;
				case 0:
					value.Invert = invert;
					goto IL_0316;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.ip_character.IPCharacterEnum, cfg.Board.ECellBuff, cfg.Cultivation.EAttributeType, bool>(out isUserDisabled, out invert, out ipid, out buffType, out attribute, out bMax);
					goto IL_079b;
				case 21:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_03cd;
				case 37:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					buffType = value.BuffType;
					attribute = value.Attribute;
					bMax = value.BMax;
					goto IL_02e3;
				case 36:
					value.BMax = bMax;
					goto IL_011d;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 29;
						break;
					}
					goto IL_0101;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0101;
				case 1:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_011d;
				case 7:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0485;
				case 12:
					value.BuffType = buffType;
					goto IL_0246;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0101;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0101;
				case 18:
					value = null;
					goto IL_011d;
				case 17:
					value.BMax = bMax;
					goto IL_011d;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCharacterMaxOrMin)), ((b2)), ((b)));
					goto IL_011d;
				case 24:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_011d;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0819;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0819;
				case 48:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0283;
				case 33:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0246;
				case 27:
					value.Ipid = ipid;
					goto IL_0283;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bMax);
					if (b != 6)
					{
					}
					goto IL_0101;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 40;
						break;
					}
					goto IL_0101;
				case 11:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0316;
				case 28:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02ba;
				case 51:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Ipid = ipid;
					value.BuffType = buffType;
					value.Attribute = attribute;
					value.BMax = bMax;
					goto IL_011d;
				case 43:
					value = new CT_CheckCharacterMaxOrMin();
					num = (MemoryPackSerializer.release ? 22 : 7);
					break;
				case 15:
				{
					CT_CheckCharacterMaxOrMin? obj = value;
					if (obj == null)
					{
						cT_CheckCharacterMaxOrMin = obj;
						num = 20;
					}
					else
					{
						cT_CheckCharacterMaxOrMin = obj;
						num = 34;
					}
					break;
				}
				case 50:
					value.Attribute = attribute;
					goto IL_06a1;
				case 9:
					value.Invert = invert;
					goto IL_03cd;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0101;
				case 34:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCharacterMaxOrMin)).OnAfterDeserialize();
						return;
					}
					IL_02e3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 19);
						break;
					}
					goto IL_0101;
					IL_079b:
					num = 43;
					break;
					IL_06a1:
					num = 24;
					break;
					IL_0283:
					num = 33;
					break;
					IL_0819:
					num = 11;
					break;
					IL_073d:
					num = 51;
					break;
					IL_0246:
					num = 23;
					break;
					IL_02ba:
					num = 6;
					break;
					IL_011d:
					num = 15;
					break;
					IL_0485:
					num = 21;
					break;
					IL_03cd:
					num = 48;
					break;
					IL_0316:
					num = 31;
					break;
					IL_0101:
					num = 38;
					break;
					IL_01fe:
					num = 28;
					break;
					IL_0755:
					num = 1;
					break;
				}
			}
		}
	}
}
