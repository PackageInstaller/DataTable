using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingMiniGameEntryUIController : UIControllerBase
{
	[AutoBind("./Root/Detail/CommonUpgradeDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonUpgradeDummy;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Root/Detail/AchievementsButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_achievementsButton;

	[AutoBind("./Root/Detail/AchievementsButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_redMark;

	[AutoBind("./Root/Detail/StoreageButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_storageButton;

	[AutoBind("./Root/Detail/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startButton;

	[AutoBind("./Root/Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./Root/Detail/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateAchievementRedPoint()
	{
		if (MiniGameUtility.IsAnyCookingGameAchievementReceivable())
		{
			m_redMark.SetActiveSafely(p2: true);
		}
		else
		{
			m_redMark.SetActiveSafely(p2: false);
		}
	}

	public void UpdateWareHouseButton(bool p1)
	{
		m_storageButton.SetActiveSafely(p1);
	}
}
