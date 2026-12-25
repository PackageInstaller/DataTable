using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using Spine.Unity;

namespace BlackJack.ProjectU.UI;

public class CrosswordMainUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./EntryGroup/Entry2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelPanelButton;

	[AutoBind("./EntryGroup/Entry3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardPanelButton;

	[AutoBind("./EntryGroup/Entry3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardPanelButtonStateCtrl;

	[AutoBind("./EntryGroup/Entry1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mapPanelButton;

	[AutoBind("./EntryGroup/Entry1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapPanelButtonStateCtrl;

	[AutoBind("./BGGroup/SceneDummy/UI_Tianzi_hou_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public SkeletonGraphic m_bgCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdatePanel()
	{
		if (m_bgCtrl.AnimationState == null)
		{
			m_bgCtrl.Initialize(overwrite: false);
		}
		m_bgCtrl.AnimationState.SetAnimation(0, "hou_D", loop: false);
		m_mapPanelButtonStateCtrl.SetToUIStateExtra(CrosswordUtil.IsMapPanelOpen() ? "Activated" : "UnActivated");
		m_rewardPanelButtonStateCtrl.SetToUIStateExtra(CrosswordUtil.IsRewardPanelOpen() ? "Activated" : "UnActivated");
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}
}
