using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerContext : MonoBehaviour
{
	private XuanYuanSwordTowerClimbTimeline m_climbTimeline;

	public int m_towerId;

	public int m_waypointId;

	public int m_waypointEventId;

	[Header("当前区域，默认1")]
	public int m_curArea = 1;

	[Header("当前区域塔总层数")]
	public int m_curAreaTotalSteps;

	[Header("当前层，默认0")]
	public int m_curAreaStep;

	[Header("速度，单位像素")]
	public float m_climbSpeed = 120f;

	[Header("原地跑动，单位秒")]
	public float m_runTime = 0.2f;

	[Header("跑动距离，单位米")]
	public float m_runDistance = 0.6f;

	[Header("位移跑动时间")]
	public float m_runDistanceTime = 0.5f;

	[Header("背景移动距离，单位比例")]
	public float m_bgscrollDistance = 0.05f;

	[Header("背景移动时间，单位秒")]
	public float m_bgscrollTime = 0.7f;

	private void Start()
	{
		m_climbTimeline = gameObject.GetComponentInParent<XuanYuanSwordTowerClimbTimeline>();
	}

	public void TestSetSteps()
	{
		m_climbTimeline.InitSteps(m_curAreaTotalSteps);
	}

	public void TestSetCurStep()
	{
		m_climbTimeline.SetCurStep(m_curAreaStep);
	}

	public void SetupTotalSteps(int _1)
	{
		m_curAreaTotalSteps = ((_1 < 1) ? 1 : _1);
	}

	public void SetupCurStep(int _1)
	{
		m_curAreaStep = Mathf.Clamp(_1, 0, m_curAreaTotalSteps);
	}
}
