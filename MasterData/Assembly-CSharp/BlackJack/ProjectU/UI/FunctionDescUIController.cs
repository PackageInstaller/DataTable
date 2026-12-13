using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FunctionDescUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part1;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part2;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part3;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_part4;

	[AutoBind("./Detail/GraphicButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_graphicButton;

	[AutoBind("./Detail/GraphicButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_graphicButtonStateCtrl;

	public void UpdatView(GameFunctionType _1)
	{
		gameObject.SetActive(value: true);
		m_stateCtrl.SetToUIStateExtra("Show");
		ConfigDataExplainDescription functionExplainConfig = FunctionDescUITask.GetFunctionExplainConfig(_1);
		string text = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Name1StrKey) : string.Empty);
		string text2 = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Desc1StrKey) : string.Empty);
		string text3 = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Name2StrKey) : string.Empty);
		string text4 = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Desc2StrKey) : string.Empty);
		string text5 = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Name3StrKey) : string.Empty);
		string text6 = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Desc3StrKey) : string.Empty);
		string text7 = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Name4StrKey) : string.Empty);
		string text8 = ((functionExplainConfig != null) ? ConfigDataUtils._0024kGb(functionExplainConfig.Desc4StrKey) : string.Empty);
		UpdateViewImp(text, text2, text3, text4, text5, text6, text7, text8, (functionExplainConfig != null) ? new List<int>(functionExplainConfig.GuideGraphicIdList) : null);
	}

	public void UpdatView(ConfigDataOperationalActivityDescription _1)
	{
		gameObject.SetActive(value: true);
		m_stateCtrl.SetToUIStateExtra("Show");
		string text = ((_1 != null) ? ConfigDataUtils._0024kGb(_1.Name1StrKey) : string.Empty);
		string text2 = ((_1 != null) ? ConfigDataUtils._0024kGb(_1.Desc1StrKey) : string.Empty);
		string text3 = ((_1 != null) ? ConfigDataUtils._0024kGb(_1.Name2StrKey) : string.Empty);
		string text4 = ((_1 != null) ? ConfigDataUtils._0024kGb(_1.Desc2StrKey) : string.Empty);
		string text5 = ((_1 != null) ? ConfigDataUtils._0024kGb(_1.Name3StrKey) : string.Empty);
		string text6 = ((_1 != null) ? ConfigDataUtils._0024kGb(_1.Desc3StrKey) : string.Empty);
		UpdateViewImp(text, text2, text3, text4, text5, text6, "", "", (_1 != null) ? new List<int>(_1.GuideGraphicIdList) : null);
	}

	public void UpdateView(ConfigDataCardContentDescription _1, UnityAction<string, string> _1 = null)
	{
		m_part1.SetActiveSafely(_1: false);
		m_part2.SetActiveSafely(_1: false);
		m_part3.SetActiveSafely(_1: false);
		m_part4.SetActiveSafely(_1: false);
		m_graphicButton.SetActiveSafely(_1: false);
		if (!string.IsNullOrEmpty(_1.Name1) || !string.IsNullOrEmpty(_1.Desc1))
		{
			m_part1.SetActiveSafely(_1: true);
			m_part1.transform.Find("TitleText").GetComponent<Text>().text = _1.Name1;
			UnderscoreLinkText component = m_part1.transform.Find("UnderLinkText").GetComponent<UnderscoreLinkText>();
			component.SetContentText(_1.Desc1);
			component.OnLinkClick.RemoveAllListeners();
			component.OnLinkClick.AddListener(_1);
			m_part1.GetComponent<CommonUIStateController>().SetToUIStateExtra("Card");
		}
		if (!string.IsNullOrEmpty(_1.Name2) || !string.IsNullOrEmpty(_1.Desc2))
		{
			m_part2.SetActiveSafely(_1: true);
			m_part2.transform.Find("TitleText").GetComponent<Text>().text = _1.Name2;
			UnderscoreLinkText component2 = m_part2.transform.Find("UnderLinkText").GetComponent<UnderscoreLinkText>();
			component2.SetContentText(_1.Desc2);
			component2.OnLinkClick.RemoveAllListeners();
			component2.OnLinkClick.AddListener(_1);
			m_part2.GetComponent<CommonUIStateController>().SetToUIStateExtra("Card");
		}
		if (!string.IsNullOrEmpty(_1.Name3) || !string.IsNullOrEmpty(_1.Desc3))
		{
			m_part3.SetActiveSafely(_1: true);
			m_part3.transform.Find("TitleText").GetComponent<Text>().text = _1.Name3;
			UnderscoreLinkText component3 = m_part3.transform.Find("UnderLinkText").GetComponent<UnderscoreLinkText>();
			component3.SetContentText(_1.Desc3);
			component3.OnLinkClick.RemoveAllListeners();
			component3.OnLinkClick.AddListener(_1);
			m_part3.GetComponent<CommonUIStateController>().SetToUIStateExtra("Card");
		}
		m_stateCtrl.SetToUIStateExtra("ShowCard");
	}

	private void UpdateViewImp(string _1, string _1, string _1, string _1, string _1, string _1, string _1 = "", string _1 = "", List<int> _1 = null)
	{
		m_part1.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", true);
		m_part2.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", true);
		m_part3.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", true);
		m_part4.GetComponent<CommonUIStateController>().SetToUIStateExtra("Normal", true);
		m_part1.transform.Find("TitleText").GetComponent<Text>().text = _1;
		m_part1.transform.Find("DescText").GetComponent<Text>().text = _1;
		m_part2.transform.Find("TitleText").GetComponent<Text>().text = _1;
		m_part2.transform.Find("DescText").GetComponent<Text>().text = _1;
		m_part3.transform.Find("TitleText").GetComponent<Text>().text = _1;
		m_part3.transform.Find("DescText").GetComponent<Text>().text = _1;
		m_part4.transform.Find("TitleText").GetComponent<Text>().text = _1;
		m_part4.transform.Find("DescText").GetComponent<Text>().text = _1;
		m_part1.transform.Find("DropRateText").SetActiveSafely(_1: false);
		m_part1.transform.Find("RewardTitleText").SetActiveSafely(_1: false);
		m_part1.transform.Find("ItemGroup").SetActiveSafely(_1: false);
		m_part2.transform.Find("DropRateText").SetActiveSafely(_1: false);
		m_part2.transform.Find("RewardTitleText").SetActiveSafely(_1: false);
		m_part2.transform.Find("ItemGroup").SetActiveSafely(_1: false);
		m_part3.transform.Find("DropRateText").SetActiveSafely(_1: false);
		m_part3.transform.Find("RewardTitleText").SetActiveSafely(_1: false);
		m_part3.transform.Find("ItemGroup").SetActiveSafely(_1: false);
		m_part4.transform.Find("DropRateText").SetActiveSafely(_1: false);
		m_part4.transform.Find("RewardTitleText").SetActiveSafely(_1: false);
		m_part4.transform.Find("ItemGroup").SetActiveSafely(_1: false);
		m_part1.transform.Find("TitleText").SetActiveSafely(_1: true);
		m_part1.transform.Find("DescText").SetActiveSafely(_1: true);
		m_part2.transform.Find("TitleText").SetActiveSafely(_1: true);
		m_part2.transform.Find("DescText").SetActiveSafely(_1: true);
		m_part3.transform.Find("TitleText").SetActiveSafely(_1: true);
		m_part3.transform.Find("DescText").SetActiveSafely(_1: true);
		m_part4.transform.Find("TitleText").SetActiveSafely(_1: true);
		m_part4.transform.Find("DescText").SetActiveSafely(_1: true);
		m_part1.SetActiveSafely(!string.IsNullOrEmpty(_1) && !string.IsNullOrEmpty(_1));
		m_part2.SetActiveSafely(!string.IsNullOrEmpty(_1) && !string.IsNullOrEmpty(_1));
		m_part3.SetActiveSafely(!string.IsNullOrEmpty(_1) && !string.IsNullOrEmpty(_1));
		m_part4.SetActiveSafely(!string.IsNullOrEmpty(_1) && !string.IsNullOrEmpty(_1));
		bool flag = _1 != null && _1.Count > 0;
		m_graphicButtonStateCtrl.SetToUIStateExtra(flag ? "Show" : "Close", !flag);
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", false, true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_graphicButtonStateCtrl, "Close", !m_graphicButton.gameObject.activeSelf, _1: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}
}
