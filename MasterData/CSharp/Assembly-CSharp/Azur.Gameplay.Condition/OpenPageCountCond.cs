using System.Collections.Generic;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.Condition;

public class OpenPageCountCond : WorldCondBase
{
	private int pageId;

	private int pageCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.OpenPage;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 2)
		{
			pageId = cond.get_Item(1);
			pageCount = ((cond.Count <= 2) ? 1 : cond.get_Item(2));
		}
	}

	protected override bool OnCheckCond()
	{
		int pageOpenCount = StoreManager.GetStore<MiscStore>().GetPageOpenCount((uint)pageId);
		if (pageId > 0)
		{
			return pageCount <= pageOpenCount;
		}
		return false;
	}

	protected override void OnClear()
	{
	}
}
