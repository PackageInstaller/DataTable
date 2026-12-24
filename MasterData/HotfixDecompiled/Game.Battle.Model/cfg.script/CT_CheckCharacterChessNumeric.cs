namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测角色棋子数值", 0)]
	public class CT_CheckCharacterChessNumeric : CConditionTask, IGetChessBuffCTDesc, IMemoryPackable<CT_CheckCharacterChessNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCharacterChessNumericFormatter : MemoryPackFormatter<CT_CheckCharacterChessNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterChessNumeric value)
			{
				CT_CheckCharacterChessNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterChessNumeric value)
			{
				cfg.script.CT_CheckCharacterChessNumeric.Deserialize(ref reader, ref value);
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

		[fsSerializeAs("nid")]
		[LubanName("nid")]
		[MemoryPackOrder(3)]
		public cfg.numeric.ENumericId Nid;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(4)]
		public int Value;

		public const int __ID__ = 1725391961;

		public string GetBuffDesc()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Format((string)("{0}角色{1}总和{3}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.numeric.ENumericId)((int)Nid)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				case 2:
					return ZString.Format((string)("{0}{1}角色{2}{3}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.script.ECheckLogicType)((int)LogicType)).Desc()), (string)(((cfg.numeric.ENumericId)((int)Nid)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				}
				num = ((LogicType != (ECheckLogicType)2) ? 2 : 1);
			}
		}

		[MemoryPackConstructor]
		public CT_CheckCharacterChessNumeric()
		{
		}

		public CT_CheckCharacterChessNumeric(ByteBuf _buf)
			: base(_buf)
		{
			CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
			LogicType = (ECheckLogicType)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Nid = (cfg.numeric.ENumericId)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckCharacterChessNumeric DeserializeCT_CheckCharacterChessNumeric(ByteBuf _buf)
		{
			return new CT_CheckCharacterChessNumeric(_buf);
		}

		public override int GetTypeId()
		{
			return 1725391961;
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
			array[2] = ",CheckRange:";
			array[3] = CheckRange.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",LogicType:";
			array[5] = LogicType.ToString();
			array[6] = ",CmpType:";
			array[7] = CmpType.ToString();
			array[8] = ",Nid:";
			array[9] = Nid.ToString();
			array[10] = ",Value:";
			array[11] = Value.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckCharacterChessNumeric()
		{
			cfg.script.CT_CheckCharacterChessNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1985_default;
			__obf_state_1985_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterChessNumeric>)(new CT_CheckCharacterChessNumericFormatter()));
				goto IL_0186;
			__obf_state_1985_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
				{
					goto __obf_state_1985_10;
				}
				return;
			__obf_state_1985_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
				return;
			__obf_state_1985_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterChessNumeric[]>)(new ArrayFormatter<CT_CheckCharacterChessNumeric>()));
				goto IL_00a0;
			__obf_state_1985_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ECheckLogicType>())
				{
					goto __obf_state_1985_4;
				}
				goto IL_005d;
			__obf_state_1985_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
				goto IL_0095;
			__obf_state_1985_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ECheckLogicType>)(new UnmanagedFormatter<ECheckLogicType>()));
				goto IL_005d;
			__obf_state_1985_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterChessNumeric>())
				{
					goto __obf_state_1985_5;
				}
				goto IL_0186;
			__obf_state_1985_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_1985_8;
				}
				goto IL_00cd;
			__obf_state_1985_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				goto IL_00cd;
			__obf_state_1985_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterChessNumeric[]>())
				{
					goto __obf_state_1985_7;
				}
				goto IL_00a0;
			__obf_state_1985_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
					{
						goto __obf_state_1985_1;
					}
					goto IL_0095;
				}
			IL_00a0:
				goto __obf_state_1985_2;
			IL_00cd:
				goto __obf_state_1985_11;
			IL_0186:
				goto __obf_state_1985_6;
			IL_0095:
				goto __obf_state_1985_9;
			IL_005d:
				goto __obf_state_1985_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterChessNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CheckRange, in value.LogicType, in value.CmpType, in value.Nid, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterChessNumeric? value)
		{
			int num = 1;
			byte b = default;
			byte b2 = default;
			ENumericCmpType cmpType = default;
			ECheckLogicType logicType = default;
			EChessCheckRange checkRange = default;
			int num2 = default;
			bool isUserDisabled = default;
			int value2 = default;
			bool invert = default;
			cfg.numeric.ENumericId nid = default;
			CT_CheckCharacterChessNumeric cT_CheckCharacterChessNumeric = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0944;
				case 50:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCharacterChessNumeric)), ((b2)), ((b)));
					goto IL_0493;
				case 28:
					value.CmpType = cmpType;
					goto IL_0153;
				case 45:
					value.LogicType = logicType;
					goto IL_04c3;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_02ae;
				case 0:
					num = ((b <= b2) ? 54 : 50);
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_02ae;
				case 3:
					num = ((value != null) ? 58 : 12);
					break;
				case 32:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0244;
				case 9:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_04c3;
				case 21:
					b2 = (byte)num2;
					num = ((b != b2) ? 0 : 3);
					break;
				case 43:
					value._isUserDisabled = isUserDisabled;
					goto IL_0967;
				case 54:
					num = ((value != null) ? 17 : 52);
					break;
				case 53:
					value.CheckRange = checkRange;
					goto IL_01da;
				case 39:
					value.Value = value2;
					goto IL_0493;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 7;
					goto IL_02ae;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 21;
					}
					else
					{
						num = 11;
					}
					break;
				case 4:
					if (7 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0493;
				case 40:
					value.CheckRange = checkRange;
					goto IL_04cf;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_02ae;
				case 36:
					if (7 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0493;
				case 35:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0238;
				case 19:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_05e7;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_02ae;
				case 58:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					logicType = value.LogicType;
					cmpType = value.CmpType;
					nid = value.Nid;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckLogicType>(out logicType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_061f;
				case 2:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_04cf;
				case 16:
					value.Nid = nid;
					goto IL_0238;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_02ae;
				case 55:
					return;
				case 57:
					value.Value = value2;
					goto IL_0493;
				case 17:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					logicType = value.LogicType;
					cmpType = value.CmpType;
					nid = value.Nid;
					value2 = value.Value;
					goto IL_0871;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_02ae;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_02ae;
				case 24:
					value.LogicType = logicType;
					goto IL_0586;
				case 26:
					if (value != null)
					{
						goto IL_061f;
					}
					goto IL_06f2;
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CheckRange = checkRange;
					value.LogicType = logicType;
					value.CmpType = cmpType;
					value.Nid = nid;
					value.Value = value2;
					goto IL_0493;
				case 13:
					value = new CT_CheckCharacterChessNumeric();
					num = ((!MemoryPackSerializer.release) ? 31 : 41);
					break;
				case 44:
				{
					CT_CheckCharacterChessNumeric? obj = value;
					if (obj == null)
					{
						cT_CheckCharacterChessNumeric = obj;
						num = 55;
					}
					else
					{
						cT_CheckCharacterChessNumeric = obj;
						num = 38;
					}
					break;
				}
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 7)
					{
					}
					goto IL_02ae;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_02ae;
				case 11:
					value = null;
					goto IL_0493;
				case 14:
					value.Invert = invert;
					goto IL_0244;
				case 6:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0586;
				case 8:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_057a;
				case 34:
					if (3 <= b)
					{
						num = 53;
						break;
					}
					goto IL_01da;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckLogicType>(out logicType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 22;
						break;
					}
					goto IL_02ae;
				case 46:
					value.CmpType = cmpType;
					goto IL_0771;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.EChessCheckRange, cfg.script.ECheckLogicType, cfg.script.ENumericCmpType, cfg.numeric.ENumericId, int>(out isUserDisabled, out invert, out checkRange, out logicType, out cmpType, out nid, out value2);
					goto IL_06f2;
				case 23:
					value.Invert = invert;
					goto IL_057a;
				case 41:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0967;
				case 33:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0771;
				case 52:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					checkRange = (EChessCheckRange)(0);
					logicType = (ECheckLogicType)ExprUtility.Multiply((-1691519837), (0));
					cmpType = (ENumericCmpType)(0);
					nid = (cfg.numeric.ENumericId)(0);
					value2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0871;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckLogicType>(out logicType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_02ae;
				case 42:
					value.Nid = nid;
					goto IL_05e7;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_02ae;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 6)
					{
						num = 56;
						break;
					}
					goto IL_02ae;
				case 30:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0153;
				case 51:
					value._isUserDisabled = isUserDisabled;
					goto IL_0944;
				case 38:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCharacterChessNumeric)).OnAfterDeserialize();
						return;
					}
					IL_04cf:
					num = 6;
					break;
					IL_0153:
					num = 19;
					break;
					IL_0771:
					num = 35;
					break;
					IL_0493:
					num = 44;
					break;
					IL_057a:
					num = 2;
					break;
					IL_01da:
					num = 9;
					break;
					IL_06f2:
					num = 13;
					break;
					IL_0586:
					num = 33;
					break;
					IL_0871:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 48 : 10);
						break;
					}
					goto IL_02ae;
					IL_0967:
					num = 8;
					break;
					IL_0944:
					num = 32;
					break;
					IL_02ae:
					num = 26;
					break;
					IL_061f:
					num = 15;
					break;
					IL_05e7:
					num = 36;
					break;
					IL_04c3:
					num = 30;
					break;
					IL_0238:
					num = 4;
					break;
					IL_0244:
					num = 34;
					break;
				}
			}
		}
	}
}
