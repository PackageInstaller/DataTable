using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityPathNavigationComponent : TReusableEvtComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStart_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EntityPathNavigationComponent _003C_003E4__this;

		public List<Vector3> navPath;

		public bool needWaitHero;

		private ulong _003Cversion_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityPathNavigationComponent entityPathNavigationComponent = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0061;
				}
				if (entityPathNavigationComponent._isResetting || entityPathNavigationComponent._entity == null || navPath == null || navPath.Count == 0)
				{
					result = false;
				}
				else
				{
					_003Cversion_003E5__2 = entityPathNavigationComponent.EndNavigation(isNormalEnd: false, teleport2End: false);
					if (_003Cversion_003E5__2 == entityPathNavigationComponent._navigationVersion)
					{
						goto IL_0061;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0061:
				try
				{
					UniTask.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0197;
					}
					entityPathNavigationComponent.BeforeStart();
					if (_003Cversion_003E5__2 == entityPathNavigationComponent._navigationVersion)
					{
						entityPathNavigationComponent.isNavigating = true;
						List<Vector3>.Enumerator enumerator = navPath.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								Vector3 current = enumerator.Current;
								entityPathNavigationComponent._pathQueue.Enqueue(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						entityPathNavigationComponent._finalPos = navPath.get_Item(navPath.Count - 1);
						entityPathNavigationComponent._needWaitHero = needWaitHero;
						entityPathNavigationComponent._navigationCom = entityPathNavigationComponent._entity.GetComponent<EntityAutoNavigationComponent>(ETComponentType.EntityNavigation);
						if (entityPathNavigationComponent._navigationCom == null)
						{
							entityPathNavigationComponent._navigationCom = entityPathNavigationComponent._entity.AddComponentWithPool<EntityAutoNavigationComponent>(ETComponentType.EntityNavigation);
						}
						entityPathNavigationComponent._task = AutoResetUniTaskCompletionSource.Create();
						UniTask task = entityPathNavigationComponent._task.Task;
						entityPathNavigationComponent.StartAgain().Forget();
						awaiter = task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0197;
					}
					result = false;
					goto end_IL_0061;
					IL_0197:
					awaiter.GetResult();
					entityPathNavigationComponent.OnNormallyEnd();
					result = true;
					end_IL_0061:;
				}
				catch (OperationCanceledException)
				{
					result = false;
				}
				catch (Exception e)
				{
					if (_003Cversion_003E5__2 == entityPathNavigationComponent._navigationVersion)
					{
						entityPathNavigationComponent.Stop(teleport2End: false);
					}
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

	private bool _needWaitHero;

	private EntityAutoNavigationComponent _navigationCom;

	private Queue<Vector3> _pathQueue = new Queue<Vector3>(4);

	private Vector3 _finalPos;

	private float _updateCheckTimer;

	private bool _isPausing;

	private AutoResetUniTaskCompletionSource _task;

	[ClassPoolCheckIgnore]
	private ulong _navigationVersion;

	private bool _isResetting;

	protected virtual float WaitMaxDistance => 5f;

	protected virtual float DontWaitDistance2FinalPos => 3f;

	protected virtual float LateralToleranceDistance => 5f;

	public override uint MaxStore => 5u;

	public bool isNavigating { get; private set; }

	[AsyncStateMachine(typeof(_003CStart_003Ed__21))]
	public UniTask<bool> Start(List<Vector3> navPath, bool needWaitHero)
	{
		_003CStart_003Ed__21 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.navPath = navPath;
		stateMachine.needWaitHero = needWaitHero;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected virtual void BeforeStart()
	{
	}

	protected virtual void OnNormallyEnd()
	{
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!isNavigating)
		{
			return;
		}
		_updateCheckTimer += deltaTime;
		if (_updateCheckTimer > 0.5f)
		{
			_updateCheckTimer = 0f;
			if (IsHeroFarAway())
			{
				Pause();
			}
			else
			{
				Resume();
			}
		}
	}

	private bool IsHeroFarAway()
	{
		if (!_needWaitHero)
		{
			return false;
		}
		TViewEntity playerAvatarEntity = Singleton<MainCityModule>.Instance.GetPlayerAvatarEntity();
		if (playerAvatarEntity == null || playerAvatarEntity.isTransformNull)
		{
			return true;
		}
		if (_entity.isTransformNull)
		{
			return true;
		}
		Vector3 position = _entity.transform.position;
		Vector3 position2 = playerAvatarEntity.transform.position;
		if (Vector3.Distance(position, position2) <= WaitMaxDistance)
		{
			return false;
		}
		Vector3 vector = _finalPos - position;
		float magnitude = vector.magnitude;
		if (magnitude < DontWaitDistance2FinalPos)
		{
			return false;
		}
		Vector3 vector2 = vector / magnitude;
		Vector3 vector3 = position2 - position;
		float num = Vector3.Dot(vector3, vector2);
		if (num < 0f)
		{
			return true;
		}
		if ((vector3 - vector2 * num).magnitude > LateralToleranceDistance)
		{
			return true;
		}
		return false;
	}

	protected void Pause()
	{
		if (isNavigating && !_isPausing)
		{
			_isPausing = true;
			_navigationVersion++;
			_navigationCom?.Stop(force: true, breakNavPath: true);
		}
	}

	protected void Resume()
	{
		if (isNavigating && _isPausing)
		{
			_isPausing = false;
			StartAgain().Forget();
		}
	}

	protected async UniTaskVoid StartAgain()
	{
		ulong version = _navigationVersion;
		bool resetAnim = true;
		try
		{
			while (_pathQueue.Count > 0)
			{
				Vector3 targetPos = _pathQueue.Peek();
				bool flag = await _navigationCom.NavigateTo(targetPos, 1f, resetAnim);
				resetAnim = false;
				if (version != _navigationVersion || !isNavigating || _isPausing)
				{
					return;
				}
				if (!flag)
				{
					Stop(teleport2End: false);
					return;
				}
				_pathQueue.Dequeue();
			}
			EndNavigation(isNormalEnd: true, teleport2End: false);
		}
		catch (Exception ex)
		{
			if (version == _navigationVersion)
			{
				Stop(teleport2End: false);
			}
			if (!(ex is OperationCanceledException))
			{
				LogGame.LogException(ex);
			}
		}
	}

	public void Stop(bool teleport2End)
	{
		EndNavigation(isNormalEnd: false, teleport2End);
	}

	private ulong EndNavigation(bool isNormalEnd, bool teleport2End)
	{
		ulong num = ++_navigationVersion;
		AutoResetUniTaskCompletionSource task = _task;
		EntityAutoNavigationComponent navigationCom = _navigationCom;
		Vector3 finalPos = _finalPos;
		TViewEntity entity = _entity;
		bool flag = isNavigating;
		_task = null;
		OnEnd();
		try
		{
			navigationCom?.Stop(force: true, breakNavPath: true);
			if ((teleport2End & flag) && num == _navigationVersion)
			{
				entity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove)?.MoveStep(finalPos, 0f, adjustRotation: false);
			}
		}
		finally
		{
			if (isNormalEnd)
			{
				task?.TrySetResult();
			}
			else
			{
				task?.TrySetCanceled();
			}
		}
		return num;
	}

	private void OnEnd()
	{
		isNavigating = false;
		_pathQueue.Clear();
		_navigationCom = null;
		_needWaitHero = false;
		_finalPos = default;
		_updateCheckTimer = 0f;
		_isPausing = false;
	}

	public override void OnPoolReset()
	{
		_isResetting = true;
		try
		{
			Stop(teleport2End: false);
		}
		finally
		{
			_isResetting = false;
		}
	}
}
