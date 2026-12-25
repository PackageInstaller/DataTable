using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaTeleport : DramaBase
{
	private DramaTeleportType m_teleportType;

	private float m_duration;

	private bool m_isStart;

	private float m_curTime;

	private SceneActorBase m_actor;

	public int actorId;

	public Grid2D targetPos;

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "teleportType")
		{
			p2 = (int)m_teleportType;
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

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "teleportType")
		{
			m_teleportType = (DramaTeleportType)p2;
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

	public override bool ParseData()
	{
		bool result = TryGet("teleportType", ref m_teleportType);
		base.ParseData();
		return result;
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
		switch (m_teleportType)
		{
		case DramaTeleportType.RootMotionMove:
			StartRootMotion();
			break;
		case DramaTeleportType.ActorMove:
			StartActorMove();
			break;
		}
	}

	protected override void OnTick(float p1)
	{
		base.OnTick(p1);
		m_curTime += p1;
		switch (m_teleportType)
		{
		case DramaTeleportType.RootMotionMove:
			TickRootMotion(p1);
			break;
		case DramaTeleportType.ActorMove:
			TickActorMove(p1);
			break;
		}
		if (m_curTime > m_duration)
		{
			m_actor.BattleActorInfo.RawLocation = targetPos;
			m_actor.BattleActorInfo._0024vTb(m_actor.BattleActorInfo.RawLocation);
			m_actor.SetActorPosition(targetPos);
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(m_actor.ActorId);
			mbCheckEnd = true;
		}
	}

	private void StartRootMotion()
	{
		m_actor.LookAtGrid2D(targetPos);
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(targetPos);
		Vector3 posFollowGrid2D2 = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_actor.BattleActorInfo.RawLocation);
		Vector3 vector = posFollowGrid2D - posFollowGrid2D2;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		m_actor.SetHorizontalMotionRootRatio(magnitude);
	}

	private void TickRootMotion(float p1)
	{
	}

	private void StartActorMove()
	{
	}

	private void TickActorMove(float p1)
	{
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(targetPos);
		Vector3 p2 = Vector3.Lerp(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_actor.BattleActorInfo.RawLocation), posFollowGrid2D, (m_duration < float.Epsilon) ? 1f : Mathf.Clamp01(m_curTime / m_duration));
		m_actor.transform.position = SceneUtility.GetPhysicsGroundPosition(p2);
	}
}
