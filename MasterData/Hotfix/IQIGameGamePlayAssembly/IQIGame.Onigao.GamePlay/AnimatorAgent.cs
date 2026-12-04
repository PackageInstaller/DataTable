using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class AnimatorAgent : IReusableClass
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDelayForAnim_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AnimatorAgent _003C_003E4__this;

		public float delaySec;

		private ulong _003Cversion_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AnimatorAgent animatorAgent = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_005c;
				}
				if (animatorAgent._isResetting)
				{
					result = false;
				}
				else
				{
					_003Cversion_003E5__2 = ++animatorAgent._delayVersion;
					animatorAgent.CancelSharedDelayTimer();
					if (_003Cversion_003E5__2 == animatorAgent._delayVersion && !animatorAgent._isResetting)
					{
						goto IL_005c;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_005c:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						animatorAgent._sharedActionDelayTimer = ManagerCenter.Timer.StartOneTimer(delaySec);
						awaiter = animatorAgent._sharedActionDelayTimer.AwaitTimer().GetAwaiter();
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
					if (_003Cversion_003E5__2 != animatorAgent._delayVersion)
					{
						result = false;
					}
					else
					{
						animatorAgent._sharedActionDelayTimer = 0u;
						result = true;
					}
				}
				catch (OperationCanceledException)
				{
					result = false;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					result = false;
				}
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

	protected uint _sharedActionDelayTimer;

	private bool _enabled;

	private object _enableRequest;

	[ClassPoolCheckIgnore]
	private ulong _delayVersion;

	private bool _isResetting;

	public Animator animator { get; set; }

	public virtual uint MaxStore { get; }

	public virtual bool isActiveAndEnabled
	{
		get
		{
			if (!(animator != null))
			{
				return false;
			}
			return animator.isActiveAndEnabled;
		}
	}

	public virtual bool HasState(int layerIndex, int stateID)
	{
		if (!(animator != null))
		{
			return false;
		}
		return animator.HasState(layerIndex, stateID);
	}

	public virtual float GetFloat(int id)
	{
		if (!(animator != null))
		{
			return 0f;
		}
		return animator.GetFloat(id);
	}

	public virtual void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset)
	{
		CrossFade(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, 0f);
	}

	public virtual void CrossFade(int stateHashName, float normalizedTransitionDuration)
	{
		CrossFade(stateHashName, normalizedTransitionDuration, -1, float.NegativeInfinity, 0f);
	}

	public virtual void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime)
	{
		if (animator != null)
		{
			StopSharedDelayTimer();
			animator.CrossFade(stateHashName, normalizedTransitionDuration, layer, normalizedTimeOffset, normalizedTransitionTime);
		}
	}

	public virtual void Play(int stateName, int layer = -1)
	{
		if (animator != null)
		{
			StopSharedDelayTimer();
			animator.Play(stateName, layer);
		}
	}

	public virtual void PlayInFixedTime(int stateName, int layer, float fixedTime)
	{
		if (animator != null)
		{
			StopSharedDelayTimer();
			animator.PlayInFixedTime(stateName, layer, fixedTime);
		}
	}

	public virtual void SetTrigger(int id)
	{
		if (animator != null)
		{
			StopSharedDelayTimer();
			animator.SetTrigger(id);
		}
	}

	public virtual void SetBool(int id, bool value)
	{
		if (animator != null)
		{
			StopSharedDelayTimer();
			animator.SetBool(id, value);
		}
	}

	public virtual void SetFloat(int id, float value)
	{
		if (animator != null)
		{
			StopSharedDelayTimer();
			animator.SetFloat(id, value);
		}
	}

	[AsyncStateMachine(typeof(_003CDelayForAnim_003Ed__24))]
	public UniTask<bool> DelayForAnim(float delaySec)
	{
		_003CDelayForAnim_003Ed__24 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.delaySec = delaySec;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected void StopSharedDelayTimer()
	{
		_delayVersion++;
		CancelSharedDelayTimer();
	}

	private void CancelSharedDelayTimer()
	{
		if (_sharedActionDelayTimer != 0)
		{
			uint sharedActionDelayTimer = _sharedActionDelayTimer;
			_sharedActionDelayTimer = 0u;
			sharedActionDelayTimer.StopTimer();
		}
	}

	public virtual void OnReset()
	{
		_isResetting = true;
		_enableRequest = null;
		try
		{
			StopSharedDelayTimer();
			animator = null;
			_enabled = false;
		}
		finally
		{
			_isResetting = false;
		}
	}

	public async UniTaskVoid Enable(bool enabled)
	{
		if (!_isResetting)
		{
			object request = (_enableRequest = new object());
			Animator targetAnimator = animator;
			_enabled = enabled;
			if (!_enabled)
			{
				SetTrigger(AnimationConst.Param_Reset);
				await UniTask.Yield();
			}
			if (!_isResetting && _enableRequest == request && (object)animator == targetAnimator && !(targetAnimator == null))
			{
				_enableRequest = null;
				targetAnimator.enabled = _enabled;
			}
		}
	}
}
