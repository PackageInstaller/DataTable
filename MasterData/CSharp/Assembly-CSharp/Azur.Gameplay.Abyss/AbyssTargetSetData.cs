using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Abyss;

public struct AbyssTargetSetData
{
	public int index;

	public EChallengeType groupType;

	public string condition;

	public string languageKey;

	public long startTime;

	public long limitTime;

	public Action<int, bool> callback;

	public int nodeId;
}
