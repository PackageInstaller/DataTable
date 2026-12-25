using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoTipUIController : UIControllerBase
{
	private int m_lingBaoId;

	public FaBaoSlotIconUIController m_iconCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Root/PanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelGroup;

	[AutoBind("./Root/PanelGroup/Detail/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconRoot;

	[AutoBind("./Root/PanelGroup/Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_descScrollRect;

	[AutoBind("./Root/PanelGroup/Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_iconCtrl = FaBaoSlotIconUIController.CreateItemIcon(m_iconRoot.transform);
	}

	public override void Clear()
	{
		base.Clear();
		if ((bool)m_iconCtrl)
		{
			m_iconCtrl.Clear();
		}
		m_iconCtrl = null;
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int p1, GameObject p2)
	{
		m_lingBaoId = p1;
		UIUtility.RefreshTipPos(m_panelGroup.transform as RectTransform, p2.transform as RectTransform, 0f, p4: false, p5: true, p6: true);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			m_titleTxt.text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
			m_descTxt.text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemDescStrKey);
		}
		m_descScrollRect.verticalNormalizedPosition = 1f;
		m_iconCtrl.ShowItem(p1);
	}
}
