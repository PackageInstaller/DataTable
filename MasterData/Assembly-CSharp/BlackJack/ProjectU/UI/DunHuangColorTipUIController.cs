using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DunHuangColorTipUIController : UIControllerBase
{
	public CommonUIStateController m_mainUiState;

	public int m_areaId;

	public int m_colorConfigId;

	[AutoBind("./Detail/Icon/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/ScrollText", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollText/ViewPort/VerText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_colorDesTxt;

	[AutoBind("./Detail/ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnButton;

	[AutoBind("./Detail/ArrowGroup/Right", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBtn;

	[AutoBind("./Detail/ArrowGroup/Left", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftBtn;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_colorNameUIState;

	[AutoBind("./Detail/TitleText/TextTwo", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_twoText1;

	[AutoBind("./Detail/TitleText/TextTwo/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_twoText2;

	[AutoBind("./Detail/TitleText/TextThree", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_threeText1;

	[AutoBind("./Detail/TitleText/TextThree/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_threeText2;

	[AutoBind("./Detail/TitleText/TextThree/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_threeText3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUiState = GetComponent<CommonUIStateController>();
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUiState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(int _1, int _1)
	{
		Debug.Log($"RefreshUI colorConfigId:{_1} areaId:{_1}");
		m_scrollRect.ScrollToTop();
		m_colorConfigId = _1;
		m_areaId = _1;
		ConfigDataDunHuangMuralColorInfo configDataDunHuangMuralColorInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralColorInfo(_1);
		if (configDataDunHuangMuralColorInfo == null)
		{
			Debug.LogError($"colorConfig==null colorConfigId:{_1}");
			return;
		}
		string text = ConfigDataUtils._0024kGb(configDataDunHuangMuralColorInfo.ColorNameStrKey);
		if (text.Length == 2)
		{
			m_colorNameUIState.SetToUIStateExtra("Two", true);
			m_twoText1.text = text.get_Chars(0).ToString();
			m_twoText2.text = text.get_Chars(1).ToString();
		}
		else if (text.Length == 3)
		{
			m_colorNameUIState.SetToUIStateExtra("Three", true);
			m_threeText1.text = text.get_Chars(0).ToString();
			m_threeText2.text = text.get_Chars(1).ToString();
			m_threeText3.text = text.get_Chars(2).ToString();
		}
		else
		{
			Debug.LogError("colorName.Length error! colorName:" + text);
		}
		m_colorDesTxt.text = ConfigDataUtils._0024kGb(configDataDunHuangMuralColorInfo.ColorDescStrKey);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataDunHuangMuralColorInfo.UnlockItem);
		UIUtility.SetItemIcon(m_iconImage, configDataItemInfo.ID, configDataItemInfo.ItemType);
	}

	public void ShowLeftColor()
	{
		Debug.Log("ShowLeftColor");
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(m_areaId);
		int num = 0;
		int num2 = configDataDunHuangMuralPaintInfo.NeedColorInfos.IndexOf(m_colorConfigId);
		num = ((num2 != 0) ? configDataDunHuangMuralPaintInfo.NeedColorInfos.get_Item(num2 - 1) : configDataDunHuangMuralPaintInfo.NeedColorInfos.get_Item(configDataDunHuangMuralPaintInfo.NeedColorInfos.Count - 1));
		RefreshUI(num, m_areaId);
	}

	public void ShowRightColor()
	{
		Debug.Log("ShowRightColor");
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(m_areaId);
		int num = 0;
		int num2 = configDataDunHuangMuralPaintInfo.NeedColorInfos.IndexOf(m_colorConfigId);
		num = ((num2 != configDataDunHuangMuralPaintInfo.NeedColorInfos.Count - 1) ? configDataDunHuangMuralPaintInfo.NeedColorInfos.get_Item(num2 + 1) : configDataDunHuangMuralPaintInfo.NeedColorInfos.get_Item(0));
		RefreshUI(num, m_areaId);
	}
}
