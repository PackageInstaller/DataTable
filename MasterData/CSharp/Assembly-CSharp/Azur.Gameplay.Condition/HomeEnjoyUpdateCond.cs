using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.Condition;

public class HomeEnjoyUpdateCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.HomeEnjoyUpdate;
	}

	protected override void OnInit(List<int> cond)
	{
	}

	protected override bool OnCheckCond()
	{
		HomeTreeData homeTreeData = StoreManager.GetStore<HomeStore>().HomeTreeModule.OnGetLandTreeStage();
		if (homeTreeData == null)
		{
			return false;
		}
		TDHomeLandscapeTree data = TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetData(homeTreeData.Stage + 1);
		int num = 0;
		if (data == null)
		{
			return false;
		}
		num = data.upNeedschedule;
		return homeTreeData.Progress >= num;
	}

	protected override void OnClear()
	{
	}
}
