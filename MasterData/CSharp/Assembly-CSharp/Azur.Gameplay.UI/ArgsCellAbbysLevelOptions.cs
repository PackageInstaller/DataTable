using Azur.Gameplay.Table;

namespace Azur.Gameplay.UI;

public class ArgsCellAbbysLevelOptions : UIOptions
{
	public TDAbbysLevel levelCfg { get; set; }

	public int level { get; set; }

	public bool IsAbyssReconfigure { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		levelCfg = default;
		level = 0;
		IsAbyssReconfigure = false;
	}
}
