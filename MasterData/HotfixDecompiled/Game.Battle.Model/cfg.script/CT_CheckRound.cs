namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断当前回合", 0)]
	public class CT_CheckRound : CConditionTask, IMemoryPackable<CT_CheckRound>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckRoundFormatter : MemoryPackFormatter<CT_CheckRound>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRound value)
			{
				CT_CheckRound.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckRound value)
			{
				cfg.script.CT_CheckRound.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ct")]
		[LubanName("CheckType")]
		[MemoryPackOrder(0)]
		public ERoundCheckType CheckType;

		[fsSerializeAs("cmp")]
		[LubanName("cmpType")]
		[MemoryPackOrder(1)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("RoundNum")]
		[MemoryPackOrder(2)]
		public int RoundNum;

		public const int __ID__ = -1124583887;

		[MemoryPackConstructor]
		public CT_CheckRound()
		{
		}

		public CT_CheckRound(ByteBuf _buf)
			: base(_buf)
		{
			CheckType = (ERoundCheckType)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			RoundNum = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckRound DeserializeCT_CheckRound(ByteBuf _buf)
		{
			return new CT_CheckRound(_buf);
		}

		public override int GetTypeId()
		{
			return -1124583887;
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
			string[] array = new string[9];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",CheckType:";
			array[3] = CheckType.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",RoundNum:";
			array[7] = RoundNum.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckRound()
		{
			cfg.script.CT_CheckRound.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2020_default;
			__obf_state_2020_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2020_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRound[]>)(new ArrayFormatter<CT_CheckRound>()));
				goto IL_00d2;
			__obf_state_2020_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ERoundCheckType>)(new UnmanagedFormatter<ERoundCheckType>()));
				goto IL_00ee;
			__obf_state_2020_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ERoundCheckType>())
				{
					goto __obf_state_2020_0;
				}
				goto IL_00ee;
			__obf_state_2020_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRound>)(new CT_CheckRoundFormatter()));
				goto IL_0076;
			__obf_state_2020_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRound>())
				{
					goto __obf_state_2020_4;
				}
				goto IL_0076;
			__obf_state_2020_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2020_7;
				}
				return;
			__obf_state_2020_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRound[]>())
					{
						goto __obf_state_2020_3;
					}
					goto IL_00d2;
				}
			IL_00ee:
				goto __obf_state_2020_5;
			IL_00d2:
				goto __obf_state_2020_1;
			IL_0076:
				goto __obf_state_2020_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRound? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CheckType, in value.CmpType, in value.RoundNum);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckRound? value)
		{
			int num = 32;
			bool isUserDisabled = default;
			bool invert = default;
			ERoundCheckType checkType = default;
			ENumericCmpType cmpType = default;
			int roundNum = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckRound cT_CheckRound = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					value = new CT_CheckRound();
					num = ((!MemoryPackSerializer.release) ? 29 : 39);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ERoundCheckType, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out checkType, out cmpType, out roundNum);
					goto IL_01db;
				case 38:
					num = ((value == null) ? 37 : 11);
					break;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CheckType = checkType;
					value.CmpType = cmpType;
					value.RoundNum = roundNum;
					goto IL_05bf;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0333;
				case 29:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0365;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckRound)), ((b2)), ((b)));
					goto IL_05bf;
				case 22:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkType = value.CheckType;
					cmpType = value.CmpType;
					roundNum = value.RoundNum;
					goto IL_04f2;
				case 4:
					value.CmpType = cmpType;
					goto IL_03c1;
				case 11:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkType = value.CheckType;
					cmpType = value.CmpType;
					roundNum = value.RoundNum;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ERoundCheckType>(out checkType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundNum);
					goto IL_05a3;
				case 17:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_03c1;
				case 45:
					value.CheckType = checkType;
					goto IL_0509;
				case 42:
					value.Invert = invert;
					goto IL_0515;
				case 8:
					b2 = (byte)num2;
					num = ((b == b2) ? 38 : 40);
					break;
				case 10:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04fd;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0333;
				case 25:
					value.CmpType = cmpType;
					goto IL_066f;
				case 28:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_05bf;
				case 26:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0509;
				case 15:
					if (value == null)
					{
						goto IL_01db;
					}
					goto IL_05a3;
				case 24:
					num = ((value != null) ? 22 : 3);
					break;
				case 3:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					checkType = (ERoundCheckType)ExprUtility.Multiply((-1691519837), (0));
					cmpType = (ENumericCmpType)ExprUtility.Multiply((-1691519837), (0));
					roundNum = 0;
					goto IL_04f2;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ERoundCheckType>(out checkType);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0333;
				case 44:
					value._isUserDisabled = isUserDisabled;
					goto IL_067b;
				case 7:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_05bf;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_0333;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ERoundCheckType>(out checkType);
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0333;
				case 34:
					value.Invert = invert;
					goto IL_04fd;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundNum);
					_ = 5;
					goto IL_0333;
				case 20:
					value = null;
					goto IL_05bf;
				case 1:
					value.RoundNum = roundNum;
					goto IL_05bf;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0365;
				case 46:
				{
					CT_CheckRound? obj = value;
					if (obj == null)
					{
						cT_CheckRound = obj;
						num = 9;
					}
					else
					{
						cT_CheckRound = obj;
						num = 0;
					}
					break;
				}
				case 5:
					value.CheckType = checkType;
					goto IL_0687;
				case 36:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0687;
				case 9:
					return;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_0333;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0333;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 8;
					break;
				case 39:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_067b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundNum);
					if (b != 5)
					{
					}
					goto IL_0333;
				case 30:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_066f;
				case 40:
					num = ((b > b2) ? 23 : 24);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_0333;
				case 33:
					value.RoundNum = roundNum;
					goto IL_05bf;
				case 19:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0515;
				case 0:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckRound)).OnAfterDeserialize();
						return;
					}
					IL_04fd:
					num = 36;
					break;
					IL_0333:
					num = 15;
					break;
					IL_0515:
					num = 26;
					break;
					IL_0509:
					num = 17;
					break;
					IL_05a3:
					num = 6;
					break;
					IL_0687:
					num = 30;
					break;
					IL_03c1:
					num = 28;
					break;
					IL_04f2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 21);
						break;
					}
					goto IL_0333;
					IL_05bf:
					num = 46;
					break;
					IL_067b:
					num = 10;
					break;
					IL_01db:
					num = 12;
					break;
					IL_066f:
					num = 7;
					break;
					IL_0365:
					num = 19;
					break;
				}
			}
		}
	}
}
