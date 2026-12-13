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

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "targetType")
		{
			_1 = (int)m_targetType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "targetType")
		{
			m_targetType = (TargetType)_1;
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
