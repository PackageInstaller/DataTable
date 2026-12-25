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

	public MoveToDestCatmuller(BattleSceneActor p1, IList<Vector3> p2, float p3, Action p4)
	{
		m_actionOnEnd = p4;
		m_sceneActor = p1;
		mfDuration = p3;
		m_isRunning = false;
		if (p2.Count > 1)
		{
			m_catmuller = CalcCatmuller(m_sceneActor.transform.position, p2);
			if (m_catmuller != null)
			{
				m_isRunning = true;
			}
		}
	}

	private Vector3[] CalcCatmuller(Vector3 p1, IList<Vector3> p2)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		num2 = num + 1;
		num3 = num2 + 1;
		if (num2 < p2.Count)
		{
			Vector3 vector = default;
			vector = ((num3 != p2.Count) ? p2.get_Item(num3) : (2f * p2.get_Item(num2) - p2.get_Item(num)));
			Vector3 vector2 = Vector3.Lerp(0.5f * (p2.get_Item(num) + vector), p2.get_Item(num2), m_fMiddleRatio);
			Vector3 vector3 = 0.5f * (p2.get_Item(num) + p2.get_Item(num2));
			return new Vector3[3] { p1, vector3, vector2 };
		}
		return null;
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
		mfTick += p1;
		bool flag = mfTick > mfDuration;
		if (flag)
		{
			mfTick = mfDuration;
		}
		Vector3 vector = CatmullRom._0024tQb(m_catmuller, mfTick / mfDuration);
		Vector3 p2 = vector - m_sceneActor.transform.position;
		p2.y = 0f;
		m_sceneActor.UpdateActorPhysicalDir(p2, 0, p3: true);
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
