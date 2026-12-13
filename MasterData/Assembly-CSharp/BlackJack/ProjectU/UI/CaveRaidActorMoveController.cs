using System;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidActorMoveController : MonoBehaviour
{
	private enum EState
	{
		None,
		Enter,
		StartLerp,
		Move,
		EndLerp,
		ExitLerp,
		Exit,
		End,
		End2
	}

	[SerializeField]
	private float m_speed;

	[SerializeField]
	private Transform m_enterTrans;

	[SerializeField]
	private Transform m_exitTrans;

	[SerializeField]
	private Transform m_stayTrans;

	[SerializeField]
	private Transform m_objTrans;

	[SerializeField]
	private float m_startLerpTime;

	[SerializeField]
	private float m_stopLerpTime;

	private float m_targetPos;

	private Vector3 m_startPos2;

	private Vector3 m_targetPos2;

	private float m_curTime;

	private float m_startPos;

	private float m_totalTime;

	private bool m_needStartLerp;

	private Action m_actionOnEnd;

	private EState m_state;

	private ICaveRaidScene m_sceneTask;

	private float startLerpTime
	{
		get
		{
			if (!m_needStartLerp)
			{
				return 0f;
			}
			return m_startLerpTime;
		}
	}

	public void Init(ICaveRaidScene _1)
	{
		m_sceneTask = _1;
	}

	public void Enter(Action _1, bool _1 = false)
	{
		m_state = ((!_1) ? EState.Enter : EState.End2);
		m_curTime = 0f;
		m_actionOnEnd = _1;
		m_startPos2 = m_enterTrans.position;
		m_targetPos2 = m_stayTrans.position;
		m_totalTime = Vector3.Distance(m_startPos2, m_targetPos2) / m_speed;
		StartActorMove(_1: false);
		Tick(0f);
	}

	public void Exit(Action _1, bool _1 = false)
	{
		m_state = (_1 ? EState.End2 : EState.ExitLerp);
		m_curTime = 0f;
		m_actionOnEnd = _1;
		m_startPos2 = m_stayTrans.position;
		m_targetPos2 = m_exitTrans.position;
		m_totalTime = m_startLerpTime;
		StartActorMove();
		Tick(0f);
	}

	public void ResetState()
	{
		m_actionOnEnd = null;
		m_state = EState.None;
	}

	public void PrepareEnter()
	{
		SetActorPos(m_enterTrans.position);
	}

	public void Move(float _1, bool _1, Action _1, bool _1 = false)
	{
		m_state = (_1 ? EState.End : EState.StartLerp);
		m_curTime = 0f;
		m_actionOnEnd = _1;
		m_targetPos = _1;
		m_needStartLerp = _1;
		m_startPos = GetPos();
		if (_1)
		{
			StopActorMove(_1: false);
		}
		else
		{
			StartActorMove();
		}
		Tick(0f);
	}

	public void Tick(float _1)
	{
		if (m_state == EState.None)
		{
			return;
		}
		if (m_state == EState.StartLerp)
		{
			m_curTime += _1;
			if (!m_needStartLerp)
			{
				m_curTime = 0f;
				m_state = EState.Move;
				Tick(_1);
			}
			else if (m_curTime > startLerpTime)
			{
				float num = m_curTime - startLerpTime;
				m_curTime = 0f;
				m_state = EState.Move;
				Tick(num);
			}
			else
			{
				float num2 = 0.5f * m_speed / startLerpTime * m_curTime * m_curTime;
				SetPos(m_startPos + num2);
			}
		}
		else if (m_state == EState.Move)
		{
			float num3 = (m_targetPos - m_startPos - 0.5f * m_speed * (startLerpTime + m_stopLerpTime)) / m_speed;
			m_curTime += _1;
			if (m_curTime > num3)
			{
				float num4 = m_curTime - num3;
				m_curTime = 0f;
				m_state = EState.EndLerp;
				StopActorMove();
				Tick(num4);
			}
			else
			{
				float num5 = 0.5f * m_speed * startLerpTime + m_speed * m_curTime;
				SetPos(m_startPos + num5);
			}
		}
		else if (m_state == EState.EndLerp)
		{
			m_curTime += _1;
			if (m_curTime > m_stopLerpTime)
			{
				End();
				return;
			}
			float pos = m_targetPos - 0.5f * m_speed * m_stopLerpTime + m_speed * m_curTime - 0.5f * m_speed / m_stopLerpTime * m_curTime * m_curTime;
			SetPos(pos);
		}
		else if (m_state == EState.End)
		{
			m_state = EState.None;
			SetPos(m_targetPos);
			NotifyEnd();
		}
		else if (m_state == EState.ExitLerp)
		{
			m_curTime += _1;
			float num6 = m_speed * m_startLerpTime / 2f;
			float num7 = Vector3.Distance(m_startPos2, m_targetPos2);
			if (m_curTime >= m_totalTime)
			{
				float num8 = m_curTime - m_totalTime;
				m_state = EState.Exit;
				m_totalTime = (num7 - num6) / m_speed;
				m_curTime = 0f;
				Tick(num8);
			}
			else
			{
				float num9 = m_curTime * m_curTime / m_totalTime / m_totalTime;
				SetActorPos(Vector3.Lerp(m_startPos2, m_targetPos2, num9 * num6 / num7));
			}
		}
		else if (m_state == EState.Exit)
		{
			m_curTime += _1;
			float num10 = m_speed * m_startLerpTime / 2f;
			float num11 = Vector3.Distance(m_startPos2, m_targetPos2);
			float num12 = m_curTime / m_totalTime;
			if (m_curTime >= m_totalTime)
			{
				End2();
			}
			else
			{
				SetActorPos(Vector3.Lerp(m_startPos2, m_targetPos2, (num12 * (num11 - num10) + num10) / num11));
			}
		}
		else if (m_state == EState.Enter)
		{
			m_curTime += _1;
			float t = m_curTime / m_totalTime;
			if (m_curTime >= m_totalTime)
			{
				End2();
			}
			else
			{
				SetActorPos(Vector3.Lerp(m_startPos2, m_targetPos2, t));
			}
		}
		else if (m_state == EState.End2)
		{
			m_state = EState.None;
			SetActorPos(m_targetPos2);
			NotifyEnd();
		}
	}

	private float GetPos()
	{
		return m_sceneTask.GetPos();
	}

	private void SetPos(float _1)
	{
		m_sceneTask.SetPos(_1);
		Singleton<EventManager>.Instance._0024VNb(EventID.CaveRaid_ScrollPosUpdate, _1);
	}

	private void SetActorPos(Vector3 _1)
	{
		m_sceneTask.SetActorPos(_1);
	}

	private void StartActorMove(bool _1 = true)
	{
		m_sceneTask.StartActorMove(_1 ? startLerpTime : 0f);
	}

	private void StopActorMove(bool _1 = true)
	{
		m_sceneTask.StopActorMove(_1 ? m_stopLerpTime : 0f);
	}

	private void End()
	{
		m_state = EState.End;
		Tick(0f);
	}

	private void End2()
	{
		m_state = EState.End2;
		Tick(0f);
	}

	private void NotifyEnd()
	{
		if (m_actionOnEnd != null)
		{
			Action actionOnEnd = m_actionOnEnd;
			m_actionOnEnd = null;
			actionOnEnd();
		}
	}
}
