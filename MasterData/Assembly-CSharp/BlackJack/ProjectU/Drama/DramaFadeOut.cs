using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaFadeOut : DramaBase
{
	private float m_fadeOutTime;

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
		if (p1 != null && p1 == "fadeOutTime")
		{
			p2 = m_fadeOutTime;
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
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actorId);
		m_duration = m_fadeOutTime;
		if (sceneActor != null)
		{
			sceneActor.SceneActorMaterialHandle.Transparent = ((m_duration <= 0.02f) ? SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide : SceneActorMaterialHandle.TransparentStruct.GraduallyHide);
			return;
		}
		mbCheckEnd = true;
		Debug.LogErrorFormat("{0} Actor Not Exist!", m_actorId);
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
