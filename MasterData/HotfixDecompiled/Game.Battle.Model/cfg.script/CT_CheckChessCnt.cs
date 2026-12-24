namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("比较棋子数量", 0)]
	public class CT_CheckChessCnt : CConditionTask, IGetChessBuffCTDesc, IMemoryPackable<CT_CheckChessCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckChessCntFormatter : MemoryPackFormatter<CT_CheckChessCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessCnt value)
			{
				CT_CheckChessCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessCnt value)
			{
				cfg.script.CT_CheckChessCnt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cr")]
		[LubanName("CheckRange")]
		[MemoryPackOrder(0)]
		public EChessCheckRange CheckRange;

		[fsSerializeAs("ct")]
		[LubanName("cmpType")]
		[MemoryPackOrder(1)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(2)]
		public int Value;

		public const int __ID__ = -181545274;

		public string GetBuffDesc()
		{
						goto __obf_state_1981_default;
			__obf_state_1981_0:
				if (CmpType == (ENumericCmpType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1981_1;
				}
				goto IL_0078;
			__obf_state_1981_2:
				if (Value == 0)
				{
					return "不与其他心得卡相邻";
				}
				goto IL_00c7;
			__obf_state_1981_1:
				if (Value == 0)
				{
					return "与任意心得卡相邻";
				}
				goto IL_0078;
			__obf_state_1981_3:
				if (CmpType == ENumericCmpType.Equal)
				{
					goto __obf_state_1981_2;
				}
				goto IL_00c7;
			__obf_state_1981_4:
				if (CheckRange == (EChessCheckRange)3)
				{
					goto __obf_state_1981_0;
				}
				goto IL_0078;
			__obf_state_1981_default:
				if (CheckRange == (EChessCheckRange)3)
				{
					goto __obf_state_1981_3;
				}
				goto IL_00c7;
			__obf_state_1981_5:
				{
					return ZString.Format((string)("{0}心得卡数量{1}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				}
			IL_0078:
				goto __obf_state_1981_5;
			IL_00c7:
				goto __obf_state_1981_4;


		}

		[MemoryPackConstructor]
		public CT_CheckChessCnt()
		{
		}

		public CT_CheckChessCnt(ByteBuf _buf)
			: base(_buf)
		{
			CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckChessCnt DeserializeCT_CheckChessCnt(ByteBuf _buf)
		{
			return new CT_CheckChessCnt(_buf);
		}

		public override int GetTypeId()
		{
			return -181545274;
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",CheckRange:";
			array[3] = CheckRange.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",Value:";
			array[7] = Value.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckChessCnt()
		{
			cfg.script.CT_CheckChessCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1982_default;
			__obf_state_1982_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessCnt>)(new CT_CheckChessCntFormatter()));
				goto IL_0041;
			__obf_state_1982_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_1982_5;
				}
				return;
			__obf_state_1982_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessCnt[]>)(new ArrayFormatter<CT_CheckChessCnt>()));
				goto IL_0039;
			__obf_state_1982_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_1982_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
				{
					goto __obf_state_1982_6;
				}
				goto IL_0031;
			__obf_state_1982_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessCnt>())
				{
					goto __obf_state_1982_0;
				}
				goto IL_0041;
			__obf_state_1982_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessCnt[]>())
				{
					goto __obf_state_1982_2;
				}
				goto IL_0039;
			__obf_state_1982_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
					goto IL_0031;
				}
			IL_0041:
				goto __obf_state_1982_3;
			IL_0031:
				goto __obf_state_1982_7;
			IL_0039:
				goto __obf_state_1982_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessCnt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CheckRange, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessCnt? value)
		{
			int num = 26;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool invert = default;
			ENumericCmpType cmpType = default;
			bool isUserDisabled = default;
			EChessCheckRange checkRange = default;
			int value2 = default;
			CT_CheckChessCnt cT_CheckChessCnt = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0763;
				case 40:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_017c;
				case 25:
					b2 = (byte)num2;
					num = ((b == b2) ? 19 : 44);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0602;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_0602;
				case 38:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_05c5;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_00f1;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_0602;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_00f1;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_06c4;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0602;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.EChessCheckRange, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out checkRange, out cmpType, out value2);
					goto IL_03af;
				case 5:
					value = new CT_CheckChessCnt();
					num = (MemoryPackSerializer.release ? 17 : 45);
					break;
				case 31:
					value.Invert = invert;
					goto IL_017c;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ac;
				case 32:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_042f;
				case 10:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					checkRange = (EChessCheckRange)(0);
					cmpType = (ENumericCmpType)(0);
					value2 = 0;
					goto IL_0520;
				case 4:
					num = ((value == null) ? 10 : 12);
					break;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0602;
				case 7:
					return;
				case 2:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02ce;
				case 34:
					value.CheckRange = checkRange;
					goto IL_05c5;
				case 12:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_0520;
				case 37:
					value.Value = value2;
					goto IL_02e7;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0602;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 25;
					}
					else
					{
						num = 46;
					}
					break;
				case 46:
					value = null;
					goto IL_02e7;
				case 39:
					if (value == null)
					{
						goto IL_03af;
					}
					goto IL_042f;
				case 8:
					value.CheckRange = checkRange;
					goto IL_00e5;
				case 44:
					num = ((b > b2) ? 42 : 4);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0602;
				case 27:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CheckRange = checkRange;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_02e7;
				case 0:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_00e5;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 5)
					{
					}
					goto IL_0602;
				case 19:
					num = ((value != null) ? 32 : 1);
					break;
				case 6:
				{
					CT_CheckChessCnt? obj = value;
					if (obj == null)
					{
						cT_CheckChessCnt = obj;
						num = 7;
					}
					else
					{
						cT_CheckChessCnt = obj;
						num = 30;
					}
					break;
				}
				case 18:
					value.CmpType = cmpType;
					goto IL_0763;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckChessCnt)), ((b2)), ((b)));
					goto IL_02e7;
				case 15:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02e7;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0602;
				case 45:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_04ac;
				case 36:
					value.Value = value2;
					goto IL_02e7;
				case 13:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_02e7;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 5;
					goto IL_0602;
				case 23:
					value.CmpType = cmpType;
					goto IL_06c4;
				case 33:
					value.Invert = invert;
					goto IL_02ce;
				case 30:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckChessCnt)).OnAfterDeserialize();
						return;
					}
					IL_042f:
					num = 27;
					break;
					IL_04ac:
					num = 2;
					break;
					IL_03af:
					num = 5;
					break;
					IL_0763:
					num = 13;
					break;
					IL_00e5:
					num = 9;
					break;
					IL_0602:
					num = 39;
					break;
					IL_06c4:
					num = 15;
					break;
					IL_02e7:
					num = 6;
					break;
					IL_017c:
					num = 38;
					break;
					IL_02ce:
					num = 0;
					break;
					IL_00f1:
					num = 40;
					break;
					IL_0520:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 41);
						break;
					}
					goto IL_0602;
					IL_05c5:
					num = 24;
					break;
				}
			}
		}
	}
}
