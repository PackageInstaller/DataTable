using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaCameraFocusGrid : DramaBase
{
	[Serializable]
	public enum TargetType
	{
		NearestTarget,
		SkillDestGrid,
		TeleportPos,
		NextOnHitTarget,
		Self
	}

	private float m_durationTime;

	private float m_durationFrame;

	private TargetType m_targetType;

	public Grid2D targetPos;

	public TargetType targetType => m_targetType;

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "targetType")
		{
			p2 = (int)m_targetType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		switch (p1)
		{
		case "durationTime":
			p2 = m_durationTime;
			return true;
		case "durationFrame":
			p2 = m_durationFrame;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "targetType")
		{
			m_targetType = (TargetType)p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		switch (p1)
		{
		case "durationTime":
			m_durationTime = p2;
			break;
		case "durationFrame":
			m_durationFrame = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		TryGet("targetType", ref m_targetType);
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		if (m_targetType == TargetType.NextOnHitTarget)
		{
			OnStartForNextOnHitTarget();
			return;
		}
		Vector3 posFollowGrid = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(targetPos.m_x, targetPos.m_y);
		float p = ((!(m_durationFrame > 0f)) ? m_durationTime : (m_durationFrame / 30f));
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPosByTime(posFollowGrid, p);
		base.OnStart();
		mbCheckEnd = true;
	}

	private void OnStartForNextOnHitTarget()
	{
		DramaOnHit nextDramaInTimeline = GetNextDramaInTimeline<DramaOnHit>();
		if (nextDramaInTimeline == null)
		{
			base.OnStart();
			mbCheckEnd = true;
			return;
		}
		if (nextDramaInTimeline.m_onHitInstances.Count > 0)
		{
			int targetId = nextDramaInTimeline.m_onHitInstances.get_Item(0).targetId;
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(targetId);
			if (!sceneActor)
			{
				base.OnStart();
				mbCheckEnd = true;
				return;
			}
			Grid2D rawLocation = sceneActor.BattleActorInfo.RawLocation;
			Vector3 posFollowGrid = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(rawLocation.m_x, rawLocation.m_y);
			float p = ((!(m_durationFrame > 0f)) ? m_durationTime : (m_durationFrame / 30f));
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPosByTime(posFollowGrid, p);
		}
		base.OnStart();
		mbCheckEnd = true;
	}
}
