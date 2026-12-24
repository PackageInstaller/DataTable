namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("比较公式结果", 0)]
	public class CT_CompareExpression : CConditionTask, IMemoryPackable<CT_CompareExpression>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CompareExpressionFormatter : MemoryPackFormatter<CT_CompareExpression>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareExpression value)
			{
				CT_CompareExpression.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CompareExpression value)
			{
				cfg.script.CT_CompareExpression.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("exp")]
		[LubanName("expression")]
		[MemoryPackOrder(0)]
		public cfg.numeric.EExpression Expression;

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(1)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(2)]
		public FP Value;

		public const int __ID__ = 12268082;

		[MemoryPackConstructor]
		public CT_CompareExpression()
		{
		}

		public CT_CompareExpression(ByteBuf _buf)
			: base(_buf)
		{
			Expression = (cfg.numeric.EExpression)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadFP64();
		}

		public static CT_CompareExpression DeserializeCT_CompareExpression(ByteBuf _buf)
		{
			return new CT_CompareExpression(_buf);
		}

		public override int GetTypeId()
		{
			return 12268082;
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
			array[2] = ",Expression:";
			array[3] = Expression.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",Value:";
			int num = 7;
			FP value = Value;
			array[num] = value.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CompareExpression()
		{
			cfg.script.CT_CompareExpression.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2030_default;
			__obf_state_2030_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareExpression>())
				{
					goto __obf_state_2030_2;
				}
				goto IL_006b;
			__obf_state_2030_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.EExpression>())
				{
					goto __obf_state_2030_4;
				}
				goto IL_0052;
			__obf_state_2030_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2030_3;
				}
				return;
			__obf_state_2030_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2030_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.EExpression>)(new UnmanagedFormatter<cfg.numeric.EExpression>()));
				goto IL_0052;
			__obf_state_2030_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareExpression[]>())
				{
					goto __obf_state_2030_5;
				}
				goto IL_00a0;
			__obf_state_2030_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareExpression[]>)(new ArrayFormatter<CT_CompareExpression>()));
				goto IL_00a0;
			__obf_state_2030_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareExpression>)(new CT_CompareExpressionFormatter()));
					goto IL_006b;
				}
			IL_0052:
				goto __obf_state_2030_7;
			IL_00a0:
				goto __obf_state_2030_0;
			IL_006b:
				goto __obf_state_2030_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareExpression? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Expression, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CompareExpression? value)
		{
			int num = 22;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.numeric.EExpression expression = default;
			ENumericCmpType cmpType = default;
			FP value2 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CT_CompareExpression cT_CompareExpression = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					expression = value.Expression;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_040d;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_044d;
				case 23:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					expression = (cfg.numeric.EExpression)(0);
					cmpType = (ENumericCmpType)(0);
					value2 = default;
					goto IL_040d;
				case 18:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0743;
				case 40:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0550;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0384;
				case 46:
					value.Value = value2;
					goto IL_0743;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CompareExpression)), ((b2)), ((b)));
					goto IL_0743;
				case 13:
					value.CmpType = cmpType;
					goto IL_0266;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.numeric.EExpression, cfg.script.ENumericCmpType, FP>(out isUserDisabled, out invert, out expression, out cmpType, out value2);
					goto IL_0526;
				case 20:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0418;
				case 30:
					value._isUserDisabled = isUserDisabled;
					goto IL_055c;
				case 43:
					b2 = (byte)num2;
					num = ((b != b2) ? 36 : 24);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_0384;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 5)
					{
					}
					goto IL_0384;
				case 38:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_065f;
				case 32:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Expression = expression;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_0743;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0384;
				case 3:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0266;
				case 7:
					value = new CT_CompareExpression();
					num = (MemoryPackSerializer.release ? 10 : 4);
					break;
				case 9:
					if (value != null)
					{
						goto IL_0272;
					}
					goto IL_0526;
				case 21:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0743;
				case 41:
					value.Expression = expression;
					goto IL_0550;
				case 31:
					value.Value = value2;
					goto IL_0743;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_055c;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 8;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 43;
					break;
				case 10:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_044d;
				case 6:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0183;
				case 25:
				{
					CT_CompareExpression? obj = value;
					if (obj == null)
					{
						cT_CompareExpression = obj;
						num = 19;
					}
					else
					{
						cT_CompareExpression = obj;
						num = 45;
					}
					break;
				}
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					_ = 5;
					goto IL_0384;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out expression);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_0384;
				case 8:
					value = null;
					goto IL_0743;
				case 42:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_039c;
				case 26:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					expression = value.Expression;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out expression);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					goto IL_0272;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_0384;
				case 28:
					num = ((value != null) ? 33 : 23);
					break;
				case 15:
					value.Expression = expression;
					goto IL_0418;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_0384;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out expression);
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0384;
				case 27:
					value.Invert = invert;
					goto IL_0183;
				case 37:
					value.CmpType = cmpType;
					goto IL_039c;
				case 35:
					value.Invert = invert;
					goto IL_065f;
				case 24:
					num = ((value != null) ? 26 : 39);
					break;
				case 19:
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0384;
				case 36:
					num = ((b <= b2) ? 28 : 44);
					break;
				case 45:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CompareExpression)).OnAfterDeserialize();
						return;
					}
					IL_0384:
					num = 9;
					break;
					IL_065f:
					num = 40;
					break;
					IL_0743:
					num = 25;
					break;
					IL_039c:
					num = 18;
					break;
					IL_055c:
					num = 6;
					break;
					IL_044d:
					num = 38;
					break;
					IL_0418:
					num = 3;
					break;
					IL_0183:
					num = 20;
					break;
					IL_0526:
					num = 7;
					break;
					IL_0266:
					num = 21;
					break;
					IL_0272:
					num = 32;
					break;
					IL_040d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 14);
						break;
					}
					goto IL_0384;
					IL_0550:
					num = 42;
					break;
				}
			}
		}
	}
}
