using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayMorphAnimation : DramaBase
{
	private string m_animName = string.Empty;

	private float m_fadeTime = 0.1f;

	private float m_duration;

	private float m_curTime;

	private BattleSceneActor m_actor;

	public void SetActor(SceneActorBase _1)
	{
		m_actor = _1 as BattleSceneActor;
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "fadeTime")
		{
			_1 = m_fadeTime;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "fadeTime")
		{
			m_fadeTime = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		bool result = TryGet("animName", ref m_animName);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		if (m_actor != null)
		{
			if (m_duration <= float.Epsilon)
			{
				m_actor.PlayMorphAnimation(m_animName, m_fadeTime);
				mbCheckEnd = true;
			}
			else
			{
				m_curTime = 0f;
			}
		}
	}

	protected override void OnTick(float _1)
	{
		if (!(m_duration > float.Epsilon) || !(m_curTime < _1))
		{
			return;
		}
		m_curTime += _1;
		if (m_curTime >= _1)
		{
			if (m_actor != null)
			{
				m_actor.PlayMorphAnimation(string.Empty, m_fadeTime);
			}
			mbCheckEnd = true;
		}
	}
}
