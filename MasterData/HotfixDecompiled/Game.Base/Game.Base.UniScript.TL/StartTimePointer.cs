namespace Game.Base.UniScript.TL
{
	public struct StartTimePointer : IDirectableTimePointer
	{
		private FP lastTargetStartTime;

		public bool triggered { get; set; }

		public IDirectable target { get; private set; }

		unsafe FP IDirectableTimePointer.time => ((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).startTime;

		public int priority => 2;

		public unsafe StartTimePointer(IDirectable target)
		{
			((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target = (IDirectable)(target);
			((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered = (((byte)(0))) != 0;
			lastTargetStartTime = ((IDirectable)(target)).startTime;
		}

		unsafe void IDirectableTimePointer.TriggerForward(FP currentTime, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00e1;
			IL_00e1:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((currentTime) >= (((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).startTime))
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered = (((byte)(1))) != 0;
					((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).Enter();
					return;
				case 1:
					if (!((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			int num2 = 463456820;
			long serializedValue = currentTime._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))));
			goto IL_00e1;
		}

		unsafe void IDirectableTimePointer.TriggerBackward(FP currentTime, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_013c;
			IL_013c:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					if (!(currentTime) < (((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).startTime))
					{
						num = 1;
						continue;
					}
					goto IL_011b;
				case 1:
					if ((currentTime) <= ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						goto IL_011b;
					}
					return;
				case 4:
					{
						((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered = (((byte)(0))) != 0;
						((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).Update(((FP)(0)), (((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).ToLocalTime((previousTime))));
						((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).Exit();
						return;
					}
					IL_011b:
					num = 3;
					continue;
				}
				break;
			}
			int num2 = 520938192;
			long serializedValue = currentTime._serializedValue;
			int num3 = (int)ExprUtility.Xor((serializedValue), (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_013c;
		}

		unsafe void IDirectableTimePointer.Update(FP currentTime, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_025d;
			IL_025d:
			num = 3;
			goto IL_000b;
			IL_000b:
			FP fP = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if ((currentTime) > ((FP)(0)))
					{
						num = 4;
						continue;
					}
					return;
				case 6:
				{
					FP fP3 = (((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).startTime) - (lastTargetStartTime);
					fP = ((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).ToLocalTime((currentTime));
					fP2 = ((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).ToLocalTime(((previousTime) + (fP3)));
					((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).TimeUpdate((fP), (fP2));
					if (!((IDirector)(((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).root)).lockFrame)
					{
						num = 8;
						continue;
					}
					goto IL_0046;
				}
				case 0:
					if ((currentTime) < (((IDirector)(((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).root)).length))
					{
						num = 6;
						continue;
					}
					goto IL_0117;
				case 4:
					((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).RootUpdated((currentTime), (previousTime));
					return;
				case 2:
					if ((currentTime) < (((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).endTime))
					{
						num = 5;
						continue;
					}
					goto IL_0117;
				case 7:
					lastTargetStartTime = ((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).startTime;
					goto IL_0117;
				case 3:
					if ((currentTime) >= (((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).startTime))
					{
						num = 2;
						continue;
					}
					goto IL_0117;
				case 5:
					if ((currentTime) >= ((FP)(0)))
					{
						num = 0;
						continue;
					}
					goto IL_0117;
				case 8:
					{
						((IDirectable)(((StartTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).Update((fP), (fP2));
						goto IL_0046;
					}
					IL_0117:
					num = 9;
					continue;
					IL_0046:
					num = 7;
					continue;
				}
				break;
			}
			int num2 = 0x43F2E1E7 ^ 1087848003;
			long serializedValue = currentTime._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_025d;
		}
	}
}
