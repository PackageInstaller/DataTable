using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class SoulDissolveUIController : UIControllerBase
{
	public SoulDissolveToggle toggleR;

	public SoulDissolveToggle toggleSR;

	public SoulDissolveToggle toggleSSR;

	public SoulDissolveToggle toggleDiscard;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDissolve;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ListItemR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleR;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ListItemSR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleSR;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ListItemSSR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleSSR;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/AbandonSoul", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleDiscard;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int p = 0;
		obj.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_SoulDecompose, 0, out p);
		toggleR.m_bChecked = (p & 1) != 0;
		toggleSR.m_bChecked = (p & 2) != 0;
		toggleDiscard.m_bChecked = (p & 4) != 0;
		toggleSSR.m_bChecked = false;
		toggleR.UpdateView(Rarity.Rarity_R);
		toggleSR.UpdateView(Rarity.Rarity_SR);
		toggleSSR.UpdateView(Rarity.Rarity_SSR);
		toggleDiscard.UpdateView(Rarity.Rarity_None);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		toggleR = GameObjectUtility.AddControllerToGameObject<SoulDissolveToggle>(m_toggleR);
		toggleSR = GameObjectUtility.AddControllerToGameObject<SoulDissolveToggle>(m_toggleSR);
		toggleSSR = GameObjectUtility.AddControllerToGameObject<SoulDissolveToggle>(m_toggleSSR);
		toggleDiscard = GameObjectUtility.AddControllerToGameObject<SoulDissolveToggle>(m_toggleDiscard);
		m_toggleSSR.SetActiveSafely(p2: false);
	}
}
