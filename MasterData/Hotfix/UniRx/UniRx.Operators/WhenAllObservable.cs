using System;
using System.Collections.Generic;

namespace UniRx.Operators;

internal class WhenAllObservable<T> : OperatorObservableBase<T[]>
{
	private class WhenAll : OperatorObserverBase<T[], T[]>
	{
		private class WhenAllCollectionObserver : IObserver<T>
		{
			private readonly WhenAll parent;

			private readonly int index;

			private bool isCompleted;

			public WhenAllCollectionObserver(WhenAll parent, int index)
			{
				this.parent = parent;
				this.index = index;
			}

			public void OnNext(T value)
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						parent.values[index] = value;
					}
				}
			}

			public void OnError(Exception error)
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						parent.OnError(error);
					}
				}
			}

			public void OnCompleted()
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						isCompleted = true;
						parent.completedCount++;
						if (parent.completedCount == parent.length)
						{
							parent.OnNext(parent.values);
							parent.OnCompleted();
						}
					}
				}
			}
		}

		private readonly IObservable<T>[] sources;

		private readonly object gate = new object();

		private int completedCount;

		private int length;

		private T[] values;

		public WhenAll(IObservable<T>[] sources, IObserver<T[]> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.sources = sources;
		}

		public IDisposable Run()
		{
			length = sources.Length;
			if (length == 0)
			{
				OnNext(new T[0]);
				try
				{
					observer.OnCompleted();
				}
				finally
				{
					Dispose();
				}
				return Disposable.Empty;
			}
			completedCount = 0;
			values = new T[length];
			IDisposable[] array = new IDisposable[length];
			for (int i = 0; i < length; i++)
			{
				IObservable<T> observable = sources[i];
				WhenAllCollectionObserver whenAllCollectionObserver = new WhenAllCollectionObserver(this, i);
				array[i] = observable.Subscribe(whenAllCollectionObserver);
			}
			return StableCompositeDisposable.CreateUnsafe(array);
		}

		public override void OnNext(T[] value)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}

		public unsafe override void OnError(Exception error)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				try
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/+ *unchecked((int*)(nint)/*Error near IL_0002: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((int)/*Error near IL_000c: Stack underflow*/) == 0)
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
					_ = /*Error near IL_0013: Stack underflow*/+ /*Error near IL_0013: Stack underflow*/;
					/*Error near IL_0013: Invalid branch target*/;
				}
			}
		}

		public override void OnCompleted()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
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
				if (/*Error near IL_0017: Stack underflow*/ < checked(/*Error near IL_0012: Stack underflow*/ - /*Error near IL_0012: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	private class WhenAll_ : OperatorObserverBase<T[], T[]>
	{
		private class WhenAllCollectionObserver : IObserver<T>
		{
			private readonly WhenAll_ parent;

			private readonly int index;

			private bool isCompleted;

			public WhenAllCollectionObserver(WhenAll_ parent, int index)
			{
				this.parent = parent;
				this.index = index;
			}

			public void OnNext(T value)
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						parent.values[index] = value;
					}
				}
			}

			public void OnError(Exception error)
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						parent.OnError(error);
					}
				}
			}

			public void OnCompleted()
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						isCompleted = true;
						parent.completedCount++;
						if (parent.completedCount == parent.length)
						{
							parent.OnNext(parent.values);
							parent.OnCompleted();
						}
					}
				}
			}
		}

		private readonly IList<IObservable<T>> sources;

		private readonly object gate = new object();

		private int completedCount;

		private int length;

		private T[] values;

		public WhenAll_(IList<IObservable<T>> sources, IObserver<T[]> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.sources = sources;
		}

		public IDisposable Run()
		{
			length = sources.Count;
			if (length == 0)
			{
				OnNext(new T[0]);
				try
				{
					observer.OnCompleted();
				}
				finally
				{
					Dispose();
				}
				return Disposable.Empty;
			}
			completedCount = 0;
			values = new T[length];
			IDisposable[] array = new IDisposable[length];
			for (int i = 0; i < length; i++)
			{
				IObservable<T> observable = sources.get_Item(i);
				WhenAllCollectionObserver whenAllCollectionObserver = new WhenAllCollectionObserver(this, i);
				array[i] = observable.Subscribe(whenAllCollectionObserver);
			}
			return StableCompositeDisposable.CreateUnsafe(array);
		}

		public override void OnNext(T[] value)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}

		public unsafe override void OnError(Exception error)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				try
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/+ *unchecked((int*)(nint)/*Error near IL_0002: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((int)/*Error near IL_000c: Stack underflow*/) == 0)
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
					_ = /*Error near IL_0013: Stack underflow*/+ /*Error near IL_0013: Stack underflow*/;
					/*Error near IL_0013: Invalid branch target*/;
				}
			}
		}

		public override void OnCompleted()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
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
				if (/*Error near IL_0017: Stack underflow*/ < checked(/*Error near IL_0012: Stack underflow*/ - /*Error near IL_0012: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	private readonly IObservable<T>[] sources;

	private readonly IEnumerable<IObservable<T>> sourcesEnumerable;

	public WhenAllObservable(IObservable<T>[] sources)
		: base(false)
	{
		this.sources = sources;
	}

	public WhenAllObservable(IEnumerable<IObservable<T>> sources)
		: base(false)
	{
		sourcesEnumerable = sources;
	}

	protected override IDisposable SubscribeCore(IObserver<T[]> observer, IDisposable cancel)
	{
		if (sources != null)
		{
			return new WhenAll(sources, observer, cancel).Run();
		}
		IList<IObservable<T>> list = sourcesEnumerable as IList<IObservable<T>>;
		if (list == null)
		{
			list = new List<IObservable<T>>(sourcesEnumerable);
		}
		return new WhenAll_(list, observer, cancel).Run();
	}
}
internal class WhenAllObservable : OperatorObservableBase<Unit>
{
	private class WhenAll : OperatorObserverBase<Unit, Unit>
	{
		private class WhenAllCollectionObserver : IObserver<Unit>
		{
			private readonly WhenAll parent;

			private bool isCompleted;

			public WhenAllCollectionObserver(WhenAll parent)
			{
				this.parent = parent;
			}

			public void OnNext(Unit value)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public void OnError(Exception error)
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						parent.OnError(error);
					}
				}
			}

			public void OnCompleted()
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						isCompleted = true;
						parent.completedCount++;
						if (parent.completedCount == parent.length)
						{
							parent.OnNext(Unit.Default);
							parent.OnCompleted();
						}
					}
				}
			}
		}

		private readonly IObservable<Unit>[] sources;

		private readonly object gate = new object();

		private int completedCount;

		private int length;

		public WhenAll(IObservable<Unit>[] sources, IObserver<Unit> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.sources = sources;
		}

		public IDisposable Run()
		{
			length = sources.Length;
			if (length == 0)
			{
				OnNext(Unit.Default);
				try
				{
					observer.OnCompleted();
				}
				finally
				{
					Dispose();
				}
				return Disposable.Empty;
			}
			completedCount = 0;
			IDisposable[] array = new IDisposable[length];
			for (int i = 0; i < sources.Length; i++)
			{
				IObservable<Unit> observable = sources[i];
				WhenAllCollectionObserver whenAllCollectionObserver = new WhenAllCollectionObserver(this);
				array[i] = observable.Subscribe(whenAllCollectionObserver);
			}
			return StableCompositeDisposable.CreateUnsafe(array);
		}

		public override void OnNext(Unit value)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}

		public override void OnError(Exception error)
		{
			try
			{
				observer.OnError(error);
			}
			finally
			{
				Dispose();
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
				if (!float.IsFinite(/*Error near IL_0012: Stack underflow*/))
				{
					throw new ArithmeticException();
				}
				if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	private class WhenAll_ : OperatorObserverBase<Unit, Unit>
	{
		private class WhenAllCollectionObserver : IObserver<Unit>
		{
			private readonly WhenAll_ parent;

			private bool isCompleted;

			public WhenAllCollectionObserver(WhenAll_ parent)
			{
				this.parent = parent;
			}

			public void OnNext(Unit value)
			{
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}

			public void OnError(Exception error)
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						parent.OnError(error);
					}
				}
			}

			public void OnCompleted()
			{
				lock (parent.gate)
				{
					if (!isCompleted)
					{
						isCompleted = true;
						parent.completedCount++;
						if (parent.completedCount == parent.length)
						{
							parent.OnNext(Unit.Default);
							parent.OnCompleted();
						}
					}
				}
			}
		}

		private readonly IList<IObservable<Unit>> sources;

		private readonly object gate = new object();

		private int completedCount;

		private int length;

		public WhenAll_(IList<IObservable<Unit>> sources, IObserver<Unit> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.sources = sources;
		}

		public IDisposable Run()
		{
			length = sources.Count;
			if (length == 0)
			{
				OnNext(Unit.Default);
				try
				{
					observer.OnCompleted();
				}
				finally
				{
					Dispose();
				}
				return Disposable.Empty;
			}
			completedCount = 0;
			IDisposable[] array = new IDisposable[length];
			for (int i = 0; i < length; i++)
			{
				IObservable<Unit> observable = sources.get_Item(i);
				WhenAllCollectionObserver whenAllCollectionObserver = new WhenAllCollectionObserver(this);
				array[i] = observable.Subscribe(whenAllCollectionObserver);
			}
			return StableCompositeDisposable.CreateUnsafe(array);
		}

		public override void OnNext(Unit value)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}

		public override void OnError(Exception error)
		{
			try
			{
				observer.OnError(error);
			}
			finally
			{
				Dispose();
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
				if (!float.IsFinite(/*Error near IL_0012: Stack underflow*/))
				{
					throw new ArithmeticException();
				}
				if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	private readonly IObservable<Unit>[] sources;

	private readonly IEnumerable<IObservable<Unit>> sourcesEnumerable;

	public WhenAllObservable(IObservable<Unit>[] sources)
		: base(false)
	{
		this.sources = sources;
	}

	public WhenAllObservable(IEnumerable<IObservable<Unit>> sources)
		: base(false)
	{
		sourcesEnumerable = sources;
	}

	protected override IDisposable SubscribeCore(IObserver<Unit> observer, IDisposable cancel)
	{
		if (sources != null)
		{
			return new WhenAll(sources, observer, cancel).Run();
		}
		IList<IObservable<Unit>> list = sourcesEnumerable as IList<IObservable<Unit>>;
		if (list == null)
		{
			list = new List<IObservable<Unit>>(sourcesEnumerable);
		}
		return new WhenAll_(list, observer, cancel).Run();
	}
}
