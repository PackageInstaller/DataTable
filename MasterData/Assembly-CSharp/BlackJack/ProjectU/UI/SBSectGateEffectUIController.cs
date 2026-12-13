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
		m_effectItemProto.SetActiveSafely(_1: false);
	}

	public void ShowEffectItems(int _1, int _1)
	{
		Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo> allConfigDataSelfBuildSectCityLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityLevelInfo();
		if (allConfigDataSelfBuildSectCityLevelInfo == null)
		{
			return;
		}
		m_gateEffectItemUICtrlPool.Deactive();
		List<ConfigDataSelfBuildSectCityLevelInfo> list = (from configDataSelfBuildSectCityLevelInfo in allConfigDataSelfBuildSectCityLevelInfo.Values
			where configDataSelfBuildSectCityLevelInfo.CityId == _1
			orderby configDataSelfBuildSectCityLevelInfo.Level
			select configDataSelfBuildSectCityLevelInfo).ToList();
		int num = list.Min((ConfigDataSelfBuildSectCityLevelInfo configDataSelfBuildSectCityLevelInfo) => configDataSelfBuildSectCityLevelInfo.Level);
		int num2 = list.Max((ConfigDataSelfBuildSectCityLevelInfo configDataSelfBuildSectCityLevelInfo) => configDataSelfBuildSectCityLevelInfo.Level);
		foreach (ConfigDataSelfBuildSectCityLevelInfo item in list)
		{
			GateEffectItemUICtrl gateEffectItemUICtrl = m_gateEffectItemUICtrlPool.Allocate();
			gateEffectItemUICtrl.transform.SetAsFirstSibling();
			gateEffectItemUICtrl.SetInfo(item.Level > _1, item.Level, item.MajorCityEffectDesc, item.Level == _1);
		}
		m_scrollRect.horizontalNormalizedPosition = 1f * (float)(_1 - num) / (float)num2;
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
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
