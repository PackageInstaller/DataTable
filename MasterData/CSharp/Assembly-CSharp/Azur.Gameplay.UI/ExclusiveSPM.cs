using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Gameplay.Manager.UIManager;

namespace Azur.Gameplay.UI;

public sealed class ExclusiveSPM : ScriptablePageMode
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpen_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ExclusiveSPM _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ExclusiveSPM exclusiveSPM = _003C_003E4__this;
			bool result2;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fc;
					}
					exclusiveSPM.OpenWithCutInAsync(exclusiveSPM.config);
					awaiter = exclusiveSPM.WaitCreated().GetAwaiter();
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
				bool result = awaiter.GetResult();
				if (result)
				{
					exclusiveSPM.HideOther();
					exclusiveSPM.group.RefreshSortingOrder();
					exclusiveSPM.RefreshBlurBackground();
					awaiter = exclusiveSPM.WaitTransitionOpen().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00fc;
				}
				UIManager.Close("pageCommonCutIn");
				goto IL_011e;
				IL_011e:
				result2 = result;
				goto end_IL_000e;
				IL_00fc:
				result = awaiter.GetResult();
				exclusiveSPM.group.OnTopUIChange();
				goto IL_011e;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ExclusiveSPM _003C_003E4__this;

		public UIOptions options;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ExclusiveSPM exclusiveSPM = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				switch (num)
				{
				default:
					awaiter = exclusiveSPM.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0073;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ed;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017d;
				case 3:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_017d:
					result = awaiter.GetResult();
					goto end_IL_000e;
					IL_0073:
					awaiter.GetResult();
					exclusiveSPM.SetOptions(options);
					if (exclusiveSPM.status == EUIStatus.None)
					{
						awaiter = exclusiveSPM.StartWait(exclusiveSPM.Open()).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00ed;
					}
					if (exclusiveSPM.status == EUIStatus.Hide)
					{
						exclusiveSPM.HideOther();
						exclusiveSPM.group.RefreshSortingOrder();
						exclusiveSPM.RefreshPagePanel();
						awaiter = exclusiveSPM.StartWait(exclusiveSPM.WaitShow(isTransition: true, topStateChange: true)).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_017d;
					}
					exclusiveSPM.group.RefreshSortingOrder();
					exclusiveSPM.RefreshPagePanel();
					exclusiveSPM.RefreshBlurBackground();
					awaiter = exclusiveSPM.StartWait(exclusiveSPM.WaitPlayOpenTransition()).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
					IL_00ed:
					result = awaiter.GetResult();
					goto end_IL_000e;
				}
				result = awaiter.GetResult();
				end_IL_000e:;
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

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__0))]
	public override UniTask<bool> OpenAsync(UIOptions options)
	{
		_003COpenAsync_003Ed__0 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.options = options;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public override UniTask CloseAsync(bool isTransition, bool isDestroy, bool isBackTo = false)
	{
		return base.CloseAsync(isTransition, isDestroy, isBackTo);
	}

	[AsyncStateMachine(typeof(_003COpen_003Ed__2))]
	private UniTask<bool> Open()
	{
		_003COpen_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void HideOther()
	{
		if (group.preTop != null)
		{
			group.TransitionShowOrHideAll(showOrHide: false, this, 1, this, !CheckHasCutIn());
		}
	}

	private bool CheckHasCutIn()
	{
		if (config.name == "pageCommonCutIn")
		{
			return false;
		}
		if (config.name == "pageShortcutGuidePc")
		{
			return false;
		}
		if (config.name == UIPageName.pageMainCity)
		{
			return false;
		}
		return config.cutinType > 0;
	}
}
