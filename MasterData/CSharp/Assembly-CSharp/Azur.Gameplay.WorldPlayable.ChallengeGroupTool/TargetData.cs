using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.ChallengeGroupTool;

[Serializable]
public class TargetData
{
	public string challengeTargetKey;

	public List<TarChildData> children = new List<TarChildData>();
}
