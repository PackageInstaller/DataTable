using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaLookAtTarget : DramaBase
{
	private float m_duration;

	public DramaLookAtType lookAtType;

	private bool m_saveDirOnComplete;

	public Grid2D targetGrid;

	public int actorId;

	private SceneActorBase m_actor;

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "lookAtType")
		{
			p2 = (int)lookAtType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = m_duration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "saveDirOnComplete")
		{
			p2 = m_saveDirOnComplete;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "lookAtType")
		{
			lookAtType = (DramaLookAtType)p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			m_duration = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "saveDirOnComplete")
		{
			m_saveDirOnComplete = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		TryGet("lookAtType", ref lookAtType);
		TryGet("saveDirOnComplete", ref m_saveDirOnComplete);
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
			m_actor.LookAtGrid2D(sceneActor.BattleActorInfo.RawLocation, (int)(m_duration * 1000f), m_saveDirOnComplete);
		}
		else
		{
			m_actor.LookAtGrid2D(targetGrid, (int)(m_duration * 1000f), m_saveDirOnComplete);
		}
		if (!m_saveDirOnComplete)
		{
			m_actor.SaveActorCurrentDir();
		}
		mbCheckEnd = true;
	}
}
