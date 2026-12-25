using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouUnlockUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterName;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterTime;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ConfigDataUnrealSeaInfo p1, bool p2)
	{
		if (p2 || p1 == null)
		{
			return;
		}
		m_chapterName.text = p1.Name;
		TimeSpan p3 = TimeSpan.Zero;
		if (p1.DaysSinceFuncOpen != 0)
		{
			DateTime dateTime = DunHuangHelper.GetActivityInfo()._0024Gke();
			DateTime dateTime2 = GameStaticVar.gamePlayer._0024PUd();
			DateTime p4 = dateTime.AddDays(p1.DaysSinceFuncOpen);
			DateTime dateTime3 = GameStaticVar.gamePlayer._0024FJD(p4);
			if (dateTime2 < dateTime3)
			{
				p3 = dateTime3 - dateTime2;
			}
			string arg = UIUtility.TimeSpanToString(p3);
			arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock2), arg);
			m_chapterTime.text = arg;
		}
	}
}
