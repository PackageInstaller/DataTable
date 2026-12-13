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

	public void ShowEvent(int _1, Action _1 = null)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			return;
		}
		m_titleText.text = ConfigDataUtils._0024MGb(configDataWayPointEventInfo.NameStrKey);
		m_panelStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
			m_panelStateCtrl.SetActiveSafely(_1: false);
		});
	}

	public void ShowUnlockCampOpeSubTask(int _1, Action _1 = null)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp == null)
		{
			return;
		}
		m_titleText2.text = ConfigDataUtils._0024MGb(configDataOperationInCamp.Title2StrKey);
		m_panelStateCtrl.SetToUIStateExtra("Show1", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
			m_panelStateCtrl.SetActiveSafely(_1: false);
		});
	}
}
