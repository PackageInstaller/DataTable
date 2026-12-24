namespace VGame.UniScript.Impl
{
	[Name("OpEnd", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_OpEnd : SimpleTask, IMemoryPackable<AT_OpEnd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_OpEndFormatter : MemoryPackFormatter<AT_OpEnd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_OpEnd value)
			{
				AT_OpEnd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_OpEnd value)
			{
				AT_OpEnd.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("s")]
		[MemoryPackOrder(0)]
		public EOpStage Stage;

		static AT_OpEnd()
		{
			AT_OpEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<EOpStage>())
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_OpEnd>)(new AT_OpEndFormatter()));
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_OpEnd[]>)(new ArrayFormatter<AT_OpEnd>()));
					goto IL_007f;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_OpEnd[]>())
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_OpEnd>())
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<EOpStage>)(new UnmanagedFormatter<EOpStage>()));
						return;
					}
					IL_007f:
					num = 3;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_OpEnd? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Stage);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_OpEnd? value)
		{
			int num = 8;
			bool isUserDisabled = default;
			EOpStage stage = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			AT_OpEnd aT_OpEnd = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					value._isUserDisabled = isUserDisabled;
					value.Stage = stage;
					goto IL_031f;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOpStage>(out stage);
					_ = 2;
					goto IL_035a;
				case 15:
					num = ((value == null) ? 25 : 20);
					break;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0124;
				case 6:
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 7;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 26;
					break;
				case 7:
					value = null;
					goto IL_031f;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, EOpStage>(out isUserDisabled, out stage);
					goto IL_00f2;
				case 11:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					stage = (EOpStage)(0);
					goto IL_01e2;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOpStage>(out stage);
					if (b != 2)
					{
					}
					goto IL_035a;
				case 2:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_031f;
				case 4:
					value.Stage = stage;
					goto IL_031f;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_0277;
				case 23:
					num = ((b <= b2) ? 27 : 18);
					break;
				case 27:
					num = ((value != null) ? 9 : 11);
					break;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_OpEnd)), ((b2)), ((b)));
					goto IL_031f;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_035a;
				case 0:
					value = new AT_OpEnd();
					num = (MemoryPackSerializer.release ? 16 : 3);
					break;
				case 9:
					isUserDisabled = value._isUserDisabled;
					stage = value.Stage;
					goto IL_01e2;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_035a;
				case 1:
				{
					AT_OpEnd? obj = value;
					if (obj == null)
					{
						aT_OpEnd = obj;
						num = 6;
					}
					else
					{
						aT_OpEnd = obj;
						num = 21;
					}
					break;
				}
				case 20:
					isUserDisabled = value._isUserDisabled;
					stage = value.Stage;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EOpStage>(out stage);
					goto IL_0244;
				case 26:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 23);
					break;
				case 13:
					if (value == null)
					{
						goto IL_00f2;
					}
					goto IL_0244;
				case 16:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0124;
				case 5:
					value.Stage = stage;
					goto IL_031f;
				case 3:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0277;
				case 19:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_031f;
				case 21:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_OpEnd)).OnAfterDeserialize();
						return;
					}
					IL_035a:
					num = 13;
					break;
					IL_01e2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 10);
						break;
					}
					goto IL_035a;
					IL_0244:
					num = 12;
					break;
					IL_031f:
					num = 1;
					break;
					IL_0124:
					num = 2;
					break;
					IL_00f2:
					num = 0;
					break;
					IL_0277:
					num = 19;
					break;
				}
			}
		}
	}
}
