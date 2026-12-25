using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaLookAtNearActor : DramaBase
{
	private float m_duration;

	public Grid2D targetGrid;

	public int actorId;

	private SceneActorBase m_actor;

	private SceneActorBase m_nearActor;

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = m_duration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			m_duration = p2;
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
		m_actor = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		if (m_actor == null)
		{
			mbCheckEnd = true;
			return;
		}
		m_nearActor = BattleSceneActorManager.Instance.GetSceneActorNearGrid(targetGrid);
		if (m_nearActor != null && m_nearActor.BattleActorInfo != null)
		{
			m_actor.LookAtGrid2D(m_nearActor.BattleActorInfo.RawLocation, (int)(m_duration * 1000f));
		}
		mbCheckEnd = true;
	}
}
