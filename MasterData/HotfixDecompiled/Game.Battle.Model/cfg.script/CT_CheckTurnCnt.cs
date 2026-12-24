namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("当前出手权使用回合数", 0)]
	public class CT_CheckTurnCnt : CConditionTask, IMemoryPackable<CT_CheckTurnCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckTurnCntFormatter : MemoryPackFormatter<CT_CheckTurnCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTurnCnt value)
			{
				CT_CheckTurnCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckTurnCnt value)
			{
				cfg.script.CT_CheckTurnCnt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("cnt")]
		[MemoryPackOrder(0)]
		public int Cnt;

		[fsSerializeAs("ct")]
		[LubanName("cmpType")]
		[MemoryPackOrder(1)]
		public ENumericCmpType CmpType;

		public const int __ID__ = -744340593;

		[MemoryPackConstructor]
		public CT_CheckTurnCnt()
		{
		}

		public CT_CheckTurnCnt(ByteBuf _buf)
			: base(_buf)
		{
			Cnt = ((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckTurnCnt DeserializeCT_CheckTurnCnt(ByteBuf _buf)
		{
			return new CT_CheckTurnCnt(_buf);
		}

		public override int GetTypeId()
		{
			return -744340593;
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
			array[2] = ",Cnt:";
			array[3] = Cnt.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckTurnCnt()
		{
			cfg.script.CT_CheckTurnCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2028_default;
			__obf_state_2028_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckTurnCnt[]>)(new ArrayFormatter<CT_CheckTurnCnt>()));
				goto IL_0098;
			__obf_state_2028_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckTurnCnt>())
				{
					goto __obf_state_2028_3;
				}
				goto IL_0074;
			__obf_state_2028_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2028_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckTurnCnt[]>())
				{
					goto __obf_state_2028_2;
				}
				goto IL_0098;
			__obf_state_2028_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckTurnCnt>)(new CT_CheckTurnCntFormatter()));
				goto IL_0074;
			__obf_state_2028_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
					{
						goto __obf_state_2028_1;
					}
					return;
				}
			IL_0074:
				goto __obf_state_2028_5;
			IL_0098:
				goto __obf_state_2028_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTurnCnt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Cnt, in value.CmpType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckTurnCnt? value)
		{
			int num = 6;
			bool isUserDisabled = default;
			bool invert = default;
			int cnt = default;
			ENumericCmpType cmpType = default;
			byte b2 = default;
			byte b = default;
			CT_CheckTurnCnt cT_CheckTurnCnt = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int, cfg.script.ENumericCmpType>(out isUserDisabled, out invert, out cnt, out cmpType);
					goto IL_035d;
				case 32:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cnt = value.Cnt;
					cmpType = value.CmpType;
					goto IL_06a1;
				case 0:
					if (2 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_01fd;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_05af;
				case 15:
					if (4 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_056f;
				case 8:
					value.Invert = invert;
					goto IL_01fd;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 5;
						break;
					}
					goto IL_00bf;
				case 28:
					if (4 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_056f;
				case 25:
					num = ((b2 <= b) ? 19 : 9);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = (MemoryPackSerializer.release ? 11 : 42);
					}
					else
					{
						num = 18;
					}
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cnt);
					if (b2 != 3)
					{
						num = 33;
						break;
					}
					goto IL_00bf;
				case 42:
					num3 = 4;
					goto IL_06ac;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 4;
						break;
					}
					goto IL_00bf;
				case 14:
					if (3 <= b2)
					{
						num = 16;
						break;
					}
					goto IL_067b;
				case 38:
					value.CmpType = cmpType;
					goto IL_056f;
				case 40:
					return;
				case 39:
					if ((1) <= b2)
					{
						num = 1;
						break;
					}
					goto IL_0274;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_00bf;
				case 13:
					value.Cnt = cnt;
					goto IL_0221;
				case 36:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					cnt = ExprUtility.Multiply((-1691519837), (0));
					cmpType = (ENumericCmpType)(0);
					goto IL_06a1;
				case 23:
				{
					CT_CheckTurnCnt? obj = value;
					if (obj == null)
					{
						cT_CheckTurnCnt = obj;
						num = 40;
					}
					else
					{
						cT_CheckTurnCnt = obj;
						num = 35;
					}
					break;
				}
				case 11:
					num3 = 4;
					goto IL_06ac;
				case 24:
					if (value == null)
					{
						goto IL_035d;
					}
					goto IL_0695;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b2 != 4)
					{
					}
					goto IL_00bf;
				case 30:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cnt = value.Cnt;
					cmpType = value.CmpType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cnt);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					goto IL_0695;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 27;
						break;
					}
					goto IL_05af;
				case 2:
					if (3 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0221;
				case 16:
					value.Cnt = cnt;
					goto IL_067b;
				case 7:
					value.Invert = invert;
					goto IL_02a3;
				case 18:
					value = null;
					goto IL_056f;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckTurnCnt)), ((b)), ((b2)));
					goto IL_056f;
				case 20:
					value = new CT_CheckTurnCnt();
					num = (MemoryPackSerializer.release ? 39 : 34);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					_ = 4;
					goto IL_00bf;
				case 37:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Cnt = cnt;
					value.CmpType = cmpType;
					goto IL_056f;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0274;
				case 21:
					if (2 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_02a3;
				case 19:
					num = ((value != null) ? 32 : 36);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cnt);
					if (b2 != 3)
					{
						num = 17;
						break;
					}
					goto IL_00bf;
				case 22:
					num = ((value != null) ? 30 : 41);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_00bf;
				case 12:
					b = (byte)num2;
					num = ((b2 != b) ? 25 : 22);
					break;
				case 29:
					value.CmpType = cmpType;
					goto IL_056f;
				case 35:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckTurnCnt)).OnAfterDeserialize();
						return;
					}
					IL_06ac:
					num2 = num3;
					num = 12;
					break;
					IL_056f:
					num = 23;
					break;
					IL_05af:
					num = 21;
					break;
					IL_035d:
					num = 20;
					break;
					IL_01fd:
					num = 2;
					break;
					IL_02a3:
					num = 14;
					break;
					IL_0695:
					num = 37;
					break;
					IL_06a1:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 10);
						break;
					}
					goto IL_00bf;
					IL_0221:
					num = 15;
					break;
					IL_00bf:
					num = 24;
					break;
					IL_0274:
					num = 0;
					break;
					IL_067b:
					num = 28;
					break;
				}
			}
		}
	}
}
