using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaScreenColorReverse : DramaBase
{
	private float m_duration = 0.2f;

	private bool m_isGray;

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "IsGray")
		{
			_1 = m_isGray;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "Duration")
		{
			_1 = m_duration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "IsGray")
		{
			m_isGray = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "Duration")
		{
			m_duration = _1;
		}
		base.Set(_1, _1);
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
