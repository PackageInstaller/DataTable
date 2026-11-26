using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class NestEnemyDetailData : UIModuleOptions
{
	public int LevelId { get; set; }

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public new void OnReset()
	{
		LevelId = 0;
	}
}
