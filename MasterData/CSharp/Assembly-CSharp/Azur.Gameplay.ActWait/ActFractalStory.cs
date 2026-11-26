using System;
using System.Collections.Generic;

namespace Azur.Gameplay.ActWait;

public class ActFractalStory : ActWaitGroupData
{
	public List<int> storyList = new List<int>(8);

	public override void Init(EActWaitCreateOrigin origin, EActWaitObjectType type)
	{
		base.Init(origin, type);
	}

	public override void Clear()
	{
		base.Clear();
		storyList.Clear();
	}

	public override Type GetObjectType()
	{
		return GetType();
	}
}
