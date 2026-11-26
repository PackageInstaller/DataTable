using System;
using UnityEngine;

namespace Gameplay.Tools.TimelineSplitTool.Common;

public class TimelineCommonState : TimelineState
{
	public Action<int> onSubDirectorStart;

	protected override void OnInit()
	{
		foreach (TimelineBindData timelineBindData in timelineBindDatas)
		{
			timelineBindData.Init();
			timelineBindData.onPlayableStart = OnPlayanlePlayed;
		}
	}

	private void OnPlayanlePlayed(TimelineBindData bindData)
	{
		if (onSubDirectorStart != null)
		{
			onSubDirectorStart(bindData.guid);
		}
	}

	public void SetDirectorBinding(string path, GameObject bindGO)
	{
		foreach (TimelineBindData timelineBindData in timelineBindDatas)
		{
			timelineBindData.SetDirectorBinding(path, bindGO);
		}
	}

	public override void OnSetCamera(Camera camera)
	{
		FollowMainCamera[] componentsInChildren = gameObject.GetComponentsInChildren<FollowMainCamera>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].camera = camera;
		}
	}
}
