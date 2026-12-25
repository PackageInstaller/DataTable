using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HotSpringFavorabilityUIController : UIControllerBase
{
	public GameObject m_heartUIParent;

	public GameObject m_rewardUiParent;

	public GameObjectPool<HotSpringFavorabilityHeartUI> m_heartPool = new GameObjectPool<HotSpringFavorabilityHeartUI>();

	public GameObjectPool<HotSpringFavorabilityRewardUI> m_rewardPool = new GameObjectPool<HotSpringFavorabilityRewardUI>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/CenterGroup/Group1/Require", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_reward;

	[AutoBind("./Root/CenterGroup/Group1/Heart", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heart;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_root;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025FavorabilityUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heartUIParent = new GameObject("HeartUIParent");
		m_heartUIParent.SetParent(m_root);
		m_heartUIParent.transform.localPosition = Vector3.zero;
		m_heartUIParent.transform.localScale = Vector3.one;
		m_heartPool.Setup(m_heart, m_heartUIParent);
		m_rewardUiParent = new GameObject("RewardUIParent");
		m_rewardUiParent.SetParent(m_root);
		m_rewardUiParent.transform.localPosition = Vector3.zero;
		m_rewardUiParent.transform.localScale = Vector3.one;
		m_rewardPool.Setup(m_reward, m_rewardUiParent);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
	}
}
