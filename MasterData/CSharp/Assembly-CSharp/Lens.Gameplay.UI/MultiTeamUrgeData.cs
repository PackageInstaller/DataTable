using Azur.Gameplay.Core.Misc;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class MultiTeamUrgeData : IClass
{
	public uint playerId;

	public ulong endTime;

	public double startTime;

	public int curCd;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int GetCurrentCd()
	{
		return curCd;
	}

	public void SetCurrentCd(float elapsed)
	{
		curCd = (int)((double)endTime - TimeUtility.NowServer);
	}

	public void OnReset()
	{
		playerId = 0u;
		endTime = 0uL;
		startTime = 0.0;
		curCd = 0;
	}
}
