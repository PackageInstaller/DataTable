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

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "teleportType")
		{
			_1 = (int)m_teleportType;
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
		if (_1 != null && _1 == "teleportType")
		{
			m_teleportType = (DramaTeleportType)_1;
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

	protected override void OnTick(float _1)
	{
		base.OnTick(_1);
		m_curTime += _1;
		switch (m_teleportType)
		{
		case DramaTeleportType.RootMotionMove:
			TickRootMotion(_1);
			break;
		case DramaTeleportType.ActorMove:
			TickActorMove(_1);
			break;
		}
		if (m_curTime > m_duration)
		{
			m_actor.BattleActorInfo.RawLocation = targetPos;
			m_actor.BattleActorInfo._0024jtb(m_actor.BattleActorInfo.RawLocation);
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

	private void TickRootMotion(float _1)
	{
	}

	private void StartActorMove()
	{
	}

	private void TickActorMove(float _1)
	{
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(targetPos);
		Vector3 vector = Vector3.Lerp(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_actor.BattleActorInfo.RawLocation), posFollowGrid2D, (m_duration < float.Epsilon) ? 1f : Mathf.Clamp01(m_curTime / m_duration));
		m_actor.transform.position = SceneUtility.GetPhysicsGroundPosition(vector);
	}
}
