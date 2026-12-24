namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("平面反射", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlanarReflection : SimpleTask, IMemoryPackable<AT_PlanarReflection>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlanarReflectionFormatter : MemoryPackFormatter<AT_PlanarReflection>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlanarReflection value)
			{
				AT_PlanarReflection.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlanarReflection value)
			{
				AT_PlanarReflection.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cpo")]
		[MemoryPackOrder(0)]
		public float clipPlaneOffset;

		[fsSerializeAs("cpo_a")]
		[MemoryPackOrder(1)]
		public float clipPlaneOffset_Add;

		static AT_PlanarReflection()
		{
			AT_PlanarReflection.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_733_default;
			__obf_state_733_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlanarReflection>())
				{
					goto __obf_state_733_0;
				}
				goto IL_0045;
			__obf_state_733_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlanarReflection[]>)(new ArrayFormatter<AT_PlanarReflection>()));
				return;
			__obf_state_733_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlanarReflection>)(new AT_PlanarReflectionFormatter()));
				goto IL_0045;
			__obf_state_733_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_PlanarReflection[]>())
					{
						goto __obf_state_733_1;
					}
					return;
				}
			IL_0045:
				goto __obf_state_733_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlanarReflection? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.clipPlaneOffset, in value.clipPlaneOffset_Add);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlanarReflection? value)
		{
			int num = 18;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			float num4 = default;
			float num2 = default;
			bool isUserDisabled = default;
			AT_PlanarReflection aT_PlanarReflection = default;
			while (true)
			{
				switch (num)
				{
				case 34:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04a8;
				case 32:
					b2 = (byte)num3;
					num = ((b != b2) ? 33 : 30);
					break;
				case 4:
					num = ((value == null) ? 5 : 10);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					_ = 3;
					goto IL_0426;
				case 21:
					value.clipPlaneOffset_Add = num4;
					goto IL_009f;
				case 8:
					value.clipPlaneOffset = num2;
					goto IL_04a8;
				case 22:
					value.clipPlaneOffset_Add = num4;
					goto IL_009f;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, float, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num4)));
					goto IL_049c;
				case 16:
					value._isUserDisabled = isUserDisabled;
					value.clipPlaneOffset = num2;
					value.clipPlaneOffset_Add = num4;
					goto IL_009f;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 3)
					{
					}
					goto IL_0426;
				case 13:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_009f;
				case 19:
					isUserDisabled = value._isUserDisabled;
					num2 = value.clipPlaneOffset;
					num4 = value.clipPlaneOffset_Add;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					goto IL_041a;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlanarReflection)), ((b2)), ((b)));
					goto IL_009f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 3 : 3);
						num = 32;
					}
					else
					{
						num = 3;
					}
					break;
				case 1:
				{
					AT_PlanarReflection? obj = value;
					if (obj == null)
					{
						aT_PlanarReflection = obj;
						num = 25;
					}
					else
					{
						aT_PlanarReflection = obj;
						num = 28;
					}
					break;
				}
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0426;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0513;
				case 5:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 1913848805;
					num4 = 1913848805;
					goto IL_04b4;
				case 27:
					value.clipPlaneOffset = num2;
					goto IL_0385;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0426;
				case 31:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0385;
				case 10:
					isUserDisabled = value._isUserDisabled;
					num2 = value.clipPlaneOffset;
					num4 = value.clipPlaneOffset_Add;
					goto IL_04b4;
				case 33:
					num = ((b <= b2) ? 4 : 26);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0426;
				case 25:
					return;
				case 3:
					value = null;
					goto IL_009f;
				case 20:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0513;
				case 29:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_009f;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_00c4;
				case 12:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_00c4;
				case 15:
					if (value != null)
					{
						goto IL_041a;
					}
					goto IL_049c;
				case 2:
					value = new AT_PlanarReflection();
					num = (MemoryPackSerializer.release ? 20 : 12);
					break;
				case 30:
					num = ((value == null) ? 9 : 19);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_0426;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlanarReflection)).OnAfterDeserialize();
						return;
					}
					IL_0426:
					num = 15;
					break;
					IL_04a8:
					num = 29;
					break;
					IL_00c4:
					num = 34;
					break;
					IL_041a:
					num = 16;
					break;
					IL_0385:
					num = 13;
					break;
					IL_04b4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 17);
						break;
					}
					goto IL_0426;
					IL_049c:
					num = 2;
					break;
					IL_0513:
					num = 31;
					break;
					IL_009f:
					num = 1;
					break;
				}
			}
		}
	}
}
