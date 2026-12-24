namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("运动模糊", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_MotionBlur : SimpleTask, IMemoryPackable<AT_MotionBlur>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_MotionBlurFormatter : MemoryPackFormatter<AT_MotionBlur>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_MotionBlur value)
			{
				AT_MotionBlur.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_MotionBlur value)
			{
				AT_MotionBlur.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("mbe")]
		[MemoryPackOrder(0)]
		public bool motionBlurEnable;

		[fsSerializeAs("mbqe")]
		[MemoryPackOrder(1)]
		public bool motionBlurQualityEnable;

		[fsSerializeAs("mbq")]
		[MemoryPackOrder(2)]
		public int motionBlurQuality;

		[fsSerializeAs("mbie")]
		[MemoryPackOrder(3)]
		public bool motionBlurIntensityEnable;

		[fsSerializeAs("mbi")]
		[MemoryPackOrder(4)]
		public FP motionBlurIntensity;

		[fsSerializeAs("mbce")]
		[MemoryPackOrder(5)]
		public bool motionBlurClampEnable;

		[fsSerializeAs("mbc")]
		[MemoryPackOrder(6)]
		public FP motionBlurClamp = (FP)(1555229842);

		[fsSerializeAs("d")]
		[MemoryPackOrder(7)]
		public float duration = 1908845755;

		static AT_MotionBlur()
		{
			AT_MotionBlur.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_730_default;
			__obf_state_730_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_MotionBlur>)(new AT_MotionBlurFormatter()));
				goto IL_0066;
			__obf_state_730_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_MotionBlur[]>)(new ArrayFormatter<AT_MotionBlur>()));
				return;
			__obf_state_730_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_MotionBlur>())
				{
					goto __obf_state_730_0;
				}
				goto IL_0066;
			__obf_state_730_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_MotionBlur[]>())
					{
						goto __obf_state_730_1;
					}
					return;
				}
			IL_0066:
				goto __obf_state_730_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_MotionBlur? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.motionBlurEnable, in value.motionBlurQualityEnable, in value.motionBlurQuality, in value.motionBlurIntensityEnable, in value.motionBlurIntensity, in value.motionBlurClampEnable, in value.motionBlurClamp, in value.duration);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_MotionBlur? value)
		{
			int num = 52;
			byte b = default;
			AT_MotionBlur aT_MotionBlur = default;
			float num2 = default;
			bool flag3 = default;
			bool isUserDisabled = default;
			bool flag2 = default;
			int num3 = default;
			bool flag = default;
			FP fP = default;
			bool flag4 = default;
			FP fP2 = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 69:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_07e2;
				case 13:
				{
					AT_MotionBlur? obj = value;
					if (obj == null)
					{
						aT_MotionBlur = obj;
						num = 2;
					}
					else
					{
						aT_MotionBlur = obj;
						num = 49;
					}
					break;
				}
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0a50;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0a50;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, int, bool, FP, bool, FP, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&flag4)), out *(FP*)((UIntPtr)(&fP2)), out *(float*)((UIntPtr)(&num2)));
					goto IL_0153;
				case 33:
					value._isUserDisabled = isUserDisabled;
					value.motionBlurEnable = flag3;
					value.motionBlurQualityEnable = flag2;
					value.motionBlurQuality = num3;
					value.motionBlurIntensityEnable = flag;
					value.motionBlurIntensity = fP;
					value.motionBlurClampEnable = flag4;
					value.motionBlurClamp = fP2;
					value.duration = num2;
					goto IL_0764;
				case 61:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = 0;
					flag = (byte)(0) != 0;
					fP = default;
					flag4 = (byte)(0) != 0;
					fP2 = default;
					num2 = 1913848805;
					goto IL_0555;
				case 16:
					value.motionBlurIntensity = fP;
					goto IL_07e2;
				case 67:
					value.motionBlurIntensityEnable = flag;
					goto IL_015f;
				case 35:
					if (3 <= b)
					{
						num = 70;
						break;
					}
					goto IL_012f;
				case 8:
					value.motionBlurQuality = num3;
					goto IL_0a25;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_MotionBlur)), ((b2)), ((b)));
					goto IL_0764;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 66;
						break;
					}
					goto IL_0a50;
				case 24:
					value = new AT_MotionBlur();
					num = ((!MemoryPackSerializer.release) ? 19 : 43);
					break;
				case 19:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0705;
				case 15:
					value.motionBlurIntensity = fP;
					goto IL_0808;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0a50;
				case 56:
					value.duration = num2;
					goto IL_0764;
				case 68:
					value.motionBlurQualityEnable = flag2;
					goto IL_01c6;
				case 53:
					isUserDisabled = value._isUserDisabled;
					flag3 = value.motionBlurEnable;
					flag2 = value.motionBlurQualityEnable;
					num3 = value.motionBlurQuality;
					flag = value.motionBlurIntensityEnable;
					fP = value.motionBlurIntensity;
					flag4 = value.motionBlurClampEnable;
					fP2 = value.motionBlurClamp;
					num2 = value.duration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					goto IL_058b;
				case 11:
					value.motionBlurClampEnable = flag4;
					goto IL_0ab7;
				case 5:
					value.motionBlurEnable = flag3;
					goto IL_0691;
				case 63:
					b2 = (byte)num4;
					num = ((b != b2) ? 59 : 7);
					break;
				case 58:
					value.motionBlurQuality = num3;
					goto IL_0a19;
				case 47:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0a25;
				case 6:
					value.motionBlurIntensityEnable = flag;
					goto IL_03ab;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0a50;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0a50;
				case 59:
					num = ((b > b2) ? 9 : 31);
					break;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 7)
					{
						num = 55;
						break;
					}
					goto IL_0a50;
				case 22:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_09f5;
				case 42:
					value.motionBlurClampEnable = flag4;
					goto IL_09f5;
				case 60:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0ab7;
				case 21:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0808;
				case 30:
					value.motionBlurEnable = flag3;
					goto IL_01ba;
				case 3:
					value = null;
					goto IL_0764;
				case 36:
					if (9 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0764;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_0a50;
				case 50:
					value.motionBlurClamp = fP2;
					goto IL_09b4;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 8)
					{
						num = 39;
						break;
					}
					goto IL_0a50;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0a50;
				case 34:
					value.motionBlurClamp = fP2;
					goto IL_0720;
				case 2:
					return;
				case 25:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01ba;
				case 64:
					isUserDisabled = value._isUserDisabled;
					flag3 = value.motionBlurEnable;
					flag2 = value.motionBlurQualityEnable;
					num3 = value.motionBlurQuality;
					flag = value.motionBlurIntensityEnable;
					fP = value.motionBlurIntensity;
					flag4 = value.motionBlurClampEnable;
					fP2 = value.motionBlurClamp;
					num2 = value.duration;
					goto IL_0555;
				case 51:
					value._isUserDisabled = isUserDisabled;
					goto IL_05a5;
				case 65:
					if (3 <= b)
					{
						num = 68;
						break;
					}
					goto IL_01c6;
				case 23:
					if (5 <= b)
					{
						num = 67;
						break;
					}
					goto IL_015f;
				case 43:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_05a5;
				case 0:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_09b4;
				case 54:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_03ab;
				case 7:
					num = ((value == null) ? 26 : 53);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_0a50;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 4)
					{
						num = 57;
						break;
					}
					goto IL_0a50;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 3;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 63;
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_0705;
				case 27:
					if (9 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0764;
				case 38:
					if (value == null)
					{
						goto IL_0153;
					}
					goto IL_058b;
				case 4:
					if (4 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0a19;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_0a50;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0a50;
				case 31:
					num = ((value != null) ? 64 : 61);
					break;
				case 62:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0691;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_0a50;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0a50;
				case 28:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0720;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0a50;
				case 70:
					value.motionBlurQualityEnable = flag2;
					goto IL_012f;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0a50;
				case 45:
					value.duration = num2;
					goto IL_0764;
				case 49:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_MotionBlur)).OnAfterDeserialize();
						return;
					}
					IL_0a19:
					num = 23;
					break;
					IL_0691:
					num = 65;
					break;
					IL_0ab7:
					num = 28;
					break;
					IL_058b:
					num = 33;
					break;
					IL_01c6:
					num = 4;
					break;
					IL_0764:
					num = 13;
					break;
					IL_0808:
					num = 22;
					break;
					IL_0705:
					num = 25;
					break;
					IL_0153:
					num = 24;
					break;
					IL_05a5:
					num = 62;
					break;
					IL_07e2:
					num = 60;
					break;
					IL_0720:
					num = 27;
					break;
					IL_09b4:
					num = 36;
					break;
					IL_0a25:
					num = 54;
					break;
					IL_01ba:
					num = 35;
					break;
					IL_012f:
					num = 47;
					break;
					IL_09f5:
					num = 0;
					break;
					IL_015f:
					num = 21;
					break;
					IL_0555:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 17);
						break;
					}
					goto IL_0a50;
					IL_0a50:
					num = 38;
					break;
					IL_03ab:
					num = 69;
					break;
				}
			}
		}
	}
}
