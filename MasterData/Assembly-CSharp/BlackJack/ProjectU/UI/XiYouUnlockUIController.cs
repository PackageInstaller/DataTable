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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ConfigDataUnrealSeaInfo _1, bool _1)
	{
		if (_1 || _1 == null)
		{
			return;
		}
		m_chapterName.text = _1.Name;
		TimeSpan timeSpan = TimeSpan.Zero;
		if (_1.DaysSinceFuncOpen != 0)
		{
			DateTime dateTime = DunHuangHelper.GetActivityInfo()._0024RIe();
			DateTime dateTime2 = GameStaticVar.gamePlayer._0024NTd();
			DateTime dateTime3 = dateTime.AddDays(_1.DaysSinceFuncOpen);
			DateTime dateTime4 = GameStaticVar.gamePlayer._0024DID(dateTime3);
			if (dateTime2 < dateTime4)
			{
				timeSpan = dateTime4 - dateTime2;
			}
			string arg = UIUtility.TimeSpanToString(timeSpan);
			arg = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChasmBossUnlock2), arg);
			m_chapterTime.text = arg;
		}
	}
}
