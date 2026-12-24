namespace VGame.UniScript.Impl
{
	[Name("消耗PP", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_DefaultUsePP : SimpleTask, IMemoryPackable<AT_DefaultUsePP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_DefaultUsePPFormatter : MemoryPackFormatter<AT_DefaultUsePP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DefaultUsePP value)
			{
				AT_DefaultUsePP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_DefaultUsePP value)
			{
				AT_DefaultUsePP.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bo")]
		[MemoryPackOrder(0)]
		public bool bOverride;

		[fsSerializeAs("on")]
		[MemoryPackOrder(0)]
		public FP overrideNum = (FP)(ExprUtility.Multiply((-1691519837), (0)));

		static AT_DefaultUsePP()
		{
			AT_DefaultUsePP.RegisterFormatter();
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
					if (!MemoryPackFormatterProvider.IsRegistered<AT_DefaultUsePP[]>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_DefaultUsePP>())
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DefaultUsePP[]>)(new ArrayFormatter<AT_DefaultUsePP>()));
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DefaultUsePP>)(new AT_DefaultUsePPFormatter()));
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DefaultUsePP? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bOverride, in value.overrideNum);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_DefaultUsePP? value)
		{
			int num = 19;
			FP fP = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool flag = default;
			bool isUserDisabled = default;
			AT_DefaultUsePP aT_DefaultUsePP = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
					}
					goto IL_046a;
				case 9:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_017c;
				case 4:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0476;
				case 34:
					b2 = (byte)num2;
					num = ((b != b2) ? 7 : 28);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_046a;
				case 5:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					fP = default;
					goto IL_0299;
				case 33:
					value.overrideNum = fP;
					goto IL_009f;
				case 2:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_019e;
				case 28:
					num = ((value == null) ? 18 : 31);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 26;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 34;
					break;
				case 26:
					value = null;
					goto IL_009f;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, FP>(out isUserDisabled, out flag, out fP);
					goto IL_0259;
				case 17:
					num = ((value == null) ? 5 : 16);
					break;
				case 6:
					value.bOverride = flag;
					goto IL_0476;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_019e;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_046a;
				case 31:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOverride;
					fP = value.overrideNum;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					goto IL_01aa;
				case 11:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_009f;
				case 23:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_009f;
				case 21:
					value.overrideNum = fP;
					goto IL_009f;
				case 22:
					return;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_01de;
				case 8:
					value._isUserDisabled = isUserDisabled;
					value.bOverride = flag;
					value.overrideNum = fP;
					goto IL_009f;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_DefaultUsePP)), ((b2)), ((b)));
					goto IL_009f;
				case 3:
					value = new AT_DefaultUsePP();
					num = (MemoryPackSerializer.release ? 32 : 2);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_046a;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_046a;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					_ = 3;
					goto IL_046a;
				case 32:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_01de;
				case 25:
					if (value != null)
					{
						goto IL_01aa;
					}
					goto IL_0259;
				case 16:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOverride;
					fP = value.overrideNum;
					goto IL_0299;
				case 20:
					value.bOverride = flag;
					goto IL_017c;
				case 7:
					num = ((b <= b2) ? 17 : 1);
					break;
				case 0:
				{
					AT_DefaultUsePP? obj = value;
					if (obj == null)
					{
						aT_DefaultUsePP = obj;
						num = 22;
					}
					else
					{
						aT_DefaultUsePP = obj;
						num = 15;
					}
					break;
				}
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_DefaultUsePP)).OnAfterDeserialize();
						return;
					}
					IL_0476:
					num = 11;
					break;
					IL_046a:
					num = 25;
					break;
					IL_017c:
					num = 23;
					break;
					IL_01de:
					num = 9;
					break;
					IL_019e:
					num = 4;
					break;
					IL_01aa:
					num = 8;
					break;
					IL_009f:
					num = 0;
					break;
					IL_0299:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 30 : 10);
						break;
					}
					goto IL_046a;
					IL_0259:
					num = 3;
					break;
				}
			}
		}
	}
}
