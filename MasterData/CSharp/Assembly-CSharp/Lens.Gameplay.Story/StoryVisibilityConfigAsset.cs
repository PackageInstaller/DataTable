using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryVisibilityConfigAsset : StoryConfigBaseAsset
{
	[Serializable]
	public class IdData
	{
		public long id;

		public bool isShow;
	}

	[Serializable]
	public class IdDataTask : IdData
	{
		public int taskId;
	}

	public bool isHideAll;

	public List<EWorldObjectType> showTypes = new List<EWorldObjectType>();

	public List<EStoryNodeType> showNodeTypes = new List<EStoryNodeType>();

	[SerializeReference]
	public List<IdData> showIds = new List<IdData>();
}
