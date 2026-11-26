using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public struct TimeLimitInitData
{
	public float TimeLimit;

	public string startTipKey;

	public float DeadLineTime;

	public bool manuelUpdate;

	public bool updateAfterStartAnim;

	public string customStartLangTextKey;

	public List<int> customStartTextParams;
}
