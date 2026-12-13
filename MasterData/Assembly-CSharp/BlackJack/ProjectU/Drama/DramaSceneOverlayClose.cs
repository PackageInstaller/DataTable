using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaSceneOverlayClose : DramaBase
{
	private float m_fadeOutTime;

	private float m_duration;

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "fadeOutTime")
		{
			_1 = m_fadeOutTime;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "fadeOutTime")
		{
			m_fadeOutTime = _1;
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
		Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(m_fadeOutTime, SceneOverlayType.Drama);
	}

	protected override void OnTick(float _1)
	{
		m_duration += _1;
		if (m_duration >= m_fadeOutTime)
		{
			mbCheckEnd = true;
		}
	}
}
