using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTower3DController : UIControllerBase
{
	public Animator m_3dHero;

	public Camera m_3dCamera;

	public BattleSceneOverlay m_battleScene;

	private readonly string m_idle = "NormalIdle";

	private readonly string m_run = "WalkMapAndRun";

	private readonly string m_runTrigger = "WalkMapTrigger";

	private readonly string m_idleTrigger = "NormalIdleTrigger";

	private readonly string m_runSpeed = "Direction";

	public Vector3 m_3dHeroInitWorldPos { get; private set; }

	public void Awake()
	{
		m_3dCamera = GetComponentInChildren<Camera>();
		m_3dHero = GetComponentInChildren<Animator>();
		m_battleScene = GetComponentInChildren<BattleSceneOverlay>();
		m_3dHeroInitWorldPos = m_3dHero.transform.position;
	}

	public void StartOrResume()
	{
		if (null != m_battleScene)
		{
			m_battleScene.UpdateSceneGlobalParam();
		}
	}

	public void SetPosition(Vector3 p1)
	{
		if (!(null == m_3dHero))
		{
			m_3dHero.transform.position = p1;
		}
	}

	public void Run()
	{
		if (!(null == m_3dHero) && (!m_3dHero.GetCurrentAnimatorStateInfo(0).IsName(m_run) || m_3dHero.IsInTransition(0)) && !m_3dHero.IsInTransition(0))
		{
			m_3dHero.ResetTrigger(m_idleTrigger);
			m_3dHero.SetTrigger(m_runTrigger);
			m_3dHero.SetFloat(m_runSpeed, 1f);
		}
	}

	public void Idle()
	{
		if (!(null == m_3dHero) && (!m_3dHero.GetCurrentAnimatorStateInfo(0).IsName(m_idle) || m_3dHero.IsInTransition(0)))
		{
			m_3dHero.ResetTrigger(m_runTrigger);
			m_3dHero.SetTrigger(m_idleTrigger);
		}
	}
}
