using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasFrontUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchStateCtrl;

	[AutoBind("./LeftInfoGroup/JeweryDetail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantmentDetailStateCtrl;

	[AutoBind("./LeftInfoGroup/ToogleGroup/EquipEffect", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enchantmentDetailToggleButton;

	[AutoBind("./LeftInfoGroup/ToogleGroup/RecommandHero", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recommandHeroToggleButton;

	[AutoBind("./LeftInfoGroup/ToogleGroup/HeroInfo", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroDetailToggleButton;

	protected override void OnBindFiledsCompleted()
	{
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshAtlasDetailToggle(EAtlasDetailToggle p1)
	{
		bool flag = p1 == EAtlasDetailToggle.HeroDetail;
		bool flag2 = p1 == EAtlasDetailToggle.EnchantmentDetail || p1 == EAtlasDetailToggle.EnchantmentRecommandHero;
		CommonUIStateController switchStateCtrl = m_switchStateCtrl;
		string p2;
		if (flag)
		{
			p2 = "HeroDetail";
		}
		else
		{
			p2 = (flag2 ? "JeweryDetail" : "BookFrontImage");
		}
		switchStateCtrl.SetToUIStateExtra(p2, p2: false, p3: false);
		m_heroDetailToggleButton.SetActiveSafely(flag);
		m_enchantmentDetailToggleButton.SetActiveSafely(flag2);
		m_recommandHeroToggleButton.SetActiveSafely(flag2);
		if (flag)
		{
			m_heroDetailToggleButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal");
		}
		if (flag2)
		{
			m_enchantmentDetailStateCtrl.SetToUIStateExtra((p1 == EAtlasDetailToggle.EnchantmentDetail) ? "JeweryEffect" : "RecommandHero");
			m_enchantmentDetailToggleButton.GetComponent<CommonUIStateController>().SetToUIStateExtra((p1 == EAtlasDetailToggle.EnchantmentDetail) ? "Normal" : "Unavailable");
			m_recommandHeroToggleButton.GetComponent<CommonUIStateController>().SetToUIStateExtra((p1 == EAtlasDetailToggle.EnchantmentRecommandHero) ? "Normal" : "Unavailable");
		}
	}
}
