using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayMorphAnimation : DramaBase
{
	private string m_animName = string.Empty;

	private float m_fadeTime = 0.1f;

	private float m_duration;

	private float m_curTime;

	private BattleSceneActor m_actor;

	public void SetActor(SceneActorBase p1)
	{
		m_actor = p1 as BattleSceneActor;
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "fadeTime")
		{
			p2 = m_fadeTime;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "fadeTime")
		{
			m_fadeTime = p2;
		}
		base.Set(p1, p2);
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

	protected override void OnTick(float p1)
	{
		if (!(m_duration > float.Epsilon) || !(m_curTime < p1))
		{
			return;
		}
		m_curTime += p1;
		if (m_curTime >= p1)
		{
			if (m_actor != null)
			{
				m_actor.PlayMorphAnimation(string.Empty, m_fadeTime);
			}
			mbCheckEnd = true;
		}
	}
}
