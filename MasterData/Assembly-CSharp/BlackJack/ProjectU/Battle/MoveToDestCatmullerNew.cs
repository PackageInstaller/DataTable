using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class MoveToDestCatmullerNew
{
	private delegate bool DelegateTick(Vector3 _1, EDir _1, float _1, out Vector3 _1, out Vector3 _1, out float _1);

	private enum EDir
	{
		None = -1,
		PositiveX,
		PositiveY,
		NegativeX,
		NegativeY,
		Max
	}

	private class GridTickInfo
	{
		public DelegateTick actionOnTick;

		public Grid2D grid;

		public Vector3 gridCenterPos;

		public EDir dir;

		public List<BattleGrid> showPath;

		public bool isStarted;

		public float curTime;

		public void Start()
		{
		}

		public bool Tick(float _1, out Vector3 _1, out Vector3 _1, out float _1)
		{
			isStarted = true;
			if (actionOnTick == null)
			{
				_1 = Vector3.zero;
				_1 = Vector3.zero;
				_1 = 0f;
				return false;
			}
			curTime += _1;
			return actionOnTick(gridCenterPos, dir, curTime, out _1, out _1, out _1);
		}
	}

	private bool m_isRunning;

	private BattleSceneActor m_sceneActor;

	private Action m_actionOnEnd;

	private float m_gridSize = 1f;

	private float m_gridHalfSize = 0.5f;

	private float m_speed = 1f;

	private bool m_isContinueMove;

	private int m_curIndex;

	private List<GridTickInfo> m_list = new List<GridTickInfo>();

	public bool isRunning => m_isRunning;

	public void Clear()
	{
		m_sceneActor = null;
		m_actionOnEnd = null;
		m_list.Clear();
	}

	public void Init(BattleSceneActor _1, IList<Grid2D> _1, List<List<BattleGrid>> _1, float _1, bool _1, Action _1)
	{
		m_actionOnEnd = _1;
		m_sceneActor = _1;
		m_isContinueMove = _1;
		m_speed = _1;
		m_isRunning = true;
		m_curIndex = 0;
		if (_1.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			Grid2D grid2D = _1.get_Item(i);
			bool flag = i != 0;
			bool flag2 = i < _1.Count - 1;
			Grid2D grid2D2 = default;
			Grid2D grid2D3 = default;
			if (flag)
			{
				grid2D3 = _1.get_Item(i - 1);
			}
			if (flag2)
			{
				grid2D2 = _1.get_Item(i + 1);
			}
			DelegateTick delegateTick = null;
			EDir eDir = EDir.None;
			if (!flag)
			{
				if (flag2)
				{
					eDir = GetDir(grid2D, grid2D2);
					delegateTick = TickMoveHalfLineStart;
				}
			}
			else if (flag2)
			{
				eDir = GetDir(grid2D3, grid2D);
				EDir dir = GetDir(grid2D, grid2D2);
				if (dir == eDir)
				{
					delegateTick = TickMoveWholeLine;
				}
				else if (dir == (EDir)((int)(eDir + 1) % 4))
				{
					delegateTick = TickMoveAntiClock;
				}
				else if ((int)(dir + 1) % 4 == (int)eDir)
				{
					delegateTick = TickMoveClock;
				}
			}
			else
			{
				eDir = GetDir(grid2D3, grid2D);
				delegateTick = TickMoveHalfLineEnd;
			}
			if (eDir == EDir.None || delegateTick == null)
			{
				break;
			}
			GridTickInfo gridTickInfo = new GridTickInfo();
			gridTickInfo.dir = eDir;
			gridTickInfo.isStarted = false;
			gridTickInfo.actionOnTick = delegateTick;
			gridTickInfo.grid = grid2D;
			gridTickInfo.gridCenterPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(grid2D);
			gridTickInfo.showPath = _1.GetValueSafely(i - 1);
			gridTickInfo.curTime = 0f;
			m_list.Add(gridTickInfo);
		}
	}

	public void Tick(float _1)
	{
		if (!m_isRunning)
		{
			return;
		}
		if (m_sceneActor.IsCancelMoveAction)
		{
			StopRunning();
			return;
		}
		float _2 = _1;
		for (int i = m_curIndex; i < m_list.Count; i++)
		{
			GridTickInfo gridTickInfo = m_list.get_Item(i);
			if (gridTickInfo.actionOnTick != null)
			{
				if (!gridTickInfo.isStarted)
				{
					_ = m_curIndex;
				}
				bool flag = gridTickInfo.Tick(_2, out var _3, out var _4, out _2);
				m_sceneActor.UpdateActorPhysicalDir(_4, 0, _1: true);
				m_sceneActor.transform.position = _3;
				m_sceneActor.AdjustActorPhysicsHeight();
				m_curIndex = i;
				if (!flag)
				{
					break;
				}
				m_curIndex++;
				if (m_curIndex < m_list.Count)
				{
					GridTickInfo valueSafely = m_list.GetValueSafely(m_curIndex);
					Singleton<BattleSceneGridManager>.Instance.ShowGuidePath(valueSafely.showPath);
					m_sceneActor.BattleActorInfo.RawLocation = valueSafely.grid;
					BattleSceneActorManager.Instance.UpdateSceneActorInFogState(m_sceneActor.ActorId);
					Singleton<EventManager>.Instance._0024SNb(EventID.PreviewSceneActorRideShiChange, m_sceneActor.ActorId, (valueSafely.showPath != null) ? valueSafely.showPath.Count : 0);
				}
			}
		}
		if (m_curIndex >= m_list.Count)
		{
			StopRunning();
		}
	}

	private void StopRunning()
	{
		m_isRunning = false;
		if (m_sceneActor != null)
		{
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(m_sceneActor.ActorId);
			m_sceneActor.UpdateBattleLine(0.2f);
		}
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}

	private EDir GetDir(Grid2D _1, Grid2D _1)
	{
		if (_1.m_x == _1.m_x)
		{
			if (_1.m_y == _1.m_y + 1)
			{
				return EDir.PositiveY;
			}
			if (_1.m_y == _1.m_y - 1)
			{
				return EDir.NegativeY;
			}
		}
		else if (_1.m_y == _1.m_y)
		{
			if (_1.m_x == _1.m_x + 1)
			{
				return EDir.PositiveX;
			}
			if (_1.m_x == _1.m_x - 1)
			{
				return EDir.NegativeX;
			}
		}
		return EDir.None;
	}

	private bool TickMoveHalfLineStart(Vector3 _1, EDir _1, float _1, out Vector3 _1, out Vector3 _1, out float _1)
	{
		float num = m_gridHalfSize / m_speed;
		Vector3 moveVecNormalized = GetMoveVecNormalized(_1);
		Vector3 vector = _1 + moveVecNormalized * m_gridHalfSize;
		return TickMoveLine(_1, vector, _1, num, out _1, out _1, out _1);
	}

	private bool TickMoveHalfLineEnd(Vector3 _1, EDir _1, float _1, out Vector3 _1, out Vector3 _1, out float _1)
	{
		float num = m_gridHalfSize / m_speed;
		Vector3 moveVecNormalized = GetMoveVecNormalized(_1);
		Vector3 vector = _1 - moveVecNormalized * m_gridHalfSize;
		return TickMoveLine(vector, _1, _1, num, out _1, out _1, out _1);
	}

	private bool TickMoveWholeLine(Vector3 _1, EDir _1, float _1, out Vector3 _1, out Vector3 _1, out float _1)
	{
		float num = m_gridSize / m_speed;
		Vector3 moveVecNormalized = GetMoveVecNormalized(_1);
		Vector3 vector = _1 - moveVecNormalized * m_gridHalfSize;
		Vector3 vector2 = _1 + moveVecNormalized * m_gridHalfSize;
		return TickMoveLine(vector, vector2, _1, num, out _1, out _1, out _1);
	}

	private bool TickMoveClock(Vector3 _1, EDir _1, float _1, out Vector3 _1, out Vector3 _1, out float _1)
	{
		float num = (float)Math.PI * 2f * m_gridHalfSize / 4f / m_speed;
		GetClockParam(_1, out var _2, out var _3, out var _4);
		return TickMoveCircle(_1 + _2, _3, _4, _1, num, _1: true, out _1, out _1, out _1);
	}

	private bool TickMoveAntiClock(Vector3 _1, EDir _1, float _1, out Vector3 _1, out Vector3 _1, out float _1)
	{
		float num = (float)Math.PI * 2f * m_gridHalfSize / 4f / m_speed;
		GetAntiClockParam(_1, out var _2, out var _3, out var _4);
		return TickMoveCircle(_1 + _2, _3, _4, _1, num, _1: false, out _1, out _1, out _1);
	}

	private void GetClockParam(EDir _1, out Vector3 _1, out float _1, out float _1)
	{
		_1 = Vector3.zero;
		_1 = 0f;
		_1 = 0f;
		switch (_1)
		{
		case EDir.PositiveX:
			_1 = new Vector3(-1f, 0f, -1f);
			_1 = 0.5f;
			_1 = 0f;
			break;
		case EDir.PositiveY:
			_1 = new Vector3(1f, 0f, -1f);
			_1 = 1f;
			_1 = 0.5f;
			break;
		case EDir.NegativeX:
			_1 = new Vector3(1f, 0f, 1f);
			_1 = 1.5f;
			_1 = 1f;
			break;
		case EDir.NegativeY:
			_1 = new Vector3(-1f, 0f, 1f);
			_1 = 2f;
			_1 = 1.5f;
			break;
		}
		_1 /= 2f;
		_1 *= (float)Math.PI;
		_1 *= (float)Math.PI;
	}

	private void GetAntiClockParam(EDir _1, out Vector3 _1, out float _1, out float _1)
	{
		_1 = Vector3.zero;
		_1 = 0f;
		_1 = 0f;
		switch (_1)
		{
		case EDir.PositiveX:
			_1 = new Vector3(-1f, 0f, 1f);
			_1 = 1.5f;
			_1 = 2f;
			break;
		case EDir.PositiveY:
			_1 = new Vector3(-1f, 0f, -1f);
			_1 = 0f;
			_1 = 0.5f;
			break;
		case EDir.NegativeX:
			_1 = new Vector3(1f, 0f, -1f);
			_1 = 0.5f;
			_1 = 1f;
			break;
		case EDir.NegativeY:
			_1 = new Vector3(1f, 0f, 1f);
			_1 = 1f;
			_1 = 1.5f;
			break;
		}
		_1 /= 2f;
		_1 *= (float)Math.PI;
		_1 *= (float)Math.PI;
	}

	private bool TickMoveCircle(Vector3 _1, float _1, float _1, float _1, float _1, bool _1, out Vector3 _1, out Vector3 _1, out float _1)
	{
		_1 -= _1;
		float t = Mathf.Clamp01(_1 / _1);
		float num = Mathf.Lerp(_1, _1, t);
		float num2 = num;
		num2 = ((!_1) ? (num2 + (float)Math.PI / 2f) : (num2 - (float)Math.PI / 2f));
		_1 += new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num)) * m_gridHalfSize;
		_1 = new Vector3(Mathf.Cos(num2), 0f, Mathf.Sin(num2));
		if (_1 < 0f)
		{
			_1 = 0f;
			return false;
		}
		return true;
	}

	private Vector3 GetMoveVecNormalized(EDir _1)
	{
		Vector3 zero = Vector3.zero;
		bool flag = (int)_1 % 2 == 0;
		bool flag2 = (int)_1 / 2 == 0;
		if (flag)
		{
			zero.x = (flag2 ? 1 : (-1));
		}
		else
		{
			zero.z = (flag2 ? 1 : (-1));
		}
		return zero;
	}

	private bool TickMoveLine(Vector3 _1, Vector3 _1, float _1, float _1, out Vector3 _1, out Vector3 _1, out float _1)
	{
		_1 -= _1;
		float t = Mathf.Clamp01(_1 / _1);
		_1 = Vector3.Lerp(_1, _1, t);
		_1 -= _1;
		if (_1 < 0f)
		{
			_1 = 0f;
			return false;
		}
		return true;
	}
}
