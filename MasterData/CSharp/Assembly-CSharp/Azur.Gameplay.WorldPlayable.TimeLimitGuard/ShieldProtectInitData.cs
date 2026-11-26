using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.TimeLimitGuard;

public struct ShieldProtectInitData
{
	public string guardTargetTag;

	public string guardTargetAnimState;

	public string dummyGuardTargetTag;

	public List<int> monsterGroupIdList;

	public List<float> monsterSpawnIntervals;

	public string challengeTargetWordKey;

	public float leaveBattleRange;

	public bool wave;

	public Action<ShieldProtect> onSuccess;

	public Action<ShieldProtect> onBeforeFail;

	public Action<ShieldProtect> onFail;

	public Action<ShieldProtect> onEnd;
}
