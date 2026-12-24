namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测棋子等级", 0)]
	public class CT_CheckChessLevel : CConditionTask, IGetChessBuffCTDesc, IMemoryPackable<CT_CheckChessLevel>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckChessLevelFormatter : MemoryPackFormatter<CT_CheckChessLevel>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessLevel value)
			{
				CT_CheckChessLevel.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessLevel value)
			{
				cfg.script.CT_CheckChessLevel.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cr")]
		[LubanName("CheckRange")]
		[MemoryPackOrder(0)]
		public EChessCheckRange CheckRange;

		[fsSerializeAs("cl")]
		[LubanName("logicType")]
		[MemoryPackOrder(1)]
		public ECheckLogicType LogicType;

		[fsSerializeAs("ct")]
		[LubanName("cmpType")]
		[MemoryPackOrder(2)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(3)]
		public int Value;

		public const int __ID__ = 1636699553;

		public string GetBuffDesc()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ZString.Format((string)("{0}心得卡等级总和{2}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.script.ECheckLogicType)((int)LogicType)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				case 0:
					return ZString.Format((string)("心得卡等级{0}"), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				default:
					num = ((CheckRange != EChessCheckRange.Self) ? 1 : 0);
					break;
				case 1:
					num = ((LogicType != (ECheckLogicType)2) ? 3 : 4);
					break;
				case 3:
					return ZString.Format((string)("{0}{1}心得卡等级{2}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.script.ECheckLogicType)((int)LogicType)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				}
			}
		}

		[MemoryPackConstructor]
		public CT_CheckChessLevel()
		{
		}

		public CT_CheckChessLevel(ByteBuf _buf)
			: base(_buf)
		{
			CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
			LogicType = (ECheckLogicType)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckChessLevel DeserializeCT_CheckChessLevel(ByteBuf _buf)
		{
			return new CT_CheckChessLevel(_buf);
		}

		public override int GetTypeId()
		{
			return 1636699553;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",CheckRange:";
			array[3] = CheckRange.ToString();
			array[4] = ",LogicType:";
			array[5] = LogicType.ToString();
			array[6] = ",CmpType:";
			array[7] = CmpType.ToString();
			array[8] = ",Value:";
			array[9] = Value.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckChessLevel()
		{
			cfg.script.CT_CheckChessLevel.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1984_default;
			__obf_state_1984_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_1984_4;
				}
				return;
			__obf_state_1984_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessLevel>)(new CT_CheckChessLevelFormatter()));
				goto IL_00c4;
			__obf_state_1984_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ECheckLogicType>())
				{
					goto __obf_state_1984_7;
				}
				goto IL_0057;
			__obf_state_1984_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessLevel>())
				{
					goto __obf_state_1984_9;
				}
				goto IL_00c4;
			__obf_state_1984_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ECheckLogicType>)(new UnmanagedFormatter<ECheckLogicType>()));
				goto IL_0057;
			__obf_state_1984_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessLevel[]>())
				{
					goto __obf_state_1984_1;
				}
				goto IL_0107;
			__obf_state_1984_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
				{
					goto __obf_state_1984_2;
				}
				goto IL_00eb;
			__obf_state_1984_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
				goto IL_00eb;
			__obf_state_1984_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessLevel[]>)(new ArrayFormatter<CT_CheckChessLevel>()));
				goto IL_0107;
			__obf_state_1984_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
					return;
				}
			IL_0057:
				goto __obf_state_1984_3;
			IL_00eb:
				goto __obf_state_1984_8;
			IL_0107:
				goto __obf_state_1984_5;
			IL_00c4:
				goto __obf_state_1984_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessLevel? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CheckRange, in value.LogicType, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessLevel? value)
		{
			int num = 9;
			byte b2 = default;
			byte b = default;
			int value2 = default;
			ECheckLogicType logicType = default;
			ENumericCmpType cmpType = default;
			bool invert = default;
			bool isUserDisabled = default;
			EChessCheckRange checkRange = default;
			CT_CheckChessLevel cT_CheckChessLevel = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckChessLevel)), ((b2)), ((b)));
					goto IL_06a9;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 6)
					{
					}
					goto IL_03b5;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckLogicType>(out logicType);
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_03b5;
				case 29:
					value.LogicType = logicType;
					goto IL_03a9;
				case 44:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0587;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_03b5;
				case 51:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0243;
				case 28:
					value.Value = value2;
					goto IL_06a9;
				case 40:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_024f;
				case 12:
					value.Invert = invert;
					goto IL_073a;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckLogicType>(out logicType);
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_03b5;
				case 52:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0373;
				case 21:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					logicType = value.LogicType;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_0838;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_03b5;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CheckRange = checkRange;
					value.LogicType = logicType;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_06a9;
				case 48:
					num = ((value != null) ? 30 : 34);
					break;
				case 25:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06a9;
				case 38:
					value.Value = value2;
					goto IL_06a9;
				case 26:
					return;
				case 10:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0684;
				case 37:
				{
					CT_CheckChessLevel? obj = value;
					if (obj == null)
					{
						cT_CheckChessLevel = obj;
						num = 26;
					}
					else
					{
						cT_CheckChessLevel = obj;
						num = 23;
					}
					break;
				}
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_03b5;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_03b5;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_03b5;
				case 32:
					value.CheckRange = checkRange;
					goto IL_0684;
				case 17:
					b2 = (byte)num2;
					num = ((b != b2) ? 39 : 48);
					break;
				case 30:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					logicType = value.LogicType;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckLogicType>(out logicType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_072e;
				case 39:
					num = ((b > b2) ? 43 : 2);
					break;
				case 18:
					value.LogicType = logicType;
					goto IL_06d9;
				case 5:
					if (value == null)
					{
						goto IL_0207;
					}
					goto IL_072e;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_024f;
				case 35:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_07dc;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 17;
					}
					else
					{
						num = 7;
					}
					break;
				case 50:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03a9;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_03b5;
				case 4:
					value = new CT_CheckChessLevel();
					num = ((!MemoryPackSerializer.release) ? 52 : 40);
					break;
				case 36:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_073a;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_03b5;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_0373;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.EChessCheckRange, cfg.script.ECheckLogicType, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out checkRange, out logicType, out cmpType, out value2);
					goto IL_0207;
				case 24:
					value.CmpType = cmpType;
					goto IL_0554;
				case 42:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_06d9;
				case 46:
					value.CmpType = cmpType;
					goto IL_0243;
				case 16:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					checkRange = (EChessCheckRange)ExprUtility.Multiply((-1691519837), (0));
					logicType = (ECheckLogicType)ExprUtility.Multiply((-1691519837), (0));
					cmpType = (ENumericCmpType)(0);
					value2 = 0;
					goto IL_0838;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_03b5;
				case 27:
					value.CheckRange = checkRange;
					goto IL_0587;
				case 6:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0554;
				case 7:
					value = null;
					goto IL_06a9;
				case 45:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06a9;
				case 2:
					num = ((value != null) ? 21 : 16);
					break;
				case 14:
					value.Invert = invert;
					goto IL_07dc;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 6;
					goto IL_03b5;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckChessLevel)).OnAfterDeserialize();
						return;
					}
					IL_0684:
					num = 50;
					break;
					IL_0243:
					num = 45;
					break;
					IL_0554:
					num = 25;
					break;
					IL_03b5:
					num = 5;
					break;
					IL_0838:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 20);
						break;
					}
					goto IL_03b5;
					IL_0587:
					num = 42;
					break;
					IL_03a9:
					num = 51;
					break;
					IL_0373:
					num = 36;
					break;
					IL_07dc:
					num = 10;
					break;
					IL_0207:
					num = 4;
					break;
					IL_06d9:
					num = 6;
					break;
					IL_072e:
					num = 19;
					break;
					IL_073a:
					num = 44;
					break;
					IL_06a9:
					num = 37;
					break;
					IL_024f:
					num = 35;
					break;
				}
			}
		}
	}
}
