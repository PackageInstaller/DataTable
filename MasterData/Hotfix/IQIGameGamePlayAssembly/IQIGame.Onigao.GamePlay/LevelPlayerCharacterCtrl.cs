using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayerCharacterCtrl : LevelPlaySubBaseCtrl
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetJumpConfig_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<JumpConfigAsset> _003C_003Et__builder;

		public LevelPlayerCharacterCtrl _003C_003E4__this;

		private UniTask<JumpConfigAsset>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayerCharacterCtrl levelPlayerCharacterCtrl = _003C_003E4__this;
			JumpConfigAsset jumpConfigAsset;
			try
			{
				UniTask<JumpConfigAsset>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (!(levelPlayerCharacterCtrl._jumpConfigAsset != null))
				{
					awaiter = levelPlayerCharacterCtrl._resloader.LoadABAssetAwait<JumpConfigAsset>(PathConstant.GetJumpConfigAsset("JumpConfigAsset")).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0092;
				}
				jumpConfigAsset = levelPlayerCharacterCtrl._jumpConfigAsset;
				goto end_IL_000e;
				IL_0092:
				JumpConfigAsset result = awaiter.GetResult();
				levelPlayerCharacterCtrl._jumpConfigAsset = result;
				jumpConfigAsset = levelPlayerCharacterCtrl._jumpConfigAsset;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(jumpConfigAsset);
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

	private InteractStateOperational _stateOperational;

	private InteractStateInteractWithNPC _stateAttack;

	private InteractStateJump _stateJump;

	private InteractStateStandby _stateStandby;

	private List<StandbyStateLockReason> _standbyStateLockReasonList = new List<StandbyStateLockReason>();

	private JumpConfigAsset _jumpConfigAsset;

	public ResLoader _resloader;

	public FSMSystem<LevelInteractState, LevelInteractEvent> fsm { get; protected set; } = new FSMSystem<LevelInteractState, LevelInteractEvent>();

	public InteractStateOperational stateOperational => _stateOperational;

	public LevelPlayerCharacterCtrl()
	{
		_resloader = ResLoader.Create();
		AddMsgListener();
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
		_stateOperational = new InteractStateOperational(regionCtrl);
		fsm.AddState(_stateOperational);
		_stateAttack = new InteractStateInteractWithNPC(regionCtrl);
		fsm.AddState(_stateAttack);
		_stateJump = new InteractStateJump(regionCtrl);
		fsm.AddState(_stateJump);
		_stateStandby = new InteractStateStandby(regionCtrl);
		fsm.AddState(_stateStandby);
	}

	public void Active()
	{
		fsm.Start(LevelInteractState.Operational);
	}

	public void AddTouchGestureEvent(Action<List<LeanFinger>> action)
	{
		_stateOperational.onTouchGesture += action;
	}

	public void AddTouchTapEvent(Action<LeanFinger> action)
	{
		_stateOperational.onTouchTap += action;
	}

	public void AddTouchUpEvent(Action<LeanFinger> action)
	{
		_stateOperational.onTouchUp += action;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		fsm.UpdateFSM(deltaTime);
	}

	private void AddMsgListener()
	{
		MsgDispatcher.AddListener<int>(MsgEventType.Level_NotifyChangePlayerCamera, NotifyPlayerCameraChange);
	}

	private void RemoveMsgListener()
	{
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_NotifyChangePlayerCamera, NotifyPlayerCameraChange);
	}

	public void NotifyPlayerCameraChange(int cameraCid)
	{
		if (cameraCid != 0)
		{
			regionCtrl.cameraCtrl.ExecChangeCharacterCamera(cameraCid);
		}
		else
		{
			regionCtrl.cameraCtrl.ExecRecoverCamera();
		}
	}

	public void Standby(StandbyStateLockReason lockReason)
	{
		if (fsm.currentStateId != LevelInteractState.Standby && fsm.currentStateId != LevelInteractState.Operational && fsm.currentStateId != LevelInteractState.InteractWithNPC)
		{
			LogGame.LogError($"关卡主角状态机切换错误：待机状态只能由可操作状态，交互状态两种状态下切入。当前状态：{fsm.currentStateId}");
			return;
		}
		_standbyStateLockReasonList.Add(lockReason);
		if (fsm.currentStateId != LevelInteractState.Standby)
		{
			fsm.ChangeState(LevelInteractState.Standby);
		}
	}

	public void QuitStandby(StandbyStateLockReason lockReason, bool forceNow = false)
	{
		if (forceNow)
		{
			_standbyStateLockReasonList.Clear();
		}
		else
		{
			_standbyStateLockReasonList.Remove(lockReason);
		}
		if (_standbyStateLockReasonList.Count == 0)
		{
			fsm.BroadcastEvent(LevelInteractEvent.QuitStandbyState);
		}
	}

	public void EndFsm()
	{
		fsm?.Dispose();
		fsm = null;
	}

	[AsyncStateMachine(typeof(_003CGetJumpConfig_003Ed__27))]
	public UniTask<JumpConfigAsset> GetJumpConfig()
	{
		_003CGetJumpConfig_003Ed__27 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<JumpConfigAsset>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Reset()
	{
		fsm.ChangeState(LevelInteractState.Operational);
	}

	protected override void OnDispose()
	{
		RemoveMsgListener();
		if (fsm != null)
		{
			EndFsm();
		}
		if (_resloader != null)
		{
			ResLoader resloader = _resloader;
			_resloader = null;
			resloader.Put2Pool();
		}
	}
}
