namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("轮次开始时", 0)]
	public class CT_CheckRoundStart : CConditionTask, IMemoryPackable<CT_CheckRoundStart>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckRoundStartFormatter : MemoryPackFormatter<CT_CheckRoundStart>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRoundStart value)
			{
				CT_CheckRoundStart.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckRoundStart value)
			{
				cfg.script.CT_CheckRoundStart.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("RoundNum")]
		[MemoryPackOrder(0)]
		public int RoundNum;

		public const int __ID__ = 471782577;

		[MemoryPackConstructor]
		public CT_CheckRoundStart()
		{
		}

		public CT_CheckRoundStart(ByteBuf _buf)
			: base(_buf)
		{
			RoundNum = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckRoundStart DeserializeCT_CheckRoundStart(ByteBuf _buf)
		{
			return new CT_CheckRoundStart(_buf);
		}

		public override int GetTypeId()
		{
			return 471782577;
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
			string[] array = new string[5];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",RoundNum:";
			array[3] = RoundNum.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckRoundStart()
		{
			cfg.script.CT_CheckRoundStart.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRoundStart[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRoundStart>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRoundStart>)(new CT_CheckRoundStartFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRoundStart[]>)(new ArrayFormatter<CT_CheckRoundStart>()));
					return;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRoundStart? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.RoundNum);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckRoundStart? value)
		{
			int num = 28;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			int roundNum = default;
			bool invert = default;
			bool isUserDisabled = default;
			CT_CheckRoundStart cT_CheckRoundStart = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					return;
				case 34:
					b2 = (byte)num2;
					num = ((b != b2) ? 2 : 25);
					break;
				case 22:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0210;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundNum);
					_ = 3;
					goto IL_018d;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundNum);
					if (b != 3)
					{
					}
					goto IL_018d;
				case 3:
					if (value == null)
					{
						goto IL_02f8;
					}
					goto IL_04d9;
				case 15:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0168;
				case 24:
					value.Invert = invert;
					goto IL_0420;
				case 9:
					value = null;
					goto IL_0414;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_018d;
				case 12:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0420;
				case 19:
					num = ((value == null) ? 31 : 18);
					break;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_028b;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckRoundStart)), ((b2)), ((b)));
					goto IL_0414;
				case 0:
				{
					CT_CheckRoundStart? obj = value;
					if (obj == null)
					{
						cT_CheckRoundStart = obj;
						num = 33;
					}
					else
					{
						cT_CheckRoundStart = obj;
						num = 13;
					}
					break;
				}
				case 25:
					num = ((value == null) ? 6 : 1);
					break;
				case 2:
					num = ((b > b2) ? 32 : 19);
					break;
				case 23:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0414;
				case 27:
					value.RoundNum = roundNum;
					goto IL_0414;
				case 30:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.RoundNum = roundNum;
					goto IL_0414;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_018d;
				case 31:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					roundNum = 0;
					goto IL_0511;
				case 1:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					roundNum = value.RoundNum;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out roundNum);
					goto IL_04d9;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 9;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 34;
					break;
				case 20:
					value.RoundNum = roundNum;
					goto IL_0414;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_018d;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out roundNum);
					goto IL_02f8;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_018d;
				case 21:
					value.Invert = invert;
					goto IL_0210;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_028b;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					roundNum = value.RoundNum;
					goto IL_0511;
				case 10:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0414;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0168;
				case 14:
					value = new CT_CheckRoundStart();
					num = ((!MemoryPackSerializer.release) ? 8 : 15);
					break;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckRoundStart)).OnAfterDeserialize();
						return;
					}
					IL_028b:
					num = 12;
					break;
					IL_018d:
					num = 3;
					break;
					IL_0511:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 7);
						break;
					}
					goto IL_018d;
					IL_0414:
					num = 0;
					break;
					IL_0420:
					num = 10;
					break;
					IL_0210:
					num = 23;
					break;
					IL_0168:
					num = 22;
					break;
					IL_04d9:
					num = 30;
					break;
					IL_02f8:
					num = 14;
					break;
				}
			}
		}
	}
}
