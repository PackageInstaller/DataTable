using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class DispatchSetRewardInfo : UIOptions
{
	public List<Protocal.Cs.CommonItem> List;

	public List<CellPetExpItem.CellPetExpItemParams> PetList;

	public Func<bool> GoCall;

	public int AreaCid;

	public override void OnReset()
	{
		base.OnReset();
		List = null;
		GoCall = null;
		PetList = null;
		AreaCid = 0;
	}
}
