using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class TearlessGateHealResultInfo : TearlessGateResultInfo
{
	public List<TearlessGateHealViewInfo> HealViewInfos = new List<TearlessGateHealViewInfo>();

	public TearlessGateHealResultInfo()
		: base(TearlessGateResultType.Heal, Grid2D.Null)
	{
	}
}
