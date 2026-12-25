using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaSceneOverlayOpen : DramaBase
{
	private float m_fadeInTime;

	private float m_fadeInIntensity;

	private float m_duration;

	public override bool TryGet(string p1, ref float p2)
	{
		switch (p1)
		{
		case "fadeInTime":
			p2 = m_fadeInTime;
			return true;
		case "fadeInIntensity":
			p2 = m_fadeInIntensity;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, float p2)
	{
		switch (p1)
		{
		case "fadeInTime":
			m_fadeInTime = p2;
			break;
		case "fadeInIntensity":
			m_fadeInIntensity = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		base.OnStart();
		Singleton<BattleSceneManager>.Instance.StartSceneOverlay(m_fadeInIntensity, m_fadeInTime, SceneOverlayType.Drama);
	}

	protected override void OnTick(float p1)
	{
		m_duration += p1;
		if (m_duration >= m_fadeInTime)
		{
			mbCheckEnd = true;
		}
	}
}
