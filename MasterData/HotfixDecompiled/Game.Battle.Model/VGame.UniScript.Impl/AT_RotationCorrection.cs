namespace VGame.UniScript.Impl
{
	[Name("旋转校正", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_RotationCorrection : SimpleTask, IMemoryPackable<AT_RotationCorrection>, IMemoryPackFormatterRegister
	{
		public enum ERotateTarget
		{
			Self,
			Enemy
		}

		[Preserve]
		private sealed class AT_RotationCorrectionFormatter : MemoryPackFormatter<AT_RotationCorrection>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RotationCorrection value)
			{
				AT_RotationCorrection.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_RotationCorrection value)
			{
				AT_RotationCorrection.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("rtt")]
		[MemoryPackOrder(0)]
		public ERotateTarget rotateTargetType;

		[fsSerializeAs("AngleLimit")]
		[MemoryPackOrder(1)]
		public int AngleLimit = 180;

		[fsSerializeAs("invert")]
		[MemoryPackOrder(2)]
		public bool Invert;

		[fsSerializeAs("frs")]
		[MemoryPackOrder(3)]
		public int frames;

		[fsSerializeAs("bHurt")]
		[MemoryPackOrder(4)]
		public bool bHurt;

		static AT_RotationCorrection()
		{
			AT_RotationCorrection.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2291_default;
			__obf_state_2291_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_RotationCorrection.ERotateTarget>)(new UnmanagedFormatter<ERotateTarget>()));
				return;
			__obf_state_2291_5:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_RotationCorrection[]>())
				{
					goto __obf_state_2291_1;
				}
				goto IL_0095;
			__obf_state_2291_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_RotationCorrection>())
				{
					goto __obf_state_2291_4;
				}
				goto IL_0050;
			__obf_state_2291_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_RotationCorrection.ERotateTarget>())
				{
					goto __obf_state_2291_2;
				}
				return;
			__obf_state_2291_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_RotationCorrection[]>)(new ArrayFormatter<AT_RotationCorrection>()));
				goto IL_0095;
			__obf_state_2291_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_RotationCorrection>)(new AT_RotationCorrectionFormatter()));
					goto IL_0050;
				}
			IL_0095:
				goto __obf_state_2291_3;
			IL_0050:
				goto __obf_state_2291_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RotationCorrection? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.rotateTargetType, in value.AngleLimit, in value.Invert, in value.frames, in value.bHurt);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_RotationCorrection? value)
		{
			int num = 47;
			byte b2 = default;
			bool isUserDisabled = default;
			ERotateTarget eRotateTarget = default;
			int angleLimit = default;
			bool invert = default;
			int num2 = default;
			bool flag = default;
			byte b = default;
			int num3 = default;
			AT_RotationCorrection aT_RotationCorrection = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (3 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0514;
				case 27:
					isUserDisabled = value._isUserDisabled;
					eRotateTarget = value.rotateTargetType;
					angleLimit = value.AngleLimit;
					invert = value.Invert;
					num2 = value.frames;
					flag = value.bHurt;
					goto IL_0543;
				case 30:
					if (6 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_02ff;
				case 25:
					if (6 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_02ff;
				case 24:
					if (value == null)
					{
						goto IL_01b5;
					}
					goto IL_0845;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 46;
						break;
					}
					goto IL_0133;
				case 28:
					isUserDisabled = value._isUserDisabled;
					eRotateTarget = value.rotateTargetType;
					angleLimit = value.AngleLimit;
					invert = value.Invert;
					num2 = value.frames;
					flag = value.bHurt;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_RotationCorrection.ERotateTarget>(out eRotateTarget);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out angleLimit);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0845;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out angleLimit);
					if (b2 != 3)
					{
						num = 8;
						break;
					}
					goto IL_00f3;
				case 22:
					value.frames = num2;
					goto IL_048e;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 4)
					{
						num = 10;
						break;
					}
					goto IL_00f3;
				case 18:
					b = (byte)num3;
					num = ((b2 != b) ? 31 : 7);
					break;
				case 21:
				{
					AT_RotationCorrection? obj = value;
					if (obj == null)
					{
						aT_RotationCorrection = obj;
						num = 44;
					}
					else
					{
						aT_RotationCorrection = obj;
						num = 45;
					}
					break;
				}
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 33;
						break;
					}
					goto IL_00f3;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 5)
					{
						num = 13;
						break;
					}
					goto IL_00f3;
				case 42:
					if (4 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_07ad;
				case 1:
					if (2 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_011b;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.rotateTargetType = eRotateTarget;
					value.AngleLimit = angleLimit;
					value.Invert = invert;
					value.frames = num2;
					value.bHurt = flag;
					goto IL_02ff;
				case 36:
					value.AngleLimit = angleLimit;
					goto IL_03e4;
				case 34:
					value = null;
					goto IL_02ff;
				case 44:
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b2 != 6)
					{
					}
					goto IL_00f3;
				case 17:
					if (4 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_02e7;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 4)
					{
						num = 52;
						break;
					}
					goto IL_00f3;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_RotationCorrection.ERotateTarget>(out eRotateTarget);
					if (b2 != 2)
					{
						num = 19;
						break;
					}
					goto IL_00f3;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_RotationCorrection.ERotateTarget>(out eRotateTarget);
					if (b2 != 2)
					{
						num = 6;
						break;
					}
					goto IL_00f3;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 6;
					goto IL_00f3;
				case 4:
					value.Invert = invert;
					goto IL_07ad;
				case 29:
					value.AngleLimit = angleLimit;
					goto IL_0514;
				case 46:
					value._isUserDisabled = isUserDisabled;
					goto IL_0133;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 20;
						break;
					}
					goto IL_00f3;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, AT_RotationCorrection.ERotateTarget, int, bool, int, bool>(out isUserDisabled, out eRotateTarget, out angleLimit, out invert, out num2, out flag);
					goto IL_01b5;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 34;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 6 : 6);
					num = 18;
					break;
				case 49:
					if ((1) <= b2)
					{
						num = 41;
						break;
					}
					goto IL_07b9;
				case 0:
					value.rotateTargetType = eRotateTarget;
					goto IL_011b;
				case 12:
					value.Invert = invert;
					goto IL_02e7;
				case 40:
					value.bHurt = flag;
					goto IL_02ff;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out angleLimit);
					if (b2 != 3)
					{
						num = 51;
						break;
					}
					goto IL_00f3;
				case 31:
					num = ((b2 > b) ? 2 : 38);
					break;
				case 26:
					if (5 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_048e;
				case 5:
					isUserDisabled = (byte)(0) != 0;
					eRotateTarget = (ERotateTarget)(0);
					angleLimit = 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					flag = (byte)(0) != 0;
					goto IL_0543;
				case 37:
					value.bHurt = flag;
					goto IL_02ff;
				case 48:
					if (3 <= b2)
					{
						num = 36;
						break;
					}
					goto IL_03e4;
				case 38:
					num = ((value == null) ? 5 : 27);
					break;
				case 14:
					value.rotateTargetType = eRotateTarget;
					goto IL_0723;
				case 7:
					num = ((value != null) ? 28 : 39);
					break;
				case 16:
					if (2 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0723;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 5)
					{
						num = 35;
						break;
					}
					goto IL_00f3;
				case 23:
					value.frames = num2;
					goto IL_07ea;
				case 50:
					value = new AT_RotationCorrection();
					num = ((!MemoryPackSerializer.release) ? 49 : 32);
					break;
				case 11:
					if (5 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_07ea;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_RotationCorrection)), ((b)), ((b2)));
					goto IL_02ff;
				case 41:
					value._isUserDisabled = isUserDisabled;
					goto IL_07b9;
				case 45:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_RotationCorrection)).OnAfterDeserialize();
						return;
					}
					IL_011b:
					num = 48;
					break;
					IL_07ea:
					num = 25;
					break;
					IL_0845:
					num = 9;
					break;
					IL_07ad:
					num = 11;
					break;
					IL_01b5:
					num = 50;
					break;
					IL_0723:
					num = 15;
					break;
					IL_0514:
					num = 42;
					break;
					IL_02ff:
					num = 21;
					break;
					IL_07b9:
					num = 1;
					break;
					IL_048e:
					num = 30;
					break;
					IL_0543:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 3);
						break;
					}
					goto IL_00f3;
					IL_00f3:
					num = 24;
					break;
					IL_0133:
					num = 16;
					break;
					IL_02e7:
					num = 26;
					break;
					IL_03e4:
					num = 17;
					break;
				}
			}
		}
	}
}
