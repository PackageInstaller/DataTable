using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectGateEffectUIController : UIControllerBase
{
	private GameObjectPool<GateEffectItemUICtrl> m_gateEffectItemUICtrlPool = new GameObjectPool<GateEffectItemUICtrl>();

	public Action ActionOnCloseBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./ItemScrollView/Viewport/Prefabs/Items", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectItemProto;

	[AutoBind("./ItemScrollView/Viewport/Prefabs", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectItemRoot;

	[AutoBind("./ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./BJImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_gateEffectItemUICtrlPool.Setup(m_effectItemProto, m_effectItemRoot);
		m_effectItemProto.SetActiveSafely(p2: false);
	}

	public void ShowEffectItems(int p1, int p2)
	{
		Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo> allConfigDataSelfBuildSectCityLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityLevelInfo();
		if (allConfigDataSelfBuildSectCityLevelInfo == null)
		{
			return;
		}
		m_gateEffectItemUICtrlPool.Deactive();
		List<ConfigDataSelfBuildSectCityLevelInfo> list = (from configDataSelfBuildSectCityLevelInfo in allConfigDataSelfBuildSectCityLevelInfo.Values
			where configDataSelfBuildSectCityLevelInfo.CityId == p1
			orderby configDataSelfBuildSectCityLevelInfo.Level
			select configDataSelfBuildSectCityLevelInfo).ToList();
		int num = list.Min((ConfigDataSelfBuildSectCityLevelInfo configDataSelfBuildSectCityLevelInfo) => configDataSelfBuildSectCityLevelInfo.Level);
		int num2 = list.Max((ConfigDataSelfBuildSectCityLevelInfo configDataSelfBuildSectCityLevelInfo) => configDataSelfBuildSectCityLevelInfo.Level);
		foreach (ConfigDataSelfBuildSectCityLevelInfo item in list)
		{
			GateEffectItemUICtrl gateEffectItemUICtrl = m_gateEffectItemUICtrlPool.Allocate();
			gateEffectItemUICtrl.transform.SetAsFirstSibling();
			gateEffectItemUICtrl.SetInfo(item.Level > p2, item.Level, item.MajorCityEffectDesc, item.Level == p2);
		}
		m_scrollRect.horizontalNormalizedPosition = 1f * (float)(p2 - num) / (float)num2;
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}
}
