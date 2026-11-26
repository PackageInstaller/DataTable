using Azur.Gameplay.PlayTimer;
using Lens.Framework;

namespace Azur.Gameplay.CommonTimer;

public class WorldCommonTimerInitData : IClass
{
	public EPlayTimerMode timerMode;

	public long totalTime;

	public long warnTime;

	public string tipLangKey;

	public bool useServerTimeSync;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		timerMode = EPlayTimerMode.None;
		totalTime = 0L;
		warnTime = 0L;
		tipLangKey = null;
		useServerTimeSync = false;
	}
}
