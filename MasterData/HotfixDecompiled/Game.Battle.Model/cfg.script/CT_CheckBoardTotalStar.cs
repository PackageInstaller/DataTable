namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测芯盒总星数", 0)]
	public class CT_CheckBoardTotalStar : CConditionTask, IGetChessBuffCTDesc, IMemoryPackable<CT_CheckBoardTotalStar>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckBoardTotalStarFormatter : MemoryPackFormatter<CT_CheckBoardTotalStar>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBoardTotalStar value)
			{
				CT_CheckBoardTotalStar.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckBoardTotalStar value)
			{
				cfg.script.CT_CheckBoardTotalStar.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ct")]
		[LubanName("cmpType")]
		[MemoryPackOrder(0)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(1)]
		public int Value;

		public const int __ID__ = -1965970899;

		public string GetBuffDesc()
		{
			return ZString.Concat((string)("芯盒总星数"), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
		}

		[MemoryPackConstructor]
		public CT_CheckBoardTotalStar()
		{
		}

		public CT_CheckBoardTotalStar(ByteBuf _buf)
			: base(_buf)
		{
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckBoardTotalStar DeserializeCT_CheckBoardTotalStar(ByteBuf _buf)
		{
			return new CT_CheckBoardTotalStar(_buf);
		}

		public override int GetTypeId()
		{
			return -1965970899;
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
			array[2] = ",CmpType:";
			array[3] = CmpType.ToString();
			array[4] = ",Value:";
			array[5] = Value.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckBoardTotalStar()
		{
			cfg.script.CT_CheckBoardTotalStar.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1978_default;
			__obf_state_1978_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBoardTotalStar[]>)(new ArrayFormatter<CT_CheckBoardTotalStar>()));
				goto IL_0037;
			__obf_state_1978_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_1978_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_1978_0;
				}
				return;
			__obf_state_1978_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBoardTotalStar[]>())
				{
					goto __obf_state_1978_4;
				}
				goto IL_0037;
			__obf_state_1978_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBoardTotalStar>())
				{
					goto __obf_state_1978_3;
				}
				goto IL_0093;
			__obf_state_1978_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBoardTotalStar>)(new CT_CheckBoardTotalStarFormatter()));
					goto IL_0093;
				}
			IL_0093:
				goto __obf_state_1978_5;
			IL_0037:
				goto __obf_state_1978_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBoardTotalStar? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckBoardTotalStar? value)
		{
			int num = 9;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			ENumericCmpType cmpType = default;
			int value2 = default;
			CT_CheckBoardTotalStar cT_CheckBoardTotalStar = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_00d8;
				case 3:
					num = ((b > b2) ? 21 : 36);
					break;
				case 2:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_049a;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_02c5;
				case 37:
					value.CmpType = cmpType;
					goto IL_00e4;
				case 1:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_02dd;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_049a;
				case 25:
					num2 = 4;
					goto IL_068e;
				case 5:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_00e4;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0482;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0482;
				case 8:
				{
					CT_CheckBoardTotalStar? obj = value;
					if (obj == null)
					{
						cT_CheckBoardTotalStar = obj;
						num = 35;
					}
					else
					{
						cT_CheckBoardTotalStar = obj;
						num = 16;
					}
					break;
				}
				case 12:
					value.Invert = invert;
					goto IL_00d8;
				case 28:
					value = null;
					goto IL_049a;
				case 13:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_068e;
				case 11:
					value.Value = value2;
					goto IL_049a;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0211;
				case 36:
					num = ((value == null) ? 34 : 1);
					break;
				case 20:
					b2 = (byte)num3;
					num = ((b == b2) ? 4 : 3);
					break;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckBoardTotalStar)), ((b2)), ((b)));
					goto IL_049a;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out cmpType, out value2);
					goto IL_01f5;
				case 4:
					num = ((value == null) ? 14 : 41);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 25);
					}
					else
					{
						num = 28;
					}
					break;
				case 22:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_049a;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0482;
				case 41:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_0682;
				case 26:
					if (value == null)
					{
						goto IL_01f5;
					}
					goto IL_0682;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0482;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 4)
					{
					}
					goto IL_0482;
				case 35:
					return;
				case 33:
					value.CmpType = cmpType;
					goto IL_0352;
				case 18:
					value.Value = value2;
					goto IL_049a;
				case 38:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0352;
				case 32:
					value = new CT_CheckBoardTotalStar();
					num = ((!MemoryPackSerializer.release) ? 24 : 15);
					break;
				case 34:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					cmpType = (ENumericCmpType)(0);
					value2 = 0;
					goto IL_02dd;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0482;
				case 23:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0476;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 4;
					goto IL_0482;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_02c5;
				case 29:
					value.Invert = invert;
					goto IL_0476;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0482;
				case 15:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0211;
				case 16:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckBoardTotalStar)).OnAfterDeserialize();
						return;
					}
					IL_0476:
					num = 5;
					break;
					IL_00e4:
					num = 31;
					break;
					IL_0352:
					num = 22;
					break;
					IL_00d8:
					num = 38;
					break;
					IL_0682:
					num = 2;
					break;
					IL_02c5:
					num = 0;
					break;
					IL_068e:
					num3 = num2;
					num = 20;
					break;
					IL_02dd:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 39);
						break;
					}
					goto IL_0482;
					IL_01f5:
					num = 32;
					break;
					IL_049a:
					num = 8;
					break;
					IL_0482:
					num = 26;
					break;
					IL_0211:
					num = 23;
					break;
				}
			}
		}
	}
}
