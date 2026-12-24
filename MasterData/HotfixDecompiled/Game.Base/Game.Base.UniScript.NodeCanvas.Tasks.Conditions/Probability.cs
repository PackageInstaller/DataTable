namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Return true or false based on the probability settings. The chance is rolled for once whenever the condition is enabled.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Probability : ConditionTask, IMemoryPackable<Probability>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ProbabilityFormatter : MemoryPackFormatter<Probability>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Probability value)
			{
				Probability.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Probability value)
			{
				Probability.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Probability?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public BBParameter<FP> probability = (BBParameter<FP>)((FP)(1671585825));

		public BBParameter<FP> maxValue = (BBParameter<FP>)((FP)(1));

		private bool success;

		protected override string info => ZString.Concat((((((BBParameter<FP>)(probability)).value) / (((BBParameter<FP>)(maxValue)).value)) * ((FP)(100))), (string)("%"));

		protected override void OnEnable()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Probability probability = default;
			while (true)
			{
				Probability probability2;
				int num3;
				switch (num)
				{
				case 0:
				{
					probability2 = this;
					TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(this)).ownerSystem)).engine)).random;
					FP fP = (FP)(1913848805);
					FP fP2 = ((BBParameter<FP>)(maxValue)).value;
					TraceRt.Rand((512917262));
					num3 = (((FP)(((TSRandom)(tSRandom)).Range((fP), (fP2)))) <= (((BBParameter<FP>)(this.probability)).value) ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						probability = probability2;
						num = 3;
						continue;
					}
					goto IL_010b;
				}
				case 3:
					probability2 = probability;
					num3 = TraceRt.WI((num2), (15667638));
					goto IL_010b;
				case 1:
					{
						probability.success = (byte)num2 != 0;
						return;
					}
					IL_010b:
					num2 = num3;
					probability = probability2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((827347551), (-588674492))));
			goto IL_0020;
		}

		protected override bool OnCheck()
		{
			return success;
		}

		static Probability()
		{
			Probability.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_29_default;
			__obf_state_29_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Probability[]>())
				{
					goto __obf_state_29_3;
				}
				return;
			__obf_state_29_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Probability>())
				{
					goto __obf_state_29_1;
				}
				goto IL_0026;
			__obf_state_29_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Probability[]>)(new ArrayFormatter<Probability>()));
				return;
			__obf_state_29_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Probability>)(new ProbabilityFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_29_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Probability? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Probability? value)
		{
			int num = 2;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			Probability probability = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					num = ((value != null) ? 7 : 27);
					break;
				case 28:
					b2 = (byte)num2;
					num = ((b == b2) ? 21 : 17);
					break;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_03f5;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c5;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Probability)), ((b2)), ((b)));
					goto IL_01f3;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_03f5;
				case 26:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_01f3;
				case 23:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_03c5;
				case 13:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_01f3;
				case 18:
					return;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_03f5;
				case 19:
					value = null;
					goto IL_01f3;
				case 1:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0313;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_03f5;
				case 24:
					value.Invert = invert;
					goto IL_01f3;
				case 16:
					value.Invert = invert;
					goto IL_01f3;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_032a;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_0142;
				case 9:
				{
					Probability? obj = value;
					if (obj == null)
					{
						probability = obj;
						num = 18;
					}
					else
					{
						probability = obj;
						num = 5;
					}
					break;
				}
				case 10:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_032a;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 28;
					}
					else
					{
						num = 19;
					}
					break;
				case 17:
					num = ((b > b2) ? 8 : 22);
					break;
				case 7:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_00ab;
				case 15:
					if (value != null)
					{
						goto IL_00ab;
					}
					goto IL_0142;
				case 12:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					goto IL_0313;
				case 22:
					num = ((value != null) ? 1 : 12);
					break;
				case 6:
					value = new Probability();
					num = ((!MemoryPackSerializer.release) ? 23 : 10);
					break;
				case 20:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01f3;
				case 5:
					{
						((Task)(probability)).OnAfterDeserialize();
						return;
					}
					IL_0313:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 0);
						break;
					}
					goto IL_03f5;
					IL_03c5:
					num = 20;
					break;
					IL_00ab:
					num = 13;
					break;
					IL_03f5:
					num = 15;
					break;
					IL_01f3:
					num = 9;
					break;
					IL_0142:
					num = 6;
					break;
					IL_032a:
					num = 26;
					break;
				}
			}
		}
	}
}
