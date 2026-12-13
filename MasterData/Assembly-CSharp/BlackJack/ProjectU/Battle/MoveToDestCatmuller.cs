using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class MoveToDestCatmuller
{
	private bool m_isRunning;

	private readonly BattleSceneActor m_sceneActor;

	private float m_fMiddleRatio = 0.707f;

	private Vector3[] m_catmuller;

	private float mfTick;

	private float mfDuration;

	private Action m_actionOnEnd;

	public bool isRunning => m_isRunning;

	public MoveToDestCatmuller(BattleSceneActor _1, IList<Vector3> _1, float _1, Action _1)
	{
		m_actionOnEnd = _1;
		m_sceneActor = _1;
		mfDuration = _1;
		m_isRunning = false;
		if (_1.Count > 1)
		{
			m_catmuller = CalcCatmuller(m_sceneActor.transform.position, _1);
			if (m_catmuller != null)
			{
				m_isRunning = true;
			}
		}
	}

	private Vector3[] CalcCatmuller(Vector3 _1, IList<Vector3> _1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		num2 = num + 1;
		num3 = num2 + 1;
		if (num2 < _1.Count)
		{
			Vector3 vector = default;
			vector = ((num3 != _1.Count) ? _1.get_Item(num3) : (2f * _1.get_Item(num2) - _1.get_Item(num)));
			Vector3 vector2 = Vector3.Lerp(0.5f * (_1.get_Item(num) + vector), _1.get_Item(num2), m_fMiddleRatio);
			Vector3 vector3 = 0.5f * (_1.get_Item(num) + _1.get_Item(num2));
			return new Vector3[3] { _1, vector3, vector2 };
		}
		return null;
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
		mfTick += _1;
		bool flag = mfTick > mfDuration;
		if (flag)
		{
			mfTick = mfDuration;
		}
		Vector3 vector = CatmullRom._0024Lqb(m_catmuller, mfTick / mfDuration);
		Vector3 vector2 = vector - m_sceneActor.transform.position;
		vector2.y = 0f;
		m_sceneActor.UpdateActorPhysicalDir(vector2, 0, _1: true);
		m_sceneActor.transform.position = vector;
		m_sceneActor.AdjustActorPhysicsHeight();
		if (flag)
		{
			StopRunning();
		}
	}

	private void StopRunning()
	{
		m_isRunning = false;
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}
}
