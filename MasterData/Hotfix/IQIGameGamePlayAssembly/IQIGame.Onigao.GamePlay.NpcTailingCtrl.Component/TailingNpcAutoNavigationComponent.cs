using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.Component;

public class TailingNpcAutoNavigationComponent : TComponent
{
	private TailingNpcEntity _tailingNpcEntity;

	private TNavigationController _navigationCtrl;

	private TailingNpcMoveComponent _tailingNpcMoveComponent;

	private AutoResetUniTaskCompletionSource<bool> _completeTaskSource;

	private int _navPathCount;

	private int _nextPosIndex = -1;

	private float _speedRatio;

	private Vector3 _finalPos;

	private List<float> _navPath = new List<float>();

	private Vector3 _nextPosInPath;

	private Vector3 _lastPosInPath;

	private Vector3 _toNextPosDir;

	private bool _pauseMove;

	private Vector3 position => _tailingNpcEntity.myTransform.position;

	public bool isNavigating => _nextPosIndex != -1;

	private void ClearNavData()
	{
		_nextPosIndex = -1;
		_nextPosInPath = default;
		_navPathCount = 0;
		_navPath.Clear();
		_finalPos = default;
		_toNextPosDir = default;
		_lastPosInPath = default;
		_speedRatio = 0f;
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

	public void StopNavigate(bool force = false, bool breakNavPath = false)
	{
		if (isNavigating)
		{
			if (!breakNavPath)
			{
				_tailingNpcMoveComponent?.MoveStep(_finalPos, 0f, adjustRotation: false);
			}
			ClearNavData();
			CallTaskComplete(!force);
		}
	}

	protected void SwitchToNextPos()
	{
		_nextPosIndex++;
		if (_nextPosIndex >= _navPathCount)
		{
			StopNavigate();
			return;
		}
		_lastPosInPath = GetPosByPathIndex(_nextPosIndex - 1);
		_nextPosInPath = GetPosByPathIndex(_nextPosIndex);
		Vector3 vector = _nextPosInPath - _lastPosInPath;
		vector.y = 0f;
		_toNextPosDir = vector.normalized;
	}

	private Vector3 GetPosByPathIndex(int index)
	{
		return new Vector3(0f - _navPath.get_Item(index * 3), _navPath.get_Item(index * 3 + 1), _navPath.get_Item(index * 3 + 2));
	}

	public void PauseMove(bool isPause)
	{
		_pauseMove = isPause;
		if (isPause)
		{
			_tailingNpcMoveComponent?.StopMove(stopAnimationNow: true);
		}
	}

	public bool NavigateTo(Vector3 targetPos, float speedRatio, bool resetAnim = true)
	{
		if (isNavigating)
		{
			StopNavigate(force: true, breakNavPath: true);
		}
		if (resetAnim)
		{
			_tailingNpcEntity.GetAnimator().SetTrigger(AnimationConst.Param_Reset);
		}
		if (position == targetPos)
		{
			return false;
		}
		_navPathCount = _navigationCtrl.FindPath(position, targetPos, _navPath);
		if (_navPathCount <= 1)
		{
			ClearNavData();
			CallTaskComplete(isFinished: false);
			return false;
		}
		_finalPos = targetPos;
		_nextPosIndex = 0;
		_speedRatio = speedRatio;
		return true;
	}

	protected override void OnDispose()
	{
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!_pauseMove && _nextPosIndex != -1)
		{
			float num = 1f * deltaTime;
			Vector3 vector = position + _toNextPosDir * num;
			Vector3 lhs = _nextPosInPath - vector;
			Vector3 rhs = _nextPosInPath - _lastPosInPath;
			if (Vector3.Dot(lhs, rhs) <= 0f)
			{
				SwitchToNextPos();
			}
			else
			{
				_tailingNpcMoveComponent?.MoveStep(vector, _speedRatio, adjustRotation: true);
			}
		}
	}

	public override void OnCreate(TEntity entity)
	{
		if (entity is TailingNpcEntity tailingNpcEntity)
		{
			_tailingNpcEntity = tailingNpcEntity;
			_navigationCtrl = Singleton<GameplayAreaManager>.Instance.curSceneArea.navigationCtrl;
			_tailingNpcMoveComponent = tailingNpcEntity.GetComponent<TailingNpcMoveComponent>(ETComponentType.TailingNpcMoveComponent);
		}
		else
		{
			LogGame.LogError("entity 不是 TailingNpcEntity");
		}
	}
}
