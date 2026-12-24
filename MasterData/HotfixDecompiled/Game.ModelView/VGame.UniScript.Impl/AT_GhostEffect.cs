namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("残影", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_GhostEffect : SimpleTask, IMemoryPackable<AT_GhostEffect>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_GhostEffectFormatter : MemoryPackFormatter<AT_GhostEffect>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_GhostEffect value)
			{
				AT_GhostEffect.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_GhostEffect value)
			{
				AT_GhostEffect.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("gc")]
		[MemoryPackOrder(0)]
		public Color ghostColor = Color.white;

		[fsSerializeAs("ia")]
		[MemoryPackOrder(1)]
		public float initialAlpha = 1908845755;

		[fsSerializeAs("st")]
		[MemoryPackOrder(2)]
		public float survivalTime = 1671585825;

		[fsSerializeAs("it")]
		[MemoryPackOrder(3)]
		public float intervalTime = 1555229842;

		[fsSerializeAs("d")]
		[MemoryPackOrder(4)]
		public float duration = 1908845755;

		static AT_GhostEffect()
		{
			AT_GhostEffect.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_728_default;
			__obf_state_728_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_GhostEffect>())
				{
					goto __obf_state_728_2;
				}
				goto IL_001e;
			__obf_state_728_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_GhostEffect[]>)(new ArrayFormatter<AT_GhostEffect>()));
				return;
			__obf_state_728_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_GhostEffect[]>())
				{
					goto __obf_state_728_3;
				}
				return;
			__obf_state_728_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_GhostEffect>)(new AT_GhostEffectFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_728_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_GhostEffect? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.ghostColor, in value.initialAlpha, in value.survivalTime, in value.intervalTime, in value.duration);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_GhostEffect? value)
		{
			int num = 31;
			float num2 = default;
			byte b = default;
			float num3 = default;
			bool isUserDisabled = default;
			Color color = default;
			float num5 = default;
			float num4 = default;
			AT_GhostEffect aT_GhostEffect = default;
			byte b2 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_05b0;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_05b0;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, Color, float, float, float, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(Color*)((UIntPtr)(&color)), out *(float*)((UIntPtr)(&num5)), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num4)));
					goto IL_0819;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_05b0;
				case 26:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0697;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_078d;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_05b0;
				case 51:
				{
					AT_GhostEffect? obj = value;
					if (obj == null)
					{
						aT_GhostEffect = obj;
						num = 27;
					}
					else
					{
						aT_GhostEffect = obj;
						num = 17;
					}
					break;
				}
				case 47:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_078d;
				case 5:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_06dd;
				case 46:
					value.initialAlpha = num5;
					goto IL_0764;
				case 36:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					color = default;
					num5 = 1913848805;
					num3 = 1913848805;
					num2 = 1913848805;
					num4 = 1913848805;
					goto IL_07d2;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_05b0;
				case 27:
					return;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_GhostEffect)), ((b2)), ((b)));
					goto IL_03d1;
				case 52:
					value.duration = num4;
					goto IL_03d1;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&color)));
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_05b0;
				case 2:
					value.ghostColor = color;
					goto IL_03dd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num6 = (MemoryPackSerializer.release ? 6 : 6);
						num = 37;
					}
					else
					{
						num = 20;
					}
					break;
				case 44:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0764;
				case 42:
					value = new AT_GhostEffect();
					num = (MemoryPackSerializer.release ? 47 : 21);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					_ = 6;
					goto IL_05b0;
				case 43:
					value.intervalTime = num2;
					goto IL_0697;
				case 37:
					b2 = (byte)num6;
					num = ((b == b2) ? 48 : 38);
					break;
				case 7:
					isUserDisabled = value._isUserDisabled;
					color = value.ghostColor;
					num5 = value.initialAlpha;
					num3 = value.survivalTime;
					num2 = value.intervalTime;
					num4 = value.duration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&color)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					goto IL_0193;
				case 38:
					num = ((b > b2) ? 12 : 10);
					break;
				case 4:
					value.ghostColor = color;
					goto IL_06dd;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_05b0;
				case 50:
					value._isUserDisabled = isUserDisabled;
					value.ghostColor = color;
					value.initialAlpha = num5;
					value.survivalTime = num3;
					value.intervalTime = num2;
					value.duration = num4;
					goto IL_03d1;
				case 9:
					value.initialAlpha = num5;
					goto IL_052b;
				case 15:
					isUserDisabled = value._isUserDisabled;
					color = value.ghostColor;
					num5 = value.initialAlpha;
					num3 = value.survivalTime;
					num2 = value.intervalTime;
					num4 = value.duration;
					goto IL_07d2;
				case 22:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03d1;
				case 32:
					if (value != null)
					{
						goto IL_0193;
					}
					goto IL_0819;
				case 29:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_03d1;
				case 45:
					value.survivalTime = num3;
					goto IL_0230;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0230;
				case 34:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_03dd;
				case 20:
					value = null;
					goto IL_03d1;
				case 40:
					value.survivalTime = num3;
					goto IL_05a4;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&color)));
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_05b0;
				case 6:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_052b;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_05b0;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_068b;
				case 21:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_068b;
				case 0:
					value.duration = num4;
					goto IL_03d1;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 6)
					{
					}
					goto IL_05b0;
				case 48:
					num = ((value != null) ? 7 : 28);
					break;
				case 10:
					num = ((value == null) ? 36 : 15);
					break;
				case 1:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_036a;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_05b0;
				case 19:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_05a4;
				case 25:
					value.intervalTime = num2;
					goto IL_036a;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_GhostEffect)).OnAfterDeserialize();
						return;
					}
					IL_0819:
					num = 42;
					break;
					IL_036a:
					num = 29;
					break;
					IL_03dd:
					num = 6;
					break;
					IL_068b:
					num = 5;
					break;
					IL_03d1:
					num = 51;
					break;
					IL_078d:
					num = 34;
					break;
					IL_05a4:
					num = 26;
					break;
					IL_07d2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 30 : 3);
						break;
					}
					goto IL_05b0;
					IL_0230:
					num = 1;
					break;
					IL_05b0:
					num = 32;
					break;
					IL_052b:
					num = 35;
					break;
					IL_0697:
					num = 22;
					break;
					IL_0764:
					num = 19;
					break;
					IL_0193:
					num = 50;
					break;
					IL_06dd:
					num = 44;
					break;
				}
			}
		}
	}
}
