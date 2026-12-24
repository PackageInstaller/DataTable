namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("强化格子数值比较", 0)]
	public class CT_CheckBuffChessValueCheck : CConditionTask, IMemoryPackable<CT_CheckBuffChessValueCheck>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckBuffChessValueCheckFormatter : MemoryPackFormatter<CT_CheckBuffChessValueCheck>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBuffChessValueCheck value)
			{
				CT_CheckBuffChessValueCheck.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckBuffChessValueCheck value)
			{
				cfg.script.CT_CheckBuffChessValueCheck.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("b")]
		[LubanName("BuffType")]
		[MemoryPackOrder(0)]
		public cfg.Board.ECellBuff BuffType;

		[fsSerializeAs("cr")]
		[LubanName("CheckRange")]
		[MemoryPackOrder(1)]
		public EBoardArea CheckRange;

		[fsSerializeAs("ct")]
		[LubanName("CheckType")]
		[MemoryPackOrder(2)]
		public EChessCheckType CheckType;

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(3)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(4)]
		public int Value;

		public const int __ID__ = -1380177977;

		[MemoryPackConstructor]
		public CT_CheckBuffChessValueCheck()
		{
		}

		public CT_CheckBuffChessValueCheck(ByteBuf _buf)
			: base(_buf)
		{
			BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
			CheckRange = (EBoardArea)((ByteBuf)(_buf)).ReadInt();
			CheckType = (EChessCheckType)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckBuffChessValueCheck DeserializeCT_CheckBuffChessValueCheck(ByteBuf _buf)
		{
			return new CT_CheckBuffChessValueCheck(_buf);
		}

		public override int GetTypeId()
		{
			return -1380177977;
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",BuffType:";
			array[3] = BuffType.ToString();
			array[4] = ",CheckRange:";
			array[5] = CheckRange.ToString();
			array[6] = ",CheckType:";
			array[7] = CheckType.ToString();
			array[8] = ",CmpType:";
			array[9] = CmpType.ToString();
			array[10] = ",Value:";
			array[11] = Value.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckBuffChessValueCheck()
		{
			cfg.script.CT_CheckBuffChessValueCheck.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2003_default;
			__obf_state_2003_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				goto IL_0083;
			__obf_state_2003_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckType>)(new UnmanagedFormatter<EChessCheckType>()));
				goto IL_00aa;
			__obf_state_2003_10:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2003_8;
				}
				return;
			__obf_state_2003_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EBoardArea>)(new UnmanagedFormatter<EBoardArea>()));
				goto IL_0118;
			__obf_state_2003_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EBoardArea>())
				{
					goto __obf_state_2003_0;
				}
				goto IL_0118;
			__obf_state_2003_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2003_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBuffChessValueCheck>)(new CT_CheckBuffChessValueCheckFormatter()));
				goto IL_0180;
			__obf_state_2003_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBuffChessValueCheck[]>)(new ArrayFormatter<CT_CheckBuffChessValueCheck>()));
				goto IL_016a;
			__obf_state_2003_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2003_5;
				}
				goto IL_0083;
			__obf_state_2003_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBuffChessValueCheck[]>())
				{
					goto __obf_state_2003_7;
				}
				goto IL_016a;
			__obf_state_2003_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckType>())
				{
					goto __obf_state_2003_3;
				}
				goto IL_00aa;
			__obf_state_2003_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBuffChessValueCheck>())
					{
						goto __obf_state_2003_1;
					}
					goto IL_0180;
				}
			IL_0083:
				goto __obf_state_2003_6;
			IL_00aa:
				goto __obf_state_2003_10;
			IL_016a:
				goto __obf_state_2003_4;
			IL_0180:
				goto __obf_state_2003_11;
			IL_0118:
				goto __obf_state_2003_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBuffChessValueCheck? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.BuffType, in value.CheckRange, in value.CheckType, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckBuffChessValueCheck? value)
		{
			int num = 57;
			int value2 = default;
			byte b = default;
			ENumericCmpType cmpType = default;
			EBoardArea checkRange = default;
			bool invert = default;
			bool isUserDisabled = default;
			cfg.Board.ECellBuff buffType = default;
			EChessCheckType checkType = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckBuffChessValueCheck cT_CheckBuffChessValueCheck = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 7;
					goto IL_03db;
				case 1:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_01ca;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_03db;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_03db;
				case 34:
					value.CheckRange = checkRange;
					goto IL_053e;
				case 19:
					return;
				case 56:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0466;
				case 43:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_053e;
				case 21:
					value.Invert = invert;
					goto IL_0373;
				case 27:
					value.Value = value2;
					goto IL_0281;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.Board.ECellBuff, cfg.script.EBoardArea, cfg.script.EChessCheckType, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out buffType, out checkRange, out checkType, out cmpType, out value2);
					goto IL_03a6;
				case 20:
					value.CmpType = cmpType;
					goto IL_03fd;
				case 47:
					value.Invert = invert;
					goto IL_0466;
				case 38:
					value.Value = value2;
					goto IL_0281;
				case 33:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0281;
				case 15:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					checkRange = value.CheckRange;
					checkType = value.CheckType;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EBoardArea>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckType>(out checkType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_020e;
				case 53:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0373;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_03db;
				case 50:
					value._isUserDisabled = isUserDisabled;
					goto IL_062c;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckType>(out checkType);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_03db;
				case 23:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_062c;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckBuffChessValueCheck)), ((b2)), ((b)));
					goto IL_0281;
				case 30:
					value = new CT_CheckBuffChessValueCheck();
					num = ((!MemoryPackSerializer.release) ? 23 : 52);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckType>(out checkType);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_03db;
				case 58:
					value = null;
					goto IL_0281;
				case 42:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0119;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_03db;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_03db;
				case 41:
					value.BuffType = buffType;
					goto IL_01ca;
				case 24:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0532;
				case 51:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_07a4;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EBoardArea>(out checkRange);
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_03db;
				case 18:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					buffType = (cfg.Board.ECellBuff)(0);
					checkRange = (EBoardArea)ExprUtility.Multiply((-1691519837), (0));
					checkType = (EChessCheckType)ExprUtility.Multiply((-1691519837), (0));
					cmpType = (ENumericCmpType)(0);
					value2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07b0;
				case 35:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_03fd;
				case 28:
					value.BuffType = buffType;
					goto IL_07a4;
				case 48:
					value.CheckType = checkType;
					goto IL_0226;
				case 54:
					num = ((value != null) ? 36 : 18);
					break;
				case 46:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0281;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_0713;
				case 11:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0226;
				case 36:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					checkRange = value.CheckRange;
					checkType = value.CheckType;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_07b0;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_03db;
				case 3:
					value.CheckRange = checkRange;
					goto IL_0269;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 58;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 16;
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 7)
					{
					}
					goto IL_03db;
				case 49:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0269;
				case 17:
					if (value != null)
					{
						goto IL_020e;
					}
					goto IL_03a6;
				case 16:
					b2 = (byte)num2;
					num = ((b != b2) ? 7 : 25);
					break;
				case 37:
					value.CheckType = checkType;
					goto IL_0532;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_03db;
				case 7:
					num = ((b <= b2) ? 54 : 0);
					break;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EBoardArea>(out checkRange);
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_03db;
				case 5:
				{
					CT_CheckBuffChessValueCheck? obj = value;
					if (obj == null)
					{
						cT_CheckBuffChessValueCheck = obj;
						num = 19;
					}
					else
					{
						cT_CheckBuffChessValueCheck = obj;
						num = 26;
					}
					break;
				}
				case 6:
					value.CmpType = cmpType;
					goto IL_0119;
				case 25:
					num = ((value == null) ? 12 : 15);
					break;
				case 2:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.BuffType = buffType;
					value.CheckRange = checkRange;
					value.CheckType = checkType;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_0281;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_03db;
				case 52:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0713;
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckBuffChessValueCheck)).OnAfterDeserialize();
						return;
					}
					IL_03db:
					num = 17;
					break;
					IL_0466:
					num = 1;
					break;
					IL_053e:
					num = 24;
					break;
					IL_062c:
					num = 53;
					break;
					IL_01ca:
					num = 49;
					break;
					IL_020e:
					num = 2;
					break;
					IL_0269:
					num = 11;
					break;
					IL_0713:
					num = 56;
					break;
					IL_0226:
					num = 35;
					break;
					IL_03fd:
					num = 33;
					break;
					IL_07b0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 32);
						break;
					}
					goto IL_03db;
					IL_03a6:
					num = 30;
					break;
					IL_0281:
					num = 5;
					break;
					IL_07a4:
					num = 43;
					break;
					IL_0373:
					num = 51;
					break;
					IL_0532:
					num = 42;
					break;
					IL_0119:
					num = 46;
					break;
				}
			}
		}
	}
}
