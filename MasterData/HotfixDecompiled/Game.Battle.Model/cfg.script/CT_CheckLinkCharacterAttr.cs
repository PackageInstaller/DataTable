namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测相邻角色属性", 0)]
	public class CT_CheckLinkCharacterAttr : CConditionTask, IGetChessBuffCTDesc, IMemoryPackable<CT_CheckLinkCharacterAttr>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckLinkCharacterAttrFormatter : MemoryPackFormatter<CT_CheckLinkCharacterAttr>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckLinkCharacterAttr value)
			{
				CT_CheckLinkCharacterAttr.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckLinkCharacterAttr value)
			{
				cfg.script.CT_CheckLinkCharacterAttr.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("attribute")]
		[LubanName("attribute")]
		[MemoryPackOrder(0)]
		public cfg.Cultivation.EAttributeType Attribute;

		[fsSerializeAs("v")]
		[LubanName("threshold")]
		[MemoryPackOrder(1)]
		public int Threshold;

		public const int __ID__ = -1524385021;

		public string GetBuffDesc()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Format((string)("相邻角色{0}达到{1}"), (string)(((cfg.Cultivation.EAttributeType)((int)Attribute)).ToLabelString()), (string)(Threshold.ToString()));
				case 0:
					return ZString.Format((string)("相邻角色{0}不足{1}"), (string)(((cfg.Cultivation.EAttributeType)((int)Attribute)).ToLabelString()), (string)(Threshold.ToString()));
				}
				num = ((!Invert) ? 1 : 0);
			}
		}

		[MemoryPackConstructor]
		public CT_CheckLinkCharacterAttr()
		{
		}

		public CT_CheckLinkCharacterAttr(ByteBuf _buf)
			: base(_buf)
		{
			Attribute = (cfg.Cultivation.EAttributeType)((ByteBuf)(_buf)).ReadInt();
			Threshold = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckLinkCharacterAttr DeserializeCT_CheckLinkCharacterAttr(ByteBuf _buf)
		{
			return new CT_CheckLinkCharacterAttr(_buf);
		}

		public override int GetTypeId()
		{
			return -1524385021;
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
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Attribute:";
			array[3] = Attribute.ToString();
			array[4] = ",Threshold:";
			array[5] = Threshold.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckLinkCharacterAttr()
		{
			cfg.script.CT_CheckLinkCharacterAttr.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1986_default;
			__obf_state_1986_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.EAttributeType>)(new UnmanagedFormatter<cfg.Cultivation.EAttributeType>()));
				return;
			__obf_state_1986_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckLinkCharacterAttr[]>)(new ArrayFormatter<CT_CheckLinkCharacterAttr>()));
				goto IL_009b;
			__obf_state_1986_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckLinkCharacterAttr>)(new CT_CheckLinkCharacterAttrFormatter()));
				goto IL_00b4;
			__obf_state_1986_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckLinkCharacterAttr>())
				{
					goto __obf_state_1986_1;
				}
				goto IL_00b4;
			__obf_state_1986_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckLinkCharacterAttr[]>())
				{
					goto __obf_state_1986_3;
				}
				goto IL_009b;
			__obf_state_1986_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.EAttributeType>())
					{
						goto __obf_state_1986_2;
					}
					return;
				}
			IL_009b:
				goto __obf_state_1986_0;
			IL_00b4:
				goto __obf_state_1986_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckLinkCharacterAttr? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Attribute, in value.Threshold);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckLinkCharacterAttr? value)
		{
			int num = 13;
			int threshold = default;
			cfg.Cultivation.EAttributeType attribute = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			int num2 = default;
			CT_CheckLinkCharacterAttr cT_CheckLinkCharacterAttr = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 36:
					num3 = 4;
					goto IL_0685;
				case 0:
					value.Threshold = threshold;
					goto IL_00f7;
				case 17:
					value = null;
					goto IL_00f7;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b2 != 3)
					{
						num = 26;
						break;
					}
					goto IL_04da;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.Cultivation.EAttributeType, int>(out isUserDisabled, out invert, out attribute, out threshold);
					goto IL_063e;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out threshold);
					_ = 4;
					goto IL_04da;
				case 10:
					if (2 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_0402;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_032c;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					if (b2 != 3)
					{
						num = 4;
						break;
					}
					goto IL_04da;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_04da;
				case 25:
					value.Invert = invert;
					goto IL_0402;
				case 31:
					num3 = 4;
					goto IL_0685;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 39;
						break;
					}
					goto IL_04da;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out threshold);
					if (b2 != 4)
					{
					}
					goto IL_04da;
				case 41:
					value.Attribute = attribute;
					goto IL_057c;
				case 28:
					if (2 <= b2)
					{
						num = 32;
						break;
					}
					goto IL_02f5;
				case 23:
					if (value != null)
					{
						goto IL_0519;
					}
					goto IL_063e;
				case 14:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					attribute = (cfg.Cultivation.EAttributeType)(0);
					threshold = 0;
					goto IL_0366;
				case 6:
					if (3 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_04b6;
				case 22:
					if ((1) <= b2)
					{
						num = 38;
						break;
					}
					goto IL_05ad;
				case 40:
					num = ((value == null) ? 14 : 7);
					break;
				case 33:
					if (4 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_00f7;
				case 38:
					value._isUserDisabled = isUserDisabled;
					goto IL_05ad;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 3;
						break;
					}
					goto IL_04da;
				case 35:
					num = ((value != null) ? 30 : 24);
					break;
				case 27:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Attribute = attribute;
					value.Threshold = threshold;
					goto IL_00f7;
				case 1:
					value.Threshold = threshold;
					goto IL_00f7;
				case 9:
					b = (byte)num2;
					num = ((b2 != b) ? 18 : 35);
					break;
				case 32:
					value.Invert = invert;
					goto IL_02f5;
				case 7:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					attribute = value.Attribute;
					threshold = value.Threshold;
					goto IL_0366;
				case 21:
					return;
				case 8:
				{
					CT_CheckLinkCharacterAttr? obj = value;
					if (obj == null)
					{
						cT_CheckLinkCharacterAttr = obj;
						num = 21;
					}
					else
					{
						cT_CheckLinkCharacterAttr = obj;
						num = 16;
					}
					break;
				}
				case 20:
					if ((1) <= b2)
					{
						num = 29;
						break;
					}
					goto IL_032c;
				case 15:
					value = new CT_CheckLinkCharacterAttr();
					num = ((!MemoryPackSerializer.release) ? 20 : 22);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 11;
						break;
					}
					goto IL_04da;
				case 30:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					attribute = value.Attribute;
					threshold = value.Threshold;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EAttributeType>(out attribute);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out threshold);
					goto IL_0519;
				case 12:
					value.Attribute = attribute;
					goto IL_04b6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 36 : 31);
					}
					else
					{
						num = 17;
					}
					break;
				case 18:
					num = ((b2 <= b) ? 40 : 2);
					break;
				case 42:
					if (3 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_057c;
				case 5:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 1;
						break;
					}
					goto IL_00f7;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckLinkCharacterAttr)), ((b)), ((b2)));
					goto IL_00f7;
				case 16:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckLinkCharacterAttr)).OnAfterDeserialize();
						return;
					}
					IL_0685:
					num2 = num3;
					num = 9;
					break;
					IL_0519:
					num = 27;
					break;
					IL_04da:
					num = 23;
					break;
					IL_02f5:
					num = 42;
					break;
					IL_057c:
					num = 5;
					break;
					IL_00f7:
					num = 8;
					break;
					IL_032c:
					num = 28;
					break;
					IL_0402:
					num = 6;
					break;
					IL_05ad:
					num = 10;
					break;
					IL_04b6:
					num = 33;
					break;
					IL_0366:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 19);
						break;
					}
					goto IL_04da;
					IL_063e:
					num = 15;
					break;
				}
			}
		}
	}
}
