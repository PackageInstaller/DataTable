using System;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessReplaceItem
{
	public EDormProcessReplaceType replaceType;

	public Transform target;

	[HideInInspector]
	public string targetPath;

	public PartAsset.LodLv biologyDataTheoryLodLv = PartAsset.LodLv.None;

	[Obsolete]
	[HideInInspector]
	public string data;

	[SerializeReference]
	public DormProcessReplaceAliveEntityFinder entityFinder;
}
