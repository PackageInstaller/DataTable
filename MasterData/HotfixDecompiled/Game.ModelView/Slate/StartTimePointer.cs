namespace Slate
{
	public struct StartTimePointer : IDirectableTimePointer
	{
		private bool triggered;

		private float lastTargetStartTime;

		private IDirector cachedRoot;

		public IDirectable target { get; private set; }

		unsafe float IDirectableTimePointer.time => ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).startTime;

		public unsafe StartTimePointer(IDirectable target)
		{
			((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target = (Slate.IDirectable)(target);
			triggered = false;
			lastTargetStartTime = ((Slate.IDirectable)(target)).startTime;
			cachedRoot = null;
		}

		private unsafe IDirector GetRoot()
		{
			return cachedRoot ?? (cachedRoot = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).root);
		}

		unsafe void IDirectableTimePointer.TriggerForward(float currentTime, float previousTime)
		{
			float num = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).startTime;
			float num2 = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).endTime;
			if (currentTime >= num && (currentTime < num2 || Mathf.Approximately((num), (num2))) && !triggered)
			{
				triggered = true;
				((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Enter();
				((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Update((((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).ToLocalTime((currentTime))), (0f));
			}
		}

		unsafe void IDirectableTimePointer.Update(float currentTime, float previousTime)
		{
			float num = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).startTime;
			if (currentTime >= num && currentTime < ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).endTime && currentTime > 0f && currentTime < ((Slate.IDirector)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->GetRoot())).length)
			{
				float num2 = num - lastTargetStartTime;
				float num3 = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).ToLocalTime((currentTime));
				float num4 = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).ToLocalTime((previousTime + num2));
				((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Update((num3), (num4));
				lastTargetStartTime = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).startTime;
			}
			if (currentTime > 0f)
			{
				((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).RootUpdated((currentTime), (previousTime));
			}
		}

		unsafe void IDirectableTimePointer.TriggerBackward(float currentTime, float previousTime)
		{
			Cutscene obj = ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).root as Cutscene;
			float num = (((object)obj != null) ? ((Cutscene)(obj)).playTimeMin : 0f);
			if ((currentTime < ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).startTime || (double)Mathf.Abs((currentTime - num)) <= 1E-06) && triggered)
			{
				triggered = false;
				((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Update((0f), (((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).ToLocalTime((previousTime))));
				((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).Reverse();
			}
		}

		unsafe void IDirectableTimePointer.Reset()
		{
			triggered = false;
			lastTargetStartTime = ((((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target != null) ? ((Slate.IDirectable)(((Slate.StartTimePointer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->target)).startTime : 0f);
		}
	}
}
