using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Drama;

public class DramaMoveTimelineObjPos : DramaBase
{
	[Serializable]
	public enum TargetType
	{
		SkillDestGrid
	}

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

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "targetType")
		{
			m_targetType = (TargetType)p2;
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
		PlayableDirector playableDirector = MonoSingleton<TimelineManager>.Instance.m_playableDirector;
		if (playableDirector != null && playableDirector.transform != null)
		{
			Vector3 posFollowGrid = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(targetPos.m_x, targetPos.m_y);
			playableDirector.transform.position = posFollowGrid;
		}
		base.OnStart();
		mbCheckEnd = true;
	}
}
