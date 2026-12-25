using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public abstract class ActivityEntryUIControllerBase : UIControllerBase
{
	public List<ActivityEntryFunDesc> m_itemFunDesc = new List<ActivityEntryFunDesc>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemFunDesc = gameObject.GetComponentsInChildren<ActivityEntryFunDesc>().ToList();
	}
}
