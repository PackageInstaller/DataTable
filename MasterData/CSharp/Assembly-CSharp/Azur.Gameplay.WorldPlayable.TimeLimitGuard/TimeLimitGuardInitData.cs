using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.TimeLimitGuard;

public struct TimeLimitGuardInitData
{
	public string guardTargetTag;

	public float guardTime;

	public string timeLimitStartTipKey;

	public float warnTime;

	public string guardTargetAnimState;

	public string dummyGuardTargetTag;

	public bool playDummyTargetRepairAnim;

	public List<int> monsterGroupIdList;

	public List<float> monsterSpawnIntervals;

	public string challengeTargetWordKey;

	public float failHpRatio;

	public bool autoSuccessAfterKillAllEnemy;

	public bool disableBuiltinEntityTip;

	public ETimerUIDisplayType timerUIDisplayType;

	public Dictionary<EMonsterType, float> monsterKillTimeReductions;

	public Dictionary<float, int> guardTargetHpRatioScoreDic;

	public Action<TimeLimitGuard> onSuccess;

	public Action<TimeLimitGuard> onBeforeFail;

	public Action<TimeLimitGuard> onGuardTargetDead;

	public Action<TimeLimitGuard> onFail;

	public Action<TimeLimitGuard> onEnd;
}
