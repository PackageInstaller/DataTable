namespace Game.Base.UniScript.TL
{
	public struct EndTimePointer : IDirectableTimePointer
	{
		public bool triggered { get; set; }

		public IDirectable target { get; private set; }

		unsafe FP IDirectableTimePointer.time => ((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).endTime;

		public int priority => 1;

		public unsafe EndTimePointer(IDirectable target)
		{
			((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target = (IDirectable)(target);
			((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered = (((byte)(0))) != 0;
		}

		unsafe void IDirectableTimePointer.TriggerForward(FP currentTime, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0104;
			IL_0104:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).TimeUpdate((((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).GetLength()), (((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).ToLocalTime((previousTime))));
					((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).Update((((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).GetLength()), (((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).ToLocalTime((previousTime))));
					((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).Exit();
					return;
				case 1:
					if ((currentTime) >= (((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).endTime))
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			int num2 = 286560073;
			long serializedValue = currentTime._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0104;
		}

		unsafe void IDirectableTimePointer.TriggerBackward(FP currentTime, FP previousTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_005b;
			IL_005b:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((currentTime) <= (((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).endTime))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered = (((byte)(0))) != 0;
					((IDirectable)(((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->target)).ReverseEnter();
					return;
				case 1:
					if (((EndTimePointer*)((nint)Unsafe.AsPointer(ref this)))->triggered)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			int num2 = 14168823;
			long serializedValue = currentTime._serializedValue;
			int num3 = (int)ExprUtility.Xor((serializedValue), (serializedValue >> 32));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_005b;
		}

		void IDirectableTimePointer.Update(FP currentTime, FP previousTime)
		{
			throw new NotImplementedException();
		}
	}
}
