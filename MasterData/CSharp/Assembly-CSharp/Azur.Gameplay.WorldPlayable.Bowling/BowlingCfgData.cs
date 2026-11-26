using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.Bowling;

public class BowlingCfgData
{
	public int maxWave;

	public List<string> waveTagList;

	public int transformId;

	public int XULiSkillId;

	public int TansheSkillID;

	public bool showTrajectoryBeforeCharging;

	public int trajectoryInitialLength = 10;

	public int trajectoryTotalLength = 20;

	public int trajectoryReboundCount = 1;

	public string tagNpc = "npc";

	public string tagKibo = "qb";

	public string tagStart;

	public string tagBowling;

	public string tagRebound;

	public string appearVirtualState;

	public string hitVirtualState;

	public string skillEndVirtualState;

	public Action onInit;

	public Action onStart;

	public Action onRestart;

	public Action onReset;

	public Action onTransform;

	public Action<int> onHitCountChange;

	public Action onSkillStart;

	public Action onSkillEnd;

	public Action onFinish;

	public Action onStop;
}
