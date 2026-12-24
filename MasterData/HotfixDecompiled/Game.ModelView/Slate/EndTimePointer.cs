namespace Slate
{
	public struct EndTimePointer : IDirectableTimePointer
	{
		private bool triggered;

		public IDirectable target { get; private set; }

		unsafe float IDirectableTimePointer.time => ((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).endTime;

		public unsafe EndTimePointer(IDirectable target)
		{
			((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target = (Slate.IDirectable)(target);
			triggered = false;
		}

		unsafe void IDirectableTimePointer.TriggerForward(float currentTime, float previousTime)
		{
			if (currentTime >= ((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).endTime && !triggered)
			{
				triggered = true;
				((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Update((((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).GetLength()), (((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).ToLocalTime((previousTime))));
				((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Exit();
			}
		}

		void IDirectableTimePointer.Update(float currentTime, float previousTime)
		{
			throw new NotImplementedException();
		}

		unsafe void IDirectableTimePointer.TriggerBackward(float currentTime, float previousTime)
		{
			if (currentTime < ((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).endTime && triggered)
			{
				triggered = false;
				((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).ReverseEnter();
				((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Update((((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).ToLocalTime((currentTime))), (((Slate.IDirectable)(((Slate.EndTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).GetLength()));
			}
		}

		void IDirectableTimePointer.Reset()
		{
			triggered = false;
		}
	}
}
