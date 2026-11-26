using Azur.Gameplay.Core.Misc;

namespace Lens.Gameplay.Modules.BigWorld;

public class PopperPartyProperty : BaseProperty
{
	public bool isPlayingPunch;

	public bool InBowCd { get; private set; }

	public double BowCdTime { get; private set; }

	public int BowCd { get; private set; }

	public void SetBowCdState(bool value)
	{
		InBowCd = value;
		BowCdTime = TimeUtility.NowMillisecond;
	}

	public void SetBowCd(int value)
	{
		BowCd = value;
	}

	public override void OnReset()
	{
		base.OnReset();
		InBowCd = false;
		BowCdTime = 0.0;
		BowCd = 0;
		isPlayingPunch = false;
	}
}
