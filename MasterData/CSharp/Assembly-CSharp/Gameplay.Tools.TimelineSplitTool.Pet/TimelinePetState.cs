using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.TimelineSplitTool.Pet;

public class TimelinePetState : TimelineState
{
	public Action<int> onSubDirectorStart;

	public List<string> petActorInfo = new List<string>();

	public double loopTime;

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
