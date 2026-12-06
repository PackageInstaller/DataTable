using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UniRx.InternalUtil;

namespace UniRx;

public class ObservableYieldInstruction<T> : IEnumerator<T>, IEnumerator, IDisposable, ICustomYieldInstructionErrorHandler
{
	private class ToYieldInstruction : IObserver<T>
	{
		private readonly ObservableYieldInstruction<T> parent;

		public ToYieldInstruction(ObservableYieldInstruction<T> parent)
		{
			this.parent = parent;
		}

		public void OnNext(T value)
		{
			parent.current = value;
		}

		public void OnError(Exception error)
		{
			parent.moveNext = false;
			parent.error = error;
		}

		public void OnCompleted()
		{
			parent.moveNext = false;
			parent.hasResult = true;
			parent.result = parent.current;
		}
	}

	private readonly IDisposable subscription;

	private readonly CancellationToken cancel;

	private bool reThrowOnError;

	private T current;

	private T result;

	private bool moveNext;

	private bool hasResult;

	private Exception error;

	public bool HasError => error != null;

	public bool HasResult => hasResult;

	public bool IsCanceled
	{
		get
		{
			if (hasResult)
			{
				return false;
			}
			if (error != null)
			{
				return false;
			}
			return cancel.IsCancellationRequested;
		}
	}

	public bool IsDone
	{
		get
		{
			if (!HasResult && !HasError)
			{
				return cancel.IsCancellationRequested;
			}
			return true;
		}
	}

	public T Result => result;

	T IEnumerator<T>.Current => current;

	object IEnumerator.Current => current;

	public Exception Error => error;

	bool ICustomYieldInstructionErrorHandler.IsReThrowOnError => reThrowOnError;

	public ObservableYieldInstruction(IObservable<T> source, bool reThrowOnError, CancellationToken cancel)
	{
		moveNext = true;
		this.reThrowOnError = reThrowOnError;
		this.cancel = cancel;
		try
		{
			subscription = source.Subscribe(new ToYieldInstruction(this));
		}
		catch
		{
			moveNext = false;
			throw;
		}
	}

	bool IEnumerator.MoveNext()
	{
		if (!moveNext)
		{
			if (reThrowOnError && HasError)
			{
				Error.Throw();
			}
			return false;
		}
		if (cancel.IsCancellationRequested)
		{
			subscription.Dispose();
			return false;
		}
		return true;
	}

	void ICustomYieldInstructionErrorHandler.ForceDisableRethrowOnError()
	{
		reThrowOnError = false;
	}

	void ICustomYieldInstructionErrorHandler.ForceEnableRethrowOnError()
	{
		reThrowOnError = true;
	}

	public void Dispose()
	{
		subscription.Dispose();
	}

	void IEnumerator.Reset()
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
