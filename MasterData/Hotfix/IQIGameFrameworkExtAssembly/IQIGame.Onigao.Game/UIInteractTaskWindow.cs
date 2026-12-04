using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public abstract class UIInteractTaskWindow<TInteractResultValue> : UIBaseWindow
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitOperation_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UIInteractResult<TInteractResultValue>> _003C_003Et__builder;

		public UIInteractTaskWindow<TInteractResultValue> _003C_003E4__this;

		private UniTask<UIInteractResult<TInteractResultValue>>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIInteractTaskWindow<TInteractResultValue> uIInteractTaskWindow = _003C_003E4__this;
			UIInteractResult<TInteractResultValue> result;
			try
			{
				UIInteractResult<TInteractResultValue> uIInteractResult = default;
				if (num != 0)
				{
					uIInteractTaskWindow._completeTaskSource = AutoResetUniTaskCompletionSource<UIInteractResult<TInteractResultValue>>.Create();
					uIInteractResult = default;
				}
				try
				{
					UniTask<UIInteractResult<TInteractResultValue>>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uIInteractTaskWindow._completeTaskSource.Task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					uIInteractResult = awaiter.GetResult();
					uIInteractTaskWindow.OnTaskComplete();
				}
				catch (OperationCanceledException)
				{
					uIInteractResult.type = UIInteractResultType.BreakCancel;
					uIInteractResult.value = default;
				}
				catch (Exception e)
				{
					uIInteractResult.type = UIInteractResultType.BreakCancel;
					uIInteractResult.value = default;
					LogGame.LogException(e);
				}
				result = uIInteractResult;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected AutoResetUniTaskCompletionSource<UIInteractResult<TInteractResultValue>> _completeTaskSource;

	[AsyncStateMachine(typeof(UIInteractTaskWindow<>._003CAwaitOperation_003Ed__1))]
	public virtual UniTask<UIInteractResult<TInteractResultValue>> AwaitOperation()
	{
		_003CAwaitOperation_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UIInteractResult<TInteractResultValue>>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected virtual void OnTaskComplete()
	{
		Close();
	}

	protected void CallTaskComplete(bool isOK, TInteractResultValue value, bool muteErr = false)
	{
		if (_completeTaskSource != null)
		{
			AutoResetUniTaskCompletionSource<UIInteractResult<TInteractResultValue>> completeTaskSource = _completeTaskSource;
			_completeTaskSource = null;
			completeTaskSource.TrySetResult(new UIInteractResult<TInteractResultValue>
			{
				type = (isOK ? UIInteractResultType.Success : UIInteractResultType.Fail),
				value = value
			});
		}
		else
		{
			if (!muteErr)
			{
				LogGame.LogError("_completeTaskSource is null，该UI可能没有在打开后立即调用AwaitOperation");
			}
			OnTaskComplete();
		}
	}

	protected virtual void BreakCancel()
	{
		if (_completeTaskSource != null)
		{
			AutoResetUniTaskCompletionSource<UIInteractResult<TInteractResultValue>> completeTaskSource = _completeTaskSource;
			_completeTaskSource = null;
			completeTaskSource.TrySetCanceled();
		}
	}

	protected override void InnerOnHide()
	{
		BreakCancel();
		base.InnerOnHide();
	}
}
