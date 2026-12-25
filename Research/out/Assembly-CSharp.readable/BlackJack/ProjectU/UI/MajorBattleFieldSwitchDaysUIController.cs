using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldSwitchDaysUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./Root/Text_02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_previousGroup;

	[AutoBind("./Root/Text_02/DAY", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_previousDay;

	[AutoBind("./Root/Text_01/DAY", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextDay;

	public void Refresh(int p1, int p2)
	{
		m_previousGroup.SetActiveSafely(p1 > 0);
		m_previousDay.SetTextSafely((p1 > 0) ? p1.ToString() : string.Empty);
		m_nextDay.SetTextSafely(p2.ToString());
	}

	public UIProcess CreateSwitchDaysProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_state, "SwitchDaysShow", p3: false, p4: true), new UIPlayingEffectInfo(m_state, "SwitchDaysClose", p3: false, p4: true));
	}
}
