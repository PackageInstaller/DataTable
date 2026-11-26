using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class PageGachaResultOptions : UIOptions
{
	public List<GachaResult> gachas;

	public int poolId;

	public override void OnReset()
	{
		base.OnReset();
		gachas = null;
		poolId = 0;
	}
}
