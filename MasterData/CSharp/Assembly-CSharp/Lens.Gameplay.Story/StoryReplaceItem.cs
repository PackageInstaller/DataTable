using System;
using Azur.Gameplay.Story;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryReplaceItem
{
	public StoryReplaceType replaceType;

	public Transform target;

	[HideInInspector]
	public string targetPath;

	public PartAsset.LodLv biologyDataTheoryLodLv = PartAsset.LodLv.None;

	[Obsolete]
	[HideInInspector]
	public string data;

	[SerializeReference]
	public StoryReplaceAliveEntityFinder entityFinder;
}
