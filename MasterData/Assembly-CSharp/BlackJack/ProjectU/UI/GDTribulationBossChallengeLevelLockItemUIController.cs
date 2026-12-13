using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeLevelLockItemUIController : UIControllerBase
{
	[AutoBind("./ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BgImages/Empty/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamText;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdateItem(int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeamName));
		stringBuilder.Append(UIUtility.GetSingleChineseNumber(_1 + 1));
		m_teamText.SetTextSafely(stringBuilder.ToString());
	}
}
