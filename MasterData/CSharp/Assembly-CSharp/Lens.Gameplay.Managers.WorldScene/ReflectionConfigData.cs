using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ReflectionConfigData : ScriptableObject
{
	[NonReorderable]
	public List<int> existBlocks = new List<int>();

	[NonReorderable]
	public List<int> resultBlocks = new List<int>();

	[NonReorderable]
	public List<ProbeBakingInfo> probeBakingInfos = new List<ProbeBakingInfo>();

	public int globalProbeIndex = -1;
}
