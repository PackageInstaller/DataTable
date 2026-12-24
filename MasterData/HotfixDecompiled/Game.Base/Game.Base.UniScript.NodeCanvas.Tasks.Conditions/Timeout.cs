namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Will return true after a specific amount of time has passed and false while still counting down", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Timeout : ConditionTask, IMemoryPackable<Timeout>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TimeoutFormatter : MemoryPackFormatter<Timeout>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Timeout value)
			{
				Timeout.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Timeout value)
			{
				Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public BBParameter<FP> timeout = (BBParameter<FP>)((FP)(1908845755));

		private FP startTime;

		private FP elapsedTime => (((ITaskSystem)(((Task)(this)).ownerSystem)).elapsedTime) - (startTime);

		protected unsafe override string info
		{
			get
			{
				FP fP = ((Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout)(this)).elapsedTime;
				return ZString.Format((string)("Timeout {0}/{1}"), (string)(((FP*)((nint)(&fP)))->ToString((string)("0.00"))), (string)(timeout.ToString()));
			}
		}

		protected override void OnEnable()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 0;
			goto IL_0008;
			IL_0008:
			Timeout timeout = default;
			FP fP = default;
			while (true)
			{
				Timeout timeout2;
				FP fP2;
				switch (num)
				{
				case 2:
					timeout2 = timeout;
					fP2 = __TraceHelpers.W_FP((fP), (63966005));
					goto IL_0090;
				case 0:
					timeout2 = this;
					fP2 = ((ITaskSystem)(((Task)(this)).ownerSystem)).elapsedTime;
					if (TraceRt.On)
					{
						fP = fP2;
						timeout = timeout2;
						num = 2;
						continue;
					}
					goto IL_0090;
				case 1:
					{
						timeout.startTime = fP;
						return;
					}
					IL_0090:
					fP = fP2;
					timeout = timeout2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((286088652));
			goto IL_0073;
		}

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (((Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout)(this)).elapsedTime) >= (((BBParameter<FP>)(timeout)).value);
			}
			TraceRt.E0((ExprUtility.Multiply((-2078367481), (1413309563))));
			goto IL_0038;
		}

		static Timeout()
		{
			Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout>)(new TimeoutFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Timeout[]>)(new ArrayFormatter<Timeout>()));
					return;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Timeout? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Timeout? value)
		{
			int num = 27;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			Timeout timeout = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_02af;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_03ce;
				case 24:
					if (value == null)
					{
						goto IL_01d6;
					}
					goto IL_0392;
				case 15:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02af;
				case 19:
					value = null;
					goto IL_02af;
				case 13:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					goto IL_0392;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					goto IL_01d6;
				case 22:
					value.Invert = invert;
					goto IL_02af;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 20;
					}
					else
					{
						num = 19;
					}
					break;
				case 5:
					value.Invert = invert;
					goto IL_02af;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0087;
				case 9:
					num = ((value == null) ? 26 : 13);
					break;
				case 21:
					value = new Timeout();
					num = (MemoryPackSerializer.release ? 17 : 23);
					break;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 9 : 8);
					break;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					_ = 2;
					goto IL_03da;
				case 16:
				{
					Timeout? obj = value;
					if (obj == null)
					{
						timeout = obj;
						num = 10;
					}
					else
					{
						timeout = obj;
						num = 28;
					}
					break;
				}
				case 12:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0218;
				case 10:
					return;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0218;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Timeout)), ((b2)), ((b)));
					goto IL_02af;
				case 23:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0087;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_03ce;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_03da;
				case 8:
					num = ((b <= b2) ? 3 : 14);
					break;
				case 2:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02af;
				case 3:
					num = ((value != null) ? 4 : 12);
					break;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
					}
					goto IL_03da;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_03da;
				case 28:
					{
						((Task)(timeout)).OnAfterDeserialize();
						return;
					}
					IL_02af:
					num = 16;
					break;
					IL_0087:
					num = 2;
					break;
					IL_0392:
					num = 25;
					break;
					IL_0218:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 6);
						break;
					}
					goto IL_03da;
					IL_01d6:
					num = 21;
					break;
					IL_03ce:
					num = 15;
					break;
					IL_03da:
					num = 24;
					break;
				}
			}
		}
	}
}
