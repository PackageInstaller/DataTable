using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuLinkageTransitionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	public UIProcess CreateTransitionStateProcess(string _1)
	{
		CommonUIStateController commonUIStateController = FindStateCtrl(_1);
		if (commonUIStateController == null)
		{
			Debug.LogError("[TaiWuLinkageTransition] missing ui state:" + _1);
			return ProjectUUIProcessFactory.CreateFailedProcess();
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(commonUIStateController, _1, false, true));
	}

	private CommonUIStateController FindStateCtrl(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		if (m_stateCtrl != null && m_stateCtrl.GetUIStateDescByName(_1) != null)
		{
			return m_stateCtrl;
		}
		return null;
	}
}
