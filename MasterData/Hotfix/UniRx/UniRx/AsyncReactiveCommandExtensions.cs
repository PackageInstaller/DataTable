using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UniRx.InternalUtil;
using UnityEngine.UI;

namespace UniRx;

public static class AsyncReactiveCommandExtensions
{
	private static readonly Action<object> Callback = CancelCallback;

	public static AsyncReactiveCommand ToAsyncReactiveCommand(this IReactiveProperty<bool> sharedCanExecuteSource)
	{
		return new AsyncReactiveCommand(sharedCanExecuteSource);
	}

	public static AsyncReactiveCommand<T> ToAsyncReactiveCommand<T>(this IReactiveProperty<bool> sharedCanExecuteSource)
	{
		return new AsyncReactiveCommand<T>(sharedCanExecuteSource);
	}

	private static void CancelCallback(object state)
	{
		Tuple<ICancellableTaskCompletionSource, IDisposable> tuple = (Tuple<ICancellableTaskCompletionSource, IDisposable>)state;
		tuple.Item2.Dispose();
		tuple.Item1.TrySetCanceled();
	}

	public static Task<T> WaitUntilExecuteAsync<T>(this IAsyncReactiveCommand<T> source, CancellationToken cancellationToken = default(CancellationToken))
	{
		CancellableTaskCompletionSource<T> tcs = new CancellableTaskCompletionSource<T>();
		IDisposable item = source.Subscribe((T x) =>
		{
			tcs.TrySetResult(x);
			return Observable.ReturnUnit();
		});
		cancellationToken.Register(Callback, Tuple.Create(tcs, item), useSynchronizationContext: false);
		return tcs.Task;
	}

	public static TaskAwaiter<T> GetAwaiter<T>(this IAsyncReactiveCommand<T> command)
	{
		return command.WaitUntilExecuteAsync(CancellationToken.None).GetAwaiter();
	}

	public static IDisposable BindTo(this IAsyncReactiveCommand<Unit> command, Button button)
	{
		IDisposable disposable = command.CanExecute.SubscribeToInteractable(button);
		IDisposable disposable2 = button.OnClickAsObservable().SubscribeWithState(command, (Unit x, IAsyncReactiveCommand<Unit> c) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((short)unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
		return StableCompositeDisposable.Create(disposable, disposable2);
	}

	public static IDisposable BindToOnClick(this IAsyncReactiveCommand<Unit> command, Button button, Func<Unit, IObservable<Unit>> asyncOnClick)
	{
		IDisposable disposable = command.CanExecute.SubscribeToInteractable(button);
		IDisposable disposable2 = button.OnClickAsObservable().SubscribeWithState(command, (Unit x, IAsyncReactiveCommand<Unit> c) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((short)unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
		IDisposable disposable3 = command.Subscribe(asyncOnClick);
		return StableCompositeDisposable.Create(disposable, disposable2, disposable3);
	}

	public static IDisposable BindToOnClick(this Button button, Func<Unit, IObservable<Unit>> asyncOnClick)
	{
		return new AsyncReactiveCommand().BindToOnClick(button, asyncOnClick);
	}

	public static IDisposable BindToOnClick(this Button button, IReactiveProperty<bool> sharedCanExecuteSource, Func<Unit, IObservable<Unit>> asyncOnClick)
	{
		return sharedCanExecuteSource.ToAsyncReactiveCommand().BindToOnClick(button, asyncOnClick);
	}
}
