using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianJudgeBattleAnimUIController : UIControllerBase
{
	[AutoBind("./BigTip", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIStateController;

	public UIProcess CreateBattleStartUIProcess()
	{
		gameObject.SetActive(value: true);
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[1]
		{
			new UIPlayingEffectInfo(m_commonUIStateController, "Show")
		};
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}
}
