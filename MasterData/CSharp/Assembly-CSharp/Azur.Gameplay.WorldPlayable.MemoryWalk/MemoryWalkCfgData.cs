using System;

namespace Azur.Gameplay.WorldPlayable.MemoryWalk;

public class MemoryWalkCfgData
{
	public string tagStart;

	public string tagEnd;

	public float endRangeSqr;

	public Action onInit;

	public Action onStart;

	public Action onFinish;

	public Action onStop;
}
