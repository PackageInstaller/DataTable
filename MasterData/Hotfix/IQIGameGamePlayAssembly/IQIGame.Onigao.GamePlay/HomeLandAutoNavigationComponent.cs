using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NF.AI.PathFinding.Common;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandAutoNavigationComponent : TComponent
{
	private HomeLandNpcEntity _homeLandNpcEntity;

	private HomeLandMapCtrl _mapCtrl;

	private HomeLandNpcMoveComponent _moveComponent;

	private AutoResetUniTaskCompletionSource<bool> _completeTaskSource;

	private int _navPathCount;

	private int _nextPosIndex = -1;

	private float _speedRatio;

	private Vector3 _finalPos;

	private List<Vector3> _navPath = new List<Vector3>();

	private Vector3 _nextPosInPath;

	private Vector3 _lastPosInPath;

	private Vector3 _toNextPosDir;

	private const float StopSnapMaxDistance = 0.35f;

	private const float PathStartAdjustMinDistance = 0.05f;

	private bool _pauseMove;

	private Action _onArrive;

	private Vector3 position
	{
		get
		{
			if (_homeLandNpcEntity.transform != null)
			{
				return _homeLandNpcEntity.transform.position;
			}
			return _homeLandNpcEntity.currentPhysicalPos;
		}
	}

	private Vector2Int meshPos => _homeLandNpcEntity.currentMeshPos;

	public bool isNavigating => _nextPosIndex != -1;

	private void ClearNavData()
	{
		_nextPosIndex = -1;
		_nextPosInPath = default;
		_navPathCount = 0;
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
			bool flag = false;
			if (!breakNavPath && Vector3.Distance(position, _finalPos) <= 0.35f)
			{
				_moveComponent?.MoveStep(_finalPos, 0f, adjustRotation: false);
				flag = true;
			}
			Vector3 worldPos = (flag ? _finalPos : position);
			_homeLandNpcEntity.currentMeshPos = HomeLandUtils.WorldToGrid(worldPos);
			ClearNavData();
			CallTaskComplete(!force);
		}
	}

	private void StartNavigate(float speedRatio)
	{
		_nextPosIndex = 0;
		_speedRatio = speedRatio;
		SwitchToNextPos();
	}

	private void InsertCurrentPositionAsPathStartIfNeeded()
	{
		if (_navPath.Count != 0)
		{
			Vector3 vector = position;
			vector.y = 0f;
			Vector3 b = _navPath.get_Item(0);
			b.y = 0f;
			if (!(Vector3.Distance(vector, b) <= 0.05f))
			{
				_navPath.Insert(0, vector);
			}
		}
	}

	private void EnsurePathEndsAtFinalPos(Vector3 finalPos)
	{
		if (_navPath.Count != 0)
		{
			Vector3 a = _navPath.get_Item(_navPath.Count - 1);
			a.y = 0f;
			Vector3 b = finalPos;
			b.y = 0f;
			if (!(Vector3.Distance(a, b) <= 0.05f))
			{
				_navPath.Add(finalPos);
			}
		}
	}

	protected void SwitchToNextPos()
	{
		_nextPosIndex++;
		if (_nextPosIndex >= _navPathCount)
		{
			StopNavigate();
			_moveComponent?.StopMove(stopAnimationNow: true);
			_onArrive?.Invoke();
			_onArrive = null;
		}
		else
		{
			_lastPosInPath = GetPosByPathIndex(_nextPosIndex - 1);
			_nextPosInPath = GetPosByPathIndex(_nextPosIndex);
			Vector3 vector = _nextPosInPath - _lastPosInPath;
			vector.y = 0f;
			_toNextPosDir = vector.normalized;
		}
	}

	private Vector3 GetPosByPathIndex(int index)
	{
		return _navPath.get_Item(index);
	}

	public void InvalidateForMapChanged()
	{
		if (isNavigating)
		{
			StopNavigate(force: true, breakNavPath: true);
		}
		else
		{
			CallTaskComplete(isFinished: false);
		}
		_navPath.Clear();
		_onArrive = null;
		ClearNavData();
		_moveComponent?.StopMove();
	}

	public void PauseMove(bool isPause)
	{
		_pauseMove = isPause;
		if (isPause)
		{
			_moveComponent?.StopMove(stopAnimationNow: true);
		}
	}

	public bool NavigateToInteractPosition(Vector3 targetPos, Action onArrive = null, float speedRatio = 1f, bool resetAnim = true)
	{
		if (_homeLandNpcEntity.isDrag)
		{
			return false;
		}
		Vector2Int vector2Int = HomeLandUtils.WorldToGrid(targetPos);
		_onArrive = onArrive;
		if (isNavigating)
		{
			StopNavigate(force: true, breakNavPath: true);
		}
		if (meshPos == vector2Int)
		{
			if (Vector3.Distance(position, targetPos) <= 0.35f)
			{
				_moveComponent?.MoveStep(targetPos, 0f, adjustRotation: false);
				return false;
			}
			_navPath.Clear();
			_navPath.Add(position);
			_navPath.Add(targetPos);
			InsertCurrentPositionAsPathStartIfNeeded();
			_navPathCount = _navPath.Count;
			_finalPos = targetPos;
			StartNavigate(speedRatio);
			return true;
		}
		_navPath.Clear();
		List<AStarNode> list = ListPool<AStarNode>.Get();
		_mapCtrl.FindPath(_homeLandNpcEntity.Floor, meshPos, vector2Int, list);
		foreach (AStarNode item in list)
		{
			_navPath.Add(HomeLandUtils.GridToWorld(new Vector2Int(item.Position.X, item.Position.Y)));
		}
		ListPool<AStarNode>.Put(list);
		_navPathCount = _navPath.Count;
		if (_navPathCount <= 1)
		{
			ClearNavData();
			CallTaskComplete(isFinished: false);
			return false;
		}
		List<Vector3> navPath = _navPath;
		int index = navPath.Count - 1;
		Vector3 a = navPath.get_Item(index);
		List<Vector3> navPath2 = _navPath;
		index = navPath2.Count - 2;
		Vector3 b = navPath2.get_Item(index);
		float num = Vector3.Distance(a, b);
		float num2 = Vector3.Distance(targetPos, b);
		if (num > num2)
		{
			_navPath.RemoveAt(_navPath.Count - 1);
		}
		InsertCurrentPositionAsPathStartIfNeeded();
		_navPath.Add(targetPos);
		_navPathCount = _navPath.Count;
		_finalPos = targetPos;
		StartNavigate(speedRatio);
		return true;
	}

	public bool NavigateTo(Vector2Int targetPos, Action onArrive = null, float speedRatio = 1f, bool resetAnim = true)
	{
		if (_homeLandNpcEntity.isDrag)
		{
			return false;
		}
		_onArrive = onArrive;
		if (isNavigating)
		{
			StopNavigate(force: true, breakNavPath: true);
		}
		if (meshPos == targetPos)
		{
			return false;
		}
		_navPath.Clear();
		List<AStarNode> list = ListPool<AStarNode>.Get();
		_mapCtrl.FindPath(_homeLandNpcEntity.Floor, meshPos, targetPos, list);
		foreach (AStarNode item in list)
		{
			_navPath.Add(HomeLandUtils.GridToWorld(item.Position.X, item.Position.Y));
		}
		ListPool<AStarNode>.Put(list);
		if (_navPath.Count <= 1)
		{
			ClearNavData();
			CallTaskComplete(isFinished: false);
			return false;
		}
		Vector3 finalPos = HomeLandUtils.GridToWorld(targetPos);
		InsertCurrentPositionAsPathStartIfNeeded();
		EnsurePathEndsAtFinalPos(finalPos);
		_navPathCount = _navPath.Count;
		_finalPos = finalPos;
		StartNavigate(speedRatio);
		return true;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!_pauseMove && _nextPosIndex != -1)
		{
			float num = Mathf.Max(0f, _speedRatio) * deltaTime;
			Vector3 vector = position + _toNextPosDir * num;
			Vector3 lhs = _nextPosInPath - vector;
			Vector3 rhs = _nextPosInPath - _lastPosInPath;
			if (Vector3.Dot(lhs, rhs) <= 0f)
			{
				Vector2Int currentMeshPos = HomeLandUtils.WorldToGrid(_navPath.get_Item(_nextPosIndex));
				_homeLandNpcEntity.currentMeshPos = currentMeshPos;
				SwitchToNextPos();
			}
			else
			{
				_moveComponent?.MoveStep(vector, _speedRatio, adjustRotation: true);
			}
		}
	}

	protected override void OnDispose()
	{
		_homeLandNpcEntity = null;
		_mapCtrl = null;
		_moveComponent = null;
		_onArrive = null;
	}

	public override void OnCreate(TEntity entity)
	{
		if (entity is HomeLandNpcEntity homeLandNpcEntity)
		{
			_homeLandNpcEntity = homeLandNpcEntity;
			_mapCtrl = Singleton<HomeLandModule>.Instance.mapCtrl;
			_moveComponent = homeLandNpcEntity.GetComponent<HomeLandNpcMoveComponent>(ETComponentType.HomeLandNpcMoveComponent);
		}
		else
		{
			LogGame.LogError("entity 不是 HomeLandNpcEntity");
		}
	}
}
