using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldNotificationUIController : UIControllerBase
{
	[AutoBind("./NotificationLayer", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./NotificationLayer/Banner/MessageText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public UIProcess CreateNotification(ConfigDataMajorBattleFieldPresentationInfo p1)
	{
		return CreateNotification(ConfigDataUtils._0024Shb(p1.TextStrKey), p1.SP1);
	}

	public UIProcess CreateNotification(string p1, string p2)
	{
		m_text.SetTextSafely(p1);
		MajorBattleFieldMapUIController.PresentationGroup presentationGroup = new MajorBattleFieldMapUIController.PresentationGroup();
		presentationGroup.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_state, string.IsNullOrEmpty(p2) ? "Show" : p2, p3: false, p4: true)));
		presentationGroup.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_state, "Hidden", p3: false, p4: true)));
		return presentationGroup;
	}
}
