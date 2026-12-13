using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaLookAtTarget : DramaBase
{
	private float m_duration;

	public DramaLookAtType lookAtType;

	public Grid2D targetGrid;

	public int actorId;

	private SceneActorBase m_actor;

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "lookAtType")
		{
			_1 = (int)lookAtType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = m_duration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "lookAtType")
		{
			lookAtType = (DramaLookAtType)_1;
		}
		base.Set(_1, _1);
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
		TryGet("lookAtType", ref lookAtType);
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
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(targetGrid, ActorType.Actor);
		if (sceneActor != null && sceneActor.BattleActorInfo != null)
		{
			m_actor.LookAtGrid2D(sceneActor.BattleActorInfo.RawLocation, (int)(m_duration * 1000f));
		}
		else
		{
			m_actor.LookAtGrid2D(targetGrid, (int)(m_duration * 1000f));
		}
		m_actor.SaveActorCurrentDir();
		mbCheckEnd = true;
	}
}
