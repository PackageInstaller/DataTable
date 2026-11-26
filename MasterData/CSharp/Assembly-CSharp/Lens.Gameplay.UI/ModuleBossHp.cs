using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public abstract class ModuleBossHp : UIModule
{
	public override void Created()
	{
	}

	public abstract void InitBoss(List<int> entityIdLst);

	public abstract void SetVisible(int bossNum);
}
