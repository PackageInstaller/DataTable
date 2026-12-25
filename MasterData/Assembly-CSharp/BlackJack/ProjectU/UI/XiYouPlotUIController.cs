using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouPlotUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./LockedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lockedGroup;

	[AutoBind("./LockedGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public void UpdatePanel(int p1)
	{
		if (p1 != 0)
		{
			m_mainStateController.SetToUIStateExtra("CloseLocked", p2: true);
			DateTime leftOpenTime = XiYouUtils.GetLeftOpenTime(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1));
			string empty = string.Empty;
			empty = $"解锁时间：{leftOpenTime.Year}年{leftOpenTime.Month}月{leftOpenTime.Day}日";
			m_timeText.text = empty;
		}
		else
		{
			m_mainStateController.SetToUIStateExtra("CloseEnd");
		}
	}
}
