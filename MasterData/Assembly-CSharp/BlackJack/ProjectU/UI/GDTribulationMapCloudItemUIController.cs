using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapCloudItemUIController : UIControllerBase
{
	private int m_bindLevelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	public void InitItem(int p1)
	{
		m_bindLevelId = p1;
	}

	public void UpdateItem(int p1, bool p2, Action p3)
	{
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra((!GDTribulationMainUtil.IsCloudUnlocked(p1, m_bindLevelId)) ? "Show" : "Hide", p2, p3: true, (bool flag) =>
			{
				if (p3 != null)
				{
					p3();
				}
			});
		}
		else
		{
			gameObject.SetActiveSafely(!GDTribulationMainUtil.IsCloudUnlocked(p1, m_bindLevelId));
			if (p3 != null)
			{
				p3();
			}
		}
	}
}
