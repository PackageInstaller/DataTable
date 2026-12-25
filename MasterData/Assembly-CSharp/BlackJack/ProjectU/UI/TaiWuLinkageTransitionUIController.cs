using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuLinkageTransitionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	public UIProcess CreateTransitionStateProcess(string p1)
	{
		CommonUIStateController commonUIStateController = FindStateCtrl(p1);
		if (commonUIStateController == null)
		{
			Debug.LogError("[TaiWuLinkageTransition] missing ui state:" + p1);
			return ProjectUUIProcessFactory.CreateFailedProcess();
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(commonUIStateController, p1, p3: false, p4: true));
	}

	private CommonUIStateController FindStateCtrl(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		if (m_stateCtrl != null && m_stateCtrl.GetUIStateDescByName(p1) != null)
		{
			return m_stateCtrl;
		}
		return null;
	}
}
