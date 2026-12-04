using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class BattleGuideBase : IBattleGuide
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForHeroPermitCast_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UnitView> _003C_003Et__builder;

		public BattleGuideBase _003C_003E4__this;

		public int heroId;

		public CancellationToken cancel;

		private UniTask<UnitView>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleGuideBase CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			UnitView result;
			try
			{
				UniTask<UnitView>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011f;
				}
				CS_0024_003C_003E8__locals9._curHeroCid = heroId;
				if (!(Singleton<BattleManager>.Instance.ctrl.queueCtrl.curCmd is BattleCommandView_PermitCast battleCommandView_PermitCast))
				{
					goto IL_0070;
				}
				UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(battleCommandView_PermitCast.executorID);
				if (unit.configID != CS_0024_003C_003E8__locals9._curHeroCid)
				{
					goto IL_0070;
				}
				result = unit;
				goto end_IL_000e;
				IL_0070:
				if (CS_0024_003C_003E8__locals9._waitHeroPermitCastTask != null)
				{
					AutoResetUniTaskCompletionSource<UnitView> waitHeroPermitCastTask = CS_0024_003C_003E8__locals9._waitHeroPermitCastTask;
					CS_0024_003C_003E8__locals9._waitHeroPermitCastTask = null;
					waitHeroPermitCastTask?.TrySetCanceled();
				}
				AutoResetUniTaskCompletionSource<UnitView> waitHeroPermitCastTask2 = AutoResetUniTaskCompletionSource<UnitView>.Create();
				CS_0024_003C_003E8__locals9._waitHeroPermitCastTask = waitHeroPermitCastTask2;
				cancel.Register(() =>
				{
					AutoResetUniTaskCompletionSource<UnitView> waitHeroPermitCastTask3 = CS_0024_003C_003E8__locals9._waitHeroPermitCastTask;
					CS_0024_003C_003E8__locals9._waitHeroPermitCastTask = null;
					waitHeroPermitCastTask3?.TrySetCanceled();
				});
				awaiter = CS_0024_003C_003E8__locals9._waitHeroPermitCastTask.Task.GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_011f;
				IL_011f:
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

	protected CancellationTokenSource cancelSource;

	private int _curHeroCid;

	private AutoResetUniTaskCompletionSource<UnitView> _waitHeroPermitCastTask;

	private AutoResetUniTaskCompletionSource _guideModuleTask;

	public int curIndex { get; set; }

	protected abstract GuideTriggerOperationType guideType { get; }

	public virtual void OnUpdate(float deltaTime)
	{
		if (_guideModuleTask != null && !Singleton<GuideModule>.Instance.isGuidePanelOpen)
		{
			AutoResetUniTaskCompletionSource guideModuleTask = _guideModuleTask;
			_guideModuleTask = null;
			guideModuleTask?.TrySetResult();
		}
	}

	public abstract UniTask StartGuide();

	public virtual void OnCommandStart(IBaseBattleCommandView cmd)
	{
		BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
		if (_waitHeroPermitCastTask != null && cmd is BattleCommandView_PermitCast battleCommandView_PermitCast)
		{
			UnitView unit = data.GetUnit(battleCommandView_PermitCast.executorID);
			if (_curHeroCid == 0 || unit.configID == _curHeroCid)
			{
				AutoResetUniTaskCompletionSource<UnitView> waitHeroPermitCastTask = _waitHeroPermitCastTask;
				_waitHeroPermitCastTask = null;
				waitHeroPermitCastTask?.TrySetResult(unit);
			}
		}
	}

	public void Cancel()
	{
		try
		{
			CancellationTokenSource cancellationTokenSource = cancelSource;
			cancelSource = null;
			cancellationTokenSource?.Cancel();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	protected async UniTask TriggerGuide(int guidId, CancellationToken cancel)
	{
		CustomGuideTriggerParam customGuideTriggerParam = ClassPool.Get<CustomGuideTriggerParam>();
		customGuideTriggerParam.Init(guideType, guidId);
		Singleton<GuideModule>.Instance.TryTrigger(customGuideTriggerParam);
		int nTimeoutCount = 0;
		while (!Singleton<GuideModule>.Instance.isGuidePanelOpen && nTimeoutCount++ < 500)
		{
			await UniTask.Yield();
			if (cancel.IsCancellationRequested)
			{
				return;
			}
		}
		AutoResetUniTaskCompletionSource guideModuleTask = AutoResetUniTaskCompletionSource.Create();
		_guideModuleTask = guideModuleTask;
		cancel.Register(() =>
		{
			AutoResetUniTaskCompletionSource guideModuleTask2 = _guideModuleTask;
			_guideModuleTask = null;
			guideModuleTask2?.TrySetCanceled();
		});
		if (_guideModuleTask != null)
		{
			await _guideModuleTask.Task;
		}
	}

	protected async UniTask TriggerGuideWithPause(int guidId, CancellationToken cancel)
	{
		Singleton<BattleManager>.Instance.Pause();
		try
		{
			CustomGuideTriggerParam customGuideTriggerParam = ClassPool.Get<CustomGuideTriggerParam>();
			customGuideTriggerParam.Init(guideType, guidId);
			Singleton<GuideModule>.Instance.TryTrigger(customGuideTriggerParam);
			int nTimeoutCount = 0;
			while (!Singleton<GuideModule>.Instance.isGuidePanelOpen && nTimeoutCount++ < 500)
			{
				await UniTask.Yield();
				if (cancel.IsCancellationRequested)
				{
					return;
				}
			}
			AutoResetUniTaskCompletionSource guideModuleTask = AutoResetUniTaskCompletionSource.Create();
			_guideModuleTask = guideModuleTask;
			cancel.Register(() =>
			{
				AutoResetUniTaskCompletionSource guideModuleTask2 = _guideModuleTask;
				_guideModuleTask = null;
				guideModuleTask2?.TrySetCanceled();
			});
			if (_guideModuleTask != null)
			{
				await _guideModuleTask.Task;
			}
		}
		finally
		{
			Singleton<BattleManager>.Instance.Resume();
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForHeroPermitCast_003Ed__16))]
	protected UniTask<UnitView> WaitForHeroPermitCast(int heroId, CancellationToken cancel)
	{
		_003CWaitForHeroPermitCast_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UnitView>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.heroId = heroId;
		stateMachine.cancel = cancel;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
