namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测能否按键输入", 0)]
	public class CT_CheckVkeyInput : CConditionTask, IMemoryPackable<CT_CheckVkeyInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckVkeyInputFormatter : MemoryPackFormatter<CT_CheckVkeyInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckVkeyInput value)
			{
				CT_CheckVkeyInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckVkeyInput value)
			{
				cfg.script.CT_CheckVkeyInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("be")]
		[LubanName("bEnemy")]
		[MemoryPackOrder(0)]
		public bool BEnemy;

		[fsSerializeAs("k")]
		[LubanName("vKey")]
		[MemoryPackOrder(1)]
		public string VKey;

		public const int __ID__ = -247098812;

		[MemoryPackConstructor]
		public CT_CheckVkeyInput()
		{
		}

		public CT_CheckVkeyInput(ByteBuf _buf)
			: base(_buf)
		{
			BEnemy = ((ByteBuf)(_buf)).ReadBool();
			VKey = ((ByteBuf)(_buf)).ReadString();
		}

		public static CT_CheckVkeyInput DeserializeCT_CheckVkeyInput(ByteBuf _buf)
		{
			return new CT_CheckVkeyInput(_buf);
		}

		public override int GetTypeId()
		{
			return 0x75D37587 ^ -2070485053;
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
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",BEnemy:";
			array[3] = BEnemy.ToString();
			array[4] = ",VKey:";
			array[5] = VKey;
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckVkeyInput()
		{
			cfg.script.CT_CheckVkeyInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2029_default;
			__obf_state_2029_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckVkeyInput[]>())
				{
					goto __obf_state_2029_1;
				}
				return;
			__obf_state_2029_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckVkeyInput>)(new CT_CheckVkeyInputFormatter()));
				goto IL_0034;
			__obf_state_2029_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckVkeyInput>())
				{
					goto __obf_state_2029_2;
				}
				goto IL_0034;
			__obf_state_2029_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckVkeyInput[]>)(new ArrayFormatter<CT_CheckVkeyInput>()));
					return;
				}
			IL_0034:
				goto __obf_state_2029_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckVkeyInput? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.BEnemy);
			writer.WriteString(value.VKey);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckVkeyInput? value)
		{
			int num = 0;
			bool isUserDisabled = default;
			byte b = default;
			bool bEnemy = default;
			bool invert = default;
			byte b2 = default;
			int num2 = default;
			string vKey = default;
			CT_CheckVkeyInput cT_CheckVkeyInput = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0304;
				case 21:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_02eb;
				case 7:
					value.BEnemy = bEnemy;
					goto IL_01b1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0304;
				case 37:
					value = null;
					goto IL_02eb;
				case 20:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02df;
				case 2:
					value = new CT_CheckVkeyInput();
					num = (MemoryPackSerializer.release ? 31 : 3);
					break;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.BEnemy = bEnemy;
					value.VKey = vKey;
					goto IL_02eb;
				case 33:
					num = ((value != null) ? 30 : 22);
					break;
				case 36:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0698;
				case 11:
					b2 = (byte)num2;
					num = ((b == b2) ? 33 : 4);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0304;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckVkeyInput)), ((b2)), ((b)));
					goto IL_02eb;
				case 10:
					value.Invert = invert;
					goto IL_02df;
				case 12:
					if (value != null)
					{
						goto IL_040e;
					}
					goto IL_05c7;
				case 6:
					value.VKey = vKey;
					goto IL_02eb;
				case 16:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bEnemy = value.BEnemy;
					vKey = value.VKey;
					goto IL_02ce;
				case 38:
					value._isUserDisabled = isUserDisabled;
					goto IL_0500;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_0304;
				case 13:
					vKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 4;
					goto IL_0304;
				case 25:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bEnemy = (byte)(0) != 0;
					vKey = null;
					goto IL_02ce;
				case 39:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0698;
				case 26:
					value.Invert = invert;
					goto IL_0256;
				case 14:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_02eb;
				case 30:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bEnemy = value.BEnemy;
					vKey = value.VKey;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					vKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_040e;
				case 29:
					value.BEnemy = bEnemy;
					goto IL_0573;
				case 32:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01b1;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0500;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f6;
				case 42:
					return;
				case 4:
					num = ((b <= b2) ? 8 : 35);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out isUserDisabled, out invert, out bEnemy);
					vKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_05c7;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0304;
				case 28:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0256;
				case 8:
					num = ((value != null) ? 16 : 25);
					break;
				case 23:
				{
					CT_CheckVkeyInput? obj = value;
					if (obj == null)
					{
						cT_CheckVkeyInput = obj;
						num = 42;
					}
					else
					{
						cT_CheckVkeyInput = obj;
						num = 40;
					}
					break;
				}
				case 18:
					value.VKey = vKey;
					goto IL_02eb;
				case 27:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0573;
				case 31:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_03f6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 39 : 36);
					}
					else
					{
						num = 37;
					}
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0304;
				case 34:
					vKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
					}
					goto IL_0304;
				case 40:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckVkeyInput)).OnAfterDeserialize();
						return;
					}
					IL_040e:
					num = 9;
					break;
					IL_05c7:
					num = 2;
					break;
					IL_0698:
					num2 = num3;
					num = 11;
					break;
					IL_01b1:
					num = 21;
					break;
					IL_03f6:
					num = 20;
					break;
					IL_0573:
					num = 14;
					break;
					IL_0256:
					num = 27;
					break;
					IL_0304:
					num = 12;
					break;
					IL_0500:
					num = 28;
					break;
					IL_02ce:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 17);
						break;
					}
					goto IL_0304;
					IL_02eb:
					num = 23;
					break;
					IL_02df:
					num = 32;
					break;
				}
			}
		}
	}
}
