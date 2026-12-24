namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("表达式", 0)]
	public class AT_NumericFormulaCalc : CActionTask, IMemoryPackable<AT_NumericFormulaCalc>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_NumericFormulaCalcFormatter : MemoryPackFormatter<AT_NumericFormulaCalc>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_NumericFormulaCalc value)
			{
				AT_NumericFormulaCalc.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_NumericFormulaCalc value)
			{
				cfg.script.AT_NumericFormulaCalc.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("src")]
		[LubanName("src")]
		[MemoryPackOrder(0)]
		public string Src;

		[fsSerializeAs("formula")]
		[LubanName("formula")]
		[MemoryPackOrder(1)]
		public string Formula;

		public const int __ID__ = 1708965463;

		[MemoryPackConstructor]
		public AT_NumericFormulaCalc()
		{
		}

		public AT_NumericFormulaCalc(ByteBuf _buf)
			: base(_buf)
		{
			Src = ((ByteBuf)(_buf)).ReadString();
			Formula = ((ByteBuf)(_buf)).ReadString();
		}

		public static AT_NumericFormulaCalc DeserializeAT_NumericFormulaCalc(ByteBuf _buf)
		{
			return new AT_NumericFormulaCalc(_buf);
		}

		public override int GetTypeId()
		{
			return 1708965463;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Src:";
			array[1] = Src;
			array[2] = ",Formula:";
			array[3] = Formula;
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_NumericFormulaCalc()
		{
			cfg.script.AT_NumericFormulaCalc.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_NumericFormulaCalc[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_NumericFormulaCalc[]>)(new ArrayFormatter<AT_NumericFormulaCalc>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_NumericFormulaCalc>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_NumericFormulaCalc>)(new AT_NumericFormulaCalcFormatter()));
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_NumericFormulaCalc? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.Src);
			writer.WriteString(value.Formula);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_NumericFormulaCalc? value)
		{
			int num = 3;
			byte b = default;
			int num2 = default;
			AT_NumericFormulaCalc aT_NumericFormulaCalc = default;
			bool isUserDisabled = default;
			byte b2 = default;
			string src = default;
			string formula = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 0;
					break;
				case 11:
					src = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0437;
				case 5:
				{
					AT_NumericFormulaCalc? obj = value;
					if (obj == null)
					{
						aT_NumericFormulaCalc = obj;
						num = 10;
					}
					else
					{
						aT_NumericFormulaCalc = obj;
						num = 4;
					}
					break;
				}
				case 17:
					value = new AT_NumericFormulaCalc();
					num = (MemoryPackSerializer.release ? 19 : 34);
					break;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0206;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_021e;
				case 31:
					value.Src = src;
					goto IL_049e;
				case 8:
					formula = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
					}
					goto IL_0437;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_0206;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0437;
				case 13:
					src = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0437;
				case 30:
					value = null;
					goto IL_0236;
				case 27:
					if (value == null)
					{
						goto IL_046b;
					}
					goto IL_04ce;
				case 29:
					num = ((value == null) ? 20 : 21);
					break;
				case 16:
					value.Formula = formula;
					goto IL_0236;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_NumericFormulaCalc)), ((b2)), ((b)));
					goto IL_0236;
				case 26:
					num = ((value == null) ? 22 : 15);
					break;
				case 0:
					b2 = (byte)num2;
					num = ((b == b2) ? 29 : 28);
					break;
				case 7:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0236;
				case 32:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0236;
				case 28:
					num = ((b <= b2) ? 26 : 33);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0437;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					src = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					formula = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_046b;
				case 2:
					value._isUserDisabled = isUserDisabled;
					value.Src = src;
					value.Formula = formula;
					goto IL_0236;
				case 21:
					isUserDisabled = value._isUserDisabled;
					src = value.Src;
					formula = value.Formula;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					src = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					formula = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_04ce;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_021e;
				case 18:
					value.Src = src;
					goto IL_0212;
				case 6:
					formula = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_0437;
				case 22:
					isUserDisabled = (byte)(0) != 0;
					src = null;
					formula = null;
					goto IL_04aa;
				case 15:
					isUserDisabled = value._isUserDisabled;
					src = value.Src;
					formula = value.Formula;
					goto IL_04aa;
				case 14:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_049e;
				case 23:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0212;
				case 10:
					return;
				case 25:
					value.Formula = formula;
					goto IL_0236;
				case 4:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_NumericFormulaCalc)).OnAfterDeserialize();
						return;
					}
					IL_0236:
					num = 5;
					break;
					IL_04aa:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 24);
						break;
					}
					goto IL_0437;
					IL_0212:
					num = 7;
					break;
					IL_049e:
					num = 32;
					break;
					IL_021e:
					num = 14;
					break;
					IL_0206:
					num = 23;
					break;
					IL_0437:
					num = 27;
					break;
					IL_04ce:
					num = 2;
					break;
					IL_046b:
					num = 17;
					break;
				}
			}
		}
	}
}
