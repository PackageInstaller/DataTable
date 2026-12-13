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

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "targetType")
		{
			_1 = (int)m_targetType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		switch (_1)
		{
		case "durationTime":
			_1 = m_durationTime;
			return true;
		case "durationFrame":
			_1 = m_durationFrame;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "targetType")
		{
			m_targetType = (TargetType)_1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		switch (_1)
		{
		case "durationTime":
			m_durationTime = _1;
			break;
		case "durationFrame":
			m_durationFrame = _1;
			break;
		}
		base.Set(_1, _1);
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
		float num = ((!(m_durationFrame > 0f)) ? m_durationTime : (m_durationFrame / 30f));
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPosByTime(posFollowGrid, num);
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
			float num = ((!(m_durationFrame > 0f)) ? m_durationTime : (m_durationFrame / 30f));
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPosByTime(posFollowGrid, num);
		}
		base.OnStart();
		mbCheckEnd = true;
	}
}
