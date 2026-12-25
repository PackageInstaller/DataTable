using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class SceneEclipseProcessClip : ActionProcessClip
{
	private Vector3 m_eclipseOriginPos;

	private bool m_eclipseDestroy;

	private int m_speed;

	private float m_duration;

	private float m_radius;

	private int m_style;

	private bool m_enable;

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessSceneEclipse actionProcessSceneEclipse))
		{
			End();
			return;
		}
		m_eclipseOriginPos = new Vector3(actionProcessSceneEclipse.m_position.X, 0f, actionProcessSceneEclipse.m_position.Y);
		if (Singleton<BattleSceneManager>.Instance.BattleMapInfo != null)
		{
			m_eclipseOriginPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(actionProcessSceneEclipse.m_position.X, actionProcessSceneEclipse.m_position.Y);
		}
		m_eclipseDestroy = actionProcessSceneEclipse.m_eclipseType == 2;
		m_speed = actionProcessSceneEclipse.m_speed;
		m_duration = (float)actionProcessSceneEclipse.m_duration / 1000f;
		m_radius = 0f;
		m_enable = true;
		m_style = actionProcessSceneEclipse.m_eclipseStyle + 1;
	}

	protected override void OnUpdate(float p1)
	{
		if (!m_enable)
		{
			return;
		}
		if (m_duration > 0f)
		{
			m_duration -= p1;
			if (m_eclipseDestroy)
			{
				m_radius += (float)m_speed * p1;
			}
			else
			{
				m_radius -= (float)m_speed * p1;
			}
			Singleton<BattleSceneManager>.Instance.UpdateSceneEclipse(m_eclipseOriginPos, m_radius, p3: true, m_style);
		}
		else
		{
			m_enable = false;
			m_radius = ((!m_eclipseDestroy) ? (-10000) : 0);
			Singleton<BattleSceneManager>.Instance.UpdateSceneEclipse(m_eclipseOriginPos, m_radius, !m_eclipseDestroy, m_style);
			End();
		}
	}
}
