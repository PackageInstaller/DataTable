using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaScreenColorReverse : DramaBase
{
	private float m_duration = 0.2f;

	private bool m_isGray;

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "IsGray")
		{
			p2 = m_isGray;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "Duration")
		{
			p2 = m_duration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "IsGray")
		{
			m_isGray = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "Duration")
		{
			m_duration = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		MonoSingleton<BattleSceneCameraManager>.Instance.UnitySceneColorReverse(m_duration, m_isGray);
		mbCheckEnd = true;
		base.OnStart();
	}
}
