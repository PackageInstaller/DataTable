using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FestivalSpActor : HomeActorBase
{
	public enum E_ActorState
	{
		E_Idle,
		E_Runing,
		E_Dialogue,
		E_Swim
	}

	public Action<FestivalSpActor> EventOnReachEnd;

	public bool m_isSwim;

	public E_ActorState m_actorState;

	public List<Vector3> m_destTransforms = new List<Vector3>();

	public int m_moveIndex;

	public ConfigDataFestiveHotSpringCharId m_charConf;

	public ConfigDataFestiveHotSpringWayPoint m_originWayPoint;

	public float m_stayLeftTime;

	public List<ConfigDataFestiveHotSpringWayPoint> m_movePoints = new List<ConfigDataFestiveHotSpringWayPoint>();

	public float m_speed = 1f;

	public GameObject m_wayPointDummy;

	public NormalSceneActor m_chrObj;

	public ConfigDataFestiveHotSpringWayPoint CurWayPointConf => m_movePoints.GetValueSafelyByLast(m_moveIndex);

	public void InitData(ConfigDataFestiveHotSpringCharId p1, ConfigDataFestiveHotSpringWayPoint p2, GameObject p3, bool p4, Action<FestivalSpActor> p5)
	{
		m_charConf = p1;
		m_wayPointDummy = p3;
		m_originWayPoint = p2;
		EventOnReachEnd = p5;
		m_isSwim = p4;
		OnInit();
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_chrObj = gameObject.GetOrAddComponent<NormalSceneActor>();
		m_destTransforms.Clear();
		m_movePoints.Clear();
		m_moveIndex = 0;
		InitWayPoint();
		if (!m_isSwim)
		{
			ChangeState(E_ActorState.E_Runing);
		}
		else
		{
			ChangeState(E_ActorState.E_Swim);
		}
	}

	private void ChangeState(E_ActorState p1, bool p2 = false)
	{
		if (m_actorState != p1 || p2)
		{
			m_actorState = p1;
			PlayDefaultAni();
		}
	}

	public void PlayDefaultAni(float p1 = 0f)
	{
		switch (m_actorState)
		{
		case E_ActorState.E_Idle:
			m_animator.ResetTrigger("WalkTrigger");
			m_animator.SetTrigger("NormalIdleTrigger");
			PlayAnimation("NormalIdle", p2: false, p1);
			break;
		case E_ActorState.E_Runing:
			m_animator.ResetTrigger("NormalIdleTrigger");
			m_animator.SetTrigger("WalkTrigger");
			PlayAnimation("WalkAndRun", p2: false, p1);
			break;
		case E_ActorState.E_Swim:
			if (CurWayPointConf != null && !string.IsNullOrEmpty(CurWayPointConf.DefaultAnimation))
			{
				PlayAnimation(CurWayPointConf.DefaultAnimation);
			}
			else
			{
				PlayAnimation("Story_Sit02", p2: false, p1);
			}
			break;
		case E_ActorState.E_Dialogue:
			break;
		}
	}

	protected override void OnTick()
	{
		float deltaTime = Time.deltaTime;
		if (m_actorState == E_ActorState.E_Runing)
		{
			CharacterMove(deltaTime);
		}
		else if (m_actorState == E_ActorState.E_Idle && !m_isSwim)
		{
			RotateNextPos(deltaTime);
			m_stayLeftTime -= deltaTime;
			if (m_stayLeftTime <= 0f && m_moveIndex >= m_destTransforms.Count)
			{
				OnReachEnd();
				m_stayLeftTime = float.MaxValue;
			}
		}
	}

	protected override void OnUnIt()
	{
		base.OnUnIt();
		SceneActorUtility.RemoveNormalSceneActor(m_chrObj);
	}

	private void RotateNextPos(float p1)
	{
		if (m_moveIndex < m_destTransforms.Count)
		{
			RotateChar(m_destTransforms.get_Item(m_moveIndex), p1);
		}
	}

	private void CharacterMove(float p1)
	{
		if (m_moveIndex >= m_destTransforms.Count)
		{
			return;
		}
		Vector3 vector = m_destTransforms.get_Item(m_moveIndex);
		ConfigDataFestiveHotSpringWayPoint configDataFestiveHotSpringWayPoint = m_movePoints.get_Item(m_moveIndex);
		Vector3 vector2 = vector - transform.position;
		float num = p1 * m_speed;
		Vector3 vector3 = vector2.normalized * num;
		Vector3 position = transform.position + vector3;
		transform.position = position;
		RotateChar(vector, p1);
		if (!(vector2.sqrMagnitude <= num * num))
		{
			return;
		}
		transform.position = vector;
		m_moveIndex++;
		if (m_moveIndex >= m_destTransforms.Count)
		{
			if (configDataFestiveHotSpringWayPoint.StayTime > 0)
			{
				m_stayLeftTime = (float)m_movePoints.get_Item(m_moveIndex).StayTime / 1000f;
				ChangeState(E_ActorState.E_Idle);
			}
			else
			{
				OnReachEnd();
			}
		}
	}

	private void RotateChar(Vector3 p1, float p2)
	{
		Quaternion b = Quaternion.LookRotation(p1 - transform.position);
		transform.rotation = Quaternion.Lerp(transform.rotation, b, 1f * p2);
	}

	private void OnReachEnd()
	{
		EventOnReachEnd?.Invoke(this);
		EventOnReachEnd = null;
	}

	protected void InitWayPoint()
	{
		ConfigDataFestiveHotSpringWayPoint configDataFestiveHotSpringWayPoint = m_originWayPoint;
		int num = 0;
		while (configDataFestiveHotSpringWayPoint != null && num < 30)
		{
			m_movePoints.Add(configDataFestiveHotSpringWayPoint);
			GameObject gameObject = UIUtility.FindChildGameObject(m_wayPointDummy, configDataFestiveHotSpringWayPoint.WayPointName);
			if (gameObject != null)
			{
				m_destTransforms.Add(gameObject.transform.position);
			}
			configDataFestiveHotSpringWayPoint = ConfigDataLoader.Instance.GetConfigDataFestiveHotSpringWayPoint(configDataFestiveHotSpringWayPoint.NextWayPoint);
			num++;
		}
		if (m_destTransforms.Count > 0)
		{
			transform.position = m_destTransforms.get_Item(0);
		}
		if (m_actorState != E_ActorState.E_Swim)
		{
			m_moveIndex = 1;
		}
	}
}
