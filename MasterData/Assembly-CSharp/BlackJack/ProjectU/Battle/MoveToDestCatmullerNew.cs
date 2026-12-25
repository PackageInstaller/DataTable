using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class MoveToDestCatmullerNew
{
	private delegate bool DelegateTick(Vector3 p1, EDir p2, float p3, out Vector3 p4, out Vector3 p5, out float p6);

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

		public bool Tick(float p1, out Vector3 p2, out Vector3 p3, out float p4)
		{
			isStarted = true;
			if (actionOnTick == null)
			{
				p2 = Vector3.zero;
				p3 = Vector3.zero;
				p4 = 0f;
				return false;
			}
			curTime += p1;
			return actionOnTick(gridCenterPos, dir, curTime, out p2, out p3, out p4);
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

	public void Init(BattleSceneActor p1, IList<Grid2D> p2, List<List<BattleGrid>> p3, float p4, bool p5, Action p6)
	{
		m_actionOnEnd = p6;
		m_sceneActor = p1;
		m_isContinueMove = p5;
		m_speed = p4;
		m_isRunning = true;
		m_curIndex = 0;
		if (p2.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < p2.Count; i++)
		{
			Grid2D grid2D = p2.get_Item(i);
			bool flag = i != 0;
			bool flag2 = i < p2.Count - 1;
			Grid2D p7 = default;
			Grid2D p8 = default;
			if (flag)
			{
				p8 = p2.get_Item(i - 1);
			}
			if (flag2)
			{
				p7 = p2.get_Item(i + 1);
			}
			DelegateTick delegateTick = null;
			EDir eDir = EDir.None;
			if (!flag)
			{
				if (flag2)
				{
					eDir = GetDir(grid2D, p7);
					delegateTick = TickMoveHalfLineStart;
				}
			}
			else if (flag2)
			{
				eDir = GetDir(p8, grid2D);
				EDir dir = GetDir(grid2D, p7);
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
				eDir = GetDir(p8, grid2D);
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
			gridTickInfo.showPath = p3.GetValueSafely(i - 1);
			gridTickInfo.curTime = 0f;
			m_list.Add(gridTickInfo);
		}
	}

	public void Tick(float p1)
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
		float p2 = p1;
		for (int i = m_curIndex; i < m_list.Count; i++)
		{
			GridTickInfo gridTickInfo = m_list.get_Item(i);
			if (gridTickInfo.actionOnTick != null)
			{
				if (!gridTickInfo.isStarted)
				{
					_ = m_curIndex;
				}
				bool flag = gridTickInfo.Tick(p2, out var p3, out var p4, out p2);
				m_sceneActor.UpdateActorPhysicalDir(p4, 0, p3: true);
				m_sceneActor.transform.position = p3;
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
					Singleton<EventManager>.Instance._0024cOb(EventID.PreviewSceneActorRideShiChange, m_sceneActor.ActorId, (valueSafely.showPath != null) ? valueSafely.showPath.Count : 0);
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

	private EDir GetDir(Grid2D p1, Grid2D p2)
	{
		if (p1.m_x == p2.m_x)
		{
			if (p2.m_y == p1.m_y + 1)
			{
				return EDir.PositiveY;
			}
			if (p2.m_y == p1.m_y - 1)
			{
				return EDir.NegativeY;
			}
		}
		else if (p1.m_y == p2.m_y)
		{
			if (p2.m_x == p1.m_x + 1)
			{
				return EDir.PositiveX;
			}
			if (p2.m_x == p1.m_x - 1)
			{
				return EDir.NegativeX;
			}
		}
		return EDir.None;
	}

	private bool TickMoveHalfLineStart(Vector3 p1, EDir p2, float p3, out Vector3 p4, out Vector3 p5, out float p6)
	{
		float p7 = m_gridHalfSize / m_speed;
		Vector3 moveVecNormalized = GetMoveVecNormalized(p2);
		Vector3 p8 = p1 + moveVecNormalized * m_gridHalfSize;
		return TickMoveLine(p1, p8, p3, p7, out p4, out p5, out p6);
	}

	private bool TickMoveHalfLineEnd(Vector3 p1, EDir p2, float p3, out Vector3 p4, out Vector3 p5, out float p6)
	{
		float p7 = m_gridHalfSize / m_speed;
		Vector3 moveVecNormalized = GetMoveVecNormalized(p2);
		Vector3 p8 = p1 - moveVecNormalized * m_gridHalfSize;
		return TickMoveLine(p8, p1, p3, p7, out p4, out p5, out p6);
	}

	private bool TickMoveWholeLine(Vector3 p1, EDir p2, float p3, out Vector3 p4, out Vector3 p5, out float p6)
	{
		float p7 = m_gridSize / m_speed;
		Vector3 moveVecNormalized = GetMoveVecNormalized(p2);
		Vector3 p8 = p1 - moveVecNormalized * m_gridHalfSize;
		Vector3 p9 = p1 + moveVecNormalized * m_gridHalfSize;
		return TickMoveLine(p8, p9, p3, p7, out p4, out p5, out p6);
	}

	private bool TickMoveClock(Vector3 p1, EDir p2, float p3, out Vector3 p4, out Vector3 p5, out float p6)
	{
		float p7 = (float)Math.PI * 2f * m_gridHalfSize / 4f / m_speed;
		GetClockParam(p2, out var p8, out var p9, out var p10);
		return TickMoveCircle(p1 + p8, p9, p10, p3, p7, p6: true, out p4, out p5, out p6);
	}

	private bool TickMoveAntiClock(Vector3 p1, EDir p2, float p3, out Vector3 p4, out Vector3 p5, out float p6)
	{
		float p7 = (float)Math.PI * 2f * m_gridHalfSize / 4f / m_speed;
		GetAntiClockParam(p2, out var p8, out var p9, out var p10);
		return TickMoveCircle(p1 + p8, p9, p10, p3, p7, p6: false, out p4, out p5, out p6);
	}

	private void GetClockParam(EDir p1, out Vector3 p2, out float p3, out float p4)
	{
		p2 = Vector3.zero;
		p3 = 0f;
		p4 = 0f;
		switch (p1)
		{
		case EDir.PositiveX:
			p2 = new Vector3(-1f, 0f, -1f);
			p3 = 0.5f;
			p4 = 0f;
			break;
		case EDir.PositiveY:
			p2 = new Vector3(1f, 0f, -1f);
			p3 = 1f;
			p4 = 0.5f;
			break;
		case EDir.NegativeX:
			p2 = new Vector3(1f, 0f, 1f);
			p3 = 1.5f;
			p4 = 1f;
			break;
		case EDir.NegativeY:
			p2 = new Vector3(-1f, 0f, 1f);
			p3 = 2f;
			p4 = 1.5f;
			break;
		}
		p2 /= 2f;
		p3 *= (float)Math.PI;
		p4 *= (float)Math.PI;
	}

	private void GetAntiClockParam(EDir p1, out Vector3 p2, out float p3, out float p4)
	{
		p2 = Vector3.zero;
		p3 = 0f;
		p4 = 0f;
		switch (p1)
		{
		case EDir.PositiveX:
			p2 = new Vector3(-1f, 0f, 1f);
			p3 = 1.5f;
			p4 = 2f;
			break;
		case EDir.PositiveY:
			p2 = new Vector3(-1f, 0f, -1f);
			p3 = 0f;
			p4 = 0.5f;
			break;
		case EDir.NegativeX:
			p2 = new Vector3(1f, 0f, -1f);
			p3 = 0.5f;
			p4 = 1f;
			break;
		case EDir.NegativeY:
			p2 = new Vector3(1f, 0f, 1f);
			p3 = 1f;
			p4 = 1.5f;
			break;
		}
		p2 /= 2f;
		p3 *= (float)Math.PI;
		p4 *= (float)Math.PI;
	}

	private bool TickMoveCircle(Vector3 p1, float p2, float p3, float p4, float p5, bool p6, out Vector3 p7, out Vector3 p8, out float p9)
	{
		p9 = p4 - p5;
		float t = Mathf.Clamp01(p4 / p5);
		float num = Mathf.Lerp(p2, p3, t);
		float num2 = num;
		num2 = ((!p6) ? (num2 + (float)Math.PI / 2f) : (num2 - (float)Math.PI / 2f));
		p7 = p1 + new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num)) * m_gridHalfSize;
		p8 = new Vector3(Mathf.Cos(num2), 0f, Mathf.Sin(num2));
		if (p9 < 0f)
		{
			p9 = 0f;
			return false;
		}
		return true;
	}

	private Vector3 GetMoveVecNormalized(EDir p1)
	{
		Vector3 zero = Vector3.zero;
		bool flag = (int)p1 % 2 == 0;
		bool flag2 = (int)p1 / 2 == 0;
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

	private bool TickMoveLine(Vector3 p1, Vector3 p2, float p3, float p4, out Vector3 p5, out Vector3 p6, out float p7)
	{
		p7 = p3 - p4;
		float t = Mathf.Clamp01(p3 / p4);
		p5 = Vector3.Lerp(p1, p2, t);
		p6 = p2 - p1;
		if (p7 < 0f)
		{
			p7 = 0f;
			return false;
		}
		return true;
	}
}
