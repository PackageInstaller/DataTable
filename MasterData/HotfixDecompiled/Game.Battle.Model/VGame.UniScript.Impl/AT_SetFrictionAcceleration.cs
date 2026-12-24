namespace VGame.UniScript.Impl
{
	[Name("设置摩擦力加速度", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetFrictionAcceleration : SimpleTask, IMemoryPackable<AT_SetFrictionAcceleration>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetFrictionAccelerationFormatter : MemoryPackFormatter<AT_SetFrictionAcceleration>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetFrictionAcceleration value)
			{
				AT_SetFrictionAcceleration.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetFrictionAcceleration value)
			{
				AT_SetFrictionAcceleration.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("FrictionAcceleration")]
		[MemoryPackOrder(0)]
		public FP FrictionAcceleration;

		static AT_SetFrictionAcceleration()
		{
			AT_SetFrictionAcceleration.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetFrictionAcceleration[]>())
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetFrictionAcceleration>())
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetFrictionAcceleration>)(new AT_SetFrictionAccelerationFormatter()));
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetFrictionAcceleration[]>)(new ArrayFormatter<AT_SetFrictionAcceleration>()));
					return;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetFrictionAcceleration? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.FrictionAcceleration);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetFrictionAcceleration? value)
		{
			int num = 10;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			FP frictionAcceleration = default;
			int num2 = default;
			AT_SetFrictionAcceleration aT_SetFrictionAcceleration = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					num = ((b > b2) ? 18 : 22);
					break;
				case 12:
					isUserDisabled = value._isUserDisabled;
					frictionAcceleration = value.FrictionAcceleration;
					goto IL_009c;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.FrictionAcceleration = frictionAcceleration;
					goto IL_036b;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP>(out isUserDisabled, out frictionAcceleration);
					goto IL_00e6;
				case 19:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					frictionAcceleration = default;
					goto IL_009c;
				case 20:
					value.FrictionAcceleration = frictionAcceleration;
					goto IL_036b;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0231;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out frictionAcceleration);
					_ = 2;
					goto IL_0231;
				case 21:
					isUserDisabled = value._isUserDisabled;
					frictionAcceleration = value.FrictionAcceleration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out frictionAcceleration);
					goto IL_01ea;
				case 4:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_036b;
				case 16:
					num = ((value == null) ? 2 : 21);
					break;
				case 6:
					if (value == null)
					{
						goto IL_00e6;
					}
					goto IL_01ea;
				case 0:
					value = new AT_SetFrictionAcceleration();
					num = ((!MemoryPackSerializer.release) ? 9 : 23);
					break;
				case 9:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_02df;
				case 14:
					return;
				case 22:
					num = ((value != null) ? 12 : 19);
					break;
				case 15:
					value.FrictionAcceleration = frictionAcceleration;
					goto IL_036b;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_00da;
				case 28:
					b2 = (byte)num2;
					num = ((b == b2) ? 16 : 17);
					break;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetFrictionAcceleration)), ((b2)), ((b)));
					goto IL_036b;
				case 24:
					value = null;
					goto IL_036b;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_0231;
				case 11:
				{
					AT_SetFrictionAcceleration? obj = value;
					if (obj == null)
					{
						aT_SetFrictionAcceleration = obj;
						num = 14;
					}
					else
					{
						aT_SetFrictionAcceleration = obj;
						num = 5;
					}
					break;
				}
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_00da;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_02df;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 28;
					}
					else
					{
						num = 24;
					}
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out frictionAcceleration);
					if (b != 2)
					{
					}
					goto IL_0231;
				case 27:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_036b;
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetFrictionAcceleration)).OnAfterDeserialize();
						return;
					}
					IL_009c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 3);
						break;
					}
					goto IL_0231;
					IL_01ea:
					num = 25;
					break;
					IL_0231:
					num = 6;
					break;
					IL_00da:
					num = 27;
					break;
					IL_00e6:
					num = 0;
					break;
					IL_02df:
					num = 4;
					break;
					IL_036b:
					num = 11;
					break;
				}
			}
		}
	}
}
