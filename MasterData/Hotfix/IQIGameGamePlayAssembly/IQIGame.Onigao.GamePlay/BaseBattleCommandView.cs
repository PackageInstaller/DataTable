using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseBattleCommandView<T> : IBaseBattleCommandView, IReusableClassWithFree, IReusableClass where T : BaseBattleCommand
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayUpdate_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseBattleCommandView<T> _003C_003E4__this;

		public bool forceExecute;

		private CancellationTokenSource _003CrCancel_003E5__2;

		private bool _003CbExecuteNow_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BaseBattleCommandView<T> baseBattleCommandView = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num > 1u)
				{
					_003CrCancel_003E5__2 = baseBattleCommandView.cancel;
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						UniTask<bool>.Awaiter awaiter2;
						if (num != 1)
						{
							_003CrCancel_003E5__2.Token.ThrowIfCancellationRequested();
							BattleRenderQueueController queueCtrl = baseBattleCommandView.ctrl.queueCtrl;
							bool flag = queueCtrl.InWaitingQueue();
							_003CbExecuteNow_003E5__3 = forceExecute || !flag;
							if (!_003CbExecuteNow_003E5__3)
							{
								switch (baseBattleCommandView.commandType)
								{
								case EBattleUpdateType.SkillEffectiveStart:
								{
									BattleTimelineComponent component = baseBattleCommandView.ctrl.data.GetUnit(baseBattleCommandView.executorID).GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
									_003CbExecuteNow_003E5__3 = baseBattleCommandView.command is BattleCommand_SkillEffectiveStart battleCommand_SkillEffectiveStart && battleCommand_SkillEffectiveStart.part == component.curTimelinePart;
									break;
								}
								case EBattleUpdateType.Catapult:
									if (baseBattleCommandView.command is BattleCommand_Catapult { isStart: not false })
									{
										_003CbExecuteNow_003E5__3 = true;
									}
									break;
								}
							}
							if (_003CbExecuteNow_003E5__3)
							{
								UnitView unit = baseBattleCommandView.ctrl.data.GetUnit(baseBattleCommandView.executorID);
								awaiter = baseBattleCommandView.OnPlayUpdate(unit).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0180;
							}
							_003CrCancel_003E5__2.Token.ThrowIfCancellationRequested();
							if (queueCtrl.AddWaitingAction(baseBattleCommandView))
							{
								goto IL_0228;
							}
							awaiter2 = baseBattleCommandView.PlayUpdate(forceExecute: true).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter2.GetResult();
						_003CbExecuteNow_003E5__3 = true;
						goto IL_0228;
					}
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
					IL_0180:
					awaiter.GetResult();
					_003CrCancel_003E5__2.Token.ThrowIfCancellationRequested();
					goto IL_0228;
					IL_0228:
					result = _003CbExecuteNow_003E5__3;
				}
				catch (OperationCanceledException)
				{
					baseBattleCommandView.StopDelayTimer();
					result = true;
				}
				catch (Exception e)
				{
					LogGame.LogError($"表现序列执行报错，需要检查序列：[{baseBattleCommandView.executorID}]_[{baseBattleCommandView.command}]_[{baseBattleCommandView}]");
					LogGame.LogException(e);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrCancel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrCancel_003E5__2 = null;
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
	private struct _003CPlayUpdateByWait_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseBattleCommandView<T> _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BaseBattleCommandView<T> baseBattleCommandView = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					baseBattleCommandView.isPlayingByWait = true;
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						baseBattleCommandView.cancel.Token.ThrowIfCancellationRequested();
						baseBattleCommandView.ctrl.queueCtrl.TrySealByEndCommand(baseBattleCommandView);
						UnitView unit = baseBattleCommandView.ctrl.data.GetUnit(baseBattleCommandView.executorID);
						awaiter = baseBattleCommandView.OnPlayUpdate(unit).GetAwaiter();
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
					awaiter.GetResult();
					baseBattleCommandView.cancel.Token.ThrowIfCancellationRequested();
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception e)
				{
					LogGame.LogError($"表现序列执行报错，需要检查序列：[{baseBattleCommandView.executorID}]_[{baseBattleCommandView.command}]_[{baseBattleCommandView}]");
					LogGame.LogException(e);
				}
				finally
				{
					if (num < 0)
					{
						baseBattleCommandView.isPlayingByWait = false;
					}
				}
				result = true;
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

	private uint _delayTimer;

	protected CancellationTokenSource cancel;

	protected BattleRenderContrller ctrl;

	public T command { get; set; }

	public int executorID { get; set; }

	public virtual bool localCommand => false;

	public bool finalBlow { get; set; }

	protected bool isPlayingByWait { get; private set; }

	protected abstract EBattleUpdateType commandType { get; }

	public virtual uint MaxStore => 5u;

	[AsyncStateMachine(typeof(BaseBattleCommandView<>._003CPlayUpdate_003Ed__23))]
	public UniTask<bool> PlayUpdate(bool forceExecute)
	{
		_003CPlayUpdate_003Ed__23 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.forceExecute = forceExecute;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(BaseBattleCommandView<>._003CPlayUpdateByWait_003Ed__24))]
	public UniTask<bool> PlayUpdateByWait()
	{
		_003CPlayUpdateByWait_003Ed__24 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected virtual async UniTask OnPlayUpdate(UnitView unit)
	{
	}

	protected async UniTask DelayTime(float time)
	{
		CancellationTokenSource rCancel = cancel;
		_delayTimer = Singleton<TimerManager>.Instance.StartOneTimer(time);
		using (rCancel.Token.Register(StopDelayTimer))
		{
			await _delayTimer.AwaitTimer();
		}
		_delayTimer = 0u;
		rCancel.Token.ThrowIfCancellationRequested();
	}

	protected async UniTask PlayFinalBlowAfterHit(Func<UniTask> playHitAction)
	{
		CancellationToken cancellationToken = cancel.Token;
		await playHitAction();
		if (!finalBlow)
		{
			return;
		}
		int nTimeScaleGuid = 0;
		try
		{
			nTimeScaleGuid = Singleton<TimeScaleManager>.Instance.AddTimeScale(0.2f, ETimeScaleType.BattleEndShow);
			await DelayUnscaled(5f);
			cancellationToken.ThrowIfCancellationRequested();
		}
		finally
		{
			if (nTimeScaleGuid > 0)
			{
				Singleton<TimeScaleManager>.Instance.RemoveTimeScale(nTimeScaleGuid);
			}
		}
	}

	private async UniTask DelayUnscaled(float time)
	{
		CancellationTokenSource rCancel = cancel;
		_delayTimer = Singleton<TimerManager>.Instance.StartOneTimer(time, TimerType.UnscaledTime);
		using (rCancel.Token.Register(StopDelayTimer))
		{
			await _delayTimer.AwaitTimer();
		}
		_delayTimer = 0u;
		rCancel.Token.ThrowIfCancellationRequested();
	}

	private void StopDelayTimer()
	{
		if (_delayTimer != 0)
		{
			uint delayTimer = _delayTimer;
			_delayTimer = 0u;
			Singleton<TimerManager>.Instance.StopTimer(delayTimer);
		}
	}

	public void Initialize(T command, int executerID, CancellationTokenSource cancel)
	{
		this.command = command;
		executorID = executerID;
		this.cancel = cancel;
		ctrl = Singleton<BattleManager>.Instance.ctrl;
		OnInitialize(command, executerID);
	}

	protected virtual void OnInitialize(T command, int executor)
	{
	}

	public virtual void OnReset()
	{
		StopDelayTimer();
		command = null;
		executorID = 0;
		finalBlow = false;
		isPlayingByWait = false;
		cancel = null;
		ctrl = null;
	}

	public virtual void Free()
	{
		ClassPool.PutAutoType(this);
	}
}
