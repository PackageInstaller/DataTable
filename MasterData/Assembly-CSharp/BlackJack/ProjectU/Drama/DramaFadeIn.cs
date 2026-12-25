using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaFadeIn : DramaBase
{
	private float m_fadeInTime;

	private int m_actorId;

	private float m_duration;

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "actorId")
		{
			p2 = m_actorId;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "fadeInTime")
		{
			p2 = m_fadeInTime;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "actorId")
		{
			m_actorId = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "fadeInTime")
		{
			m_fadeInTime = p2;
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
		m_duration = m_fadeInTime;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actorId);
		if (sceneActor != null)
		{
			sceneActor.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.GraduallyShow;
			return;
		}
		mbCheckEnd = true;
		Debug.LogError("Can't Find Actor: " + m_actorId);
	}

	protected override void OnTick(float p1)
	{
		if (!mbCheckEnd)
		{
			m_duration -= p1;
			if (m_duration <= 0f)
			{
				mbCheckEnd = true;
			}
		}
	}
}
