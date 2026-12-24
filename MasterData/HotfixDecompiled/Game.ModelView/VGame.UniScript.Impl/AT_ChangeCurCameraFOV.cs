namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("调整当前相机FOV", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ChangeCurCameraFOV : SimpleTask, IMemoryPackable<AT_ChangeCurCameraFOV>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ChangeCurCameraFOVFormatter : MemoryPackFormatter<AT_ChangeCurCameraFOV>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeCurCameraFOV value)
			{
				AT_ChangeCurCameraFOV.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeCurCameraFOV value)
			{
				AT_ChangeCurCameraFOV.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("fd")]
		[MemoryPackOrder(0)]
		public float fovDelta;

		[fsSerializeAs("ft")]
		[MemoryPackOrder(1)]
		public int frame;

		static AT_ChangeCurCameraFOV()
		{
			AT_ChangeCurCameraFOV.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_722_default;
			__obf_state_722_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeCurCameraFOV[]>)(new ArrayFormatter<AT_ChangeCurCameraFOV>()));
				return;
			__obf_state_722_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeCurCameraFOV[]>())
				{
					goto __obf_state_722_1;
				}
				return;
			__obf_state_722_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeCurCameraFOV>())
				{
					goto __obf_state_722_3;
				}
				goto IL_003d;
			__obf_state_722_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeCurCameraFOV>)(new AT_ChangeCurCameraFOVFormatter()));
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_722_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeCurCameraFOV? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.fovDelta, in value.frame);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeCurCameraFOV? value)
		{
			int num = 0;
			bool isUserDisabled = default;
			float num2 = default;
			int num3 = default;
			byte b2 = default;
			byte b = default;
			int num4 = default;
			AT_ChangeCurCameraFOV aT_ChangeCurCameraFOV = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					isUserDisabled = value._isUserDisabled;
					num2 = value.fovDelta;
					num3 = value.frame;
					goto IL_0513;
				case 19:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 1913848805;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0513;
				case 30:
					if (3 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0449;
				case 10:
					value._isUserDisabled = isUserDisabled;
					value.fovDelta = num2;
					value.frame = num3;
					goto IL_0449;
				case 21:
					b = (byte)num4;
					num = ((b2 != b) ? 24 : 32);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b2 != 2)
					{
						num = 22;
						break;
					}
					goto IL_03d0;
				case 29:
					if (2 <= b2)
					{
						num = 16;
						break;
					}
					goto IL_03b8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = 8;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 21;
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b2 != 2)
					{
						num = 28;
						break;
					}
					goto IL_03d0;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 3;
					goto IL_03d0;
				case 15:
				{
					AT_ChangeCurCameraFOV? obj = value;
					if (obj == null)
					{
						aT_ChangeCurCameraFOV = obj;
						num = 27;
					}
					else
					{
						aT_ChangeCurCameraFOV = obj;
						num = 25;
					}
					break;
				}
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_012e;
				case 1:
					isUserDisabled = value._isUserDisabled;
					num2 = value.fovDelta;
					num3 = value.frame;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_01ed;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, float, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(float*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0181;
				case 11:
					if (2 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_00e0;
				case 26:
					value.frame = num3;
					goto IL_0449;
				case 13:
					value.frame = num3;
					goto IL_0449;
				case 9:
					if (3 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_0449;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 18;
						break;
					}
					goto IL_03d0;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0242;
				case 16:
					value.fovDelta = num2;
					goto IL_03b8;
				case 17:
					value = new AT_ChangeCurCameraFOV();
					num = ((!MemoryPackSerializer.release) ? 31 : 6);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b2 != 3)
					{
					}
					goto IL_03d0;
				case 32:
					num = ((value != null) ? 1 : 12);
					break;
				case 24:
					num = ((b2 <= b) ? 20 : 23);
					break;
				case 6:
					if ((1) <= b2)
					{
						num = 3;
						break;
					}
					goto IL_012e;
				case 34:
					value.fovDelta = num2;
					goto IL_00e0;
				case 20:
					num = ((value == null) ? 19 : 2);
					break;
				case 8:
					value = null;
					goto IL_0449;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0242;
				case 14:
					if (value == null)
					{
						goto IL_0181;
					}
					goto IL_01ed;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 33;
						break;
					}
					goto IL_03d0;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeCurCameraFOV)), ((b)), ((b2)));
					goto IL_0449;
				case 27:
					return;
				case 25:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeCurCameraFOV)).OnAfterDeserialize();
						return;
					}
					IL_0513:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 7);
						break;
					}
					goto IL_03d0;
					IL_03d0:
					num = 14;
					break;
					IL_0242:
					num = 29;
					break;
					IL_0449:
					num = 15;
					break;
					IL_03b8:
					num = 30;
					break;
					IL_00e0:
					num = 9;
					break;
					IL_0181:
					num = 17;
					break;
					IL_01ed:
					num = 10;
					break;
					IL_012e:
					num = 11;
					break;
				}
			}
		}
	}
}
