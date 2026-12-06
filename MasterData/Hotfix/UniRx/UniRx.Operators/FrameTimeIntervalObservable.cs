using System;
using UnityEngine;

namespace UniRx.Operators;

internal class FrameTimeIntervalObservable<T> : OperatorObservableBase<TimeInterval<T>>
{
	private class FrameTimeInterval : OperatorObserverBase<T, TimeInterval<T>>
	{
		private readonly FrameTimeIntervalObservable<T> parent;

		private float lastTime;

		public FrameTimeInterval(FrameTimeIntervalObservable<T> parent, IObserver<TimeInterval<T>> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			lastTime = (parent.ignoreTimeScale ? Time.unscaledTime : Time.time);
		}

		public override void OnNext(T value)
		{
			float num = (parent.ignoreTimeScale ? Time.unscaledTime : Time.time);
			float num2 = num - lastTime;
			lastTime = num;
			observer.OnNext(new TimeInterval<T>(value, TimeSpan.FromSeconds(num2)));
		}

		public unsafe override void OnError(Exception error)
		{
			//IL_0005: Invalid comparison between Unknown and I4
			try
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ != checked((ushort)(*unchecked((int*)(nint)/*Error near IL_0002: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000c: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000e: Unknown opcode: 0xE8*/;
			}
			finally
			{
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Unknown opcode: 0xB2*/;
			}
		}

		public override void OnCompleted()
		{
			try
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x24*/;
			}
			finally
			{
				if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0011: Unknown opcode: 0xBE*/;
			}
		}
	}

	private readonly IObservable<T> source;

	private readonly bool ignoreTimeScale;

	public FrameTimeIntervalObservable(IObservable<T> source, bool ignoreTimeScale)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.ignoreTimeScale = ignoreTimeScale;
	}

	protected override IDisposable SubscribeCore(IObserver<TimeInterval<T>> observer, IDisposable cancel)
	{
		return source.Subscribe(new FrameTimeInterval(this, observer, cancel));
	}
}
