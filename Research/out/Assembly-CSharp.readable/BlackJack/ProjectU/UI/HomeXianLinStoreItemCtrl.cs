using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinStoreItemCtrl : UIControllerBase
{
	public Action EventOnRewardCb;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buildingCtrl;

	[AutoBind("./TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeGroup;

	[AutoBind("./TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public void ShowItem(HomeAutoData p1)
	{
		if (p1.IsAuto)
		{
			DateTime startTime = p1.StartTime;
			if (!p1.IsAutoDataFull())
			{
				string text = UIUtility.TimeSpanToString(startTime.AddHours(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeAutoFullHours)) - GameStaticVar.playerContext.GetCurrServerTime()) + ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelSetTip7);
				m_timeText.text = text;
				m_timeGroup.SetActiveSafely(p2: true);
				DateTime dateTime = startTime.AddSeconds(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeAutoProductIntervalTime));
				bool flag = GameStaticVar.playerContext.GetCurrServerTime() > dateTime;
				m_buildingCtrl.SetToUIStateExtra(flag ? "NotFull" : "Empty");
			}
			else
			{
				m_buildingCtrl.SetToUIStateExtra("Full");
				m_timeGroup.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_buildingCtrl.SetToUIStateExtra("Empty", p2: true);
			m_timeGroup.SetActiveSafely(p2: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_btn != null)
		{
			m_btn.onClick.AddListener(OnClickCb);
		}
	}

	private void OnClickCb()
	{
		if (EventOnRewardCb != null)
		{
			EventOnRewardCb();
		}
	}
}
