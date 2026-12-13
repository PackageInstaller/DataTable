using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeRewardUIController : UIControllerBase
{
	private GameObject m_spine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./PanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BGImages/TitleTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./ServerRewardState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_serverRewardState;

	[AutoBind("./RankRewardState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankRewardState;

	[AutoBind("./ToggleLightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleLightGroup;

	[AutoBind("./ToggleLightGroup/ServrRewardLight", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_servrRewardLight;

	[AutoBind("./ToggleLightGroup/RankRewardLight", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankRewardLight;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charSpineRoot;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, bool _1)
	{
		m_serverRewardState.SetToUIStateExtra(_1 ? "Light" : "Gray");
		m_rankRewardState.SetToUIStateExtra((!_1) ? "Light" : "Gray");
		m_panelStateCtrl.SetToUIStateExtra(_1 ? "ServerRewardPanel" : "RankRewardPanel");
		m_titleStateCtrl.SetToUIStateExtra(_1 ? "ServerRewardText" : "RankRewardText");
		if (m_spine == null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(_1).RewardCharResPath);
			if (asset != null)
			{
				m_spine = Object.Instantiate(asset, m_charSpineRoot.transform);
				m_spine.transform.localPosition = Vector3.zero;
				m_spine.transform.localScale = Vector3.one;
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
		if (m_spine != null)
		{
			Object.Destroy(m_spine);
			m_spine = null;
		}
	}
}
