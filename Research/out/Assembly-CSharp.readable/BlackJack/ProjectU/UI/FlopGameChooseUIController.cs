using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlopGameChooseUIController : UIControllerBase
{
	private TearlessGateGridInfo m_gridInfo;

	private ConfigDataTearlessGateEventInfo m_eventConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/TextGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_text;

	[AutoBind("./Detail/ButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button1;

	[AutoBind("./Detail/ButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button2;

	[AutoBind("./Detail/ButtonGroup/Button3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button3;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(TearlessGateGridInfo p1)
	{
		m_gridInfo = p1;
		m_eventConf = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1.EventId);
		ShowList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_text.OnLinkClick.RemoveAllListeners();
		m_text.OnLinkClick.AddListener(OnContentEmojiLinkTextClick);
	}

	private void ShowList()
	{
		ConfigDataTearlessGateChooseEventInfo configDataTearlessGateChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventInfo(m_eventConf.Param1);
		if (configDataTearlessGateChooseEventInfo != null)
		{
			m_titleText.text = ConfigDataUtils._0024Shb(configDataTearlessGateChooseEventInfo.NameStrKey);
			BagUtilty.SetContentTxt(m_text, ConfigDataUtils._0024Shb(configDataTearlessGateChooseEventInfo.DescStrKey));
			UpdateSingleBtn(m_button1, configDataTearlessGateChooseEventInfo.ChooseEffectList.get_Item(0));
			UpdateSingleBtn(m_button2, (configDataTearlessGateChooseEventInfo.ChooseEffectList.Count > 1) ? configDataTearlessGateChooseEventInfo.ChooseEffectList.get_Item(1) : 0);
			UpdateSingleBtn(m_button3, (configDataTearlessGateChooseEventInfo.ChooseEffectList.Count > 2) ? configDataTearlessGateChooseEventInfo.ChooseEffectList.get_Item(2) : 0);
		}
	}

	private void UpdateSingleBtn(Button p1, int p2)
	{
		if (p2 == 0)
		{
			p1.SetActiveSafely(p2: false);
			return;
		}
		p1.SetActiveSafely(p2: true);
		ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(p2);
		UnderscoreLinkText underscoreLinkText = UIUtility.FindChildComponent<UnderscoreLinkText>(p1.gameObject, "Text");
		underscoreLinkText.OnLinkClick.RemoveAllListeners();
		underscoreLinkText.OnLinkClick.AddListener(OnContentEmojiLinkTextClick);
		BagUtilty.SetContentTxt(underscoreLinkText, ConfigDataUtils._0024Shb(configDataTearlessGateChooseEventEffectInfo.DescStrKey));
	}

	private void OnContentEmojiLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("item") && int.TryParse(p2, out var result) && ConfigDataLoader.Instance.GetConfigDataItemInfo(result) != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(result);
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, m_text.gameObject);
		}
	}
}
