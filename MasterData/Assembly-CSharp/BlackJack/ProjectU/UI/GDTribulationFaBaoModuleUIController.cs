using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoModuleUIController : UIControllerBase
{
	public Action ActionOnBackBtnClick;

	public Action<int> ActionOnActiveBtnClick;

	public Action<string, string, GameObject> ActionOnContentLinkTextClick;

	private int m_gdFabaoInfoId;

	private int m_fabaoPointItemId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/PanelGroup/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moduleDesc;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/PanelGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activeBtn;

	[AutoBind("./Root/PanelGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeBtnState;

	[AutoBind("./Root/PanelGroup/SkipButton/Currency1/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_costItemBtn;

	[AutoBind("./Root/PanelGroup/SkipButton/Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./Root/PanelGroup/SkipButton/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_activeBtn.AddClickListener(OnActiveBtnClick);
		m_backBtn.AddClickListener(OnBackBtnClick);
		if (m_moduleDesc is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_moduleDesc).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public void ShowModuleDescPanel(int _1, bool _1, int _1)
	{
		m_gdFabaoInfoId = _1;
		m_fabaoPointItemId = _1;
		ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(_1);
		m_titleText.SetTextSafely(configDataGDTribulationFaBaoInfo.ModuleName);
		m_moduleDesc.SetTextSafely(configDataGDTribulationFaBaoInfo.ModuleDesc);
		m_itemCount.SetTextSafely(configDataGDTribulationFaBaoInfo.StudyNeedPoints);
		if (_1 > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			m_itemIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		m_activeBtnState.SetToUIStateExtra(_1 ? "Grey" : "Common");
		m_mainState.SetToUIStateExtra("Show");
	}

	public void ClosePanel(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnActiveBtnClick()
	{
		if (ActionOnActiveBtnClick != null)
		{
			ActionOnActiveBtnClick(m_gdFabaoInfoId);
		}
	}

	private void OnBackBtnClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		ActionOnContentLinkTextClick?.Invoke(_1, _1, m_moduleDesc.gameObject);
	}
}
