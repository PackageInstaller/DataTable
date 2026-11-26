using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessReplaceParam
{
	[SerializeField]
	public List<DormProcessReplaceItem> replaceItems = new List<DormProcessReplaceItem>();
}
