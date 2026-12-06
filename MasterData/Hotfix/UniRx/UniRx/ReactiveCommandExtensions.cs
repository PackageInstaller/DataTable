using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UniRx.InternalUtil;
using UnityEngine.UI;

namespace UniRx;

public static class ReactiveCommandExtensions
{
	private static readonly Action<object> Callback = CancelCallback;

	public static ReactiveCommand ToReactiveCommand(this IObservable<bool> canExecuteSource, bool initialValue = true)
	{
		return new ReactiveCommand(canExecuteSource, initialValue);
	}

	public static ReactiveCommand<T> ToReactiveCommand<T>(this IObservable<bool> canExecuteSource, bool initialValue = true)
	{
		return new ReactiveCommand<T>(canExecuteSource, initialValue);
	}

	private static void CancelCallback(object state)
	{
		Tuple<ICancellableTaskCompletionSource, IDisposable> tuple = (Tuple<ICancellableTaskCompletionSource, IDisposable>)state;
		tuple.Item2.Dispose();
		tuple.Item1.TrySetCanceled();
	}

	public static Task<T> WaitUntilExecuteAsync<T>(this IReactiveCommand<T> source, CancellationToken cancellationToken = default(CancellationToken))
	{
		CancellableTaskCompletionSource<T> tcs = new CancellableTaskCompletionSource<T>();
		SingleAssignmentDisposable disposable = new SingleAssignmentDisposable();
		disposable.Disposable = source.Subscribe((T x) =>
		{
			disposable.Dispose();
			tcs.TrySetResult(x);
		}, (Exception ex) =>
		{
			tcs.TrySetException(ex);
		}, () =>
		{
			tcs.TrySetCanceled();
		});
		cancellationToken.Register(Callback, Tuple.Create(tcs, disposable.Disposable), useSynchronizationContext: false);
		return tcs.Task;
	}

	public static TaskAwaiter<T> GetAwaiter<T>(this IReactiveCommand<T> command)
	{
		return command.WaitUntilExecuteAsync(CancellationToken.None).GetAwaiter();
	}

	public unsafe static IDisposable BindTo(this IReactiveCommand<Unit> command, Button button)
	{
		IDisposable disposable = command.CanExecute.SubscribeToInteractable(button);
		IDisposable disposable2 = button.OnClickAsObservable().SubscribeWithState(command, (Unit x, IReactiveCommand<Unit> c) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)(nint)(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/))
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

	public unsafe static IDisposable BindToOnClick(this IReactiveCommand<Unit> command, Button button, Action<Unit> onClick)
	{
		IDisposable disposable = command.CanExecute.SubscribeToInteractable(button);
		IDisposable disposable2 = button.OnClickAsObservable().SubscribeWithState(command, (Unit x, IReactiveCommand<Unit> c) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)(nint)(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/))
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
		IDisposable disposable3 = command.Subscribe(onClick);
		return StableCompositeDisposable.Create(disposable, disposable2, disposable3);
	}

	public static IDisposable BindToButtonOnClick(this IObservable<bool> canExecuteSource, Button button, Action<Unit> onClick, bool initialValue = true)
	{
		return canExecuteSource.ToReactiveCommand(initialValue).BindToOnClick(button, onClick);
	}
}
