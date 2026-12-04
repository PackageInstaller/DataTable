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

public class EntityAutoNavigationComponent : TReusableEvtComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNavigateTo_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EntityAutoNavigationComponent _003C_003E4__this;

		public bool resetAnim;

		public Vector3 targetPos;

		public float speedRatio;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityAutoNavigationComponent entityAutoNavigationComponent = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00fb;
				}
				if (entityAutoNavigationComponent._moveCom == null)
				{
					LogGame.LogError("导航失败，尝试导航发现实体缺少移动组件。");
					result = false;
				}
				else
				{
					entityAutoNavigationComponent._moveCom.ClearActionPosition();
					if (entityAutoNavigationComponent.isNavigating)
					{
						entityAutoNavigationComponent.Stop(force: true, breakNavPath: true);
					}
					if (resetAnim)
					{
						entityAutoNavigationComponent._animCom?.ResetAnim();
					}
					if (entityAutoNavigationComponent._entity.unityPosOfData == targetPos)
					{
						result = true;
					}
					else
					{
						entityAutoNavigationComponent._completeTaskSource = AutoResetUniTaskCompletionSource<bool>.Create();
						entityAutoNavigationComponent._navPathCount = entityAutoNavigationComponent._entity.navigationCtrl.FindPath(entityAutoNavigationComponent._entity.unityPosOfData, targetPos, entityAutoNavigationComponent._navPath);
						if (entityAutoNavigationComponent._navPathCount > 1)
						{
							entityAutoNavigationComponent._finalPos = targetPos;
							entityAutoNavigationComponent._nextPosIndex = 0;
							entityAutoNavigationComponent._speedRatio = speedRatio;
							entityAutoNavigationComponent.SwitchToNextPos();
							goto IL_00fb;
						}
						entityAutoNavigationComponent.ClearNavData();
						entityAutoNavigationComponent.CallTaskComplete(isFinished: false);
						result = false;
					}
				}
				goto end_IL_000e;
				IL_00fb:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = entityAutoNavigationComponent._completeTaskSource.Task.GetAwaiter();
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
					result = awaiter.GetResult();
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

	private AutoResetUniTaskCompletionSource<bool> _completeTaskSource;

	private int _navPathCount;

	private int _nextPosIndex = -1;

	private float _speedRatio;

	private Vector3 _finalPos;

	private List<float> _navPath = new List<float>();

	private Vector3 _nextPosInPath;

	private EntityMoveComponent _moveCom;

	private EntityAnimationComponent _animCom;

	public bool isNavigating => _nextPosIndex != -1;

	public override uint MaxStore => 50u;

	public override void OnCreate(TEntity entity)
	{
		base.OnCreate(entity);
		_moveCom = _entity.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove);
		_animCom = _entity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation);
	}

	[AsyncStateMachine(typeof(_003CNavigateTo_003Ed__14))]
	public UniTask<bool> NavigateTo(Vector3 targetPos, float speedRatio, bool resetAnim = true)
	{
		_003CNavigateTo_003Ed__14 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.targetPos = targetPos;
		stateMachine.speedRatio = speedRatio;
		stateMachine.resetAnim = resetAnim;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void SwitchToNextPos()
	{
		_nextPosIndex++;
		if (_nextPosIndex >= _navPathCount)
		{
			Stop();
		}
		else
		{
			_nextPosInPath = GetPosByPathIndex(_nextPosIndex);
		}
	}

	private Vector3 GetPosByPathIndex(int index)
	{
		return new Vector3(0f - _navPath.get_Item(index * 3), _navPath.get_Item(index * 3 + 1), _navPath.get_Item(index * 3 + 2));
	}

	public override void OnUpdate(float deltaTime)
	{
		if (!isNavigating)
		{
			return;
		}
		float num = _entity.defaultMeterSpeed * _speedRatio * deltaTime;
		if (num <= 0f)
		{
			return;
		}
		Vector3 vector = _entity.transform.dataPos;
		Vector3? moveDirection = null;
		bool flag = false;
		int num2 = _navPathCount - _nextPosIndex;
		int num3 = 0;
		while (num > 0f)
		{
			if (++num3 > num2)
			{
				LogGame.LogError($"自动导航循环超过上限 {num2}，路径点数：{_navPathCount}，目标索引：{_nextPosIndex}，剩余路程：{num}。导航已中断。");
				Stop(force: true, breakNavPath: true);
				return;
			}
			Vector3 value = _nextPosInPath - vector;
			value.y = 0f;
			float magnitude = value.magnitude;
			if (magnitude > 0f)
			{
				moveDirection = value;
			}
			if (magnitude > num)
			{
				vector = Vector3.Lerp(vector, _nextPosInPath, num / magnitude);
				break;
			}
			vector = _nextPosInPath;
			num -= magnitude;
			if (_nextPosIndex + 1 >= _navPathCount)
			{
				vector = _finalPos;
				flag = true;
				break;
			}
			SwitchToNextPos();
		}
		MoveTo(vector, flag, moveDirection);
		if (flag)
		{
			ClearNavData();
			CallTaskComplete(isFinished: true);
		}
	}

	private void MoveTo(Vector3 position, bool stopMoving, Vector3? moveDirection = null)
	{
		_moveCom?.MoveStep(position, stopMoving ? 0f : _speedRatio, moveDirection.HasValue, moveDirection);
	}

	public void Stop(bool force = false, bool breakNavPath = false)
	{
		if (isNavigating)
		{
			if (!breakNavPath)
			{
				MoveTo(_finalPos, stopMoving: true);
			}
			else
			{
				MoveTo(_entity.transform.dataPos, stopMoving: true);
			}
			ClearNavData();
			CallTaskComplete(!force);
		}
	}

	public void ForceEndTask()
	{
		CallTaskComplete(isFinished: false);
	}

	private void CallTaskComplete(bool isFinished)
	{
		if (_completeTaskSource != null)
		{
			AutoResetUniTaskCompletionSource<bool> completeTaskSource = _completeTaskSource;
			_completeTaskSource = null;
			completeTaskSource.TrySetResult(isFinished);
		}
	}

	private void ClearNavData()
	{
		_nextPosIndex = -1;
		_nextPosInPath = default;
		_navPathCount = 0;
		_navPath.Clear();
		_finalPos = default;
		_speedRatio = 0f;
	}

	public override void OnPoolReset()
	{
		ClearNavData();
		_moveCom = null;
		_animCom = null;
		CallTaskComplete(isFinished: false);
	}
}
