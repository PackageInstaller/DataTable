namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("距离范围", 0)]
	public class CT_CheckRange : CConditionTask, IMemoryPackable<CT_CheckRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckRangeFormatter : MemoryPackFormatter<CT_CheckRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRange value)
			{
				CT_CheckRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckRange value)
			{
				cfg.script.CT_CheckRange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v1")]
		[LubanName("Min")]
		[MemoryPackOrder(0)]
		public FP Min;

		[fsSerializeAs("v2")]
		[LubanName("Max")]
		[MemoryPackOrder(1)]
		public FP Max;

		public const int __ID__ = -1125007904;

		[MemoryPackConstructor]
		public CT_CheckRange()
		{
		}

		public CT_CheckRange(ByteBuf _buf)
			: base(_buf)
		{
			Min = ((ByteBuf)(_buf)).ReadFP64();
			Max = ((ByteBuf)(_buf)).ReadFP64();
		}

		public static CT_CheckRange DeserializeCT_CheckRange(ByteBuf _buf)
		{
			return new CT_CheckRange(_buf);
		}

		public override int GetTypeId()
		{
			return -1125007904;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",Min:";
			int num = 3;
			FP min = Min;
			array[num] = min.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Max:";
			int num2 = 5;
			min = Max;
			array[num2] = min.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckRange()
		{
			cfg.script.CT_CheckRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2018_default;
			__obf_state_2018_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRange>())
				{
					goto __obf_state_2018_0;
				}
				goto IL_0045;
			__obf_state_2018_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRange>)(new CT_CheckRangeFormatter()));
				goto IL_0045;
			__obf_state_2018_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRange[]>())
				{
					goto __obf_state_2018_2;
				}
				return;
			__obf_state_2018_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRange[]>)(new ArrayFormatter<CT_CheckRange>()));
					return;
				}
			IL_0045:
				goto __obf_state_2018_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Min, in value.Max);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckRange? value)
		{
			int num = 0;
			CT_CheckRange cT_CheckRange = default;
			byte b = default;
			bool invert = default;
			FP min = default;
			bool isUserDisabled = default;
			byte b2 = default;
			FP max = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 25:
				{
					CT_CheckRange? obj = value;
					if (obj == null)
					{
						cT_CheckRange = obj;
						num = 42;
					}
					else
					{
						cT_CheckRange = obj;
						num = 12;
					}
					break;
				}
				case 9:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_066d;
				case 36:
					if (value == null)
					{
						goto IL_00cb;
					}
					goto IL_04b0;
				case 21:
					value.Invert = invert;
					goto IL_066d;
				case 41:
					value.Min = min;
					goto IL_01e8;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_03f1;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_014f;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_03f1;
				case 35:
					num = ((value == null) ? 26 : 6);
					break;
				case 30:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_014f;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckRange)), ((b2)), ((b)));
					goto IL_02fd;
				case 3:
					value = new CT_CheckRange();
					num = (MemoryPackSerializer.release ? 18 : 30);
					break;
				case 18:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0315;
				case 13:
					num = ((b <= b2) ? 38 : 37);
					break;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out min);
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_03f1;
				case 32:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02fd;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out max);
					_ = 4;
					goto IL_03f1;
				case 1:
					value.Invert = invert;
					goto IL_021c;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					min = value.Min;
					max = value.Max;
					goto IL_0479;
				case 5:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_01e8;
				case 27:
					value.Max = max;
					goto IL_02fd;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out min);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_03f1;
				case 38:
					num = ((value != null) ? 4 : 8);
					break;
				case 40:
					value._isUserDisabled = isUserDisabled;
					goto IL_0315;
				case 29:
					value.Max = max;
					goto IL_02fd;
				case 14:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0679;
				case 6:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					min = value.Min;
					max = value.Max;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out min);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out max);
					goto IL_04b0;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out max);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_03f1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 14);
					}
					else
					{
						num = 23;
					}
					break;
				case 28:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_021c;
				case 7:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02fd;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_03f1;
				case 42:
					return;
				case 2:
					num3 = 4;
					goto IL_0679;
				case 19:
					value.Min = min;
					goto IL_02e2;
				case 20:
					b2 = (byte)num2;
					num = ((b != b2) ? 13 : 35);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_03f1;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Min = min;
					value.Max = max;
					goto IL_02fd;
				case 24:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_02e2;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					min = default;
					max = default;
					goto IL_0479;
				case 23:
					value = null;
					goto IL_02fd;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, FP, FP>(out isUserDisabled, out invert, out min, out max);
					goto IL_00cb;
				case 12:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckRange)).OnAfterDeserialize();
						return;
					}
					IL_01e8:
					num = 7;
					break;
					IL_0315:
					num = 9;
					break;
					IL_02e2:
					num = 32;
					break;
					IL_02fd:
					num = 25;
					break;
					IL_04b0:
					num = 11;
					break;
					IL_0679:
					num2 = num3;
					num = 20;
					break;
					IL_00cb:
					num = 3;
					break;
					IL_0479:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 22 : 33);
						break;
					}
					goto IL_03f1;
					IL_014f:
					num = 28;
					break;
					IL_021c:
					num = 5;
					break;
					IL_066d:
					num = 24;
					break;
					IL_03f1:
					num = 36;
					break;
				}
			}
		}
	}
}
