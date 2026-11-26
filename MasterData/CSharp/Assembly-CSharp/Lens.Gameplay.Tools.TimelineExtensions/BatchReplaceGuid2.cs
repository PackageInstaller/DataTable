using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.TimelineExtensions;

public class BatchReplaceGuid2 : MonoBehaviour
{
	[Serializable]
	public class ReplaceData
	{
		public Transform sourceTran;

		public Transform targetTran;
	}

	[NonReorderable]
	public List<ReplaceData> replaceData = new List<ReplaceData>();
}
