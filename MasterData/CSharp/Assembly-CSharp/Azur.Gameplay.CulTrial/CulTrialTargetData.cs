using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CulTrial;

public struct CulTrialTargetData
{
	public int condId;

	public EChallengeType groupType;

	public EChallengeState state;

	public long startTime;

	public long limitTime;

	public string content;

	public Action<int, bool> callback;

	public int nodeId;

	public int itemId;

	public int worldMapId;

	public int spawnerId;
}
