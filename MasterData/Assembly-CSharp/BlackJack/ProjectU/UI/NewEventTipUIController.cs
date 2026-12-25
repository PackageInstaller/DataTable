using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewEventTipUIController : UIControllerBase
{
	[AutoBind("./Detail/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/Group/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText2;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	public void ShowEvent(int p1, Action p2 = null)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			return;
		}
		m_titleText.text = ConfigDataUtils._0024Shb(configDataWayPointEventInfo.NameStrKey);
		m_panelStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
			m_panelStateCtrl.SetActiveSafely(p2: false);
		});
	}

	public void ShowUnlockCampOpeSubTask(int p1, Action p2 = null)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p1);
		if (configDataOperationInCamp == null)
		{
			return;
		}
		m_titleText2.text = ConfigDataUtils._0024Shb(configDataOperationInCamp.Title2StrKey);
		m_panelStateCtrl.SetToUIStateExtra("Show1", p2: false, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
			m_panelStateCtrl.SetActiveSafely(p2: false);
		});
	}
}
