using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbyssDungeonEndData : IStoreData<SCAbyssDungeonEndSync>
{
	public int type;

	public CampaignStatusType state;

	public int star;

	public int costTime;

	public int totalCostTime;

	public List<AbyssHeroUnitHP> list_heros;

	public void Populate(SCAbyssDungeonEndSync data)
	{
		type = (int)data.type;
		state = data.state;
		star = (int)data.star;
		costTime = (int)data.costTime;
		totalCostTime = (int)data.totalCostTime;
		list_heros = data.heros;
	}
}
