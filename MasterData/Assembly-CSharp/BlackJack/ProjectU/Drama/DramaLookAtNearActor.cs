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

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = m_duration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			m_duration = _1;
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
