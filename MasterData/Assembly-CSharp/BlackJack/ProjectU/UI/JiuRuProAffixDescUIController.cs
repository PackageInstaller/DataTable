using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProAffixDescUIController : UIControllerBase
{
	private PopWindowPositionAdjustComponent m_adjustComponent;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./DescPrefab/Group1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DescPrefab/Group1/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_detailRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_adjustComponent = m_detailRoot.gameObject.AddComponent<PopWindowPositionAdjustComponent>();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, GameObject _1)
	{
		ConfigDataJiuRuProAffixInfo configDataJiuRuProAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixInfo(_1);
		m_nameText.SetTextSafely(configDataJiuRuProAffixInfo.Name);
		m_descText.SetTextSafely(configDataJiuRuProAffixInfo.Desc);
		m_adjustComponent.Init(m_detailRoot.pivot);
		m_adjustComponent.AdjustPosition(_1);
	}
}
