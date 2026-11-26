using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.PageSelectPetDuelLevel;

public class PageSelectPetDuelLevelParams : UIOptions
{
	public int kiboDuelGroupId;

	public override void OnReset()
	{
		base.OnReset();
		kiboDuelGroupId = 0;
	}
}
