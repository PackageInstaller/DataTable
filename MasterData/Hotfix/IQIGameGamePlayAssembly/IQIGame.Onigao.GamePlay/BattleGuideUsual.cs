using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class BattleGuideUsual : BattleGuideBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowGuide_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleGuideUsual _003C_003E4__this;

		private UniTask<UnitView>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleGuideUsual battleGuideUsual = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				switch (num)
				{
				default:
				{
					int num2 = battleGuideUsual.curIndex++;
					if (num2 == 1 || num2 == 2)
					{
						break;
					}
					result = false;
					goto end_IL_000e;
				}
				case 0:
				{
					UniTask<UnitView>.Awaiter awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					awaiter2.GetResult();
					awaiter = battleGuideUsual.TriggerGuideWithPause(0, battleGuideUsual.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00d8;
				}
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d8;
				case 2:
				{
					UniTask<UnitView>.Awaiter awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					awaiter2.GetResult();
					awaiter = battleGuideUsual.TriggerGuideWithPause(0, battleGuideUsual.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_016d;
				}
				case 3:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016d;
					}
					IL_00d8:
					awaiter.GetResult();
					break;
					IL_016d:
					awaiter.GetResult();
					break;
				}
				result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForMonsterWeaknessBreak_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UnitView> _003C_003Et__builder;

		public BattleGuideUsual _003C_003E4__this;

		public CancellationToken cancel;

		private UniTask<UnitView>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleGuideUsual CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			UnitView result;
			try
			{
				UniTask<UnitView>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				if (!(Singleton<BattleManager>.Instance.ctrl.queueCtrl.curCmd is BattleCommandView_WeaknessPoint battleCommandView_WeaknessPoint) || battleCommandView_WeaknessPoint.command.point > 0)
				{
					if (CS_0024_003C_003E8__locals7._waitWeaknessBreakTask != null)
					{
						AutoResetUniTaskCompletionSource<UnitView> waitWeaknessBreakTask = CS_0024_003C_003E8__locals7._waitWeaknessBreakTask;
						CS_0024_003C_003E8__locals7._waitWeaknessBreakTask = null;
						waitWeaknessBreakTask?.TrySetCanceled();
					}
					AutoResetUniTaskCompletionSource<UnitView> waitWeaknessBreakTask2 = AutoResetUniTaskCompletionSource<UnitView>.Create();
					CS_0024_003C_003E8__locals7._waitWeaknessBreakTask = waitWeaknessBreakTask2;
					cancel.Register(() =>
					{
						AutoResetUniTaskCompletionSource<UnitView> waitWeaknessBreakTask3 = CS_0024_003C_003E8__locals7._waitWeaknessBreakTask;
						CS_0024_003C_003E8__locals7._waitWeaknessBreakTask = null;
						waitWeaknessBreakTask3?.TrySetCanceled();
					});
					awaiter = CS_0024_003C_003E8__locals7._waitWeaknessBreakTask.Task.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_010e;
				}
				result = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(battleCommandView_WeaknessPoint.executorID);
				goto end_IL_000e;
				IL_010e:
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

	private AutoResetUniTaskCompletionSource<UnitView> _waitWeaknessBreakTask;

	protected override GuideTriggerOperationType guideType => GuideTriggerOperationType.Battle;

	public override async UniTask StartGuide()
	{
		curIndex = 1;
		cancelSource = new CancellationTokenSource();
		while (await ShowGuide() && cancelSource != null && !cancelSource.IsCancellationRequested)
		{
		}
	}

	public override void OnCommandStart(IBaseBattleCommandView cmd)
	{
		base.OnCommandStart(cmd);
		if (_waitWeaknessBreakTask != null)
		{
			BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
			if (_waitWeaknessBreakTask != null && cmd is BattleCommandView_WeaknessPoint battleCommandView_WeaknessPoint && battleCommandView_WeaknessPoint.command.point <= 0)
			{
				AutoResetUniTaskCompletionSource<UnitView> waitWeaknessBreakTask = _waitWeaknessBreakTask;
				_waitWeaknessBreakTask = null;
				UnitView unit = data.GetUnit(battleCommandView_WeaknessPoint.executorID);
				waitWeaknessBreakTask?.TrySetResult(unit);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CShowGuide_003Ed__5))]
	private UniTask<bool> ShowGuide()
	{
		_003CShowGuide_003Ed__5 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForMonsterWeaknessBreak_003Ed__6))]
	private UniTask<UnitView> WaitForMonsterWeaknessBreak(CancellationToken cancel)
	{
		_003CWaitForMonsterWeaknessBreak_003Ed__6 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UnitView>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cancel = cancel;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
