using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaSceneOverlayOpen : DramaBase
{
	private float m_fadeInTime;

	private float m_fadeInIntensity;

	private float m_duration;

	public override bool TryGet(string _1, ref float _1)
	{
		switch (_1)
		{
		case "fadeInTime":
			_1 = m_fadeInTime;
			return true;
		case "fadeInIntensity":
			_1 = m_fadeInIntensity;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, float _1)
	{
		switch (_1)
		{
		case "fadeInTime":
			m_fadeInTime = _1;
			break;
		case "fadeInIntensity":
			m_fadeInIntensity = _1;
			break;
		}
		base.Set(_1, _1);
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

	protected override void OnTick(float _1)
	{
		m_duration += _1;
		if (m_duration >= m_fadeInTime)
		{
			mbCheckEnd = true;
		}
	}
}
