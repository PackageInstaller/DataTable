using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.DormProcess;

public class DormProcessDynaParam : IClass
{
	public List<IDormProcessTrackParam> TrackParamList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int StoryId { get; set; }

	public Action<int> OnStoryEndEvent { get; set; }

	public Action<int> OnFragEndEvent { get; set; }

	public void OnReset()
	{
		StoryId = 0;
		TrackParamList = null;
	}

	public void OnAddTrackParam(IDormProcessTrackParam param)
	{
		if (TrackParamList == null)
		{
			TrackParamList = new List<IDormProcessTrackParam>();
		}
		TrackParamList.Add(param);
	}
}
