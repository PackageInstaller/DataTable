using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.ShowWayGrass;

public class ShowWayGrassInitData
{
	public ShowWayGrassTag tagConfig;

	public ShowWayGrassSpawnDelay spawnDelay;

	public bool keepNpcAfterStop;

	public bool keepTargetAfterStop;

	public int chestObjId;

	public int chestTipConfigId;

	public float chestTipDuration;

	public float stopDestroyDelay;

	public Dictionary<int, int> stepInteractStories;

	public Action onInteractStartTask;

	public Action<int> onStepNpcReady;

	public Action<int> onStepBegin;

	public Action<int, EntityHandle> onStepTargetCreated;

	public Action<int> onStepReached;

	public Action onPerformanceBegin;

	public Action onStopCleanup;

	public Action onPlayableFinish;
}
