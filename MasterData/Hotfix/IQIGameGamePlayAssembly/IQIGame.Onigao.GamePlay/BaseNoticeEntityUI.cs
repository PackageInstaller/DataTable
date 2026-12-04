using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseNoticeEntityUI : UIEntityWindow
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAndAwaitTask_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NoticeResultType> _003C_003Et__builder;

		public BaseNoticeEntityUI _003C_003E4__this;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BaseNoticeEntityUI baseNoticeEntityUI = _003C_003E4__this;
			NoticeResultType result;
			try
			{
				NoticeResultType noticeResultType;
				if (num != 0)
				{
					baseNoticeEntityUI._completeTaskSource = AutoResetUniTaskCompletionSource<NoticeResultType>.Create();
					noticeResultType = NoticeResultType.None;
				}
				try
				{
					UniTask<NoticeResultType>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = baseNoticeEntityUI._completeTaskSource.Task.GetAwaiter();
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
					noticeResultType = awaiter.GetResult();
					baseNoticeEntityUI.OnNoticeComplete();
				}
				catch (OperationCanceledException)
				{
					noticeResultType = NoticeResultType.CancelBySystem;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					noticeResultType = NoticeResultType.Exception;
				}
				result = noticeResultType;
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

	private AutoResetUniTaskCompletionSource<NoticeResultType> _completeTaskSource;

	public abstract UniTask<NoticeResultType> PopWindow(UIBaseData data);

	protected abstract void OnNoticeComplete();

	[AsyncStateMachine(typeof(_003CCreateAndAwaitTask_003Ed__3))]
	protected UniTask<NoticeResultType> CreateAndAwaitTask()
	{
		_003CCreateAndAwaitTask_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<NoticeResultType>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected void CallTaskComplete(NoticeResultType type)
	{
		if (_completeTaskSource != null)
		{
			AutoResetUniTaskCompletionSource<NoticeResultType> completeTaskSource = _completeTaskSource;
			_completeTaskSource = null;
			completeTaskSource.TrySetResult(type);
		}
		else
		{
			OnNoticeComplete();
		}
	}

	protected override void OnHide()
	{
		if (_completeTaskSource != null)
		{
			AutoResetUniTaskCompletionSource<NoticeResultType> completeTaskSource = _completeTaskSource;
			_completeTaskSource = null;
			completeTaskSource.TrySetCanceled();
		}
	}
}
