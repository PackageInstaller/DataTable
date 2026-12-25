using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaSceneOverlayClose : DramaBase
{
	private float m_fadeOutTime;

	private float m_duration;

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "fadeOutTime")
		{
			p2 = m_fadeOutTime;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "fadeOutTime")
		{
			m_fadeOutTime = p2;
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
		Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(m_fadeOutTime, SceneOverlayType.Drama);
	}

	protected override void OnTick(float p1)
	{
		m_duration += p1;
		if (m_duration >= m_fadeOutTime)
		{
			mbCheckEnd = true;
		}
	}
}
