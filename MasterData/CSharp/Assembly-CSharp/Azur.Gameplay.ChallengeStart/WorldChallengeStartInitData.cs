using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.ChallengeStart;

public class WorldChallengeStartInitData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public ChallengeConst.EChallengeStartPageType startType { get; set; }

	public virtual void OnReset()
	{
		startType = ChallengeConst.EChallengeStartPageType.StartThreeTwoOne;
	}
}
