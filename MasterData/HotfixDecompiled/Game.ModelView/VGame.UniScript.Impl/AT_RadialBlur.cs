namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("径向模糊", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_RadialBlur : SimpleTask, IMemoryPackable<AT_RadialBlur>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_RadialBlurFormatter : MemoryPackFormatter<AT_RadialBlur>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RadialBlur value)
			{
				AT_RadialBlur.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_RadialBlur value)
			{
				AT_RadialBlur.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("rbe")]
		[MemoryPackOrder(0)]
		public bool radialBlurEnable;

		[fsSerializeAs("rbie")]
		[MemoryPackOrder(1)]
		public bool radialBlurIntensityEnable;

		[fsSerializeAs("rbce")]
		[MemoryPackOrder(2)]
		public bool radialBlurCenterEnable;

		[fsSerializeAs("rbsce")]
		[MemoryPackOrder(3)]
		public bool radialBlurSampleCountEnable;

		[fsSerializeAs("rbcme")]
		[MemoryPackOrder(4)]
		public bool radialBlurCharacterMaskEnable;

		[fsSerializeAs("rbi")]
		[MemoryPackOrder(5)]
		public float radialBlurIntensity = 1908845755;

		[fsSerializeAs("rbc")]
		[MemoryPackOrder(6)]
		public Vector2 radialBlurCenter = Vector2.zero;

		[fsSerializeAs("rbsc")]
		[MemoryPackOrder(7)]
		public int radialBlurSampleCount = 16;

		[fsSerializeAs("d")]
		[MemoryPackOrder(8)]
		public float duration = 1908845755;

		[fsSerializeAs("c")]
		[MemoryPackOrder(9)]
		public Ease curve = (Ease)ExprUtility.Xor((-2097817526), (-2097817525));

		static AT_RadialBlur()
		{
			AT_RadialBlur.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_744_default;
			__obf_state_744_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_RadialBlur[]>)(new ArrayFormatter<AT_RadialBlur>()));
				goto IL_009b;
			__obf_state_744_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Ease>)(new UnmanagedFormatter<Ease>()));
				return;
			__obf_state_744_4:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_RadialBlur[]>())
				{
					goto __obf_state_744_2;
				}
				goto IL_009b;
			__obf_state_744_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_RadialBlur>())
				{
					goto __obf_state_744_3;
				}
				goto IL_002e;
			__obf_state_744_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Ease>())
				{
					goto __obf_state_744_1;
				}
				return;
			__obf_state_744_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_RadialBlur>)(new AT_RadialBlurFormatter()));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_744_4;
			IL_009b:
				goto __obf_state_744_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RadialBlur? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.radialBlurEnable, in value.radialBlurIntensityEnable, in value.radialBlurCenterEnable, in value.radialBlurSampleCountEnable, in value.radialBlurCharacterMaskEnable, in value.radialBlurIntensity, in value.radialBlurCenter, in value.radialBlurSampleCount, in value.duration, in value.curve);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_RadialBlur? value)
		{
			int num = 60;
			bool flag = default;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool flag2 = default;
			bool flag3 = default;
			bool flag4 = default;
			bool flag5 = default;
			float num4 = default;
			Vector2 vector = default;
			int num2 = default;
			float num3 = default;
			Ease ease = default;
			int num6 = default;
			AT_RadialBlur aT_RadialBlur = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_08d3;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_RadialBlur)), ((b2)), ((b)));
					goto IL_0bf5;
				case 61:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_01d0;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, bool, bool, bool, float, Vector2, int, float, Ease>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&flag5)), out *(float*)((UIntPtr)(&num4)), out *(Vector2*)((UIntPtr)(&vector)), out *(int*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), out *(Ease*)((UIntPtr)(&ease)));
					goto IL_0511;
				case 12:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0dce;
				case 58:
					if (6 <= b)
					{
						num = 69;
						break;
					}
					goto IL_03ca;
				case 25:
					value.radialBlurIntensityEnable = flag;
					goto IL_0dce;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_08d3;
				case 0:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					goto IL_077c;
				case 42:
					isUserDisabled = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag5 = (byte)(0) != 0;
					num4 = 1913848805;
					vector = default;
					num2 = 0;
					num3 = 1913848805;
					ease = (Ease)ExprUtility.Multiply((-1691519837), (0));
					goto IL_095e;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 5)
					{
						num = 78;
						break;
					}
					goto IL_08d3;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 71;
						break;
					}
					goto IL_08d3;
				case 11:
					value.radialBlurCenter = vector;
					goto IL_0377;
				case 38:
					if (11 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0bf5;
				case 23:
					value.radialBlurCenterEnable = flag3;
					goto IL_0555;
				case 55:
					isUserDisabled = value._isUserDisabled;
					flag2 = value.radialBlurEnable;
					flag = value.radialBlurIntensityEnable;
					flag3 = value.radialBlurCenterEnable;
					flag4 = value.radialBlurSampleCountEnable;
					flag5 = value.radialBlurCharacterMaskEnable;
					num4 = value.radialBlurIntensity;
					vector = value.radialBlurCenter;
					num2 = value.radialBlurSampleCount;
					num3 = value.duration;
					ease = value.curve;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Ease>(out *(Ease*)((UIntPtr)(&ease)));
					goto IL_07ac;
				case 63:
					value.radialBlurCharacterMaskEnable = flag5;
					goto IL_0ae9;
				case 48:
					if (10 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a12;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 10)
					{
						num = 81;
						break;
					}
					goto IL_08d3;
				case 13:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0883;
				case 36:
					if (11 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0bf5;
				case 66:
					value.radialBlurIntensityEnable = flag;
					goto IL_0646;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Ease>(out *(Ease*)((UIntPtr)(&ease)));
					ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_08d3;
				case 39:
					value.curve = ease;
					goto IL_0bf5;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 10)
					{
						num = 54;
						break;
					}
					goto IL_08d3;
				case 82:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0a37;
				case 47:
					value.radialBlurSampleCount = num2;
					goto IL_077c;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_08d3;
				case 6:
					if (value == null)
					{
						goto IL_0511;
					}
					goto IL_07ac;
				case 57:
					if (9 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0243;
				case 69:
					value.radialBlurCharacterMaskEnable = flag5;
					goto IL_03ca;
				case 43:
					value.radialBlurCenterEnable = flag3;
					goto IL_0586;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_08d3;
				case 37:
					if (7 <= b)
					{
						num = 65;
						break;
					}
					goto IL_09a9;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_08d3;
				case 24:
					value.radialBlurSampleCountEnable = flag4;
					goto IL_051d;
				case 7:
					if (2 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0d5f;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0237;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 14 : 16);
					}
					else
					{
						num = 53;
					}
					break;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_08d3;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 35;
						break;
					}
					goto IL_08d3;
				case 40:
					value.duration = num3;
					goto IL_0a12;
				case 14:
					num5 = 11;
					goto IL_0e11;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector)));
					if (b != 8)
					{
						num = 84;
						break;
					}
					goto IL_08d3;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 5)
					{
						num = 79;
						break;
					}
					goto IL_08d3;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 4)
					{
						num = 62;
						break;
					}
					goto IL_08d3;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Ease>(out *(Ease*)((UIntPtr)(&ease)));
					if (b != 11)
					{
					}
					goto IL_08d3;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_0237;
				case 56:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0ae9;
				case 28:
					value.radialBlurCenter = vector;
					goto IL_0d88;
				case 53:
					value = null;
					goto IL_0bf5;
				case 33:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_051d;
				case 44:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0d88;
				case 65:
					value.radialBlurIntensity = num4;
					goto IL_09a9;
				case 74:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0b49;
				case 27:
					value.radialBlurEnable = flag2;
					goto IL_0b49;
				case 73:
					b2 = (byte)num6;
					num = ((b == b2) ? 80 : 46);
					break;
				case 64:
					value = new AT_RadialBlur();
					num = (MemoryPackSerializer.release ? 26 : 13);
					break;
				case 59:
					value.radialBlurSampleCount = num2;
					goto IL_0243;
				case 16:
					num5 = 11;
					goto IL_0e11;
				case 5:
				{
					AT_RadialBlur? obj = value;
					if (obj == null)
					{
						aT_RadialBlur = obj;
						num = 10;
					}
					else
					{
						aT_RadialBlur = obj;
						num = 72;
					}
					break;
				}
				case 67:
					value.curve = ease;
					goto IL_0bf5;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0586;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_08d3;
				case 52:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0555;
				case 51:
					value._isUserDisabled = isUserDisabled;
					value.radialBlurEnable = flag2;
					value.radialBlurIntensityEnable = flag;
					value.radialBlurCenterEnable = flag3;
					value.radialBlurSampleCountEnable = flag4;
					value.radialBlurCharacterMaskEnable = flag5;
					value.radialBlurIntensity = num4;
					value.radialBlurCenter = vector;
					value.radialBlurSampleCount = num2;
					value.duration = num3;
					value.curve = ease;
					goto IL_0bf5;
				case 49:
					value._isUserDisabled = isUserDisabled;
					goto IL_0883;
				case 41:
					value.radialBlurSampleCountEnable = flag4;
					goto IL_0a37;
				case 29:
					value.radialBlurIntensity = num4;
					goto IL_0745;
				case 68:
					value.radialBlurEnable = flag2;
					goto IL_0d5f;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_08d3;
				case 50:
					isUserDisabled = value._isUserDisabled;
					flag2 = value.radialBlurEnable;
					flag = value.radialBlurIntensityEnable;
					flag3 = value.radialBlurCenterEnable;
					flag4 = value.radialBlurSampleCountEnable;
					flag5 = value.radialBlurCharacterMaskEnable;
					num4 = value.radialBlurIntensity;
					vector = value.radialBlurCenter;
					num2 = value.radialBlurSampleCount;
					num3 = value.duration;
					ease = value.curve;
					goto IL_095e;
				case 20:
					value.duration = num3;
					goto IL_01d0;
				case 32:
					if (8 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0377;
				case 80:
					num = ((value == null) ? 17 : 55);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_08d3;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 75;
						break;
					}
					goto IL_08d3;
				case 76:
					if (3 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0646;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_08d3;
				case 46:
					num = ((b <= b2) ? 34 : 31);
					break;
				case 34:
					num = ((value == null) ? 42 : 50);
					break;
				case 10:
					return;
				case 83:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0745;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector)));
					if (b != 8)
					{
						num = 70;
						break;
					}
					goto IL_08d3;
				case 72:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_RadialBlur)).OnAfterDeserialize();
						return;
					}
					IL_0a37:
					num = 58;
					break;
					IL_0646:
					num = 21;
					break;
					IL_0bf5:
					num = 5;
					break;
					IL_0745:
					num = 32;
					break;
					IL_0883:
					num = 7;
					break;
					IL_03ca:
					num = 37;
					break;
					IL_0a12:
					num = 36;
					break;
					IL_0ae9:
					num = 83;
					break;
					IL_07ac:
					num = 51;
					break;
					IL_0b49:
					num = 12;
					break;
					IL_0555:
					num = 82;
					break;
					IL_0d88:
					num = 0;
					break;
					IL_0377:
					num = 57;
					break;
					IL_0e11:
					num6 = num5;
					num = 73;
					break;
					IL_0dce:
					num = 52;
					break;
					IL_095e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 77 : 30);
						break;
					}
					goto IL_08d3;
					IL_0511:
					num = 64;
					break;
					IL_0237:
					num = 74;
					break;
					IL_0d5f:
					num = 76;
					break;
					IL_051d:
					num = 56;
					break;
					IL_08d3:
					num = 6;
					break;
					IL_09a9:
					num = 44;
					break;
					IL_01d0:
					num = 38;
					break;
					IL_0586:
					num = 33;
					break;
					IL_077c:
					num = 61;
					break;
					IL_0243:
					num = 48;
					break;
				}
			}
		}
	}
}
