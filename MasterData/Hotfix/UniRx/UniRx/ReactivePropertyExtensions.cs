using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UniRx.InternalUtil;

namespace UniRx;

public static class ReactivePropertyExtensions
{
	private static readonly Action<object> Callback = CancelCallback;

	public static IReadOnlyReactiveProperty<T> ToReactiveProperty<T>(this IObservable<T> source)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEA*/;
	}

	public static IReadOnlyReactiveProperty<T> ToReactiveProperty<T>(this IObservable<T> source, T initialValue)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public static ReadOnlyReactiveProperty<T> ToReadOnlyReactiveProperty<T>(this IObservable<T> source)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEA*/;
	}

	private static void CancelCallback(object state)
	{
		Tuple<ICancellableTaskCompletionSource, IDisposable> tuple = (Tuple<ICancellableTaskCompletionSource, IDisposable>)state;
		tuple.Item2.Dispose();
		tuple.Item1.TrySetCanceled();
	}

	public unsafe static Task<T> WaitUntilValueChangedAsync<T>(this IReadOnlyReactiveProperty<T> source, CancellationToken cancellationToken = default(CancellationToken))
	{
		CancellableTaskCompletionSource<T> tcs = new CancellableTaskCompletionSource<T>();
		SingleAssignmentDisposable disposable = new SingleAssignmentDisposable();
		if (source.HasValue)
		{
			bool isFirstValue = true;
			disposable.Disposable = source.Subscribe((T x) =>
			{
				if (isFirstValue)
				{
					isFirstValue = false;
				}
				else
				{
					disposable.Dispose();
					tcs.TrySetResult(x);
				}
			}, (Exception ex) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			});
		}
		else
		{
			disposable.Disposable = source.Subscribe((T x) =>
			{
				disposable.Dispose();
				tcs.TrySetResult(x);
			}, (Exception ex) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			});
		}
		cancellationToken.Register(Callback, Tuple.Create(tcs, disposable.Disposable), useSynchronizationContext: false);
		return tcs.Task;
	}

	public static TaskAwaiter<T> GetAwaiter<T>(this IReadOnlyReactiveProperty<T> source)
	{
		return source.WaitUntilValueChangedAsync(CancellationToken.None).GetAwaiter();
	}

	public static ReadOnlyReactiveProperty<T> ToSequentialReadOnlyReactiveProperty<T>(this IObservable<T> source)
	{
		return new ReadOnlyReactiveProperty<T>(source, distinctUntilChanged: false);
	}

	public static ReadOnlyReactiveProperty<T> ToReadOnlyReactiveProperty<T>(this IObservable<T> source, T initialValue)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public static ReadOnlyReactiveProperty<T> ToSequentialReadOnlyReactiveProperty<T>(this IObservable<T> source, T initialValue)
	{
		return new ReadOnlyReactiveProperty<T>(source, initialValue, distinctUntilChanged: false);
	}

	public static IObservable<T> SkipLatestValueOnSubscribe<T>(this IReadOnlyReactiveProperty<T> source)
	{
		if (!source.HasValue)
		{
			return source;
		}
		return source.Skip(1);
	}

	public static IObservable<bool> CombineLatestValuesAreAllTrue(this IEnumerable<IObservable<bool>> sources)
	{
		return sources.CombineLatest().Select((IList<bool> xs) =>
		{
			foreach (bool x in xs)
			{
				if (!x)
				{
					return false;
				}
			}
			return true;
		});
	}

	public static IObservable<bool> CombineLatestValuesAreAllFalse(this IEnumerable<IObservable<bool>> sources)
	{
		return sources.CombineLatest().Select((IList<bool> xs) =>
		{
			foreach (bool x in xs)
			{
				if (x)
				{
					return false;
				}
			}
			return true;
		});
	}
}
