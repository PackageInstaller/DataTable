using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class HomeLevelUpOptions : UIOptions
{
	public uint OldLevel;

	public uint OldExp;

	public uint LatestLevel;

	public uint LatestExp;

	public uint DeltaExp;

	public bool ShowLevelUp;

	public override void OnReset()
	{
		base.OnReset();
		OldLevel = 0u;
		OldExp = 0u;
		LatestLevel = 0u;
		LatestExp = 0u;
		DeltaExp = 0u;
		ShowLevelUp = false;
	}
}
