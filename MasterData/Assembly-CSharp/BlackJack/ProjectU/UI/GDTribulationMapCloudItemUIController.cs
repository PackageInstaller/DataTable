using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapCloudItemUIController : UIControllerBase
{
	private int m_bindLevelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	public void InitItem(int _1)
	{
		m_bindLevelId = _1;
	}

	public void UpdateItem(int _1, bool _1, Action _1)
	{
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra((!GDTribulationMainUtil.IsCloudUnlocked(_1, m_bindLevelId)) ? "Show" : "Hide", _1, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			gameObject.SetActiveSafely(!GDTribulationMainUtil.IsCloudUnlocked(_1, m_bindLevelId));
			if (_1 != null)
			{
				_1();
			}
		}
	}
}
